#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// ABSTRACT Class: RLevelTransition<br/>
/// (size = 517)
/// (flags = 142606483)
/// </summary>
public partial class RLevelTransition : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RLevelTransition", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RLevelTransition.
    /// </summary>
    public static RLevelTransition DefaultObject => (RLevelTransition)StaticClass().DefaultObject;

    internal RLevelTransition() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RLevelTransition(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RLevelTransition>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RLevelTransition>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RLevelTransition>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RLevelTransition>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RLevelTransition>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RLevelTransition>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RLevelTransition>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RLevelTransition>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_TriggerEventOutput;
    /// <summary>
    /// Function: TriggerEventOutput
    /// </summary>
    public unsafe virtual bool TriggerEventOutput(BmSDK.Class EventClass, int outputIndex)
    {
        if (__fn_TriggerEventOutput?.IsValid != true) __fn_TriggerEventOutput = this.FindFunction("TriggerEventOutput", true);
        var funcManaged = __fn_TriggerEventOutput;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(outputIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_FinishPreloadingLevelsForEntering;
    /// <summary>
    /// Function: FinishPreloadingLevelsForEntering
    /// </summary>
    public unsafe virtual void FinishPreloadingLevelsForEntering()
    {
        if (__name_FinishPreloadingLevelsForEntering.Index == 0) __name_FinishPreloadingLevelsForEntering = new("FinishPreloadingLevelsForEntering");
        var funcManaged = this.FindFunction(__name_FinishPreloadingLevelsForEntering, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreloadLevelsForEntering;
    /// <summary>
    /// Function: PreloadLevelsForEntering
    /// </summary>
    public unsafe virtual void PreloadLevelsForEntering()
    {
        if (__name_PreloadLevelsForEntering.Index == 0) __name_PreloadLevelsForEntering = new("PreloadLevelsForEntering");
        var funcManaged = this.FindFunction(__name_PreloadLevelsForEntering, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShouldActivateStreamingAfterPreloading;
    /// <summary>
    /// Function: ShouldActivateStreamingAfterPreloading
    /// </summary>
    public unsafe virtual bool ShouldActivateStreamingAfterPreloading()
    {
        if (__name_ShouldActivateStreamingAfterPreloading.Index == 0) __name_ShouldActivateStreamingAfterPreloading = new("ShouldActivateStreamingAfterPreloading");
        var funcManaged = this.FindFunction(__name_ShouldActivateStreamingAfterPreloading, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetLevelInFront;
    /// <summary>
    /// Function: GetLevelInFront
    /// </summary>
    public unsafe virtual BmSDK.FName GetLevelInFront(bool InFront)
    {
        if (__fn_GetLevelInFront?.IsValid != true) __fn_GetLevelInFront = this.FindFunction("GetLevelInFront", true);
        var funcManaged = __fn_GetLevelInFront;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InFront, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_StartLevelFromHere;
    /// <summary>
    /// Function: StartLevelFromHere
    /// </summary>
    public unsafe virtual void StartLevelFromHere(bool LevelStart = default)
    {
        if (__name_StartLevelFromHere.Index == 0) __name_StartLevelFromHere = new("StartLevelFromHere");
        var funcManaged = this.FindFunction(__name_StartLevelFromHere, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LevelStart, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ExitTransition;
    /// <summary>
    /// Function: ExitTransition
    /// </summary>
    public unsafe virtual void ExitTransition(bool LevelStart = default)
    {
        if (__fn_ExitTransition?.IsValid != true) __fn_ExitTransition = this.FindFunction("ExitTransition", true);
        var funcManaged = __fn_ExitTransition;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LevelStart, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerLevelVolumes;
    /// <summary>
    /// Function: TriggerLevelVolumes
    /// </summary>
    public unsafe virtual void TriggerLevelVolumes(bool LevelStart = default)
    {
        if (__fn_TriggerLevelVolumes?.IsValid != true) __fn_TriggerLevelVolumes = this.FindFunction("TriggerLevelVolumes", true);
        var funcManaged = __fn_TriggerLevelVolumes;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LevelStart, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerLevelReentered;
    /// <summary>
    /// Function: TriggerLevelReentered
    /// </summary>
    public unsafe virtual void TriggerLevelReentered()
    {
        if (__fn_TriggerLevelReentered?.IsValid != true) __fn_TriggerLevelReentered = this.FindFunction("TriggerLevelReentered", true);
        var funcManaged = __fn_TriggerLevelReentered;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ExitPlayerFromTransition;
    /// <summary>
    /// Function: ExitPlayerFromTransition
    /// </summary>
    public unsafe virtual void ExitPlayerFromTransition()
    {
        if (__name_ExitPlayerFromTransition.Index == 0) __name_ExitPlayerFromTransition = new("ExitPlayerFromTransition");
        var funcManaged = this.FindFunction(__name_ExitPlayerFromTransition, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MovePlayerHere;
    /// <summary>
    /// Function: MovePlayerHere
    /// </summary>
    public unsafe virtual void MovePlayerHere()
    {
        if (__name_MovePlayerHere.Index == 0) __name_MovePlayerHere = new("MovePlayerHere");
        var funcManaged = this.FindFunction(__name_MovePlayerHere, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MovePlayerInFront;
    /// <summary>
    /// Function: MovePlayerInFront
    /// </summary>
    public unsafe virtual void MovePlayerInFront(BmSDK.BmGame.RPlayerController PC, float DistInFront, bool InFront, bool TellPlayerHesMoved = default, bool bForSaveOnly = default)
    {
        if (__name_MovePlayerInFront.Index == 0) __name_MovePlayerInFront = new("MovePlayerInFront");
        var funcManaged = this.FindFunction(__name_MovePlayerInFront, false);
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DistInFront, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InFront, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TellPlayerHesMoved, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForSaveOnly, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPlayerLocation;
    /// <summary>
    /// Function: SetPlayerLocation
    /// </summary>
    public unsafe virtual void SetPlayerLocation(BmSDK.BmGame.RPlayerController PC, System.Numerics.Vector3 pos, BmSDK.Rotator Rot, bool TellPlayerHesMoved = default, bool bForSavingOnly = default)
    {
        if (__fn_SetPlayerLocation?.IsValid != true) __fn_SetPlayerLocation = this.FindFunction("SetPlayerLocation", true);
        var funcManaged = __fn_SetPlayerLocation;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(pos, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Rot, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TellPlayerHesMoved, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForSavingOnly, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SaveGame;
    /// <summary>
    /// Function: SaveGame
    /// </summary>
    public unsafe virtual void SaveGame(BmSDK.BmGame.RPlayerController PC, float DistInFront, bool InFront, BmSDK.BmGame.RPlayerStartInLevel SaveHere = default)
    {
        if (__fn_SaveGame?.IsValid != true) __fn_SaveGame = this.FindFunction("SaveGame", true);
        var funcManaged = __fn_SaveGame;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DistInFront, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InFront, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SaveHere, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckPlayerStartFromHere;
    /// <summary>
    /// Function: CheckPlayerStartFromHere
    /// </summary>
    public unsafe virtual void CheckPlayerStartFromHere()
    {
        if (__fn_CheckPlayerStartFromHere?.IsValid != true) __fn_CheckPlayerStartFromHere = this.FindFunction("CheckPlayerStartFromHere", true);
        var funcManaged = __fn_CheckPlayerStartFromHere;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheckPlayerStart;
    /// <summary>
    /// Function: CheckPlayerStart
    /// </summary>
    public unsafe virtual void CheckPlayerStart(BmSDK.Engine.PlayerController PC)
    {
        if (__name_CheckPlayerStart.Index == 0) __name_CheckPlayerStart = new("CheckPlayerStart");
        var funcManaged = this.FindFunction(__name_CheckPlayerStart, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLockDown;
    /// <summary>
    /// Function: OnLockDown
    /// </summary>
    public unsafe virtual void OnLockDown(BmSDK.BmGame.RSeqAct_LockDown Action)
    {
        if (__fn_OnLockDown?.IsValid != true) __fn_OnLockDown = this.FindFunction("OnLockDown", true);
        var funcManaged = __fn_OnLockDown;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HandleKismetAction;
    /// <summary>
    /// Function: HandleKismetAction
    /// </summary>
    public unsafe virtual void HandleKismetAction(int Index, BmSDK.BmGame.RSeqAct_LockDown Action)
    {
        if (__name_HandleKismetAction.Index == 0) __name_HandleKismetAction = new("HandleKismetAction");
        var funcManaged = this.FindFunction(__name_HandleKismetAction, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Destroyed;
    /// <summary>
    /// Function: Destroyed
    /// </summary>
    public unsafe override void Destroyed()
    {
        if (__name_Destroyed.Index == 0) __name_Destroyed = new("Destroyed");
        var funcManaged = this.FindFunction(__name_Destroyed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreStreamOut;
    /// <summary>
    /// Function: PreStreamOut
    /// </summary>
    public unsafe override void PreStreamOut()
    {
        if (__name_PreStreamOut.Index == 0) __name_PreStreamOut = new("PreStreamOut");
        var funcManaged = this.FindFunction(__name_PreStreamOut, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostBeginPlay;
    /// <summary>
    /// Function: PostBeginPlay
    /// </summary>
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TeleportPlayerToHere;
    /// <summary>
    /// Function: TeleportPlayerToHere
    /// </summary>
    public unsafe virtual void TeleportPlayerToHere(bool EnterFront)
    {
        if (__fn_TeleportPlayerToHere?.IsValid != true) __fn_TeleportPlayerToHere = this.FindFunction("TeleportPlayerToHere", true);
        var funcManaged = __fn_TeleportPlayerToHere;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EnterFront, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsInFront;
    /// <summary>
    /// Function: IsInFront
    /// </summary>
    public unsafe virtual bool IsInFront(BmSDK.Engine.PlayerController PC)
    {
        if (__name_IsInFront.Index == 0) __name_IsInFront = new("IsInFront");
        var funcManaged = this.FindFunction(__name_IsInFront, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_ReadyToSwitchLevels;
    /// <summary>
    /// Function: ReadyToSwitchLevels
    /// </summary>
    public unsafe virtual bool ReadyToSwitchLevels()
    {
        if (__name_ReadyToSwitchLevels.Index == 0) __name_ReadyToSwitchLevels = new("ReadyToSwitchLevels");
        var funcManaged = this.FindFunction(__name_ReadyToSwitchLevels, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StopOtherSideStreamedLevels;
    /// <summary>
    /// Function: StopOtherSideStreamedLevels
    /// </summary>
    public unsafe virtual void StopOtherSideStreamedLevels(bool bDontHideLevels = default)
    {
        if (__fn_StopOtherSideStreamedLevels?.IsValid != true) __fn_StopOtherSideStreamedLevels = this.FindFunction("StopOtherSideStreamedLevels", true);
        var funcManaged = __fn_StopOtherSideStreamedLevels;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDontHideLevels, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartOtherSideStreamedLevels;
    /// <summary>
    /// Function: StartOtherSideStreamedLevels
    /// </summary>
    public unsafe virtual void StartOtherSideStreamedLevels()
    {
        if (__fn_StartOtherSideStreamedLevels?.IsValid != true) __fn_StartOtherSideStreamedLevels = this.FindFunction("StartOtherSideStreamedLevels", true);
        var funcManaged = __fn_StartOtherSideStreamedLevels;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReadyToSwitchStreamingLevels;
    /// <summary>
    /// Function: ReadyToSwitchStreamingLevels
    /// </summary>
    public unsafe virtual bool ReadyToSwitchStreamingLevels()
    {
        if (__fn_ReadyToSwitchStreamingLevels?.IsValid != true) __fn_ReadyToSwitchStreamingLevels = this.FindFunction("ReadyToSwitchStreamingLevels", true);
        var funcManaged = __fn_ReadyToSwitchStreamingLevels;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ResetStreaming;
    /// <summary>
    /// Function: ResetStreaming
    /// </summary>
    public unsafe virtual void ResetStreaming()
    {
        if (__name_ResetStreaming.Index == 0) __name_ResetStreaming = new("ResetStreaming");
        var funcManaged = this.FindFunction(__name_ResetStreaming, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DetachVisibleComponents;
    /// <summary>
    /// Function: DetachVisibleComponents
    /// </summary>
    public unsafe virtual void DetachVisibleComponents()
    {
        if (__name_DetachVisibleComponents.Index == 0) __name_DetachVisibleComponents = new("DetachVisibleComponents");
        var funcManaged = this.FindFunction(__name_DetachVisibleComponents, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AttachVisibleComponents;
    /// <summary>
    /// Function: AttachVisibleComponents
    /// </summary>
    public unsafe virtual void AttachVisibleComponents()
    {
        if (__name_AttachVisibleComponents.Index == 0) __name_AttachVisibleComponents = new("AttachVisibleComponents");
        var funcManaged = this.FindFunction(__name_AttachVisibleComponents, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FlushTexturesStreaming;
    /// <summary>
    /// Function: FlushTexturesStreaming
    /// </summary>
    public unsafe virtual void FlushTexturesStreaming()
    {
        if (__fn_FlushTexturesStreaming?.IsValid != true) __fn_FlushTexturesStreaming = this.FindFunction("FlushTexturesStreaming", true);
        var funcManaged = __fn_FlushTexturesStreaming;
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

    private static BmSDK.Function __fn_GetNonCurrentLevel;
    /// <summary>
    /// Function: GetNonCurrentLevel
    /// </summary>
    public unsafe virtual BmSDK.FName GetNonCurrentLevel()
    {
        if (__fn_GetNonCurrentLevel?.IsValid != true) __fn_GetNonCurrentLevel = this.FindFunction("GetNonCurrentLevel", true);
        var funcManaged = __fn_GetNonCurrentLevel;
        byte* paramsPtr = stackalloc byte[8];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetLevelVolumeInFront;
    /// <summary>
    /// Function: GetLevelVolumeInFront
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RLevelVolume GetLevelVolumeInFront(bool InFront)
    {
        if (__fn_GetLevelVolumeInFront?.IsValid != true) __fn_GetLevelVolumeInFront = this.FindFunction("GetLevelVolumeInFront", true);
        var funcManaged = __fn_GetLevelVolumeInFront;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InFront, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RLevelVolume>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_DoesLevelStreaming;
    /// <summary>
    /// Function: DoesLevelStreaming
    /// </summary>
    public unsafe virtual bool DoesLevelStreaming()
    {
        if (__name_DoesLevelStreaming.Index == 0) __name_DoesLevelStreaming = new("DoesLevelStreaming");
        var funcManaged = this.FindFunction(__name_DoesLevelStreaming, false);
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

    private static BmSDK.Function __fn_DeactivateStreaming;
    /// <summary>
    /// Function: DeactivateStreaming
    /// </summary>
    public unsafe virtual void DeactivateStreaming()
    {
        if (__fn_DeactivateStreaming?.IsValid != true) __fn_DeactivateStreaming = this.FindFunction("DeactivateStreaming", true);
        var funcManaged = __fn_DeactivateStreaming;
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

    private static BmSDK.FName __name_ActivateStreaming;
    /// <summary>
    /// Function: ActivateStreaming
    /// </summary>
    public unsafe virtual void ActivateStreaming()
    {
        if (__name_ActivateStreaming.Index == 0) __name_ActivateStreaming = new("ActivateStreaming");
        var funcManaged = this.FindFunction(__name_ActivateStreaming, false);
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

    private static BmSDK.Function __fn_IsConnectedToCurrentLevels;
    /// <summary>
    /// Function: IsConnectedToCurrentLevels
    /// </summary>
    public unsafe virtual bool IsConnectedToCurrentLevels()
    {
        if (__fn_IsConnectedToCurrentLevels?.IsValid != true) __fn_IsConnectedToCurrentLevels = this.FindFunction("IsConnectedToCurrentLevels", true);
        var funcManaged = __fn_IsConnectedToCurrentLevels;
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

    private static BmSDK.Function __fn_GetGRI;
    /// <summary>
    /// Function: GetGRI
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RGameRI GetGRI()
    {
        if (__fn_GetGRI?.IsValid != true) __fn_GetGRI = this.FindFunction("GetGRI", true);
        var funcManaged = __fn_GetGRI;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameRI>(paramsPtr + 0);
    }

    /// <summary>
    /// Enum: EMapIconType
    /// </summary>
    public enum EMapIconType : byte
    {
        MapIcon_None = 0,
        MapIcon_DoorSmall = 1,
        MapIcon_DoorNormal = 2,
        MapIcon_DoorBunker = 3,
        MapIcon_DoorDouble = 4,
        MapIcon_MAX = 5,
    }

    /// <summary>
    /// NameProperty: LevelInFront
    /// </summary>
    public unsafe BmSDK.FName LevelInFront
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// NameProperty: LevelBehind
    /// </summary>
    public unsafe BmSDK.FName LevelBehind
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }

    /// <summary>
    /// ArrayProperty: AdditionalStreamingLevels
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> AdditionalStreamingLevels
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    /// <summary>
    /// BoolProperty: bLevelsStreamingDoneByLevelVolume
    /// </summary>
    public unsafe bool bLevelsStreamingDoneByLevelVolume
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: bDetachComponentsWhenUnconnected
    /// </summary>
    public unsafe bool bDetachComponentsWhenUnconnected
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: bComponentsDetached
    /// </summary>
    public unsafe bool bComponentsDetached
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: bDisabled
    /// </summary>
    public unsafe bool bDisabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: DisableAllStreaming
    /// </summary>
    public unsafe bool DisableAllStreaming
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: DisableAutoSaveGame
    /// </summary>
    public unsafe bool DisableAutoSaveGame
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: UpdateRoomEntryPositionOnSave
    /// </summary>
    public unsafe bool UpdateRoomEntryPositionOnSave
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: bCombatCanStopStreaming
    /// </summary>
    public unsafe bool bCombatCanStopStreaming
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: bDisplayCombatLockText
    /// </summary>
    public unsafe bool bDisplayCombatLockText
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: StartedStreaming
    /// </summary>
    public unsafe bool StartedStreaming
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: EnterFromFront
    /// </summary>
    public unsafe bool EnterFromFront
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: HasStartedLevelsInPIE
    /// </summary>
    public unsafe bool HasStartedLevelsInPIE
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// StructProperty: StreamingBox
    /// </summary>
    public unsafe ref BmSDK.GameObject.FBox StreamingBox
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FBox>(Ptr + 460);

    /// <summary>
    /// FloatProperty: MaxStreamingSize
    /// </summary>
    public unsafe float MaxStreamingSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }

    /// <summary>
    /// StructProperty: StreamingSizeScaleHint
    /// </summary>
    public unsafe ref System.Numerics.Vector3 StreamingSizeScaleHint
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 492);

    /// <summary>
    /// StructProperty: InvestigateOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector3 InvestigateOffset
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 504);

    /// <summary>
    /// ByteProperty: MapIconType
    /// </summary>
    public unsafe BmSDK.BmGame.RLevelTransition.EMapIconType MapIconType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RLevelTransition.EMapIconType>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }
}
