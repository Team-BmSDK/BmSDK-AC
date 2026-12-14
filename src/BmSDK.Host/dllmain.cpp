#include <Windows.h>

#include "Framework/offsets.h"
#include "Framework/detour_manager.h"
#include "log.h"
#include "runtime.h"

static void init_runtime() {
    logging::init(runtime::get_exe_dir());
    try {
        offsets::init();
        DetourRestoreAfterWith();
        DetourManager::RegisterEngineLoopPreInitDetour();
    } catch (const logging::Error& e) {
        logging::report_failure(e.message, true);
    }
}

BOOL APIENTRY DllMain(HMODULE hModule, DWORD ul_reason_for_call, LPVOID lpReserved) {
    switch (ul_reason_for_call) {
        case DLL_PROCESS_ATTACH:
            init_runtime();
            break;
        case DLL_THREAD_ATTACH:
        case DLL_THREAD_DETACH:
        case DLL_PROCESS_DETACH:
            break;
    }
    return TRUE;
}
