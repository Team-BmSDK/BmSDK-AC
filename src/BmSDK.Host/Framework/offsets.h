#pragma once

#include <Windows.h>
#include <cstdint>

#include "../log.h"

namespace offsets {
    inline constexpr uint32_t TimeDateStampEpic = 0x5D9F84DF;
    inline constexpr uint32_t TimeDateStampSteam = 0x520000F7;

    inline uintptr_t BaseAddress = 0;
    inline uintptr_t EngineLoopPreInit = 0;

    // Identifies the build from the PE header's TimeDateStamp
    inline void init() {
        BaseAddress = (uintptr_t)GetModuleHandle(NULL);

        auto dosHeader = (PIMAGE_DOS_HEADER)BaseAddress;
        auto ntHeaders = (PIMAGE_NT_HEADERS32)(BaseAddress + dosHeader->e_lfanew);

        const DWORD timeDateStamp = ntHeaders->FileHeader.TimeDateStamp;
        switch (timeDateStamp) {
            case TimeDateStampEpic:
                EngineLoopPreInit = 0x7DB210;
                return;
            case TimeDateStampSteam:
                EngineLoopPreInit = 0x7E8F70;
                return;
            default:
                logging::throw_error(L"Unsupported game build (exe TimeDateStamp 0x{:08X})", timeDateStamp);
        }
    }
}
