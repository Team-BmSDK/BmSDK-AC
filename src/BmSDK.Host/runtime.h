#pragma once

#include <filesystem>

namespace runtime {
    /// Returns the directory of the game exe (Binaries/Win32).
    std::filesystem::path get_exe_dir();

    /// Starts the .NET runtime and runs BmSDK's managed entry point. Throws logging::Error on failure.
    void load_dll();
}
