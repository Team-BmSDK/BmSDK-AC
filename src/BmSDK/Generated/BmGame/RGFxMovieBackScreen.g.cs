#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieBackScreen<br/>
/// (size = 748)
/// (flags = 134217878)
/// </summary>
public partial class RGFxMovieBackScreen : BmSDK.BmGame.RGFxMovie, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieBackScreen", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieBackScreen.
    /// </summary>
    public static RGFxMovieBackScreen DefaultObject => (RGFxMovieBackScreen)StaticClass().DefaultObject;

    internal RGFxMovieBackScreen() { }

    /// <summary>
    /// Constructs a new RGFxMovieBackScreen
    /// </summary>
    public RGFxMovieBackScreen(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieBackScreen Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieBackScreen(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieBackScreen>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieBackScreen>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieBackScreen>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieBackScreen>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieBackScreen>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieBackScreen>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieBackScreen>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieBackScreen>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_XI_RiddlerGrid_SelectItem;
    /// <summary>
    /// Function: XI_RiddlerGrid_SelectItem
    /// </summary>
    public unsafe virtual void XI_RiddlerGrid_SelectItem(int GridId, int GridIndex)
    {
        if (__fn_XI_RiddlerGrid_SelectItem?.IsValid != true) __fn_XI_RiddlerGrid_SelectItem = this.FindFunction("XI_RiddlerGrid_SelectItem", true);
        var funcManaged = __fn_XI_RiddlerGrid_SelectItem;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GridId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GridIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_XI_ClosedScreen;
    /// <summary>
    /// Function: XI_ClosedScreen
    /// </summary>
    public unsafe virtual void XI_ClosedScreen(BmSDK.FString ScreenName)
    {
        if (__fn_XI_ClosedScreen?.IsValid != true) __fn_XI_ClosedScreen = this.FindFunction("XI_ClosedScreen", true);
        var funcManaged = __fn_XI_ClosedScreen;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_XI_OpenedScreen;
    /// <summary>
    /// Function: XI_OpenedScreen
    /// </summary>
    public unsafe virtual void XI_OpenedScreen(BmSDK.FString ScreenName)
    {
        if (__fn_XI_OpenedScreen?.IsValid != true) __fn_XI_OpenedScreen = this.FindFunction("XI_OpenedScreen", true);
        var funcManaged = __fn_XI_OpenedScreen;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayRiddle;
    /// <summary>
    /// Function: PlayRiddle
    /// </summary>
    public unsafe virtual void PlayRiddle(int Idx)
    {
        if (__fn_PlayRiddle?.IsValid != true) __fn_PlayRiddle = this.FindFunction("PlayRiddle", true);
        var funcManaged = __fn_PlayRiddle;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Idx, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_DoTickRiddler;
    /// <summary>
    /// Function: DoTickRiddler
    /// </summary>
    public unsafe virtual void DoTickRiddler()
    {
        if (__fn_DoTickRiddler?.IsValid != true) __fn_DoTickRiddler = this.FindFunction("DoTickRiddler", true);
        var funcManaged = __fn_DoTickRiddler;
        byte* paramsPtr = stackalloc byte[0];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_UnloadRiddlerBanks;
    /// <summary>
    /// Function: UnloadRiddlerBanks
    /// </summary>
    public unsafe virtual void UnloadRiddlerBanks()
    {
        if (__fn_UnloadRiddlerBanks?.IsValid != true) __fn_UnloadRiddlerBanks = this.FindFunction("UnloadRiddlerBanks", true);
        var funcManaged = __fn_UnloadRiddlerBanks;
        byte* paramsPtr = stackalloc byte[0];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_LoadRiddlerBanks;
    /// <summary>
    /// Function: LoadRiddlerBanks
    /// </summary>
    public unsafe virtual void LoadRiddlerBanks()
    {
        if (__fn_LoadRiddlerBanks?.IsValid != true) __fn_LoadRiddlerBanks = this.FindFunction("LoadRiddlerBanks", true);
        var funcManaged = __fn_LoadRiddlerBanks;
        byte* paramsPtr = stackalloc byte[0];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_PlayAzraelMinigameDialogue;
    /// <summary>
    /// Function: PlayAzraelMinigameDialogue
    /// </summary>
    public unsafe virtual void PlayAzraelMinigameDialogue(byte dialogue_index)
    {
        if (__fn_PlayAzraelMinigameDialogue?.IsValid != true) __fn_PlayAzraelMinigameDialogue = this.FindFunction("PlayAzraelMinigameDialogue", true);
        var funcManaged = __fn_PlayAzraelMinigameDialogue;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dialogue_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HangUpZsaszPhoneAudio;
    /// <summary>
    /// Function: HangUpZsaszPhoneAudio
    /// </summary>
    public unsafe virtual void HangUpZsaszPhoneAudio()
    {
        if (__fn_HangUpZsaszPhoneAudio?.IsValid != true) __fn_HangUpZsaszPhoneAudio = this.FindFunction("HangUpZsaszPhoneAudio", true);
        var funcManaged = __fn_HangUpZsaszPhoneAudio;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartZsaszPhoneAudio;
    /// <summary>
    /// Function: StartZsaszPhoneAudio
    /// </summary>
    public unsafe virtual bool StartZsaszPhoneAudio()
    {
        if (__fn_StartZsaszPhoneAudio?.IsValid != true) __fn_StartZsaszPhoneAudio = this.FindFunction("StartZsaszPhoneAudio", true);
        var funcManaged = __fn_StartZsaszPhoneAudio;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetZsaszTowerMaximumScoreToReach;
    /// <summary>
    /// Function: GetZsaszTowerMaximumScoreToReach
    /// </summary>
    public unsafe virtual float GetZsaszTowerMaximumScoreToReach()
    {
        if (__fn_GetZsaszTowerMaximumScoreToReach?.IsValid != true) __fn_GetZsaszTowerMaximumScoreToReach = this.FindFunction("GetZsaszTowerMaximumScoreToReach", true);
        var funcManaged = __fn_GetZsaszTowerMaximumScoreToReach;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetZsaszTowerMinimumScoreToReach;
    /// <summary>
    /// Function: GetZsaszTowerMinimumScoreToReach
    /// </summary>
    public unsafe virtual float GetZsaszTowerMinimumScoreToReach()
    {
        if (__fn_GetZsaszTowerMinimumScoreToReach?.IsValid != true) __fn_GetZsaszTowerMinimumScoreToReach = this.FindFunction("GetZsaszTowerMinimumScoreToReach", true);
        var funcManaged = __fn_GetZsaszTowerMinimumScoreToReach;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetZsaszTowerActivationPeriodRange;
    /// <summary>
    /// Function: GetZsaszTowerActivationPeriodRange
    /// </summary>
    public unsafe virtual float GetZsaszTowerActivationPeriodRange()
    {
        if (__fn_GetZsaszTowerActivationPeriodRange?.IsValid != true) __fn_GetZsaszTowerActivationPeriodRange = this.FindFunction("GetZsaszTowerActivationPeriodRange", true);
        var funcManaged = __fn_GetZsaszTowerActivationPeriodRange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetZsaszTowerActivationMinPeriod;
    /// <summary>
    /// Function: GetZsaszTowerActivationMinPeriod
    /// </summary>
    public unsafe virtual float GetZsaszTowerActivationMinPeriod()
    {
        if (__fn_GetZsaszTowerActivationMinPeriod?.IsValid != true) __fn_GetZsaszTowerActivationMinPeriod = this.FindFunction("GetZsaszTowerActivationMinPeriod", true);
        var funcManaged = __fn_GetZsaszTowerActivationMinPeriod;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetZsaszPercentAccumulatedPerSecondOnTarget;
    /// <summary>
    /// Function: GetZsaszPercentAccumulatedPerSecondOnTarget
    /// </summary>
    public unsafe virtual float GetZsaszPercentAccumulatedPerSecondOnTarget()
    {
        if (__fn_GetZsaszPercentAccumulatedPerSecondOnTarget?.IsValid != true) __fn_GetZsaszPercentAccumulatedPerSecondOnTarget = this.FindFunction("GetZsaszPercentAccumulatedPerSecondOnTarget", true);
        var funcManaged = __fn_GetZsaszPercentAccumulatedPerSecondOnTarget;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetZsaszInterTowerMovementPeriod;
    /// <summary>
    /// Function: GetZsaszInterTowerMovementPeriod
    /// </summary>
    public unsafe virtual float GetZsaszInterTowerMovementPeriod()
    {
        if (__fn_GetZsaszInterTowerMovementPeriod?.IsValid != true) __fn_GetZsaszInterTowerMovementPeriod = this.FindFunction("GetZsaszInterTowerMovementPeriod", true);
        var funcManaged = __fn_GetZsaszInterTowerMovementPeriod;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DoTickZsasz;
    /// <summary>
    /// Function: DoTickZsasz
    /// </summary>
    public unsafe virtual void DoTickZsasz()
    {
        if (__fn_DoTickZsasz?.IsValid != true) __fn_DoTickZsasz = this.FindFunction("DoTickZsasz", true);
        var funcManaged = __fn_DoTickZsasz;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetZsaszTickEnabled;
    /// <summary>
    /// Function: SetZsaszTickEnabled
    /// </summary>
    public unsafe virtual void SetZsaszTickEnabled(bool should_enable)
    {
        if (__fn_SetZsaszTickEnabled?.IsValid != true) __fn_SetZsaszTickEnabled = this.FindFunction("SetZsaszTickEnabled", true);
        var funcManaged = __fn_SetZsaszTickEnabled;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(should_enable, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRumbleFromFlash;
    /// <summary>
    /// Function: SetRumbleFromFlash
    /// </summary>
    public unsafe virtual void SetRumbleFromFlash(float left_rumble, float right_rumble)
    {
        if (__fn_SetRumbleFromFlash?.IsValid != true) __fn_SetRumbleFromFlash = this.FindFunction("SetRumbleFromFlash", true);
        var funcManaged = __fn_SetRumbleFromFlash;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(left_rumble, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(right_rumble, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMouseCursorEnabled;
    /// <summary>
    /// Function: SetMouseCursorEnabled
    /// </summary>
    public unsafe virtual void SetMouseCursorEnabled(bool is_enabled)
    {
        if (__fn_SetMouseCursorEnabled?.IsValid != true) __fn_SetMouseCursorEnabled = this.FindFunction("SetMouseCursorEnabled", true);
        var funcManaged = __fn_SetMouseCursorEnabled;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_enabled, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PreemptivelyBlockInputForMinigame;
    /// <summary>
    /// Function: PreemptivelyBlockInputForMinigame
    /// </summary>
    public unsafe virtual void PreemptivelyBlockInputForMinigame()
    {
        if (__fn_PreemptivelyBlockInputForMinigame?.IsValid != true) __fn_PreemptivelyBlockInputForMinigame = this.FindFunction("PreemptivelyBlockInputForMinigame", true);
        var funcManaged = __fn_PreemptivelyBlockInputForMinigame;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ResetMousePosition;
    /// <summary>
    /// Function: ResetMousePosition
    /// </summary>
    public unsafe virtual void ResetMousePosition(float x_prop, float y_prop)
    {
        if (__name_ResetMousePosition.Index == 0) __name_ResetMousePosition = new("ResetMousePosition");
        var funcManaged = this.FindFunction(__name_ResetMousePosition, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(x_prop, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(y_prop, paramsPtr + 4);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_RiddlerSave;
    /// <summary>
    /// Function: RiddlerSave
    /// </summary>
    public unsafe virtual void RiddlerSave(int LocIndex, int IndexX, int IndexY)
    {
        if (__fn_RiddlerSave?.IsValid != true) __fn_RiddlerSave = this.FindFunction("RiddlerSave", true);
        var funcManaged = __fn_RiddlerSave;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IndexX, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IndexY, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockRiddlerRow;
    /// <summary>
    /// Function: UnlockRiddlerRow
    /// </summary>
    public unsafe virtual BmSDK.FString UnlockRiddlerRow(int LocIndex, int RowIndex)
    {
        if (__fn_UnlockRiddlerRow?.IsValid != true) __fn_UnlockRiddlerRow = this.FindFunction("UnlockRiddlerRow", true);
        var funcManaged = __fn_UnlockRiddlerRow;
        byte* paramsPtr = stackalloc byte[53];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RowIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_PrepBatmanChallengeRequirements;
    /// <summary>
    /// Function: PrepBatmanChallengeRequirements
    /// </summary>
    public unsafe virtual void PrepBatmanChallengeRequirements(out BmSDK.TArray<int> AreNotPossible)
    {
        if (__fn_PrepBatmanChallengeRequirements?.IsValid != true) __fn_PrepBatmanChallengeRequirements = this.FindFunction("PrepBatmanChallengeRequirements", true);
        var funcManaged = __fn_PrepBatmanChallengeRequirements;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        AreNotPossible = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_GetBatmanItemInfo;
    /// <summary>
    /// Function: GetBatmanItemInfo
    /// </summary>
    public unsafe virtual BmSDK.FString GetBatmanItemInfo(int InChallengeId)
    {
        if (__fn_GetBatmanItemInfo?.IsValid != true) __fn_GetBatmanItemInfo = this.FindFunction("GetBatmanItemInfo", true);
        var funcManaged = __fn_GetBatmanItemInfo;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InChallengeId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetBatmanItemDetails;
    /// <summary>
    /// Function: GetBatmanItemDetails
    /// </summary>
    public unsafe virtual BmSDK.FString GetBatmanItemDetails(int InChallengeId)
    {
        if (__fn_GetBatmanItemDetails?.IsValid != true) __fn_GetBatmanItemDetails = this.FindFunction("GetBatmanItemDetails", true);
        var funcManaged = __fn_GetBatmanItemDetails;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InChallengeId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ClearRiddlerNewLocation;
    /// <summary>
    /// Function: ClearRiddlerNewLocation
    /// </summary>
    public unsafe virtual void ClearRiddlerNewLocation(int LocIndex)
    {
        if (__fn_ClearRiddlerNewLocation?.IsValid != true) __fn_ClearRiddlerNewLocation = this.FindFunction("ClearRiddlerNewLocation", true);
        var funcManaged = __fn_ClearRiddlerNewLocation;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickOffRiddlerItem;
    /// <summary>
    /// Function: TickOffRiddlerItem
    /// </summary>
    public unsafe virtual void TickOffRiddlerItem(int LocIndex, int ItemIndex, int Value)
    {
        if (__fn_TickOffRiddlerItem?.IsValid != true) __fn_TickOffRiddlerItem = this.FindFunction("TickOffRiddlerItem", true);
        var funcManaged = __fn_TickOffRiddlerItem;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemIndex, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CountRiddlerPercentGot;
    /// <summary>
    /// Function: CountRiddlerPercentGot
    /// </summary>
    public unsafe virtual BmSDK.FString CountRiddlerPercentGot()
    {
        if (__fn_CountRiddlerPercentGot?.IsValid != true) __fn_CountRiddlerPercentGot = this.FindFunction("CountRiddlerPercentGot", true);
        var funcManaged = __fn_CountRiddlerPercentGot;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RequestRiddlerPageData;
    /// <summary>
    /// Function: RequestRiddlerPageData
    /// </summary>
    public unsafe virtual void RequestRiddlerPageData(BmSDK.FString TargetPath, int LocIndex)
    {
        if (__fn_RequestRiddlerPageData?.IsValid != true) __fn_RequestRiddlerPageData = this.FindFunction("RequestRiddlerPageData", true);
        var funcManaged = __fn_RequestRiddlerPageData;
        byte* paramsPtr = stackalloc byte[96];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocIndex, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestRiddlerData;
    /// <summary>
    /// Function: RequestRiddlerData
    /// </summary>
    public unsafe virtual void RequestRiddlerData(BmSDK.FString TargetPath)
    {
        if (__fn_RequestRiddlerData?.IsValid != true) __fn_RequestRiddlerData = this.FindFunction("RequestRiddlerData", true);
        var funcManaged = __fn_RequestRiddlerData;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenRiddler;
    /// <summary>
    /// Function: OpenRiddler
    /// </summary>
    public unsafe virtual void OpenRiddler()
    {
        if (__fn_OpenRiddler?.IsValid != true) __fn_OpenRiddler = this.FindFunction("OpenRiddler", true);
        var funcManaged = __fn_OpenRiddler;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearNewRingingPhone;
    /// <summary>
    /// Function: ClearNewRingingPhone
    /// </summary>
    public unsafe virtual void ClearNewRingingPhone()
    {
        if (__fn_ClearNewRingingPhone?.IsValid != true) __fn_ClearNewRingingPhone = this.FindFunction("ClearNewRingingPhone", true);
        var funcManaged = __fn_ClearNewRingingPhone;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsNewRingingPhone;
    /// <summary>
    /// Function: IsNewRingingPhone
    /// </summary>
    public unsafe virtual bool IsNewRingingPhone()
    {
        if (__fn_IsNewRingingPhone?.IsValid != true) __fn_IsNewRingingPhone = this.FindFunction("IsNewRingingPhone", true);
        var funcManaged = __fn_IsNewRingingPhone;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsZsaszRaceComplete;
    /// <summary>
    /// Function: IsZsaszRaceComplete
    /// </summary>
    public unsafe virtual bool IsZsaszRaceComplete(int race_index)
    {
        if (__fn_IsZsaszRaceComplete?.IsValid != true) __fn_IsZsaszRaceComplete = this.FindFunction("IsZsaszRaceComplete", true);
        var funcManaged = __fn_IsZsaszRaceComplete;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(race_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetZsaszRingingPhone;
    /// <summary>
    /// Function: GetZsaszRingingPhone
    /// </summary>
    public unsafe virtual int GetZsaszRingingPhone()
    {
        if (__fn_GetZsaszRingingPhone?.IsValid != true) __fn_GetZsaszRingingPhone = this.FindFunction("GetZsaszRingingPhone", true);
        var funcManaged = __fn_GetZsaszRingingPhone;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetNumRacesCompleted;
    /// <summary>
    /// Function: GetNumRacesCompleted
    /// </summary>
    public unsafe virtual int GetNumRacesCompleted()
    {
        if (__name_GetNumRacesCompleted.Index == 0) __name_GetNumRacesCompleted = new("GetNumRacesCompleted");
        var funcManaged = this.FindFunction(__name_GetNumRacesCompleted, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetZsaszIntroSequenceDelayRemaining;
    /// <summary>
    /// Function: GetZsaszIntroSequenceDelayRemaining
    /// </summary>
    public unsafe virtual float GetZsaszIntroSequenceDelayRemaining()
    {
        if (__fn_GetZsaszIntroSequenceDelayRemaining?.IsValid != true) __fn_GetZsaszIntroSequenceDelayRemaining = this.FindFunction("GetZsaszIntroSequenceDelayRemaining", true);
        var funcManaged = __fn_GetZsaszIntroSequenceDelayRemaining;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetCharacterPercentage;
    /// <summary>
    /// Function: SetCharacterPercentage
    /// </summary>
    public unsafe virtual void SetCharacterPercentage(int CharacterIndex, int PercentageValue)
    {
        if (__fn_SetCharacterPercentage?.IsValid != true) __fn_SetCharacterPercentage = this.FindFunction("SetCharacterPercentage", true);
        var funcManaged = __fn_SetCharacterPercentage;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CharacterIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PercentageValue, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCharacterProgress;
    /// <summary>
    /// Function: SetCharacterProgress
    /// </summary>
    public unsafe virtual void SetCharacterProgress(int CharacterIndex, int ProgressValue)
    {
        if (__fn_SetCharacterProgress?.IsValid != true) __fn_SetCharacterProgress = this.FindFunction("SetCharacterProgress", true);
        var funcManaged = __fn_SetCharacterProgress;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CharacterIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ProgressValue, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCharacterProgressText;
    /// <summary>
    /// Function: SetCharacterProgressText
    /// </summary>
    public unsafe virtual void SetCharacterProgressText(int CharacterIndex, int TextId)
    {
        if (__fn_SetCharacterProgressText?.IsValid != true) __fn_SetCharacterProgressText = this.FindFunction("SetCharacterProgressText", true);
        var funcManaged = __fn_SetCharacterProgressText;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CharacterIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextId, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCharacterSynopsisText;
    /// <summary>
    /// Function: SetCharacterSynopsisText
    /// </summary>
    public unsafe virtual void SetCharacterSynopsisText(int CharacterIndex, int TextId)
    {
        if (__fn_SetCharacterSynopsisText?.IsValid != true) __fn_SetCharacterSynopsisText = this.FindFunction("SetCharacterSynopsisText", true);
        var funcManaged = __fn_SetCharacterSynopsisText;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CharacterIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextId, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestProgressData;
    /// <summary>
    /// Function: RequestProgressData
    /// </summary>
    public unsafe virtual void RequestProgressData(BmSDK.FString TargetPath)
    {
        if (__fn_RequestProgressData?.IsValid != true) __fn_RequestProgressData = this.FindFunction("RequestProgressData", true);
        var funcManaged = __fn_RequestProgressData;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetProgressCharacterList;
    /// <summary>
    /// Function: GetProgressCharacterList
    /// </summary>
    public unsafe virtual void GetProgressCharacterList(BmSDK.BmGame.RPersistentData PData, BmSDK.BmGame.RPersistentShared PShared, out BmSDK.TArray<BmSDK.FString> CharList, out BmSDK.TArray<int> BioUnlockedList)
    {
        if (__fn_GetProgressCharacterList?.IsValid != true) __fn_GetProgressCharacterList = this.FindFunction("GetProgressCharacterList", true);
        var funcManaged = __fn_GetProgressCharacterList;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PData, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PShared, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        CharList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(paramsPtr + 8);
        BioUnlockedList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(paramsPtr + 20);
        return;
    }

    private static BmSDK.Function __fn_EnygmaSave;
    /// <summary>
    /// Function: EnygmaSave
    /// </summary>
    public unsafe virtual void EnygmaSave(int IndexLeft, int IndexRight)
    {
        if (__fn_EnygmaSave?.IsValid != true) __fn_EnygmaSave = this.FindFunction("EnygmaSave", true);
        var funcManaged = __fn_EnygmaSave;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IndexLeft, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IndexRight, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnygmaGotEnoughMsgDone;
    /// <summary>
    /// Function: EnygmaGotEnoughMsgDone
    /// </summary>
    public unsafe virtual bool EnygmaGotEnoughMsgDone()
    {
        if (__fn_EnygmaGotEnoughMsgDone?.IsValid != true) __fn_EnygmaGotEnoughMsgDone = this.FindFunction("EnygmaGotEnoughMsgDone", true);
        var funcManaged = __fn_EnygmaGotEnoughMsgDone;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PlayEnygmaDialogue;
    /// <summary>
    /// Function: PlayEnygmaDialogue
    /// </summary>
    public unsafe virtual void PlayEnygmaDialogue(int PlayId)
    {
        if (__fn_PlayEnygmaDialogue?.IsValid != true) __fn_PlayEnygmaDialogue = this.FindFunction("PlayEnygmaDialogue", true);
        var funcManaged = __fn_PlayEnygmaDialogue;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GuessRiddle;
    /// <summary>
    /// Function: GuessRiddle
    /// </summary>
    public unsafe virtual void GuessRiddle(bool bCorrectGuess, int RiddleId)
    {
        if (__fn_GuessRiddle?.IsValid != true) __fn_GuessRiddle = this.FindFunction("GuessRiddle", true);
        var funcManaged = __fn_GuessRiddle;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCorrectGuess, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RiddleId, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetCooldownTimer;
    /// <summary>
    /// Function: GetCooldownTimer
    /// </summary>
    public unsafe virtual float GetCooldownTimer()
    {
        if (__fn_GetCooldownTimer?.IsValid != true) __fn_GetCooldownTimer = this.FindFunction("GetCooldownTimer", true);
        var funcManaged = __fn_GetCooldownTimer;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetEnygmaRiddleNumber;
    /// <summary>
    /// Function: GetEnygmaRiddleNumber
    /// </summary>
    public unsafe virtual int GetEnygmaRiddleNumber()
    {
        if (__fn_GetEnygmaRiddleNumber?.IsValid != true) __fn_GetEnygmaRiddleNumber = this.FindFunction("GetEnygmaRiddleNumber", true);
        var funcManaged = __fn_GetEnygmaRiddleNumber;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsEnygmaRiddleActive;
    /// <summary>
    /// Function: IsEnygmaRiddleActive
    /// </summary>
    public unsafe virtual bool IsEnygmaRiddleActive()
    {
        if (__fn_IsEnygmaRiddleActive?.IsValid != true) __fn_IsEnygmaRiddleActive = this.FindFunction("IsEnygmaRiddleActive", true);
        var funcManaged = __fn_IsEnygmaRiddleActive;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsEnygmaRiddleSolved;
    /// <summary>
    /// Function: IsEnygmaRiddleSolved
    /// </summary>
    public unsafe virtual bool IsEnygmaRiddleSolved()
    {
        if (__fn_IsEnygmaRiddleSolved?.IsValid != true) __fn_IsEnygmaRiddleSolved = this.FindFunction("IsEnygmaRiddleSolved", true);
        var funcManaged = __fn_IsEnygmaRiddleSolved;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RequestEnygmaData;
    /// <summary>
    /// Function: RequestEnygmaData
    /// </summary>
    public unsafe virtual void RequestEnygmaData(BmSDK.FString TargetPath)
    {
        if (__fn_RequestEnygmaData?.IsValid != true) __fn_RequestEnygmaData = this.FindFunction("RequestEnygmaData", true);
        var funcManaged = __fn_RequestEnygmaData;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenEnygma;
    /// <summary>
    /// Function: OpenEnygma
    /// </summary>
    public unsafe virtual void OpenEnygma()
    {
        if (__fn_OpenEnygma?.IsValid != true) __fn_OpenEnygma = this.FindFunction("OpenEnygma", true);
        var funcManaged = __fn_OpenEnygma;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LoadedBioPackage;
    /// <summary>
    /// Function: LoadedBioPackage
    /// </summary>
    public unsafe virtual void LoadedBioPackage()
    {
        if (__fn_LoadedBioPackage?.IsValid != true) __fn_LoadedBioPackage = this.FindFunction("LoadedBioPackage", true);
        var funcManaged = __fn_LoadedBioPackage;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LoadBioPackageSF;
    /// <summary>
    /// Function: LoadBioPackageSF
    /// </summary>
    public unsafe virtual void LoadBioPackageSF(BmSDK.FString PackageName, BmSDK.FString TheBioCallback)
    {
        if (__fn_LoadBioPackageSF?.IsValid != true) __fn_LoadBioPackageSF = this.FindFunction("LoadBioPackageSF", true);
        var funcManaged = __fn_LoadBioPackageSF;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PackageName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheBioCallback, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_CancelBioPackagesSF;
    /// <summary>
    /// Function: CancelBioPackagesSF
    /// </summary>
    public unsafe virtual void CancelBioPackagesSF()
    {
        if (__fn_CancelBioPackagesSF?.IsValid != true) __fn_CancelBioPackagesSF = this.FindFunction("CancelBioPackagesSF", true);
        var funcManaged = __fn_CancelBioPackagesSF;
        byte* paramsPtr = stackalloc byte[0];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_BioSave;
    /// <summary>
    /// Function: BioSave
    /// </summary>
    public unsafe virtual void BioSave(int LocIndex, int Loc0Index, int Loc1Index, int Loc2Index, int PageIndex, int TapeIndex)
    {
        if (__fn_BioSave?.IsValid != true) __fn_BioSave = this.FindFunction("BioSave", true);
        var funcManaged = __fn_BioSave;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc0Index, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc1Index, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc2Index, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PageIndex, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TapeIndex, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearCityStoryNew;
    /// <summary>
    /// Function: ClearCityStoryNew
    /// </summary>
    public unsafe virtual void ClearCityStoryNew(int Index)
    {
        if (__fn_ClearCityStoryNew?.IsValid != true) __fn_ClearCityStoryNew = this.FindFunction("ClearCityStoryNew", true);
        var funcManaged = __fn_ClearCityStoryNew;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearBioNew;
    /// <summary>
    /// Function: ClearBioNew
    /// </summary>
    public unsafe virtual void ClearBioNew(int Index)
    {
        if (__fn_ClearBioNew?.IsValid != true) __fn_ClearBioNew = this.FindFunction("ClearBioNew", true);
        var funcManaged = __fn_ClearBioNew;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestBiosLocNews;
    /// <summary>
    /// Function: RequestBiosLocNews
    /// </summary>
    public unsafe virtual void RequestBiosLocNews(BmSDK.FString TargetPath)
    {
        if (__fn_RequestBiosLocNews?.IsValid != true) __fn_RequestBiosLocNews = this.FindFunction("RequestBiosLocNews", true);
        var funcManaged = __fn_RequestBiosLocNews;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestBiosData;
    /// <summary>
    /// Function: RequestBiosData
    /// </summary>
    public unsafe virtual void RequestBiosData(int PageId, BmSDK.FString TargetPath)
    {
        if (__fn_RequestBiosData?.IsValid != true) __fn_RequestBiosData = this.FindFunction("RequestBiosData", true);
        var funcManaged = __fn_RequestBiosData;
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PageId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestBiosBaseData;
    /// <summary>
    /// Function: RequestBiosBaseData
    /// </summary>
    public unsafe virtual void RequestBiosBaseData(BmSDK.FString TargetPath)
    {
        if (__fn_RequestBiosBaseData?.IsValid != true) __fn_RequestBiosBaseData = this.FindFunction("RequestBiosBaseData", true);
        var funcManaged = __fn_RequestBiosBaseData;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetBioCharacterList;
    /// <summary>
    /// Function: GetBioCharacterList
    /// </summary>
    public unsafe virtual void GetBioCharacterList(out BmSDK.TArray<BmSDK.FString> CharList)
    {
        if (__fn_GetBioCharacterList?.IsValid != true) __fn_GetBioCharacterList = this.FindFunction("GetBioCharacterList", true);
        var funcManaged = __fn_GetBioCharacterList;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        CharList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_OpenBios;
    /// <summary>
    /// Function: OpenBios
    /// </summary>
    public unsafe virtual void OpenBios(BmSDK.BmGame.RPersistentData.EBioCharacter Bio_Character, int PageId, int TapeID, bool bAutoPlayTape, int CityIndex = default)
    {
        if (__fn_OpenBios?.IsValid != true) __fn_OpenBios = this.FindFunction("OpenBios", true);
        var funcManaged = __fn_OpenBios;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Bio_Character, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PageId, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TapeID, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAutoPlayTape, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CityIndex, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpgradeSave;
    /// <summary>
    /// Function: UpgradeSave
    /// </summary>
    public unsafe virtual void UpgradeSave(int CategoryIndex, int ItemIndex)
    {
        if (__fn_UpgradeSave?.IsValid != true) __fn_UpgradeSave = this.FindFunction("UpgradeSave", true);
        var funcManaged = __fn_UpgradeSave;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CategoryIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleTutorial;
    /// <summary>
    /// Function: ToggleTutorial
    /// </summary>
    public unsafe virtual void ToggleTutorial(BmSDK.FString ItemName, BmSDK.BmGame.RPersistentData.ETutorialType TutorialID)
    {
        if (__fn_ToggleTutorial?.IsValid != true) __fn_ToggleTutorial = this.FindFunction("ToggleTutorial", true);
        var funcManaged = __fn_ToggleTutorial;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TutorialID, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsTutorialEnabled;
    /// <summary>
    /// Function: IsTutorialEnabled
    /// </summary>
    public unsafe virtual bool IsTutorialEnabled(BmSDK.FString ItemName, BmSDK.BmGame.RPersistentData.ETutorialType TutorialID)
    {
        if (__fn_IsTutorialEnabled?.IsValid != true) __fn_IsTutorialEnabled = this.FindFunction("IsTutorialEnabled", true);
        var funcManaged = __fn_IsTutorialEnabled;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TutorialID, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_UnlockUpgrade;
    /// <summary>
    /// Function: UnlockUpgrade
    /// </summary>
    public unsafe virtual void UnlockUpgrade(BmSDK.FString ItemName, BmSDK.BmGame.RPersistentData.ETutorialType TutorialID, bool bIsCatwomanUpgrade)
    {
        if (__fn_UnlockUpgrade?.IsValid != true) __fn_UnlockUpgrade = this.FindFunction("UnlockUpgrade", true);
        var funcManaged = __fn_UnlockUpgrade;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TutorialID, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsCatwomanUpgrade, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearUpgradeNew;
    /// <summary>
    /// Function: ClearUpgradeNew
    /// </summary>
    public unsafe virtual void ClearUpgradeNew(int Index)
    {
        if (__fn_ClearUpgradeNew?.IsValid != true) __fn_ClearUpgradeNew = this.FindFunction("ClearUpgradeNew", true);
        var funcManaged = __fn_ClearUpgradeNew;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestUpgradeScoreData;
    /// <summary>
    /// Function: RequestUpgradeScoreData
    /// </summary>
    public unsafe virtual void RequestUpgradeScoreData(BmSDK.FString TargetPath)
    {
        if (__fn_RequestUpgradeScoreData?.IsValid != true) __fn_RequestUpgradeScoreData = this.FindFunction("RequestUpgradeScoreData", true);
        var funcManaged = __fn_RequestUpgradeScoreData;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetXPNeededStr;
    /// <summary>
    /// Function: GetXPNeededStr
    /// </summary>
    public unsafe virtual BmSDK.FString GetXPNeededStr(int XPNeeded)
    {
        if (__fn_GetXPNeededStr?.IsValid != true) __fn_GetXPNeededStr = this.FindFunction("GetXPNeededStr", true);
        var funcManaged = __fn_GetXPNeededStr;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPNeeded, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_RequestUpgradeItems;
    /// <summary>
    /// Function: RequestUpgradeItems
    /// </summary>
    public unsafe virtual void RequestUpgradeItems(BmSDK.FString TargetPath, int CategoryId)
    {
        if (__fn_RequestUpgradeItems?.IsValid != true) __fn_RequestUpgradeItems = this.FindFunction("RequestUpgradeItems", true);
        var funcManaged = __fn_RequestUpgradeItems;
        byte* paramsPtr = stackalloc byte[200];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CategoryId, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestUpgradeData;
    /// <summary>
    /// Function: RequestUpgradeData
    /// </summary>
    public unsafe virtual void RequestUpgradeData(BmSDK.FString TargetPath)
    {
        if (__fn_RequestUpgradeData?.IsValid != true) __fn_RequestUpgradeData = this.FindFunction("RequestUpgradeData", true);
        var funcManaged = __fn_RequestUpgradeData;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenUpgrades;
    /// <summary>
    /// Function: OpenUpgrades
    /// </summary>
    public unsafe virtual void OpenUpgrades()
    {
        if (__fn_OpenUpgrades?.IsValid != true) __fn_OpenUpgrades = this.FindFunction("OpenUpgrades", true);
        var funcManaged = __fn_OpenUpgrades;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetStickAngMag;
    /// <summary>
    /// Function: GetStickAngMag
    /// </summary>
    public unsafe virtual void GetStickAngMag(BmSDK.FString TargetBasePath)
    {
        if (__fn_GetStickAngMag?.IsValid != true) __fn_GetStickAngMag = this.FindFunction("GetStickAngMag", true);
        var funcManaged = __fn_GetStickAngMag;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetBasePath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetCameraRotation;
    /// <summary>
    /// Function: GetCameraRotation
    /// </summary>
    public unsafe virtual float GetCameraRotation(int Axis)
    {
        if (__fn_GetCameraRotation?.IsValid != true) __fn_GetCameraRotation = this.FindFunction("GetCameraRotation", true);
        var funcManaged = __fn_GetCameraRotation;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Axis, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetPlayerRotation;
    /// <summary>
    /// Function: GetPlayerRotation
    /// </summary>
    public unsafe virtual float GetPlayerRotation(int Axis)
    {
        if (__fn_GetPlayerRotation?.IsValid != true) __fn_GetPlayerRotation = this.FindFunction("GetPlayerRotation", true);
        var funcManaged = __fn_GetPlayerRotation;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Axis, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetPlayerRoomDescription;
    /// <summary>
    /// Function: GetPlayerRoomDescription
    /// </summary>
    public unsafe virtual BmSDK.FString GetPlayerRoomDescription()
    {
        if (__fn_GetPlayerRoomDescription?.IsValid != true) __fn_GetPlayerRoomDescription = this.FindFunction("GetPlayerRoomDescription", true);
        var funcManaged = __fn_GetPlayerRoomDescription;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StopMapIconDialogue;
    /// <summary>
    /// Function: StopMapIconDialogue
    /// </summary>
    public unsafe virtual void StopMapIconDialogue(BmSDK.FString IconName)
    {
        if (__fn_StopMapIconDialogue?.IsValid != true) __fn_StopMapIconDialogue = this.FindFunction("StopMapIconDialogue", true);
        var funcManaged = __fn_StopMapIconDialogue;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IconName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayMapIconDialogue;
    /// <summary>
    /// Function: PlayMapIconDialogue
    /// </summary>
    public unsafe virtual BmSDK.FString PlayMapIconDialogue(BmSDK.FString IconName)
    {
        if (__fn_PlayMapIconDialogue?.IsValid != true) __fn_PlayMapIconDialogue = this.FindFunction("PlayMapIconDialogue", true);
        var funcManaged = __fn_PlayMapIconDialogue;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IconName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_RiddleNameCorrect;
    /// <summary>
    /// Function: RiddleNameCorrect
    /// </summary>
    public unsafe virtual BmSDK.FString RiddleNameCorrect(BmSDK.FString ItemName, BmSDK.FString InName)
    {
        if (__name_RiddleNameCorrect.Index == 0) __name_RiddleNameCorrect = new("RiddleNameCorrect");
        var funcManaged = this.FindFunction(__name_RiddleNameCorrect, false);
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_SetCustomWaypointSideStoryInfo;
    /// <summary>
    /// Function: SetCustomWaypointSideStoryInfo
    /// </summary>
    public unsafe virtual void SetCustomWaypointSideStoryInfo(BmSDK.FString SS_Character, BmSDK.FString VisibleFlag, BmSDK.FString DoneFlag, BmSDK.FString StatesNew)
    {
        if (__fn_SetCustomWaypointSideStoryInfo?.IsValid != true) __fn_SetCustomWaypointSideStoryInfo = this.FindFunction("SetCustomWaypointSideStoryInfo", true);
        var funcManaged = __fn_SetCustomWaypointSideStoryInfo;
        byte* paramsPtr = stackalloc byte[84];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SS_Character, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(VisibleFlag, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DoneFlag, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StatesNew, paramsPtr + 36);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCustomWaypoint;
    /// <summary>
    /// Function: SetCustomWaypoint
    /// </summary>
    public unsafe virtual void SetCustomWaypoint(bool bEnabled, float atX, float atY, float atZ, BmSDK.FString WayPointName, BmSDK.FString WayPointTypeName, BmSDK.FString WayPointSubTypeName)
    {
        if (__fn_SetCustomWaypoint?.IsValid != true) __fn_SetCustomWaypoint = this.FindFunction("SetCustomWaypoint", true);
        var funcManaged = __fn_SetCustomWaypoint;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnabled, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(atX, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(atY, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(atZ, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WayPointName, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WayPointTypeName, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WayPointSubTypeName, paramsPtr + 40);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveMapObj;
    /// <summary>
    /// Function: RemoveMapObj
    /// </summary>
    public unsafe virtual void RemoveMapObj(BmSDK.FString ItemName)
    {
        if (__fn_RemoveMapObj?.IsValid != true) __fn_RemoveMapObj = this.FindFunction("RemoveMapObj", true);
        var funcManaged = __fn_RemoveMapObj;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MapSave;
    /// <summary>
    /// Function: MapSave
    /// </summary>
    public unsafe virtual void MapSave(int DBIndex)
    {
        if (__fn_MapSave?.IsValid != true) __fn_MapSave = this.FindFunction("MapSave", true);
        var funcManaged = __fn_MapSave;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DBIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FetchCWLootCount;
    /// <summary>
    /// Function: FetchCWLootCount
    /// </summary>
    public unsafe virtual void FetchCWLootCount(BmSDK.FString TargetPath)
    {
        if (__fn_FetchCWLootCount?.IsValid != true) __fn_FetchCWLootCount = this.FindFunction("FetchCWLootCount", true);
        var funcManaged = __fn_FetchCWLootCount;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FetchRiddlerSecretsCounts;
    /// <summary>
    /// Function: FetchRiddlerSecretsCounts
    /// </summary>
    public unsafe virtual void FetchRiddlerSecretsCounts(BmSDK.FString TargetPath, BmSDK.FString MapName)
    {
        if (__fn_FetchRiddlerSecretsCounts?.IsValid != true) __fn_FetchRiddlerSecretsCounts = this.FindFunction("FetchRiddlerSecretsCounts", true);
        var funcManaged = __fn_FetchRiddlerSecretsCounts;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MapName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheckForChapterSpecificRiddles;
    /// <summary>
    /// Function: CheckForChapterSpecificRiddles
    /// </summary>
    public unsafe virtual bool CheckForChapterSpecificRiddles(BmSDK.FString ItemName)
    {
        if (__name_CheckForChapterSpecificRiddles.Index == 0) __name_CheckForChapterSpecificRiddles = new("CheckForChapterSpecificRiddles");
        var funcManaged = this.FindFunction(__name_CheckForChapterSpecificRiddles, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_RequestPMapIconData;
    /// <summary>
    /// Function: RequestPMapIconData
    /// </summary>
    public unsafe virtual void RequestPMapIconData(BmSDK.FString MapName, BmSDK.FString TargetBasePath)
    {
        if (__fn_RequestPMapIconData?.IsValid != true) __fn_RequestPMapIconData = this.FindFunction("RequestPMapIconData", true);
        var funcManaged = __fn_RequestPMapIconData;
        byte* paramsPtr = stackalloc byte[144];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MapName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetBasePath, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestMapFlagData;
    /// <summary>
    /// Function: RequestMapFlagData
    /// </summary>
    public unsafe virtual void RequestMapFlagData(BmSDK.FString TargetBasePath)
    {
        if (__fn_RequestMapFlagData?.IsValid != true) __fn_RequestMapFlagData = this.FindFunction("RequestMapFlagData", true);
        var funcManaged = __fn_RequestMapFlagData;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetBasePath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestCriminalDBData;
    /// <summary>
    /// Function: RequestCriminalDBData
    /// </summary>
    public unsafe virtual void RequestCriminalDBData(BmSDK.FString TargetPath)
    {
        if (__fn_RequestCriminalDBData?.IsValid != true) __fn_RequestCriminalDBData = this.FindFunction("RequestCriminalDBData", true);
        var funcManaged = __fn_RequestCriminalDBData;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestMapData;
    /// <summary>
    /// Function: RequestMapData
    /// </summary>
    public unsafe virtual void RequestMapData(BmSDK.FString TargetBasePath)
    {
        if (__fn_RequestMapData?.IsValid != true) __fn_RequestMapData = this.FindFunction("RequestMapData", true);
        var funcManaged = __fn_RequestMapData;
        byte* paramsPtr = stackalloc byte[80];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetBasePath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestObjectiveData;
    /// <summary>
    /// Function: RequestObjectiveData
    /// </summary>
    public unsafe virtual void RequestObjectiveData(BmSDK.FString TargetObjectiveNames)
    {
        if (__fn_RequestObjectiveData?.IsValid != true) __fn_RequestObjectiveData = this.FindFunction("RequestObjectiveData", true);
        var funcManaged = __fn_RequestObjectiveData;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetObjectiveNames, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenMap;
    /// <summary>
    /// Function: OpenMap
    /// </summary>
    public unsafe virtual void OpenMap(BmSDK.FString TheMapScript)
    {
        if (__fn_OpenMap?.IsValid != true) __fn_OpenMap = this.FindFunction("OpenMap", true);
        var funcManaged = __fn_OpenMap;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheMapScript, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestBackScreenData;
    /// <summary>
    /// Function: RequestBackScreenData
    /// </summary>
    public unsafe virtual int RequestBackScreenData(BmSDK.FString TargetPath)
    {
        if (__fn_RequestBackScreenData?.IsValid != true) __fn_RequestBackScreenData = this.FindFunction("RequestBackScreenData", true);
        var funcManaged = __fn_RequestBackScreenData;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_Destroy;
    /// <summary>
    /// Function: Destroy
    /// </summary>
    public unsafe virtual void Destroy()
    {
        if (__fn_Destroy?.IsValid != true) __fn_Destroy = this.FindFunction("Destroy", true);
        var funcManaged = __fn_Destroy;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnClosed;
    /// <summary>
    /// Function: OnClosed
    /// </summary>
    public unsafe virtual void OnClosed()
    {
        if (__fn_OnClosed?.IsValid != true) __fn_OnClosed = this.FindFunction("OnClosed", true);
        var funcManaged = __fn_OnClosed;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetPlayingBiosPackage;
    /// <summary>
    /// Function: GetPlayingBiosPackage
    /// </summary>
    public unsafe virtual BmSDK.FString GetPlayingBiosPackage()
    {
        if (__fn_GetPlayingBiosPackage?.IsValid != true) __fn_GetPlayingBiosPackage = this.FindFunction("GetPlayingBiosPackage", true);
        var funcManaged = __fn_GetPlayingBiosPackage;
        byte* paramsPtr = stackalloc byte[12];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_PlayTapeFinishedCallback;
    /// <summary>
    /// Function: PlayTapeFinishedCallback
    /// </summary>
    public unsafe override void PlayTapeFinishedCallback()
    {
        if (__name_PlayTapeFinishedCallback.Index == 0) __name_PlayTapeFinishedCallback = new("PlayTapeFinishedCallback");
        var funcManaged = this.FindFunction(__name_PlayTapeFinishedCallback, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetSubtitle;
    /// <summary>
    /// Function: SetSubtitle
    /// </summary>
    public unsafe override void SetSubtitle(BmSDK.FString TheText)
    {
        if (__name_SetSubtitle.Index == 0) __name_SetSubtitle = new("SetSubtitle");
        var funcManaged = this.FindFunction(__name_SetSubtitle, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheText, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnTick;
    /// <summary>
    /// Function: OnTick
    /// </summary>
    public unsafe virtual void OnTick()
    {
        if (__fn_OnTick?.IsValid != true) __fn_OnTick = this.FindFunction("OnTick", true);
        var funcManaged = __fn_OnTick;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PromptClicked;
    /// <summary>
    /// Function: PromptClicked
    /// </summary>
    public unsafe virtual void PromptClicked(int PromptId)
    {
        if (__fn_PromptClicked?.IsValid != true) __fn_PromptClicked = this.FindFunction("PromptClicked", true);
        var funcManaged = __fn_PromptClicked;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PromptId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StoreVariablesToPData;
    /// <summary>
    /// Function: StoreVariablesToPData
    /// </summary>
    public unsafe virtual void StoreVariablesToPData()
    {
        if (__fn_StoreVariablesToPData?.IsValid != true) __fn_StoreVariablesToPData = this.FindFunction("StoreVariablesToPData", true);
        var funcManaged = __fn_StoreVariablesToPData;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetVariablesFromPData;
    /// <summary>
    /// Function: SetVariablesFromPData
    /// </summary>
    public unsafe virtual void SetVariablesFromPData()
    {
        if (__fn_SetVariablesFromPData?.IsValid != true) __fn_SetVariablesFromPData = this.FindFunction("SetVariablesFromPData", true);
        var funcManaged = __fn_SetVariablesFromPData;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Init;
    /// <summary>
    /// Function: Init
    /// </summary>
    public unsafe override void Init(BmSDK.Engine.LocalPlayer LocPlay = default)
    {
        if (__name_Init.Index == 0) __name_Init = new("Init");
        var funcManaged = this.FindFunction(__name_Init, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsRiddleActive;
    /// <summary>
    /// Function: IsRiddleActive
    /// </summary>
    public unsafe virtual bool IsRiddleActive()
    {
        if (__fn_IsRiddleActive?.IsValid != true) __fn_IsRiddleActive = this.FindFunction("IsRiddleActive", true);
        var funcManaged = __fn_IsRiddleActive;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsTelephoneActive;
    /// <summary>
    /// Function: IsTelephoneActive
    /// </summary>
    public unsafe virtual bool IsTelephoneActive()
    {
        if (__fn_IsTelephoneActive?.IsValid != true) __fn_IsTelephoneActive = this.FindFunction("IsTelephoneActive", true);
        var funcManaged = __fn_IsTelephoneActive;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TickTapePlayer;
    /// <summary>
    /// Function: TickTapePlayer
    /// </summary>
    public unsafe virtual void TickTapePlayer()
    {
        if (__fn_TickTapePlayer?.IsValid != true) __fn_TickTapePlayer = this.FindFunction("TickTapePlayer", true);
        var funcManaged = __fn_TickTapePlayer;
        byte* paramsPtr = stackalloc byte[0];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    /// <summary>
    /// ArrayProperty: MapIconsThatTalk
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> MapIconsThatTalk
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// ArrayProperty: MapAudioEntry
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> MapAudioEntry
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// ArrayProperty: MapIconSpeaker
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> MapIconSpeaker
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// ArrayProperty: MapRiddleIconsInSubLocations
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> MapRiddleIconsInSubLocations
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// ArrayProperty: MapCriminalDBCharacterList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RPersistentData.EProgressCharacter> MapCriminalDBCharacterList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPersistentData.EProgressCharacter>>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// ByteProperty: MapCriminalDBIndex
    /// </summary>
    public unsafe BmSDK.BmGame.RPersistentData.EProgressCharacter MapCriminalDBIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData.EProgressCharacter>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// ByteProperty: ProgressCharacter
    /// </summary>
    public unsafe BmSDK.BmGame.RPersistentData.EProgressCharacter ProgressCharacter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData.EProgressCharacter>(Ptr + 557); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 557); }
    }

    /// <summary>
    /// ByteProperty: RiddlerLocIndex
    /// </summary>
    public unsafe byte RiddlerLocIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 558); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 558); }
    }

    /// <summary>
    /// ByteProperty: RiddlerIndexX
    /// </summary>
    public unsafe byte RiddlerIndexX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 559); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 559); }
    }

    /// <summary>
    /// ByteProperty: RiddlerIndexY
    /// </summary>
    public unsafe byte RiddlerIndexY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 560); }
    }

    /// <summary>
    /// ByteProperty: SelectedScreen
    /// </summary>
    public unsafe BmSDK.BmGame.RGFxMovieBackScreen.BackScreenType SelectedScreen
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieBackScreen.BackScreenType>(Ptr + 561); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 561); }
    }

    /// <summary>
    /// ByteProperty: RiddlerStatus
    /// </summary>
    public unsafe BmSDK.BmGame.RGFxMovieBackScreen.RiddleLoadingStatus RiddlerStatus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieBackScreen.RiddleLoadingStatus>(Ptr + 562); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 562); }
    }

    /// <summary>
    /// StrProperty: MapScript
    /// </summary>
    public unsafe BmSDK.FString MapScript
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }

    /// <summary>
    /// StrProperty: MapCallback
    /// </summary>
    public unsafe BmSDK.FString MapCallback
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }

    /// <summary>
    /// BoolProperty: bMovedUserMarker
    /// </summary>
    public unsafe bool bMovedUserMarker
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: BioAutoSelect
    /// </summary>
    public unsafe bool BioAutoSelect
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: BiobAutoPlay
    /// </summary>
    public unsafe bool BiobAutoPlay
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: bEnygmaClosePending
    /// </summary>
    public unsafe bool bEnygmaClosePending
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: RumbleActive
    /// </summary>
    public unsafe bool RumbleActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: bManualOpen
    /// </summary>
    public unsafe bool bManualOpen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: bSaveGameWhenClosed
    /// </summary>
    public unsafe bool bSaveGameWhenClosed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: TickRiddler
    /// </summary>
    public unsafe bool TickRiddler
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: TickZsasz
    /// </summary>
    public unsafe bool TickZsasz
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: ZsaszPhoneActive
    /// </summary>
    public unsafe bool ZsaszPhoneActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: ZsaszPhoneBlockedBySystemUI
    /// </summary>
    public unsafe bool ZsaszPhoneBlockedBySystemUI
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 588); }
    }

    /// <summary>
    /// ArrayProperty: UpgradePrompts
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RGFxMovieBackScreen.FPromptEntry> UpgradePrompts
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RGFxMovieBackScreen.FPromptEntry>>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    /// <summary>
    /// IntProperty: UpgradeCategoryIndex
    /// </summary>
    public unsafe int UpgradeCategoryIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 604); }
    }

    /// <summary>
    /// IntProperty: UpgradeItemIndex
    /// </summary>
    public unsafe int UpgradeItemIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 608); }
    }

    /// <summary>
    /// IntProperty: BioLocIndex
    /// </summary>
    public unsafe int BioLocIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 612); }
    }

    /// <summary>
    /// ArrayProperty: BioIndex
    /// </summary>
    public unsafe BmSDK.TArray<int> BioIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 616); }
    }

    /// <summary>
    /// IntProperty: BioPageId
    /// </summary>
    public unsafe int BioPageId
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 628); }
    }

    /// <summary>
    /// IntProperty: BioTapeId
    /// </summary>
    public unsafe int BioTapeId
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 632); }
    }

    /// <summary>
    /// StrProperty: BioCallback
    /// </summary>
    public unsafe BmSDK.FString BioCallback
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 636); }
    }

    /// <summary>
    /// StrProperty: RiddlerCallback
    /// </summary>
    public unsafe BmSDK.FString RiddlerCallback
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 648); }
    }

    /// <summary>
    /// IntProperty: EnygmaIndexLeft
    /// </summary>
    public unsafe int EnygmaIndexLeft
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }

    /// <summary>
    /// IntProperty: EnygmaIndexRight
    /// </summary>
    public unsafe int EnygmaIndexRight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 664); }
    }

    /// <summary>
    /// FloatProperty: FlashRumbleValueLeft
    /// </summary>
    public unsafe float FlashRumbleValueLeft
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 668); }
    }

    /// <summary>
    /// FloatProperty: FlashRumbleValueRight
    /// </summary>
    public unsafe float FlashRumbleValueRight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 672); }
    }

    /// <summary>
    /// ObjectProperty: MinigameFFWaveForm
    /// </summary>
    public unsafe BmSDK.Engine.ForceFeedbackWaveform MinigameFFWaveForm
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 676); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 676); }
    }

    /// <summary>
    /// ArrayProperty: BackScreenList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> BackScreenList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 680); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 680); }
    }

    /// <summary>
    /// ArrayProperty: MapLoads_SF
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> MapLoads_SF
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 692); }
    }

    /// <summary>
    /// ArrayProperty: BioLoads_SF
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> BioLoads_SF
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 704); }
    }

    /// <summary>
    /// ArrayProperty: RiddlerLoads_SF
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> RiddlerLoads_SF
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 716); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 716); }
    }

    /// <summary>
    /// ObjectProperty: RiddlerAssetPack
    /// </summary>
    public unsafe BmSDK.Engine.AkAssetPack RiddlerAssetPack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkAssetPack>(Ptr + 728); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 728); }
    }

    /// <summary>
    /// IntProperty: RiddleToPlay
    /// </summary>
    public unsafe int RiddleToPlay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 732); }
    }

    /// <summary>
    /// StructProperty: RiddlerHandle
    /// </summary>
    public unsafe ref BmSDK.Engine.AkWwise.FAkSoundHandle RiddlerHandle
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.AkWwise.FAkSoundHandle>(Ptr + 736);

    /// <summary>
    /// Enum: RiddleLoadingStatus
    /// </summary>
    public enum RiddleLoadingStatus : byte
    {
        RLS_None = 0,
        RLS_Package = 1,
        RLS_Banks = 2,
        RLS_Done = 3,
        RLS_MAX = 4,
    }

    /// <summary>
    /// Struct: FPromptEntry
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FPromptEntry
    {
        /// <summary>
        /// ByteProperty: Id
        /// </summary>
        public unsafe BmSDK.BmGame.RHUDPrompt.EControlIcon Id
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHUDPrompt.EControlIcon>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// StrProperty: Label
        /// </summary>
        public unsafe BmSDK.FString Label
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }
    }

    /// <summary>
    /// Enum: UpgradeItemType
    /// </summary>
    public enum UpgradeItemType : byte
    {
        UIT_Batsuit = 0,
        UIT_Gadgets = 1,
        UIT_Combat = 2,
        UIT_Predator = 3,
        UIT_Catwoman = 4,
        UIT_MAX = 5,
    }

    /// <summary>
    /// Enum: BackScreenType
    /// </summary>
    public enum BackScreenType : byte
    {
        BST_Upgrade = 0,
        BST_Map = 1,
        BST_Riddler = 2,
        BST_Enygma = 3,
        BST_Bios = 4,
        BST_MAX = 5,
    }
}
