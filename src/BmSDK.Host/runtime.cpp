#include <filesystem>
#include <string>

#include <Windows.h>

#include <coreclr_delegates.h>
#include <hostfxr.h>
#include <nethost.h>

#include "log.h"
#include "runtime.h"

using namespace std;
using namespace std::filesystem;

namespace runtime {
    // Func aliases for hostfxr
    using HostInitFn = hostfxr_initialize_for_dotnet_command_line_fn;
    using HostGetDelegateFn = hostfxr_get_runtime_delegate_fn;
    using HostCloseFn = hostfxr_close_fn;
    using HostSetErrorWriterFn = hostfxr_set_error_writer_fn;
    using HostLoadAssemblyFn = load_assembly_and_get_function_pointer_fn;
    // Entry point func type alias
    typedef void(CORECLR_DELEGATE_CALLTYPE* ComponentEntryFn)();

    // Funcs from hostfxr
    static HostInitFn hostInitFn = nullptr;
    static HostGetDelegateFn hostGetDelegateFn = nullptr;
    static HostCloseFn hostCloseFn = nullptr;
    static HostLoadAssemblyFn hostLoadAssemblyFn = nullptr;

    path get_exe_dir() {
        wstring result(MAX_PATH, L'\0');
        result.resize(GetModuleFileNameW(NULL, result.data(), (DWORD)result.size()));
        return path(result).parent_path();
    }

    static void* load_library(const char_t* path) {
        HMODULE h = LoadLibraryW(path);
        if (h == nullptr) {
            logging::throw_error(L"Failed to load {} ({})", path, logging::describe_win32_error(GetLastError()));
        }
        return (void*)h;
    }

    static void* get_export(void* h, const char* name) {
        void* f = GetProcAddress((HMODULE)h, name);
        if (f == nullptr) {
            logging::throw_error(L"hostfxr has no export {}", wstring(name, name + strlen(name)));
        }
        return f;
    }

    static void HOSTFXR_CALLTYPE log_hostfxr_error(const char_t* message) {
        logging::log(L"hostfxr: {}", message);
    }

    // Using the nethost library, discover the location of hostfxr and get exports
    static void load_hostfxr(const path& assemblyPath) {
        // Point to local hostfxr.dll (or fall back to global .NET copy if not a publish build)
        get_hostfxr_parameters params{ sizeof(get_hostfxr_parameters), assemblyPath.c_str(), nullptr };

        char_t buffer[MAX_PATH];
        size_t buffer_size = sizeof(buffer) / sizeof(char_t);
        int rc = get_hostfxr_path(buffer, &buffer_size, &params);
        if (rc != 0) {
            logging::throw_error(L"Failed to find hostfxr, is the .NET runtime installed? (0x{:08X})", (uint32_t)rc);
        }
        logging::log(L"Using {}", buffer);

        // Load hostfxr and get desired exports
        void* lib = load_library(buffer);
        auto hostSetErrorWriterFn = (HostSetErrorWriterFn)get_export(lib, "hostfxr_set_error_writer");
        hostInitFn = (HostInitFn)get_export(lib, "hostfxr_initialize_for_dotnet_command_line");
        hostGetDelegateFn = (HostGetDelegateFn)get_export(lib, "hostfxr_get_runtime_delegate");
        hostCloseFn = (HostCloseFn)get_export(lib, "hostfxr_close");

        hostSetErrorWriterFn(log_hostfxr_error);
    }

    // Load and initialize .NET Core and get desired function pointer for scenario
    static HostLoadAssemblyFn get_dotnet_load_assembly(const char_t* assembly_path) {
        // Load .NET Core
        hostfxr_handle cxt = nullptr;
        const char_t* argv[] = { assembly_path };
        int rc = hostInitFn(1, argv, nullptr, &cxt);
        // Positive codes are successes too, e.g. Success_HostAlreadyInitialized
        if (rc < 0 || cxt == nullptr) {
            if (cxt != nullptr) {
                hostCloseFn(cxt);
            }
            logging::throw_error(L"Failed to initialize the .NET runtime (0x{:08X})", (uint32_t)rc);
        }

        // Get the load assembly function pointer
        void* loadAssemblyFn = nullptr;
        rc = hostGetDelegateFn(cxt, hdt_load_assembly_and_get_function_pointer, &loadAssemblyFn);
        hostCloseFn(cxt);
        if (rc != 0 || loadAssemblyFn == nullptr) {
            logging::throw_error(L"Failed to get the .NET load assembly delegate (0x{:08X})", (uint32_t)rc);
        }
        return (HostLoadAssemblyFn)loadAssemblyFn;
    }

    void load_dll() {
        const path dotnetDllPath = get_exe_dir() / L"sdk" / L"BmSDK.dll";

        // Load HostFxr and get exported hosting functions
        load_hostfxr(dotnetDllPath);

        // Initialize and start the .NET Core runtime
        hostLoadAssemblyFn = get_dotnet_load_assembly(dotnetDllPath.c_str());

        // Load managed assembly and get function pointer to a managed method
        const wstring dotnetType = L"BmSDK.Framework.Loader, BmSDK";
        const wstring dotnetMethod = L"GuardedDllMain";

        // Function pointer to managed delegate
        ComponentEntryFn GuardedDllMain = nullptr;
        int rc = hostLoadAssemblyFn(
            dotnetDllPath.c_str(),
            dotnetType.c_str(),
            dotnetMethod.c_str(),
            UNMANAGEDCALLERSONLY_METHOD,
            nullptr,
            (void**)&GuardedDllMain);

        if (rc != 0 || GuardedDllMain == nullptr) {
            logging::throw_error(L"Failed to load {} from {} (0x{:08X})", dotnetMethod, dotnetDllPath.native(), (uint32_t)rc);
        }

        GuardedDllMain();
    }
}
