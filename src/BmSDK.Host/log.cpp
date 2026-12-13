#include <Windows.h>

#include "log.h"

namespace logging {
    static std::wstring logPath;

    void init(const std::filesystem::path& dir) {
        logPath = (dir / L"BmSDK.log").wstring();
        HANDLE file = CreateFileW(logPath.c_str(), GENERIC_WRITE, FILE_SHARE_READ, nullptr, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
        if (file != INVALID_HANDLE_VALUE) {
            CloseHandle(file);
        }
    }

    void write(std::wstring_view msg) {
        const std::wstring line = std::format(L"BmSDK.Host: {}\r\n", msg);
        OutputDebugStringW(line.c_str());

        const int size = WideCharToMultiByte(CP_UTF8, 0, line.data(), (int)line.size(), nullptr, 0, nullptr, nullptr);
        std::string utf8(size, '\0');
        WideCharToMultiByte(CP_UTF8, 0, line.data(), (int)line.size(), utf8.data(), size, nullptr, nullptr);

        // Opened per line: the managed side can't open the log while the host holds a write handle
        HANDLE file = CreateFileW(logPath.c_str(), FILE_APPEND_DATA, FILE_SHARE_READ, nullptr, OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
        if (file == INVALID_HANDLE_VALUE) {
            return;
        }
        DWORD written;
        WriteFile(file, utf8.data(), (DWORD)utf8.size(), &written, nullptr);
        CloseHandle(file);
    }

    std::wstring describe_win32_error(unsigned long code) {
        wchar_t* buffer = nullptr;
        const DWORD length = FormatMessageW(
            FORMAT_MESSAGE_ALLOCATE_BUFFER | FORMAT_MESSAGE_FROM_SYSTEM | FORMAT_MESSAGE_IGNORE_INSERTS,
            nullptr, code, 0, (LPWSTR)&buffer, 0, nullptr);
        std::wstring text = length != 0 ? std::wstring(buffer, length) : L"";
        LocalFree(buffer);

        text.erase(text.find_last_not_of(L"\r\n ") + 1);
        return text.empty() ? std::format(L"error {}", code) : std::format(L"error {}: {}", code, text);
    }

    static DWORD WINAPI show_failure_box(LPVOID param) {
        auto text = static_cast<std::wstring*>(param);
        MessageBoxW(nullptr, text->c_str(), L"BmSDK", MB_OK | MB_ICONERROR | MB_TOPMOST | MB_SETFOREGROUND);
        delete text;
        return 0;
    }

    void report_failure(std::wstring_view msg, bool async) {
        write(msg);

        auto text = new std::wstring(std::format(
            L"BmSDK failed to load, so mods are disabled.\n\n{}\n\nSee {} for details.", msg, logPath));
        if (!async) {
            show_failure_box(text);
            return;
        }

        // The thread starts once the loader lock is released
        HANDLE thread = CreateThread(nullptr, 0, show_failure_box, text, 0, nullptr);
        if (thread) {
            CloseHandle(thread);
        } else {
            delete text;
        }
    }
}
