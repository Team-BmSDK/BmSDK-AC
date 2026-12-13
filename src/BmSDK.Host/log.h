#pragma once

#include <filesystem>
#include <format>
#include <string>

namespace logging {
    /// Thrown when the host can't continue. Caught where the host gives up and passed to report_failure().
    struct Error {
        std::wstring message;
    };

    /// Creates or truncates BmSDK.log in dir. The managed side appends to it later.
    void init(const std::filesystem::path& dir);

    /// Writes one line to the debugger output and to BmSDK.log.
    void write(std::wstring_view msg);

    template <typename... Args>
    void log(std::wformat_string<Args...> fmt, Args&&... args) {
        write(std::format(fmt, std::forward<Args>(args)...));
    }

    /// Formats a Win32 error code with its system message, e.g. "error 2: The system cannot find the file specified."
    std::wstring describe_win32_error(unsigned long code);

    template <typename... Args>
    [[noreturn]] void throw_error(std::wformat_string<Args...> fmt, Args&&... args) {
        throw Error{ std::format(fmt, std::forward<Args>(args)...) };
    }

    /// Logs msg and shows it in a message box that points to the log.
    /// Pass async when holding the loader lock (DllMain), where a message box can deadlock.
    void report_failure(std::wstring_view msg, bool async = false);
}
