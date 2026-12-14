#include "detour_manager.h"
#include "offsets.h"
#include "../runtime.h"

DECLARE_DETOUR(EngineLoopPreInit, int, __fastcall, void*, void*, void*)

static int __fastcall EngineLoopPreInitDetour(void* a1, void* a2, void* Source) {
    // Init .NET and BmSDK.dll on the first call. On failure the game runs without mods.
    static bool isRuntimeLoadAttempted = false;
    if (!isRuntimeLoadAttempted) {
        isRuntimeLoadAttempted = true;
        try {
            runtime::load_dll();
        } catch (const logging::Error& e) {
            logging::report_failure(e.message);
        }
    }

    // Call original
    return EngineLoopPreInit(a1, a2, Source);
}

void DetourManager::RegisterEngineLoopPreInitDetour() {
    Attach(
        offsets::BaseAddress + offsets::EngineLoopPreInit,
        &EngineLoopPreInit,
        &EngineLoopPreInitDetour
    );
}
