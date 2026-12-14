#pragma once

#include <Windows.h>

#include <detours/detours.h>

#include "../log.h"

#define DECLARE_DETOUR(NAME, RETURN, CONV, ...) \
    using NAME##Func = RETURN (CONV*)(__VA_ARGS__); \
    NAME##Func NAME = nullptr;

class DetourManager {
private:
    DetourManager() = delete;

public:
    template <typename TFunc>
    inline static void Attach(uintptr_t pOrigAddr, TFunc* pOrigFunc, TFunc pDetourFunc) {
        // Set original function reference
        *pOrigFunc = (TFunc)pOrigAddr;

        // Register detour
        DetourTransactionBegin();
        DetourUpdateThread(GetCurrentThread());
        LONG rc = DetourAttach(&(PVOID&)*pOrigFunc, pDetourFunc);
        if (rc != NO_ERROR) {
            DetourTransactionAbort();
            logging::throw_error(L"Failed to detour 0x{:08X} ({})", pOrigAddr, logging::describe_win32_error(rc));
        }

        rc = DetourTransactionCommit();
        if (rc != NO_ERROR) {
            logging::throw_error(L"Failed to commit the detour of 0x{:08X} ({})", pOrigAddr, logging::describe_win32_error(rc));
        }
    }

    static void RegisterEngineLoopPreInitDetour();
};
