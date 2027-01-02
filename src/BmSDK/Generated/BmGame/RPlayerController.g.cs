namespace BmSDK.BmGame;

public partial class RPlayerController : BmSDK.BmGame.RPlayerControllerBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RPlayerController", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPlayerController.
    /// </summary>
    public static RPlayerController DefaultObject => (RPlayerController)StaticClass().DefaultObject;

    internal RPlayerController() { }

    /// <summary>
    /// Constructs a new RPlayerController
    /// </summary>
    public RPlayerController(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPlayerController(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPlayerController>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerController>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPlayerController>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerController>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerController>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerController>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPlayerController>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPlayerController>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SplitScreenTimer;
    public unsafe virtual void SplitScreenTimer()
    {
        if (__fn_SplitScreenTimer?.IsValid != true) __fn_SplitScreenTimer = this.FindFunction("SplitScreenTimer", true);
        var funcManaged = __fn_SplitScreenTimer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSpecialDontUnpauseAfterErrorUI;
    public unsafe virtual bool GetSpecialDontUnpauseAfterErrorUI()
    {
        if (__fn_GetSpecialDontUnpauseAfterErrorUI?.IsValid != true) __fn_GetSpecialDontUnpauseAfterErrorUI = this.FindFunction("GetSpecialDontUnpauseAfterErrorUI", true);
        var funcManaged = __fn_GetSpecialDontUnpauseAfterErrorUI;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetSpecialDontUnpauseAfterErrorUI;
    public unsafe virtual void SetSpecialDontUnpauseAfterErrorUI(bool toState)
    {
        if (__fn_SetSpecialDontUnpauseAfterErrorUI?.IsValid != true) __fn_SetSpecialDontUnpauseAfterErrorUI = this.FindFunction("SetSpecialDontUnpauseAfterErrorUI", true);
        var funcManaged = __fn_SetSpecialDontUnpauseAfterErrorUI;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(toState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsVictimForcingQuickTakedown;
    public unsafe virtual bool IsVictimForcingQuickTakedown(BmSDK.BmGame.RPawnVillain TakedownTarget)
    {
        if (__fn_IsVictimForcingQuickTakedown?.IsValid != true) __fn_IsVictimForcingQuickTakedown = this.FindFunction("IsVictimForcingQuickTakedown", true);
        var funcManaged = __fn_IsVictimForcingQuickTakedown;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TakedownTarget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_CanEvade;
    public unsafe virtual bool CanEvade()
    {
        if (__name_CanEvade.Index == 0) __name_CanEvade = new("CanEvade");
        var funcManaged = this.FindFunction(__name_CanEvade, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsCatwoman;
    public unsafe virtual bool IsCatwoman()
    {
        if (__fn_IsCatwoman?.IsValid != true) __fn_IsCatwoman = this.FindFunction("IsCatwoman", true);
        var funcManaged = __fn_IsCatwoman;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsBatman;
    public unsafe virtual bool IsBatman()
    {
        if (__fn_IsBatman?.IsValid != true) __fn_IsBatman = this.FindFunction("IsBatman", true);
        var funcManaged = __fn_IsBatman;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetCharacterName;
    public unsafe virtual BmSDK.FName GetCharacterName()
    {
        if (__fn_GetCharacterName?.IsValid != true) __fn_GetCharacterName = this.FindFunction("GetCharacterName", true);
        var funcManaged = __fn_GetCharacterName;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ScriptIsHidden;
    public unsafe virtual bool ScriptIsHidden()
    {
        if (__fn_ScriptIsHidden?.IsValid != true) __fn_ScriptIsHidden = this.FindFunction("ScriptIsHidden", true);
        var funcManaged = __fn_ScriptIsHidden;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ShowHealthAndArmour;
    public unsafe virtual void ShowHealthAndArmour()
    {
        if (__fn_ShowHealthAndArmour?.IsValid != true) __fn_ShowHealthAndArmour = this.FindFunction("ShowHealthAndArmour", true);
        var funcManaged = __fn_ShowHealthAndArmour;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHealthStats;
    public unsafe virtual void UpdateHealthStats()
    {
        if (__fn_UpdateHealthStats?.IsValid != true) __fn_UpdateHealthStats = this.FindFunction("UpdateHealthStats", true);
        var funcManaged = __fn_UpdateHealthStats;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_logCombat;
    public unsafe virtual void logCombat()
    {
        if (__fn_logCombat?.IsValid != true) __fn_logCombat = this.FindFunction("logCombat", true);
        var funcManaged = __fn_logCombat;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForCatwalkAboveTakedownTarget;
    public unsafe virtual bool CheckForCatwalkAboveTakedownTarget(BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator Locator)
    {
        if (__fn_CheckForCatwalkAboveTakedownTarget?.IsValid != true) __fn_CheckForCatwalkAboveTakedownTarget = this.FindFunction("CheckForCatwalkAboveTakedownTarget", true);
        var funcManaged = __fn_CheckForCatwalkAboveTakedownTarget;
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Locator, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 112);
    }

    private static BmSDK.Function __fn_CheckForInvertedTakedownTarget;
    public unsafe virtual void CheckForInvertedTakedownTarget()
    {
        if (__fn_CheckForInvertedTakedownTarget?.IsValid != true) __fn_CheckForInvertedTakedownTarget = this.FindFunction("CheckForInvertedTakedownTarget", true);
        var funcManaged = __fn_CheckForInvertedTakedownTarget;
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

    private static BmSDK.Function __fn_StartLedgeHangCamera;
    public unsafe virtual void StartLedgeHangCamera()
    {
        if (__fn_StartLedgeHangCamera?.IsValid != true) __fn_StartLedgeHangCamera = this.FindFunction("StartLedgeHangCamera", true);
        var funcManaged = __fn_StartLedgeHangCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForGrates;
    public unsafe virtual void CheckForGrates()
    {
        if (__fn_CheckForGrates?.IsValid != true) __fn_CheckForGrates = this.FindFunction("CheckForGrates", true);
        var funcManaged = __fn_CheckForGrates;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CasualtyVisibleToThugForUnhidingCeilingPlayer;
    public unsafe virtual bool CasualtyVisibleToThugForUnhidingCeilingPlayer(BmSDK.BmGame.RPawnVillain Cas, BmSDK.BmGame.RPawnVillain Spotter)
    {
        if (__name_CasualtyVisibleToThugForUnhidingCeilingPlayer.Index == 0) __name_CasualtyVisibleToThugForUnhidingCeilingPlayer = new("CasualtyVisibleToThugForUnhidingCeilingPlayer");
        var funcManaged = this.FindFunction(__name_CasualtyVisibleToThugForUnhidingCeilingPlayer, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Cas, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Spotter, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_CanDropFromCeiling;
    public unsafe virtual bool CanDropFromCeiling()
    {
        if (__fn_CanDropFromCeiling?.IsValid != true) __fn_CanDropFromCeiling = this.FindFunction("CanDropFromCeiling", true);
        var funcManaged = __fn_CanDropFromCeiling;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StartGrateCrawlingCamera;
    public unsafe virtual void StartGrateCrawlingCamera()
    {
        if (__fn_StartGrateCrawlingCamera?.IsValid != true) __fn_StartGrateCrawlingCamera = this.FindFunction("StartGrateCrawlingCamera", true);
        var funcManaged = __fn_StartGrateCrawlingCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopCeilingCrouching;
    public unsafe virtual void StopCeilingCrouching()
    {
        if (__fn_StopCeilingCrouching?.IsValid != true) __fn_StopCeilingCrouching = this.FindFunction("StopCeilingCrouching", true);
        var funcManaged = __fn_StopCeilingCrouching;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartCeilingCrouching;
    public unsafe virtual void StartCeilingCrouching()
    {
        if (__fn_StartCeilingCrouching?.IsValid != true) __fn_StartCeilingCrouching = this.FindFunction("StartCeilingCrouching", true);
        var funcManaged = __fn_StartCeilingCrouching;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCeilingCrouchingCollision;
    public unsafe virtual void SetCeilingCrouchingCollision()
    {
        if (__fn_SetCeilingCrouchingCollision?.IsValid != true) __fn_SetCeilingCrouchingCollision = this.FindFunction("SetCeilingCrouchingCollision", true);
        var funcManaged = __fn_SetCeilingCrouchingCollision;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StopBlockingUnCrouch;
    public unsafe virtual void StopBlockingUnCrouch()
    {
        if (__name_StopBlockingUnCrouch.Index == 0) __name_StopBlockingUnCrouch = new("StopBlockingUnCrouch");
        var funcManaged = this.FindFunction(__name_StopBlockingUnCrouch, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableCover;
    public unsafe virtual void EnableCover()
    {
        if (__fn_EnableCover?.IsValid != true) __fn_EnableCover = this.FindFunction("EnableCover", true);
        var funcManaged = __fn_EnableCover;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableCover;
    public unsafe virtual void DisableCover(float DisableTime)
    {
        if (__fn_DisableCover?.IsValid != true) __fn_DisableCover = this.FindFunction("DisableCover", true);
        var funcManaged = __fn_DisableCover;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisableTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DetachHangRope;
    public unsafe virtual void DetachHangRope()
    {
        if (__fn_DetachHangRope?.IsValid != true) __fn_DetachHangRope = this.FindFunction("DetachHangRope", true);
        var funcManaged = __fn_DetachHangRope;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AttachHangRope;
    public unsafe virtual void AttachHangRope(BmSDK.BmGame.RHidePoint HangPoint)
    {
        if (__fn_AttachHangRope?.IsValid != true) __fn_AttachHangRope = this.FindFunction("AttachHangRope", true);
        var funcManaged = __fn_AttachHangRope;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HangPoint, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ProcessRailingTurns;
    public unsafe virtual void ProcessRailingTurns()
    {
        if (__fn_ProcessRailingTurns?.IsValid != true) __fn_ProcessRailingTurns = this.FindFunction("ProcessRailingTurns", true);
        var funcManaged = __fn_ProcessRailingTurns;
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetRailingTurnCapeState;
    public unsafe virtual BmSDK.FName GetRailingTurnCapeState()
    {
        if (__name_GetRailingTurnCapeState.Index == 0) __name_GetRailingTurnCapeState = new("GetRailingTurnCapeState");
        var funcManaged = this.FindFunction(__name_GetRailingTurnCapeState, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_UpdateSwingCamera;
    public unsafe virtual void UpdateSwingCamera()
    {
        if (__name_UpdateSwingCamera.Index == 0) __name_UpdateSwingCamera = new("UpdateSwingCamera");
        var funcManaged = this.FindFunction(__name_UpdateSwingCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SettleOnRailing;
    public unsafe virtual void SettleOnRailing()
    {
        if (__name_SettleOnRailing.Index == 0) __name_SettleOnRailing = new("SettleOnRailing");
        var funcManaged = this.FindFunction(__name_SettleOnRailing, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RailingPlayerMove;
    public unsafe virtual bool RailingPlayerMove(float DeltaTime)
    {
        if (__fn_RailingPlayerMove?.IsValid != true) __fn_RailingPlayerMove = this.FindFunction("RailingPlayerMove", true);
        var funcManaged = __fn_RailingPlayerMove;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_RailingModeModifyPlayerMovement;
    public unsafe virtual float RailingModeModifyPlayerMovement(out System.Numerics.Vector3 MoveDirection, float DeltaTime, bool HoldingRun)
    {
        if (__fn_RailingModeModifyPlayerMovement?.IsValid != true) __fn_RailingModeModifyPlayerMovement = this.FindFunction("RailingModeModifyPlayerMovement", true);
        var funcManaged = __fn_RailingModeModifyPlayerMovement;
        byte* paramsPtr = stackalloc byte[24];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MoveDirection);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDirection, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HoldingRun, paramsPtr + 16);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        MoveDirection = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 20);
    }

    private static BmSDK.FName __name_JumpOffRailing;
    public unsafe virtual void JumpOffRailing(System.Numerics.Vector3 Dir, bool bCanClimbDown = default)
    {
        if (__name_JumpOffRailing.Index == 0) __name_JumpOffRailing = new("JumpOffRailing");
        var funcManaged = this.FindFunction(__name_JumpOffRailing, false);
        byte* paramsPtr = stackalloc byte[132];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Dir, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCanClimbDown, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_JumpOffRailingLeft;
    public unsafe virtual void JumpOffRailingLeft()
    {
        if (__name_JumpOffRailingLeft.Index == 0) __name_JumpOffRailingLeft = new("JumpOffRailingLeft");
        var funcManaged = this.FindFunction(__name_JumpOffRailingLeft, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_JumpOffRailingRight;
    public unsafe virtual void JumpOffRailingRight()
    {
        if (__name_JumpOffRailingRight.Index == 0) __name_JumpOffRailingRight = new("JumpOffRailingRight");
        var funcManaged = this.FindFunction(__name_JumpOffRailingRight, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetDeathCameraLocation;
    public unsafe virtual System.Numerics.Vector3 GetDeathCameraLocation(System.Numerics.Vector3 DesiredLocation)
    {
        if (__fn_GetDeathCameraLocation?.IsValid != true) __fn_GetDeathCameraLocation = this.FindFunction("GetDeathCameraLocation", true);
        var funcManaged = __fn_GetDeathCameraLocation;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredLocation, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_TurnOffNearbyThugBlockingVolumes;
    public unsafe virtual void TurnOffNearbyThugBlockingVolumes()
    {
        if (__fn_TurnOffNearbyThugBlockingVolumes?.IsValid != true) __fn_TurnOffNearbyThugBlockingVolumes = this.FindFunction("TurnOffNearbyThugBlockingVolumes", true);
        var funcManaged = __fn_TurnOffNearbyThugBlockingVolumes;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerGameOver;
    public unsafe virtual void TriggerGameOver()
    {
        if (__fn_TriggerGameOver?.IsValid != true) __fn_TriggerGameOver = this.FindFunction("TriggerGameOver", true);
        var funcManaged = __fn_TriggerGameOver;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FadeOutForDeath;
    public unsafe virtual void FadeOutForDeath()
    {
        if (__fn_FadeOutForDeath?.IsValid != true) __fn_FadeOutForDeath = this.FindFunction("FadeOutForDeath", true);
        var funcManaged = __fn_FadeOutForDeath;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartFadeoutSequence;
    public unsafe virtual void StartFadeoutSequence()
    {
        if (__fn_StartFadeoutSequence?.IsValid != true) __fn_StartFadeoutSequence = this.FindFunction("StartFadeoutSequence", true);
        var funcManaged = __fn_StartFadeoutSequence;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCalibrationState;
    public unsafe virtual void SetCalibrationState(bool bState)
    {
        if (__fn_SetCalibrationState?.IsValid != true) __fn_SetCalibrationState = this.FindFunction("SetCalibrationState", true);
        var funcManaged = __fn_SetCalibrationState;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_GetBenchmarkAverage;
    public unsafe virtual int FE_GetBenchmarkAverage()
    {
        if (__fn_FE_GetBenchmarkAverage?.IsValid != true) __fn_FE_GetBenchmarkAverage = this.FindFunction("FE_GetBenchmarkAverage", true);
        var funcManaged = __fn_FE_GetBenchmarkAverage;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FE_GetBenchmarkMax;
    public unsafe virtual int FE_GetBenchmarkMax()
    {
        if (__fn_FE_GetBenchmarkMax?.IsValid != true) __fn_FE_GetBenchmarkMax = this.FindFunction("FE_GetBenchmarkMax", true);
        var funcManaged = __fn_FE_GetBenchmarkMax;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FE_GetBenchmarkMin;
    public unsafe virtual int FE_GetBenchmarkMin()
    {
        if (__fn_FE_GetBenchmarkMin?.IsValid != true) __fn_FE_GetBenchmarkMin = this.FindFunction("FE_GetBenchmarkMin", true);
        var funcManaged = __fn_FE_GetBenchmarkMin;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FE_SetBenchmarkingActive;
    public unsafe virtual void FE_SetBenchmarkingActive(bool is_active)
    {
        if (__fn_FE_SetBenchmarkingActive?.IsValid != true) __fn_FE_SetBenchmarkingActive = this.FindFunction("FE_SetBenchmarkingActive", true);
        var funcManaged = __fn_FE_SetBenchmarkingActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_active, paramsPtr + 0);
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

    private static BmSDK.Function __fn_FE_UpdateMouseLock;
    public unsafe virtual void FE_UpdateMouseLock()
    {
        if (__fn_FE_UpdateMouseLock?.IsValid != true) __fn_FE_UpdateMouseLock = this.FindFunction("FE_UpdateMouseLock", true);
        var funcManaged = __fn_FE_UpdateMouseLock;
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

    private static BmSDK.Function __fn_FE_RestoreDefaultGamma;
    public unsafe virtual void FE_RestoreDefaultGamma()
    {
        if (__fn_FE_RestoreDefaultGamma?.IsValid != true) __fn_FE_RestoreDefaultGamma = this.FindFunction("FE_RestoreDefaultGamma", true);
        var funcManaged = __fn_FE_RestoreDefaultGamma;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_GetSubtitlesFromNewGame;
    public unsafe virtual void FE_GetSubtitlesFromNewGame()
    {
        if (__fn_FE_GetSubtitlesFromNewGame?.IsValid != true) __fn_FE_GetSubtitlesFromNewGame = this.FindFunction("FE_GetSubtitlesFromNewGame", true);
        var funcManaged = __fn_FE_GetSubtitlesFromNewGame;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ApplyOptions;
    public unsafe virtual void ApplyOptions()
    {
        if (__fn_ApplyOptions?.IsValid != true) __fn_ApplyOptions = this.FindFunction("ApplyOptions", true);
        var funcManaged = __fn_ApplyOptions;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_SetLiveDefaults;
    public unsafe virtual void FE_SetLiveDefaults()
    {
        if (__fn_FE_SetLiveDefaults?.IsValid != true) __fn_FE_SetLiveDefaults = this.FindFunction("FE_SetLiveDefaults", true);
        var funcManaged = __fn_FE_SetLiveDefaults;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_GetLiveDifficulty;
    public unsafe virtual int FE_GetLiveDifficulty()
    {
        if (__fn_FE_GetLiveDifficulty?.IsValid != true) __fn_FE_GetLiveDifficulty = this.FindFunction("FE_GetLiveDifficulty", true);
        var funcManaged = __fn_FE_GetLiveDifficulty;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FE_RestoreVibrationSettingsFromSave;
    public unsafe virtual void FE_RestoreVibrationSettingsFromSave()
    {
        if (__fn_FE_RestoreVibrationSettingsFromSave?.IsValid != true) __fn_FE_RestoreVibrationSettingsFromSave = this.FindFunction("FE_RestoreVibrationSettingsFromSave", true);
        var funcManaged = __fn_FE_RestoreVibrationSettingsFromSave;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_RestoreSettingsFromSave;
    public unsafe virtual void FE_RestoreSettingsFromSave()
    {
        if (__fn_FE_RestoreSettingsFromSave?.IsValid != true) __fn_FE_RestoreSettingsFromSave = this.FindFunction("FE_RestoreSettingsFromSave", true);
        var funcManaged = __fn_FE_RestoreSettingsFromSave;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_RestorePS3LeaderboardCache;
    public unsafe virtual void FE_RestorePS3LeaderboardCache()
    {
        if (__fn_FE_RestorePS3LeaderboardCache?.IsValid != true) __fn_FE_RestorePS3LeaderboardCache = this.FindFunction("FE_RestorePS3LeaderboardCache", true);
        var funcManaged = __fn_FE_RestorePS3LeaderboardCache;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_SetAllDefaultOptions;
    public unsafe virtual void FE_SetAllDefaultOptions()
    {
        if (__fn_FE_SetAllDefaultOptions?.IsValid != true) __fn_FE_SetAllDefaultOptions = this.FindFunction("FE_SetAllDefaultOptions", true);
        var funcManaged = __fn_FE_SetAllDefaultOptions;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PauseGamePostLoadIfNeeded;
    public unsafe virtual void PauseGamePostLoadIfNeeded()
    {
        if (__name_PauseGamePostLoadIfNeeded.Index == 0) __name_PauseGamePostLoadIfNeeded = new("PauseGamePostLoadIfNeeded");
        var funcManaged = this.FindFunction(__name_PauseGamePostLoadIfNeeded, false);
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

    private static BmSDK.FName __name_IsGameRenderingEnabled;
    public unsafe virtual bool IsGameRenderingEnabled()
    {
        if (__name_IsGameRenderingEnabled.Index == 0) __name_IsGameRenderingEnabled = new("IsGameRenderingEnabled");
        var funcManaged = this.FindFunction(__name_IsGameRenderingEnabled, false);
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

    private static BmSDK.FName __name_IsGuideOpen;
    public unsafe virtual bool IsGuideOpen()
    {
        if (__name_IsGuideOpen.Index == 0) __name_IsGuideOpen = new("IsGuideOpen");
        var funcManaged = this.FindFunction(__name_IsGuideOpen, false);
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

    private static BmSDK.Function __fn_IsCatwomanLootComplete;
    public unsafe virtual bool IsCatwomanLootComplete()
    {
        if (__fn_IsCatwomanLootComplete?.IsValid != true) __fn_IsCatwomanLootComplete = this.FindFunction("IsCatwomanLootComplete", true);
        var funcManaged = __fn_IsCatwomanLootComplete;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsRiddlerGridComplete;
    public unsafe virtual bool IsRiddlerGridComplete()
    {
        if (__fn_IsRiddlerGridComplete?.IsValid != true) __fn_IsRiddlerGridComplete = this.FindFunction("IsRiddlerGridComplete", true);
        var funcManaged = __fn_IsRiddlerGridComplete;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_UnlockRemainingChallengesAndModifiers;
    public unsafe virtual void UnlockRemainingChallengesAndModifiers()
    {
        if (__fn_UnlockRemainingChallengesAndModifiers?.IsValid != true) __fn_UnlockRemainingChallengesAndModifiers = this.FindFunction("UnlockRemainingChallengesAndModifiers", true);
        var funcManaged = __fn_UnlockRemainingChallengesAndModifiers;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UI_OptionRumble;
    public unsafe virtual void UI_OptionRumble(bool bRumble)
    {
        if (__fn_UI_OptionRumble?.IsValid != true) __fn_UI_OptionRumble = this.FindFunction("UI_OptionRumble", true);
        var funcManaged = __fn_UI_OptionRumble;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRumble, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetReplayId;
    public unsafe virtual int GetReplayId()
    {
        if (__fn_GetReplayId?.IsValid != true) __fn_GetReplayId = this.FindFunction("GetReplayId", true);
        var funcManaged = __fn_GetReplayId;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FetchRiddlerDataFor;
    public unsafe virtual void FetchRiddlerDataFor(BmSDK.FString MapName, out int Count_Trophy, out int Count_Riddles, out int Count_CWTrophy, out int Count_Breakables, out int Count_Crate)
    {
        if (__fn_FetchRiddlerDataFor?.IsValid != true) __fn_FetchRiddlerDataFor = this.FindFunction("FetchRiddlerDataFor", true);
        var funcManaged = __fn_FetchRiddlerDataFor;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MapName, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Count_Trophy);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count_Trophy, paramsPtr + 12);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Count_Riddles);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count_Riddles, paramsPtr + 16);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Count_CWTrophy);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count_CWTrophy, paramsPtr + 20);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Count_Breakables);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count_Breakables, paramsPtr + 24);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Count_Crate);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count_Crate, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Count_Trophy = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
        Count_Riddles = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 16);
        Count_CWTrophy = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 20);
        Count_Breakables = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 24);
        Count_Crate = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 28);
        return;
    }

    private static BmSDK.Function __fn_UpdateBatmanChallenge;
    public unsafe virtual void UpdateBatmanChallenge(BmSDK.BmGame.RPersistentData.EBatmanChallenge ChallengeID, float Value, bool bCompleted)
    {
        if (__fn_UpdateBatmanChallenge?.IsValid != true) __fn_UpdateBatmanChallenge = this.FindFunction("UpdateBatmanChallenge", true);
        var funcManaged = __fn_UpdateBatmanChallenge;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChallengeID, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCompleted, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BeatRiddlerBatmanChallenge;
    public unsafe virtual void BeatRiddlerBatmanChallenge(BmSDK.BmGame.RPersistentData.EBatmanChallenge ChallengeID)
    {
        if (__fn_BeatRiddlerBatmanChallenge?.IsValid != true) __fn_BeatRiddlerBatmanChallenge = this.FindFunction("BeatRiddlerBatmanChallenge", true);
        var funcManaged = __fn_BeatRiddlerBatmanChallenge;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChallengeID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetClockTimer;
    public unsafe virtual void SetClockTimer(BmSDK.FString Text, bool bVisible, bool bWarning)
    {
        if (__fn_SetClockTimer?.IsValid != true) __fn_SetClockTimer = this.FindFunction("SetClockTimer", true);
        var funcManaged = __fn_SetClockTimer;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Text, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWarning, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PausePlayTextureMovie;
    public unsafe virtual void PausePlayTextureMovie(bool bPause)
    {
        if (__fn_PausePlayTextureMovie?.IsValid != true) __fn_PausePlayTextureMovie = this.FindFunction("PausePlayTextureMovie", true);
        var funcManaged = __fn_PausePlayTextureMovie;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPause, paramsPtr + 0);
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

    private static BmSDK.Function __fn_GetGameStatus;
    public unsafe virtual BmSDK.BmGame.RGameRI.EGameStatus GetGameStatus()
    {
        if (__fn_GetGameStatus?.IsValid != true) __fn_GetGameStatus = this.FindFunction("GetGameStatus", true);
        var funcManaged = __fn_GetGameStatus;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameRI.EGameStatus>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetGameStatus;
    public unsafe virtual void SetGameStatus(BmSDK.BmGame.RGameRI.EGameStatus Status)
    {
        if (__fn_SetGameStatus?.IsValid != true) __fn_SetGameStatus = this.FindFunction("SetGameStatus", true);
        var funcManaged = __fn_SetGameStatus;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Status, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FSM_StopMovie;
    public unsafe virtual void FSM_StopMovie()
    {
        if (__fn_FSM_StopMovie?.IsValid != true) __fn_FSM_StopMovie = this.FindFunction("FSM_StopMovie", true);
        var funcManaged = __fn_FSM_StopMovie;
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

    private static BmSDK.Function __fn_FSM_PlayMovie;
    public unsafe virtual void FSM_PlayMovie(BmSDK.FString TheMovieName)
    {
        if (__fn_FSM_PlayMovie?.IsValid != true) __fn_FSM_PlayMovie = this.FindFunction("FSM_PlayMovie", true);
        var funcManaged = __fn_FSM_PlayMovie;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheMovieName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_SetActiveFocusMovie;
    public unsafe virtual void SetActiveFocusMovie(BmSDK.FString ToThis)
    {
        if (__fn_SetActiveFocusMovie?.IsValid != true) __fn_SetActiveFocusMovie = this.FindFunction("SetActiveFocusMovie", true);
        var funcManaged = __fn_SetActiveFocusMovie;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ToThis, paramsPtr + 0);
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

    private static BmSDK.Function __fn_GetActiveFocusMovie;
    public unsafe virtual BmSDK.FString GetActiveFocusMovie()
    {
        if (__fn_GetActiveFocusMovie?.IsValid != true) __fn_GetActiveFocusMovie = this.FindFunction("GetActiveFocusMovie", true);
        var funcManaged = __fn_GetActiveFocusMovie;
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

    private static BmSDK.Function __fn_KillAndRestoreMemorySave;
    public unsafe virtual void KillAndRestoreMemorySave()
    {
        if (__fn_KillAndRestoreMemorySave?.IsValid != true) __fn_KillAndRestoreMemorySave = this.FindFunction("KillAndRestoreMemorySave", true);
        var funcManaged = __fn_KillAndRestoreMemorySave;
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

    private static BmSDK.Function __fn_IsBlockStorageSavingNoWrite;
    public unsafe virtual bool IsBlockStorageSavingNoWrite()
    {
        if (__fn_IsBlockStorageSavingNoWrite?.IsValid != true) __fn_IsBlockStorageSavingNoWrite = this.FindFunction("IsBlockStorageSavingNoWrite", true);
        var funcManaged = __fn_IsBlockStorageSavingNoWrite;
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

    private static BmSDK.Function __fn_IsBlockStorageSaving;
    public unsafe virtual bool IsBlockStorageSaving()
    {
        if (__fn_IsBlockStorageSaving?.IsValid != true) __fn_IsBlockStorageSaving = this.FindFunction("IsBlockStorageSaving", true);
        var funcManaged = __fn_IsBlockStorageSaving;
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

    private static BmSDK.Function __fn_BlockStorageSaving;
    public unsafe virtual void BlockStorageSaving(bool bBlock, bool bNoWrite = default)
    {
        if (__fn_BlockStorageSaving?.IsValid != true) __fn_BlockStorageSaving = this.FindFunction("BlockStorageSaving", true);
        var funcManaged = __fn_BlockStorageSaving;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBlock, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNoWrite, paramsPtr + 4);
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

    private static BmSDK.Function __fn_Game_Exit;
    public unsafe virtual void Game_Exit()
    {
        if (__fn_Game_Exit?.IsValid != true) __fn_Game_Exit = this.FindFunction("Game_Exit", true);
        var funcManaged = __fn_Game_Exit;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Game_Restart;
    public unsafe virtual void Game_Restart()
    {
        if (__fn_Game_Restart?.IsValid != true) __fn_Game_Restart = this.FindFunction("Game_Restart", true);
        var funcManaged = __fn_Game_Restart;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GoLobby;
    public unsafe virtual void GoLobby()
    {
        if (__fn_GoLobby?.IsValid != true) __fn_GoLobby = this.FindFunction("GoLobby", true);
        var funcManaged = __fn_GoLobby;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NextChallenge;
    public unsafe virtual void NextChallenge()
    {
        if (__fn_NextChallenge?.IsValid != true) __fn_NextChallenge = this.FindFunction("NextChallenge", true);
        var funcManaged = __fn_NextChallenge;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AreMoreChallengesToPlay;
    public unsafe virtual bool AreMoreChallengesToPlay()
    {
        if (__fn_AreMoreChallengesToPlay?.IsValid != true) __fn_AreMoreChallengesToPlay = this.FindFunction("AreMoreChallengesToPlay", true);
        var funcManaged = __fn_AreMoreChallengesToPlay;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsCampaign;
    public unsafe virtual bool IsCampaign()
    {
        if (__fn_IsCampaign?.IsValid != true) __fn_IsCampaign = this.FindFunction("IsCampaign", true);
        var funcManaged = __fn_IsCampaign;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StartLoadingChallenge;
    public unsafe virtual void StartLoadingChallenge()
    {
        if (__fn_StartLoadingChallenge?.IsValid != true) __fn_StartLoadingChallenge = this.FindFunction("StartLoadingChallenge", true);
        var funcManaged = __fn_StartLoadingChallenge;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DestroySession;
    public unsafe virtual void DestroySession()
    {
        if (__fn_DestroySession?.IsValid != true) __fn_DestroySession = this.FindFunction("DestroySession", true);
        var funcManaged = __fn_DestroySession;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowPredatorWon;
    public unsafe virtual void ShowPredatorWon(float TimeTaken, bool GA1, bool GA2, bool GA3)
    {
        if (__fn_ShowPredatorWon?.IsValid != true) __fn_ShowPredatorWon = this.FindFunction("ShowPredatorWon", true);
        var funcManaged = __fn_ShowPredatorWon;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TimeTaken, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GA1, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GA2, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GA3, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowWaveComplete;
    public unsafe virtual void ShowWaveComplete()
    {
        if (__fn_ShowWaveComplete?.IsValid != true) __fn_ShowWaveComplete = this.FindFunction("ShowWaveComplete", true);
        var funcManaged = __fn_ShowWaveComplete;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowChallengeCombatWave;
    public unsafe virtual void ShowChallengeCombatWave(int player_index, int WaveScore, int VariationScore, int VariationCount, int GadgetVariationScore, int GadgetVariationCount, int NoHitBonus, int EndlessComboBonus, int NeverHitBonus)
    {
        if (__fn_ShowChallengeCombatWave?.IsValid != true) __fn_ShowChallengeCombatWave = this.FindFunction("ShowChallengeCombatWave", true);
        var funcManaged = __fn_ShowChallengeCombatWave;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(player_index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WaveScore, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(VariationScore, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(VariationCount, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetVariationScore, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetVariationCount, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NoHitBonus, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndlessComboBonus, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NeverHitBonus, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsPrimaryLocalPlayer;
    public unsafe virtual bool IsPrimaryLocalPlayer()
    {
        if (__fn_IsPrimaryLocalPlayer?.IsValid != true) __fn_IsPrimaryLocalPlayer = this.FindFunction("IsPrimaryLocalPlayer", true);
        var funcManaged = __fn_IsPrimaryLocalPlayer;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ShowBankLevelInternal;
    public unsafe virtual void ShowBankLevelInternal()
    {
        if (__fn_ShowBankLevelInternal?.IsValid != true) __fn_ShowBankLevelInternal = this.FindFunction("ShowBankLevelInternal", true);
        var funcManaged = __fn_ShowBankLevelInternal;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCampaignProgressVisibleIfExists;
    public unsafe virtual void SetCampaignProgressVisibleIfExists(bool MakeVisible)
    {
        if (__fn_SetCampaignProgressVisibleIfExists?.IsValid != true) __fn_SetCampaignProgressVisibleIfExists = this.FindFunction("SetCampaignProgressVisibleIfExists", true);
        var funcManaged = __fn_SetCampaignProgressVisibleIfExists;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MakeVisible, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartPredatorIntro;
    public unsafe virtual void StartPredatorIntro(BmSDK.BmGame.RGameInfo.EGameAction GoalGA1, BmSDK.BmGame.RGameInfo.EGameAction GoalGA2, BmSDK.BmGame.RGameInfo.EGameAction GoalGA3, BmSDK.FString IntroText)
    {
        if (__fn_StartPredatorIntro?.IsValid != true) __fn_StartPredatorIntro = this.FindFunction("StartPredatorIntro", true);
        var funcManaged = __fn_StartPredatorIntro;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GoalGA1, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GoalGA2, paramsPtr + 1);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GoalGA3, paramsPtr + 2);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IntroText, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPredatorTimerInternalClientOnly;
    public unsafe virtual void SetPredatorTimerInternalClientOnly()
    {
        if (__fn_SetPredatorTimerInternalClientOnly?.IsValid != true) __fn_SetPredatorTimerInternalClientOnly = this.FindFunction("SetPredatorTimerInternalClientOnly", true);
        var funcManaged = __fn_SetPredatorTimerInternalClientOnly;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPredatorTimer;
    public unsafe virtual void SetPredatorTimer(float inTimeSecs, bool force_client_update = default)
    {
        if (__fn_SetPredatorTimer?.IsValid != true) __fn_SetPredatorTimer = this.FindFunction("SetPredatorTimer", true);
        var funcManaged = __fn_SetPredatorTimer;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inTimeSecs, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(force_client_update, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyHudChallengeIntroFinished;
    public unsafe virtual void NotifyHudChallengeIntroFinished()
    {
        if (__fn_NotifyHudChallengeIntroFinished?.IsValid != true) __fn_NotifyHudChallengeIntroFinished = this.FindFunction("NotifyHudChallengeIntroFinished", true);
        var funcManaged = __fn_NotifyHudChallengeIntroFinished;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHudChallengeIntroFinished;
    public unsafe virtual void SetHudChallengeIntroFinished(bool is_finished)
    {
        if (__fn_SetHudChallengeIntroFinished?.IsValid != true) __fn_SetHudChallengeIntroFinished = this.FindFunction("SetHudChallengeIntroFinished", true);
        var funcManaged = __fn_SetHudChallengeIntroFinished;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_finished, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPushYourLuckCombatData;
    public unsafe virtual void SetPushYourLuckCombatData(int score_bronze, int score_silver, int score_gold)
    {
        if (__fn_SetPushYourLuckCombatData?.IsValid != true) __fn_SetPushYourLuckCombatData = this.FindFunction("SetPushYourLuckCombatData", true);
        var funcManaged = __fn_SetPushYourLuckCombatData;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(score_bronze, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(score_silver, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(score_gold, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHudChallengeCombatDataInternal;
    public unsafe virtual void ShowHudChallengeCombatDataInternal()
    {
        if (__fn_ShowHudChallengeCombatDataInternal?.IsValid != true) __fn_ShowHudChallengeCombatDataInternal = this.FindFunction("ShowHudChallengeCombatDataInternal", true);
        var funcManaged = __fn_ShowHudChallengeCombatDataInternal;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHudChallengeCombatData;
    public unsafe virtual void ShowHudChallengeCombatData(BmSDK.FString intro_text, int number_waves, int score_bronze, int score_silver, int score_gold)
    {
        if (__fn_ShowHudChallengeCombatData?.IsValid != true) __fn_ShowHudChallengeCombatData = this.FindFunction("ShowHudChallengeCombatData", true);
        var funcManaged = __fn_ShowHudChallengeCombatData;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(intro_text, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(number_waves, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(score_bronze, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(score_silver, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(score_gold, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetStringForMove;
    public unsafe virtual BmSDK.FString GetStringForMove(BmSDK.BmGame.RGameInfo.EComboMoveType MoveType)
    {
        if (__fn_GetStringForMove?.IsValid != true) __fn_GetStringForMove = this.FindFunction("GetStringForMove", true);
        var funcManaged = __fn_GetStringForMove;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ShowHudMoveDescInternal;
    public unsafe virtual void ShowHudMoveDescInternal()
    {
        if (__fn_ShowHudMoveDescInternal?.IsValid != true) __fn_ShowHudMoveDescInternal = this.FindFunction("ShowHudMoveDescInternal", true);
        var funcManaged = __fn_ShowHudMoveDescInternal;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHudMoveDesc;
    public unsafe virtual void SetHudMoveDesc(int ComboMultiplier, int BaseScore, BmSDK.BmGame.RGameInfo.EComboMoveType MoveType, int NumTargets)
    {
        if (__fn_SetHudMoveDesc?.IsValid != true) __fn_SetHudMoveDesc = this.FindFunction("SetHudMoveDesc", true);
        var funcManaged = __fn_SetHudMoveDesc;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ComboMultiplier, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BaseScore, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveType, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumTargets, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHudScoreOpponentInternal;
    public unsafe virtual void ShowHudScoreOpponentInternal()
    {
        if (__fn_ShowHudScoreOpponentInternal?.IsValid != true) __fn_ShowHudScoreOpponentInternal = this.FindFunction("ShowHudScoreOpponentInternal", true);
        var funcManaged = __fn_ShowHudScoreOpponentInternal;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHudScoreOpponent;
    public unsafe virtual void SetHudScoreOpponent(int hud_score)
    {
        if (__fn_SetHudScoreOpponent?.IsValid != true) __fn_SetHudScoreOpponent = this.FindFunction("SetHudScoreOpponent", true);
        var funcManaged = __fn_SetHudScoreOpponent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(hud_score, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHudScoreInternal;
    public unsafe virtual void ShowHudScoreInternal()
    {
        if (__fn_ShowHudScoreInternal?.IsValid != true) __fn_ShowHudScoreInternal = this.FindFunction("ShowHudScoreInternal", true);
        var funcManaged = __fn_ShowHudScoreInternal;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHudScore;
    public unsafe virtual void SetHudScore(int hud_score)
    {
        if (__fn_SetHudScore?.IsValid != true) __fn_SetHudScore = this.FindFunction("SetHudScore", true);
        var funcManaged = __fn_SetHudScore;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(hud_score, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenLobby;
    public unsafe virtual void OpenLobby()
    {
        if (__fn_OpenLobby?.IsValid != true) __fn_OpenLobby = this.FindFunction("OpenLobby", true);
        var funcManaged = __fn_OpenLobby;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateCrimeSceneInfo;
    public unsafe virtual void UpdateCrimeSceneInfo()
    {
        if (__fn_UpdateCrimeSceneInfo?.IsValid != true) __fn_UpdateCrimeSceneInfo = this.FindFunction("UpdateCrimeSceneInfo", true);
        var funcManaged = __fn_UpdateCrimeSceneInfo;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseCrimeSceneInfo;
    public unsafe virtual void CloseCrimeSceneInfo()
    {
        if (__fn_CloseCrimeSceneInfo?.IsValid != true) __fn_CloseCrimeSceneInfo = this.FindFunction("CloseCrimeSceneInfo", true);
        var funcManaged = __fn_CloseCrimeSceneInfo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenCrimeSceneInfo;
    public unsafe virtual void OpenCrimeSceneInfo()
    {
        if (__fn_OpenCrimeSceneInfo?.IsValid != true) __fn_OpenCrimeSceneInfo = this.FindFunction("OpenCrimeSceneInfo", true);
        var funcManaged = __fn_OpenCrimeSceneInfo;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenInterceptAlertHud;
    public unsafe virtual void OpenInterceptAlertHud()
    {
        if (__fn_OpenInterceptAlertHud?.IsValid != true) __fn_OpenInterceptAlertHud = this.FindFunction("OpenInterceptAlertHud", true);
        var funcManaged = __fn_OpenInterceptAlertHud;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseBackScreen;
    public unsafe virtual void CloseBackScreen()
    {
        if (__fn_CloseBackScreen?.IsValid != true) __fn_CloseBackScreen = this.FindFunction("CloseBackScreen", true);
        var funcManaged = __fn_CloseBackScreen;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenBackScreen;
    public unsafe virtual void OpenBackScreen(BmSDK.FString ScriptRef = default, bool bManualOpen = default)
    {
        if (__fn_OpenBackScreen?.IsValid != true) __fn_OpenBackScreen = this.FindFunction("OpenBackScreen", true);
        var funcManaged = __fn_OpenBackScreen;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScriptRef, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bManualOpen, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BackscreenChangeShowFlags;
    public unsafe virtual void BackscreenChangeShowFlags(bool bCheap)
    {
        if (__fn_BackscreenChangeShowFlags?.IsValid != true) __fn_BackscreenChangeShowFlags = this.FindFunction("BackscreenChangeShowFlags", true);
        var funcManaged = __fn_BackscreenChangeShowFlags;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheap, paramsPtr + 0);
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

    private static BmSDK.FName __name_FlushPendingObjectiveMessage;
    public unsafe virtual void FlushPendingObjectiveMessage(BmSDK.FString Title)
    {
        if (__name_FlushPendingObjectiveMessage.Index == 0) __name_FlushPendingObjectiveMessage = new("FlushPendingObjectiveMessage");
        var funcManaged = this.FindFunction(__name_FlushPendingObjectiveMessage, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Title, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_QueueObjectiveMessage;
    public unsafe virtual void QueueObjectiveMessage(float Time, BmSDK.FString Title, BmSDK.FString Desc, BmSDK.FString OrgDesc, int ArrowType, bool bForceShowMap, BmSDK.FString BackPrompt, bool bNoDuplicates, bool bPulseCompassIndicator)
    {
        if (__fn_QueueObjectiveMessage?.IsValid != true) __fn_QueueObjectiveMessage = this.FindFunction("QueueObjectiveMessage", true);
        var funcManaged = __fn_QueueObjectiveMessage;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Time, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Title, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Desc, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OrgDesc, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArrowType, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceShowMap, paramsPtr + 44);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BackPrompt, paramsPtr + 48);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNoDuplicates, paramsPtr + 60);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPulseCompassIndicator, paramsPtr + 64);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseObjectives;
    public unsafe virtual void CloseObjectives()
    {
        if (__fn_CloseObjectives?.IsValid != true) __fn_CloseObjectives = this.FindFunction("CloseObjectives", true);
        var funcManaged = __fn_CloseObjectives;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenObjectives;
    public unsafe virtual void OpenObjectives()
    {
        if (__fn_OpenObjectives?.IsValid != true) __fn_OpenObjectives = this.FindFunction("OpenObjectives", true);
        var funcManaged = __fn_OpenObjectives;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerSaveIcon;
    public unsafe virtual void TriggerSaveIcon()
    {
        if (__fn_TriggerSaveIcon?.IsValid != true) __fn_TriggerSaveIcon = this.FindFunction("TriggerSaveIcon", true);
        var funcManaged = __fn_TriggerSaveIcon;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_CheckPS3LeaderboardUser;
    public unsafe virtual void FE_CheckPS3LeaderboardUser()
    {
        if (__fn_FE_CheckPS3LeaderboardUser?.IsValid != true) __fn_FE_CheckPS3LeaderboardUser = this.FindFunction("FE_CheckPS3LeaderboardUser", true);
        var funcManaged = __fn_FE_CheckPS3LeaderboardUser;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateFlashesNickname;
    public unsafe virtual void UpdateFlashesNickname()
    {
        if (__name_UpdateFlashesNickname.Index == 0) __name_UpdateFlashesNickname = new("UpdateFlashesNickname");
        var funcManaged = this.FindFunction(__name_UpdateFlashesNickname, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsCircleToAccept;
    public unsafe virtual bool IsCircleToAccept()
    {
        if (__fn_IsCircleToAccept?.IsValid != true) __fn_IsCircleToAccept = this.FindFunction("IsCircleToAccept", true);
        var funcManaged = __fn_IsCircleToAccept;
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

    private static BmSDK.Function __fn_IsWritingStats;
    public unsafe virtual bool IsWritingStats()
    {
        if (__fn_IsWritingStats?.IsValid != true) __fn_IsWritingStats = this.FindFunction("IsWritingStats", true);
        var funcManaged = __fn_IsWritingStats;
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

    private static BmSDK.Function __fn_ResetWritingStatsCount;
    public unsafe virtual void ResetWritingStatsCount()
    {
        if (__fn_ResetWritingStatsCount?.IsValid != true) __fn_ResetWritingStatsCount = this.FindFunction("ResetWritingStatsCount", true);
        var funcManaged = __fn_ResetWritingStatsCount;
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

    private static BmSDK.Function __fn_IsReturningToPressStart;
    public unsafe virtual bool IsReturningToPressStart()
    {
        if (__fn_IsReturningToPressStart?.IsValid != true) __fn_IsReturningToPressStart = this.FindFunction("IsReturningToPressStart", true);
        var funcManaged = __fn_IsReturningToPressStart;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsAmerican;
    public unsafe virtual bool IsAmerican()
    {
        if (__fn_IsAmerican?.IsValid != true) __fn_IsAmerican = this.FindFunction("IsAmerican", true);
        var funcManaged = __fn_IsAmerican;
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

    private static BmSDK.Function __fn_UnlockConceptArt;
    public unsafe virtual bool UnlockConceptArt(BmSDK.BmGame.RPersistentData.EConceptArt Art)
    {
        if (__fn_UnlockConceptArt?.IsValid != true) __fn_UnlockConceptArt = this.FindFunction("UnlockConceptArt", true);
        var funcManaged = __fn_UnlockConceptArt;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Art, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_UnlockTapes;
    public unsafe virtual bool UnlockTapes(BmSDK.BmGame.RPersistentData.ETapeCharacter Tape)
    {
        if (__fn_UnlockTapes?.IsValid != true) __fn_UnlockTapes = this.FindFunction("UnlockTapes", true);
        var funcManaged = __fn_UnlockTapes;
        byte* paramsPtr = stackalloc byte[13];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Tape, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_UnlockCharacterBio;
    public unsafe virtual bool UnlockCharacterBio(BmSDK.BmGame.RPersistentData.EBioCharacter Character)
    {
        if (__fn_UnlockCharacterBio?.IsValid != true) __fn_UnlockCharacterBio = this.FindFunction("UnlockCharacterBio", true);
        var funcManaged = __fn_UnlockCharacterBio;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Character, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_UnlockCharacterViewer;
    public unsafe virtual bool UnlockCharacterViewer(BmSDK.BmGame.RPersistentData.ECharacterViewer Character)
    {
        if (__fn_UnlockCharacterViewer?.IsValid != true) __fn_UnlockCharacterViewer = this.FindFunction("UnlockCharacterViewer", true);
        var funcManaged = __fn_UnlockCharacterViewer;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Character, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_FE_ShowDLCError;
    public unsafe virtual void FE_ShowDLCError()
    {
        if (__fn_FE_ShowDLCError?.IsValid != true) __fn_FE_ShowDLCError = this.FindFunction("FE_ShowDLCError", true);
        var funcManaged = __fn_FE_ShowDLCError;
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

    private static BmSDK.Function __fn_SetDLCLoadingFlag;
    public unsafe virtual void SetDLCLoadingFlag(bool bDLC)
    {
        if (__fn_SetDLCLoadingFlag?.IsValid != true) __fn_SetDLCLoadingFlag = this.FindFunction("SetDLCLoadingFlag", true);
        var funcManaged = __fn_SetDLCLoadingFlag;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDLC, paramsPtr + 0);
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

    private static BmSDK.Function __fn_FE_GetActiveScreenName;
    public unsafe virtual BmSDK.FString FE_GetActiveScreenName()
    {
        if (__fn_FE_GetActiveScreenName?.IsValid != true) __fn_FE_GetActiveScreenName = this.FindFunction("FE_GetActiveScreenName", true);
        var funcManaged = __fn_FE_GetActiveScreenName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsHUDVisible;
    public unsafe virtual bool IsHUDVisible()
    {
        if (__fn_IsHUDVisible?.IsValid != true) __fn_IsHUDVisible = this.FindFunction("IsHUDVisible", true);
        var funcManaged = __fn_IsHUDVisible;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckMedalsForAchievements;
    public unsafe virtual void CheckMedalsForAchievements()
    {
        if (__fn_CheckMedalsForAchievements?.IsValid != true) __fn_CheckMedalsForAchievements = this.FindFunction("CheckMedalsForAchievements", true);
        var funcManaged = __fn_CheckMedalsForAchievements;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnExternalUIChanged;
    public unsafe override void OnExternalUIChanged(bool bIsOpening)
    {
        if (__name_OnExternalUIChanged.Index == 0) __name_OnExternalUIChanged = new("OnExternalUIChanged");
        var funcManaged = this.FindFunction(__name_OnExternalUIChanged, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsOpening, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GuideOpening;
    public unsafe virtual void GuideOpening()
    {
        if (__name_GuideOpening.Index == 0) __name_GuideOpening = new("GuideOpening");
        var funcManaged = this.FindFunction(__name_GuideOpening, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsGamepadConnected;
    public unsafe virtual bool IsGamepadConnected()
    {
        if (__fn_IsGamepadConnected?.IsValid != true) __fn_IsGamepadConnected = this.FindFunction("IsGamepadConnected", true);
        var funcManaged = __fn_IsGamepadConnected;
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

    private static BmSDK.Function __fn_GarbageCollect;
    public unsafe virtual void GarbageCollect()
    {
        if (__fn_GarbageCollect?.IsValid != true) __fn_GarbageCollect = this.FindFunction("GarbageCollect", true);
        var funcManaged = __fn_GarbageCollect;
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

    private static BmSDK.Function __fn_GetCreditsStringsBm2;
    public unsafe virtual void GetCreditsStringsBm2(BmSDK.TArray<BmSDK.FString> SectionList, out BmSDK.TArray<BmSDK.FString> LeftStrings, out BmSDK.TArray<BmSDK.FString> RightStrings, bool bPad, bool bTerminate)
    {
        if (__fn_GetCreditsStringsBm2?.IsValid != true) __fn_GetCreditsStringsBm2 = this.FindFunction("GetCreditsStringsBm2", true);
        var funcManaged = __fn_GetCreditsStringsBm2;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SectionList, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPad, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTerminate, paramsPtr + 40);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        LeftStrings = BmSDK.TArray<BmSDK.FString>.TakeResult(paramsPtr + 12);
        RightStrings = BmSDK.TArray<BmSDK.FString>.TakeResult(paramsPtr + 24);
        return;
    }

    private static BmSDK.Function __fn_GetCreditsStrings;
    public unsafe virtual int GetCreditsStrings(out BmSDK.TArray<BmSDK.FString> OutCredits, BmSDK.TArray<BmSDK.FString> Sections, out BmSDK.TArray<BmSDK.FString> Refs, out BmSDK.TArray<int> RefIndex)
    {
        if (__fn_GetCreditsStrings?.IsValid != true) __fn_GetCreditsStrings = this.FindFunction("GetCreditsStrings", true);
        var funcManaged = __fn_GetCreditsStrings;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Sections, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        OutCredits = BmSDK.TArray<BmSDK.FString>.TakeResult(paramsPtr + 0);
        Refs = BmSDK.TArray<BmSDK.FString>.TakeResult(paramsPtr + 24);
        RefIndex = BmSDK.TArray<int>.TakeResult(paramsPtr + 36);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 48);
    }

    private static BmSDK.Function __fn_CutdownFlagNames;
    public unsafe virtual void CutdownFlagNames(out BmSDK.TArray<BmSDK.FString> FlagNames)
    {
        if (__fn_CutdownFlagNames?.IsValid != true) __fn_CutdownFlagNames = this.FindFunction("CutdownFlagNames", true);
        var funcManaged = __fn_CutdownFlagNames;
        byte* paramsPtr = stackalloc byte[12];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        FlagNames = BmSDK.TArray<BmSDK.FString>.TakeResult(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_SetReturnPoint;
    public unsafe virtual void SetReturnPoint(BmSDK.FString ScreenName)
    {
        if (__fn_SetReturnPoint?.IsValid != true) __fn_SetReturnPoint = this.FindFunction("SetReturnPoint", true);
        var funcManaged = __fn_SetReturnPoint;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreenName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_GetReturnPoint;
    public unsafe virtual BmSDK.FString GetReturnPoint()
    {
        if (__fn_GetReturnPoint?.IsValid != true) __fn_GetReturnPoint = this.FindFunction("GetReturnPoint", true);
        var funcManaged = __fn_GetReturnPoint;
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

    private static BmSDK.Function __fn_IsPlayingFullScreenMovie;
    public unsafe virtual bool IsPlayingFullScreenMovie(bool bIgnoreAudioCrossOver = default)
    {
        if (__fn_IsPlayingFullScreenMovie?.IsValid != true) __fn_IsPlayingFullScreenMovie = this.FindFunction("IsPlayingFullScreenMovie", true);
        var funcManaged = __fn_IsPlayingFullScreenMovie;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIgnoreAudioCrossOver, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_DrawProgressStatus;
    public unsafe virtual void DrawProgressStatus(BmSDK.Engine.Canvas C)
    {
        if (__fn_DrawProgressStatus?.IsValid != true) __fn_DrawProgressStatus = this.FindFunction("DrawProgressStatus", true);
        var funcManaged = __fn_DrawProgressStatus;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CalcTotalPercentage;
    public unsafe virtual BmSDK.TArray<BmSDK.FString> CalcTotalPercentage(bool bOutputDebug = default)
    {
        if (__fn_CalcTotalPercentage?.IsValid != true) __fn_CalcTotalPercentage = this.FindFunction("CalcTotalPercentage", true);
        var funcManaged = __fn_CalcTotalPercentage;
        byte* paramsPtr = stackalloc byte[128];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOutputDebug, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.TArray<BmSDK.FString>.TakeResult(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CountIntsMatching;
    public unsafe virtual int CountIntsMatching(BmSDK.TArray<int> Values, byte MatchVal, bool bNotMatching = default)
    {
        if (__fn_CountIntsMatching?.IsValid != true) __fn_CountIntsMatching = this.FindFunction("CountIntsMatching", true);
        var funcManaged = __fn_CountIntsMatching;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Values, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MatchVal, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNotMatching, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_CountBytesMatching;
    public unsafe virtual int CountBytesMatching(BmSDK.TArray<byte> Values, byte MatchVal, bool bNotMatching = default)
    {
        if (__fn_CountBytesMatching?.IsValid != true) __fn_CountBytesMatching = this.FindFunction("CountBytesMatching", true);
        var funcManaged = __fn_CountBytesMatching;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Values, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MatchVal, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNotMatching, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_FE_RunCommand;
    public unsafe virtual void FE_RunCommand(BmSDK.FString Cmd)
    {
        if (__fn_FE_RunCommand?.IsValid != true) __fn_FE_RunCommand = this.FindFunction("FE_RunCommand", true);
        var funcManaged = __fn_FE_RunCommand;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Cmd, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Localise;
    public unsafe virtual BmSDK.FString Localise(BmSDK.FString Map, BmSDK.FString Conv, BmSDK.FString Line)
    {
        if (__fn_Localise?.IsValid != true) __fn_Localise = this.FindFunction("Localise", true);
        var funcManaged = __fn_Localise;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Map, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Conv, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Line, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 36);
    }

    private static BmSDK.Function __fn_PauseExit;
    public unsafe virtual void PauseExit()
    {
        if (__fn_PauseExit?.IsValid != true) __fn_PauseExit = this.FindFunction("PauseExit", true);
        var funcManaged = __fn_PauseExit;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetScore;
    public unsafe virtual int GetScore()
    {
        if (__fn_GetScore?.IsValid != true) __fn_GetScore = this.FindFunction("GetScore", true);
        var funcManaged = __fn_GetScore;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsChallengeMode;
    public unsafe virtual bool IsChallengeMode()
    {
        if (__fn_IsChallengeMode?.IsValid != true) __fn_IsChallengeMode = this.FindFunction("IsChallengeMode", true);
        var funcManaged = __fn_IsChallengeMode;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FE_IsFrontendSaveSet;
    public unsafe virtual bool FE_IsFrontendSaveSet()
    {
        if (__fn_FE_IsFrontendSaveSet?.IsValid != true) __fn_FE_IsFrontendSaveSet = this.FindFunction("FE_IsFrontendSaveSet", true);
        var funcManaged = __fn_FE_IsFrontendSaveSet;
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

    private static BmSDK.Function __fn_FE_CheckNeedToSaveFromMemory;
    public unsafe virtual void FE_CheckNeedToSaveFromMemory()
    {
        if (__fn_FE_CheckNeedToSaveFromMemory?.IsValid != true) __fn_FE_CheckNeedToSaveFromMemory = this.FindFunction("FE_CheckNeedToSaveFromMemory", true);
        var funcManaged = __fn_FE_CheckNeedToSaveFromMemory;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_ExitGame;
    public unsafe virtual void FE_ExitGame()
    {
        if (__fn_FE_ExitGame?.IsValid != true) __fn_FE_ExitGame = this.FindFunction("FE_ExitGame", true);
        var funcManaged = __fn_FE_ExitGame;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_DebugFrontend;
    public unsafe virtual void FE_DebugFrontend()
    {
        if (__fn_FE_DebugFrontend?.IsValid != true) __fn_FE_DebugFrontend = this.FindFunction("FE_DebugFrontend", true);
        var funcManaged = __fn_FE_DebugFrontend;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRadioAudioStatesByString;
    public unsafe virtual void SetRadioAudioStatesByString(BmSDK.FString base_state_string_parent, BmSDK.FString base_state_string, BmSDK.FString sequence_state_string_parent, BmSDK.FString sequence_state_string)
    {
        if (__fn_SetRadioAudioStatesByString?.IsValid != true) __fn_SetRadioAudioStatesByString = this.FindFunction("SetRadioAudioStatesByString", true);
        var funcManaged = __fn_SetRadioAudioStatesByString;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(base_state_string_parent, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(base_state_string, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(sequence_state_string_parent, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(sequence_state_string, paramsPtr + 36);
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

    private static BmSDK.Function __fn_DebugLevelSelect;
    public unsafe virtual void DebugLevelSelect()
    {
        if (__fn_DebugLevelSelect?.IsValid != true) __fn_DebugLevelSelect = this.FindFunction("DebugLevelSelect", true);
        var funcManaged = __fn_DebugLevelSelect;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FE_UpdateBenchmarkStats;
    public unsafe virtual void FE_UpdateBenchmarkStats()
    {
        if (__name_FE_UpdateBenchmarkStats.Index == 0) __name_FE_UpdateBenchmarkStats = new("FE_UpdateBenchmarkStats");
        var funcManaged = this.FindFunction(__name_FE_UpdateBenchmarkStats, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_Benchmark;
    public unsafe virtual void FE_Benchmark()
    {
        if (__fn_FE_Benchmark?.IsValid != true) __fn_FE_Benchmark = this.FindFunction("FE_Benchmark", true);
        var funcManaged = __fn_FE_Benchmark;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_Continue;
    public unsafe virtual void FE_Continue()
    {
        if (__fn_FE_Continue?.IsValid != true) __fn_FE_Continue = this.FindFunction("FE_Continue", true);
        var funcManaged = __fn_FE_Continue;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsStorageChangeHandledByMovie;
    public unsafe virtual bool IsStorageChangeHandledByMovie()
    {
        if (__fn_IsStorageChangeHandledByMovie?.IsValid != true) __fn_IsStorageChangeHandledByMovie = this.FindFunction("IsStorageChangeHandledByMovie", true);
        var funcManaged = __fn_IsStorageChangeHandledByMovie;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FE_IsDLCRescanPending;
    public unsafe virtual bool FE_IsDLCRescanPending()
    {
        if (__fn_FE_IsDLCRescanPending?.IsValid != true) __fn_FE_IsDLCRescanPending = this.FindFunction("FE_IsDLCRescanPending", true);
        var funcManaged = __fn_FE_IsDLCRescanPending;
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

    private static BmSDK.Function __fn_FE_DLCRescanPending;
    public unsafe virtual void FE_DLCRescanPending(bool bState)
    {
        if (__fn_FE_DLCRescanPending?.IsValid != true) __fn_FE_DLCRescanPending = this.FindFunction("FE_DLCRescanPending", true);
        var funcManaged = __fn_FE_DLCRescanPending;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bState, paramsPtr + 0);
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

    private static BmSDK.Function __fn_FE_IsDLCScanning;
    public unsafe virtual bool FE_IsDLCScanning()
    {
        if (__fn_FE_IsDLCScanning?.IsValid != true) __fn_FE_IsDLCScanning = this.FindFunction("FE_IsDLCScanning", true);
        var funcManaged = __fn_FE_IsDLCScanning;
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

    private static BmSDK.Function __fn_FE_DLCScanning;
    public unsafe virtual void FE_DLCScanning(bool bState)
    {
        if (__fn_FE_DLCScanning?.IsValid != true) __fn_FE_DLCScanning = this.FindFunction("FE_DLCScanning", true);
        var funcManaged = __fn_FE_DLCScanning;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bState, paramsPtr + 0);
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

    private static BmSDK.Function __fn_FE_IsDLCScanningActive;
    public unsafe virtual bool FE_IsDLCScanningActive()
    {
        if (__fn_FE_IsDLCScanningActive?.IsValid != true) __fn_FE_IsDLCScanningActive = this.FindFunction("FE_IsDLCScanningActive", true);
        var funcManaged = __fn_FE_IsDLCScanningActive;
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

    private static BmSDK.Function __fn_FE_DLCScanningActive;
    public unsafe virtual void FE_DLCScanningActive(bool bState)
    {
        if (__fn_FE_DLCScanningActive?.IsValid != true) __fn_FE_DLCScanningActive = this.FindFunction("FE_DLCScanningActive", true);
        var funcManaged = __fn_FE_DLCScanningActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bState, paramsPtr + 0);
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

    private static BmSDK.Function __fn_FE_AreNotifiesBlocked;
    public unsafe virtual bool FE_AreNotifiesBlocked()
    {
        if (__fn_FE_AreNotifiesBlocked?.IsValid != true) __fn_FE_AreNotifiesBlocked = this.FindFunction("FE_AreNotifiesBlocked", true);
        var funcManaged = __fn_FE_AreNotifiesBlocked;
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

    private static BmSDK.Function __fn_FE_UnblockInitialNotifies;
    public unsafe virtual void FE_UnblockInitialNotifies()
    {
        if (__fn_FE_UnblockInitialNotifies?.IsValid != true) __fn_FE_UnblockInitialNotifies = this.FindFunction("FE_UnblockInitialNotifies", true);
        var funcManaged = __fn_FE_UnblockInitialNotifies;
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

    private static BmSDK.Function __fn_FE_IsBufferDLCRemovalSet;
    public unsafe virtual bool FE_IsBufferDLCRemovalSet()
    {
        if (__fn_FE_IsBufferDLCRemovalSet?.IsValid != true) __fn_FE_IsBufferDLCRemovalSet = this.FindFunction("FE_IsBufferDLCRemovalSet", true);
        var funcManaged = __fn_FE_IsBufferDLCRemovalSet;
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

    private static BmSDK.Function __fn_FE_BufferDLCRemoval;
    public unsafe virtual void FE_BufferDLCRemoval(bool bState)
    {
        if (__fn_FE_BufferDLCRemoval?.IsValid != true) __fn_FE_BufferDLCRemoval = this.FindFunction("FE_BufferDLCRemoval", true);
        var funcManaged = __fn_FE_BufferDLCRemoval;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bState, paramsPtr + 0);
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

    private static BmSDK.Function __fn_FE_GetActiveDLCPack;
    public unsafe virtual int FE_GetActiveDLCPack()
    {
        if (__fn_FE_GetActiveDLCPack?.IsValid != true) __fn_FE_GetActiveDLCPack = this.FindFunction("FE_GetActiveDLCPack", true);
        var funcManaged = __fn_FE_GetActiveDLCPack;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FE_SetActiveDLCPack;
    public unsafe virtual void FE_SetActiveDLCPack(int Id)
    {
        if (__fn_FE_SetActiveDLCPack?.IsValid != true) __fn_FE_SetActiveDLCPack = this.FindFunction("FE_SetActiveDLCPack", true);
        var funcManaged = __fn_FE_SetActiveDLCPack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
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

    private static BmSDK.FName __name_CloseFrontendMovie;
    public unsafe virtual void CloseFrontendMovie()
    {
        if (__name_CloseFrontendMovie.Index == 0) __name_CloseFrontendMovie = new("CloseFrontendMovie");
        var funcManaged = this.FindFunction(__name_CloseFrontendMovie, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_IsUnBoundController;
    public unsafe virtual bool FE_IsUnBoundController()
    {
        if (__fn_FE_IsUnBoundController?.IsValid != true) __fn_FE_IsUnBoundController = this.FindFunction("FE_IsUnBoundController", true);
        var funcManaged = __fn_FE_IsUnBoundController;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FE_BindController;
    public unsafe virtual void FE_BindController(bool bShouldBind)
    {
        if (__fn_FE_BindController?.IsValid != true) __fn_FE_BindController = this.FindFunction("FE_BindController", true);
        var funcManaged = __fn_FE_BindController;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShouldBind, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KismetEvent;
    public unsafe virtual void KismetEvent(BmSDK.FString EventName)
    {
        if (__fn_KismetEvent?.IsValid != true) __fn_KismetEvent = this.FindFunction("KismetEvent", true);
        var funcManaged = __fn_KismetEvent;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RestoreFocus;
    public unsafe virtual void RestoreFocus()
    {
        if (__fn_RestoreFocus?.IsValid != true) __fn_RestoreFocus = this.FindFunction("RestoreFocus", true);
        var funcManaged = __fn_RestoreFocus;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_GameOverContinue;
    public unsafe virtual void FE_GameOverContinue()
    {
        if (__fn_FE_GameOverContinue?.IsValid != true) __fn_FE_GameOverContinue = this.FindFunction("FE_GameOverContinue", true);
        var funcManaged = __fn_FE_GameOverContinue;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ExtendedPause;
    public unsafe virtual void ExtendedPause(BmSDK.FString Screen)
    {
        if (__fn_ExtendedPause?.IsValid != true) __fn_ExtendedPause = this.FindFunction("ExtendedPause", true);
        var funcManaged = __fn_ExtendedPause;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Screen, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveDeathHint;
    public unsafe virtual void RemoveDeathHint()
    {
        if (__name_RemoveDeathHint.Index == 0) __name_RemoveDeathHint = new("RemoveDeathHint");
        var funcManaged = this.FindFunction(__name_RemoveDeathHint, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_ExitToFrontend;
    public unsafe virtual void FE_ExitToFrontend()
    {
        if (__fn_FE_ExitToFrontend?.IsValid != true) __fn_FE_ExitToFrontend = this.FindFunction("FE_ExitToFrontend", true);
        var funcManaged = __fn_FE_ExitToFrontend;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_PauseExitToFrontend;
    public unsafe virtual void FE_PauseExitToFrontend()
    {
        if (__fn_FE_PauseExitToFrontend?.IsValid != true) __fn_FE_PauseExitToFrontend = this.FindFunction("FE_PauseExitToFrontend", true);
        var funcManaged = __fn_FE_PauseExitToFrontend;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_BeginExit;
    public unsafe virtual void FE_BeginExit()
    {
        if (__fn_FE_BeginExit?.IsValid != true) __fn_FE_BeginExit = this.FindFunction("FE_BeginExit", true);
        var funcManaged = __fn_FE_BeginExit;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_BeginRestart;
    public unsafe virtual void FE_BeginRestart()
    {
        if (__fn_FE_BeginRestart?.IsValid != true) __fn_FE_BeginRestart = this.FindFunction("FE_BeginRestart", true);
        var funcManaged = __fn_FE_BeginRestart;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_FadedOutRestart;
    public unsafe virtual void FE_FadedOutRestart()
    {
        if (__fn_FE_FadedOutRestart?.IsValid != true) __fn_FE_FadedOutRestart = this.FindFunction("FE_FadedOutRestart", true);
        var funcManaged = __fn_FE_FadedOutRestart;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_Restart;
    public unsafe virtual void FE_Restart()
    {
        if (__fn_FE_Restart?.IsValid != true) __fn_FE_Restart = this.FindFunction("FE_Restart", true);
        var funcManaged = __fn_FE_Restart;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_ChallengeRestart;
    public unsafe virtual void FE_ChallengeRestart()
    {
        if (__fn_FE_ChallengeRestart?.IsValid != true) __fn_FE_ChallengeRestart = this.FindFunction("FE_ChallengeRestart", true);
        var funcManaged = __fn_FE_ChallengeRestart;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FE_FadeOutBats;
    public unsafe virtual void FE_FadeOutBats()
    {
        if (__fn_FE_FadeOutBats?.IsValid != true) __fn_FE_FadeOutBats = this.FindFunction("FE_FadeOutBats", true);
        var funcManaged = __fn_FE_FadeOutBats;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClosePauseMovie;
    public unsafe virtual void ClosePauseMovie(bool bKeepHUDEffect = default, bool bKeepPaused = default)
    {
        if (__fn_ClosePauseMovie?.IsValid != true) __fn_ClosePauseMovie = this.FindFunction("ClosePauseMovie", true);
        var funcManaged = __fn_ClosePauseMovie;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKeepHUDEffect, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKeepPaused, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OpenPauseMovie;
    public unsafe virtual void OpenPauseMovie(BmSDK.FString Screen = default, bool bForcePause = default)
    {
        if (__name_OpenPauseMovie.Index == 0) __name_OpenPauseMovie = new("OpenPauseMovie");
        var funcManaged = this.FindFunction(__name_OpenPauseMovie, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Screen, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForcePause, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRegularGamePauseFlag;
    public unsafe virtual void SetRegularGamePauseFlag(bool bState)
    {
        if (__fn_SetRegularGamePauseFlag?.IsValid != true) __fn_SetRegularGamePauseFlag = this.FindFunction("SetRegularGamePauseFlag", true);
        var funcManaged = __fn_SetRegularGamePauseFlag;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bState, paramsPtr + 0);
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

    private static BmSDK.Function __fn_StopInvestigateMovie;
    public unsafe virtual void StopInvestigateMovie()
    {
        if (__fn_StopInvestigateMovie?.IsValid != true) __fn_StopInvestigateMovie = this.FindFunction("StopInvestigateMovie", true);
        var funcManaged = __fn_StopInvestigateMovie;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartInvestigateMovie;
    public unsafe virtual void StartInvestigateMovie()
    {
        if (__fn_StartInvestigateMovie?.IsValid != true) __fn_StartInvestigateMovie = this.FindFunction("StartInvestigateMovie", true);
        var funcManaged = __fn_StartInvestigateMovie;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartInvestigateMovieAsExtraHud;
    public unsafe virtual void StartInvestigateMovieAsExtraHud(BmSDK.GFxUI.SwfMovie SpecialForensicsHud)
    {
        if (__fn_StartInvestigateMovieAsExtraHud?.IsValid != true) __fn_StartInvestigateMovieAsExtraHud = this.FindFunction("StartInvestigateMovieAsExtraHud", true);
        var funcManaged = __fn_StartInvestigateMovieAsExtraHud;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpecialForensicsHud, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RestoreInvestigateMovieIfNecessary;
    public unsafe virtual void RestoreInvestigateMovieIfNecessary()
    {
        if (__fn_RestoreInvestigateMovieIfNecessary?.IsValid != true) __fn_RestoreInvestigateMovieIfNecessary = this.FindFunction("RestoreInvestigateMovieIfNecessary", true);
        var funcManaged = __fn_RestoreInvestigateMovieIfNecessary;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowRoomName;
    public unsafe virtual void ShowRoomName(BmSDK.FString roomName, bool bForceInCinematicMode = default)
    {
        if (__fn_ShowRoomName?.IsValid != true) __fn_ShowRoomName = this.FindFunction("ShowRoomName", true);
        var funcManaged = __fn_ShowRoomName;
        byte* paramsPtr = stackalloc byte[96];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(roomName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceInCinematicMode, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MarkOffRiddlerItem;
    public unsafe virtual void MarkOffRiddlerItem(BmSDK.BmGame.RPersistentData.ERiddlerLocationName LocIndex, BmSDK.BmGame.RPlayerController.RiddlerType ItemType, int ItemIndex)
    {
        if (__fn_MarkOffRiddlerItem?.IsValid != true) __fn_MarkOffRiddlerItem = this.FindFunction("MarkOffRiddlerItem", true);
        var funcManaged = __fn_MarkOffRiddlerItem;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemType, paramsPtr + 1);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitialiseRiddlerForRoom;
    public unsafe virtual void InitialiseRiddlerForRoom(BmSDK.FString roomName)
    {
        if (__fn_InitialiseRiddlerForRoom?.IsValid != true) __fn_InitialiseRiddlerForRoom = this.FindFunction("InitialiseRiddlerForRoom", true);
        var funcManaged = __fn_InitialiseRiddlerForRoom;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(roomName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldShowRiddles;
    public unsafe virtual bool ShouldShowRiddles(bool bForRoomName = default)
    {
        if (__fn_ShouldShowRiddles?.IsValid != true) __fn_ShouldShowRiddles = this.FindFunction("ShouldShowRiddles", true);
        var funcManaged = __fn_ShouldShowRiddles;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForRoomName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_SpeakRiddleInRoom;
    public unsafe virtual void SpeakRiddleInRoom()
    {
        if (__name_SpeakRiddleInRoom.Index == 0) __name_SpeakRiddleInRoom = new("SpeakRiddleInRoom");
        var funcManaged = this.FindFunction(__name_SpeakRiddleInRoom, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindRiddleForRoom;
    public unsafe virtual bool FindRiddleForRoom(BmSDK.FString roomName, out BmSDK.BmGame.RPlayerController.FRiddleData Riddle)
    {
        if (__fn_FindRiddleForRoom?.IsValid != true) __fn_FindRiddleForRoom = this.FindFunction("FindRiddleForRoom", true);
        var funcManaged = __fn_FindRiddleForRoom;
        byte* paramsPtr = stackalloc byte[136];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(roomName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Riddle = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.FRiddleData>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 64);
    }

    private static BmSDK.Function __fn_StopHUDMovie;
    public unsafe virtual void StopHUDMovie()
    {
        if (__fn_StopHUDMovie?.IsValid != true) __fn_StopHUDMovie = this.FindFunction("StopHUDMovie", true);
        var funcManaged = __fn_StopHUDMovie;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitStandardHUD;
    public unsafe virtual void InitStandardHUD()
    {
        if (__fn_InitStandardHUD?.IsValid != true) __fn_InitStandardHUD = this.FindFunction("InitStandardHUD", true);
        var funcManaged = __fn_InitStandardHUD;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateBaseHud;
    public unsafe virtual void CreateBaseHud()
    {
        if (__fn_CreateBaseHud?.IsValid != true) __fn_CreateBaseHud = this.FindFunction("CreateBaseHud", true);
        var funcManaged = __fn_CreateBaseHud;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopHUDExtra;
    public unsafe virtual void StopHUDExtra()
    {
        if (__fn_StopHUDExtra?.IsValid != true) __fn_StopHUDExtra = this.FindFunction("StopHUDExtra", true);
        var funcManaged = __fn_StopHUDExtra;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnCloseUpgrades;
    public unsafe virtual void OnCloseUpgrades()
    {
        if (__fn_OnCloseUpgrades?.IsValid != true) __fn_OnCloseUpgrades = this.FindFunction("OnCloseUpgrades", true);
        var funcManaged = __fn_OnCloseUpgrades;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenErrorBox;
    public unsafe virtual void OpenErrorBox(BmSDK.BmGame.RGFxMovieGenericError.GE_Type typeID, bool bPlatformSpecific, BmSDK.FString Message, BmSDK.FString PromptA, BmSDK.FString PromptB = default)
    {
        if (__fn_OpenErrorBox?.IsValid != true) __fn_OpenErrorBox = this.FindFunction("OpenErrorBox", true);
        var funcManaged = __fn_OpenErrorBox;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(typeID, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlatformSpecific, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PromptA, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PromptB, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseAllPopUps;
    public unsafe virtual void CloseAllPopUps()
    {
        if (__fn_CloseAllPopUps?.IsValid != true) __fn_CloseAllPopUps = this.FindFunction("CloseAllPopUps", true);
        var funcManaged = __fn_CloseAllPopUps;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenPopUpError;
    public unsafe virtual BmSDK.BmGame.RGFxMoviePopupRequester OpenPopUpError(BmSDK.BmGame.RGFxMoviePopupRequester.GPopup_Type TheType, BmSDK.BmGame.RGFxMovie RespondTo, BmSDK.FString Message, BmSDK.TArray<BmSDK.FString> Prompts)
    {
        if (__fn_OpenPopUpError?.IsValid != true) __fn_OpenPopUpError = this.FindFunction("OpenPopUpError", true);
        var funcManaged = __fn_OpenPopUpError;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheType, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RespondTo, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Prompts, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMoviePopupRequester>(paramsPtr + 32);
    }

    private static BmSDK.Function __fn_ClosePredatorChallenge;
    public unsafe virtual void ClosePredatorChallenge(bool bAltF4)
    {
        if (__fn_ClosePredatorChallenge?.IsValid != true) __fn_ClosePredatorChallenge = this.FindFunction("ClosePredatorChallenge", true);
        var funcManaged = __fn_ClosePredatorChallenge;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAltF4, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenPredatorChallenge;
    public unsafe virtual void OpenPredatorChallenge()
    {
        if (__fn_OpenPredatorChallenge?.IsValid != true) __fn_OpenPredatorChallenge = this.FindFunction("OpenPredatorChallenge", true);
        var funcManaged = __fn_OpenPredatorChallenge;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OpenLevelUpOrMap;
    public unsafe virtual void OpenLevelUpOrMap()
    {
        if (__name_OpenLevelUpOrMap.Index == 0) __name_OpenLevelUpOrMap = new("OpenLevelUpOrMap");
        var funcManaged = this.FindFunction(__name_OpenLevelUpOrMap, false);
        byte* paramsPtr = stackalloc byte[29];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopPausePP;
    public unsafe virtual void StopPausePP(bool bKeepHUDEffect = default)
    {
        if (__fn_StopPausePP?.IsValid != true) __fn_StopPausePP = this.FindFunction("StopPausePP", true);
        var funcManaged = __fn_StopPausePP;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKeepHUDEffect, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FromScreenBackToGame;
    public unsafe virtual void FromScreenBackToGame()
    {
        if (__fn_FromScreenBackToGame?.IsValid != true) __fn_FromScreenBackToGame = this.FindFunction("FromScreenBackToGame", true);
        var funcManaged = __fn_FromScreenBackToGame;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartPausePP;
    public unsafe virtual void StartPausePP()
    {
        if (__fn_StartPausePP?.IsValid != true) __fn_StartPausePP = this.FindFunction("StartPausePP", true);
        var funcManaged = __fn_StartPausePP;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopBackScreenPP;
    public unsafe virtual void StopBackScreenPP(bool bKeepHUDEffect = default)
    {
        if (__fn_StopBackScreenPP?.IsValid != true) __fn_StopBackScreenPP = this.FindFunction("StopBackScreenPP", true);
        var funcManaged = __fn_StopBackScreenPP;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKeepHUDEffect, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBackScreenPP;
    public unsafe virtual void StartBackScreenPP()
    {
        if (__fn_StartBackScreenPP?.IsValid != true) __fn_StartBackScreenPP = this.FindFunction("StartBackScreenPP", true);
        var funcManaged = __fn_StartBackScreenPP;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnConnectionError;
    public unsafe virtual void OnConnectionError(BmSDK.Engine.PlayerController.EProgressMessageType MessageType)
    {
        if (__fn_OnConnectionError?.IsValid != true) __fn_OnConnectionError = this.FindFunction("OnConnectionError", true);
        var funcManaged = __fn_OnConnectionError;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MessageType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndGameSession;
    public unsafe virtual void EndGameSession(BmSDK.BmGame.RGameInfo.EGS_Reason Reason)
    {
        if (__fn_EndGameSession?.IsValid != true) __fn_EndGameSession = this.FindFunction("EndGameSession", true);
        var funcManaged = __fn_EndGameSession;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Reason, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Flash_HandleStatsWrite;
    public unsafe virtual void Flash_HandleStatsWrite()
    {
        if (__fn_Flash_HandleStatsWrite?.IsValid != true) __fn_Flash_HandleStatsWrite = this.FindFunction("Flash_HandleStatsWrite", true);
        var funcManaged = __fn_Flash_HandleStatsWrite;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CalcLeaderboardRating;
    public unsafe virtual int CalcLeaderboardRating()
    {
        if (__fn_CalcLeaderboardRating?.IsValid != true) __fn_CalcLeaderboardRating = this.FindFunction("CalcLeaderboardRating", true);
        var funcManaged = __fn_CalcLeaderboardRating;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_UnlockAchievement;
    public unsafe virtual bool UnlockAchievement(BmSDK.BmGame.RGameInfo.EAchievementID Id)
    {
        if (__fn_UnlockAchievement?.IsValid != true) __fn_UnlockAchievement = this.FindFunction("UnlockAchievement", true);
        var funcManaged = __fn_UnlockAchievement;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetUnlockedChallengeCount;
    public unsafe virtual bool GetUnlockedChallengeCount(out int Count)
    {
        if (__fn_GetUnlockedChallengeCount?.IsValid != true) __fn_GetUnlockedChallengeCount = this.FindFunction("GetUnlockedChallengeCount", true);
        var funcManaged = __fn_GetUnlockedChallengeCount;
        byte* paramsPtr = stackalloc byte[28];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Count);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Count = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetMedalTotalsByCharacter;
    public unsafe virtual void GetMedalTotalsByCharacter(out int MedalTotal, out BmSDK.TArray<int> MedalCounts)
    {
        if (__fn_GetMedalTotalsByCharacter?.IsValid != true) __fn_GetMedalTotalsByCharacter = this.FindFunction("GetMedalTotalsByCharacter", true);
        var funcManaged = __fn_GetMedalTotalsByCharacter;
        byte* paramsPtr = stackalloc byte[36];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MedalTotal);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MedalTotal, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        MedalTotal = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        MedalCounts = BmSDK.TArray<int>.TakeResult(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_GetMedalsTotalsByType;
    public unsafe virtual void GetMedalsTotalsByType(out int RankedGot, out int RankedTotal, out int CustomGot, out int CustomTotal, out int CampaignGot, out int CampaignTotal, BmSDK.BmGame.RChallengeManager.EPlayableCharacters ForCharacter)
    {
        if (__fn_GetMedalsTotalsByType?.IsValid != true) __fn_GetMedalsTotalsByType = this.FindFunction("GetMedalsTotalsByType", true);
        var funcManaged = __fn_GetMedalsTotalsByType;
        byte* paramsPtr = stackalloc byte[48];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out RankedGot);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RankedGot, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out RankedTotal);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RankedTotal, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out CustomGot);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CustomGot, paramsPtr + 8);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out CustomTotal);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CustomTotal, paramsPtr + 12);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out CampaignGot);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CampaignGot, paramsPtr + 16);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out CampaignTotal);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CampaignTotal, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForCharacter, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        RankedGot = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        RankedTotal = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
        CustomGot = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
        CustomTotal = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
        CampaignGot = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 16);
        CampaignTotal = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 20);
        return;
    }

    private static BmSDK.Function __fn_GetMedalsTotals;
    public unsafe virtual void GetMedalsTotals(out BmSDK.TArray<BmSDK.BmGame.RChallengeManager.FCountsByCharacter> MedalData)
    {
        if (__fn_GetMedalsTotals?.IsValid != true) __fn_GetMedalsTotals = this.FindFunction("GetMedalsTotals", true);
        var funcManaged = __fn_GetMedalsTotals;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        MedalData = BmSDK.TArray<BmSDK.BmGame.RChallengeManager.FCountsByCharacter>.TakeResult(paramsPtr + 0);
        return;
    }

    private static BmSDK.FName __name_IsPlayableCharacterPresent_ByBaseId;
    public unsafe virtual bool IsPlayableCharacterPresent_ByBaseId(BmSDK.BmGame.RChallengeManager.EPlayableCharacters TheCharacter)
    {
        if (__name_IsPlayableCharacterPresent_ByBaseId.Index == 0) __name_IsPlayableCharacterPresent_ByBaseId = new("IsPlayableCharacterPresent_ByBaseId");
        var funcManaged = this.FindFunction(__name_IsPlayableCharacterPresent_ByBaseId, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheCharacter, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_UnlockChallenge;
    public unsafe virtual bool UnlockChallenge(int ChallengeID)
    {
        if (__fn_UnlockChallenge?.IsValid != true) __fn_UnlockChallenge = this.FindFunction("UnlockChallenge", true);
        var funcManaged = __fn_UnlockChallenge;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChallengeID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ArePointsToSpend;
    public unsafe virtual bool ArePointsToSpend()
    {
        if (__fn_ArePointsToSpend?.IsValid != true) __fn_ArePointsToSpend = this.FindFunction("ArePointsToSpend", true);
        var funcManaged = __fn_ArePointsToSpend;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_RefreshCurrentlyAvailableUpgrades;
    public unsafe virtual void RefreshCurrentlyAvailableUpgrades()
    {
        if (__name_RefreshCurrentlyAvailableUpgrades.Index == 0) __name_RefreshCurrentlyAvailableUpgrades = new("RefreshCurrentlyAvailableUpgrades");
        var funcManaged = this.FindFunction(__name_RefreshCurrentlyAvailableUpgrades, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_xGetGlobalFlag;
    public unsafe virtual int xGetGlobalFlag(BmSDK.FString FlagName)
    {
        if (__fn_xGetGlobalFlag?.IsValid != true) __fn_xGetGlobalFlag = this.FindFunction("xGetGlobalFlag", true);
        var funcManaged = __fn_xGetGlobalFlag;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlagName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_xSetGlobalFlag;
    public unsafe virtual void xSetGlobalFlag(BmSDK.FString FlagName, bool bValue)
    {
        if (__fn_xSetGlobalFlag?.IsValid != true) __fn_xSetGlobalFlag = this.FindFunction("xSetGlobalFlag", true);
        var funcManaged = __fn_xSetGlobalFlag;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlagName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bValue, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetGlobalFlag;
    public unsafe virtual bool GetGlobalFlag(BmSDK.FString FlagName)
    {
        if (__fn_GetGlobalFlag?.IsValid != true) __fn_GetGlobalFlag = this.FindFunction("GetGlobalFlag", true);
        var funcManaged = __fn_GetGlobalFlag;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlagName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_SetGlobalFlag;
    public unsafe virtual void SetGlobalFlag(BmSDK.FString FlagName, bool bValue)
    {
        if (__fn_SetGlobalFlag?.IsValid != true) __fn_SetGlobalFlag = this.FindFunction("SetGlobalFlag", true);
        var funcManaged = __fn_SetGlobalFlag;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlagName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bValue, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetRoomName;
    public unsafe virtual BmSDK.FString GetRoomName()
    {
        if (__fn_GetRoomName?.IsValid != true) __fn_GetRoomName = this.FindFunction("GetRoomName", true);
        var funcManaged = __fn_GetRoomName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetPMapName;
    public unsafe virtual BmSDK.FString GetPMapName()
    {
        if (__fn_GetPMapName?.IsValid != true) __fn_GetPMapName = this.FindFunction("GetPMapName", true);
        var funcManaged = __fn_GetPMapName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetFlagManager;
    public unsafe virtual BmSDK.BmGame.RFlagManager GetFlagManager()
    {
        if (__fn_GetFlagManager?.IsValid != true) __fn_GetFlagManager = this.FindFunction("GetFlagManager", true);
        var funcManaged = __fn_GetFlagManager;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RFlagManager>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetRGFxGameViewportClient;
    public unsafe virtual BmSDK.BmGame.RGFxGameViewportClient GetRGFxGameViewportClient()
    {
        if (__fn_GetRGFxGameViewportClient?.IsValid != true) __fn_GetRGFxGameViewportClient = this.FindFunction("GetRGFxGameViewportClient", true);
        var funcManaged = __fn_GetRGFxGameViewportClient;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxGameViewportClient>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetUIMouse;
    public unsafe virtual void SetUIMouse(bool bAlwaysShow)
    {
        if (__fn_SetUIMouse?.IsValid != true) __fn_SetUIMouse = this.FindFunction("SetUIMouse", true);
        var funcManaged = __fn_SetUIMouse;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAlwaysShow, paramsPtr + 0);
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

    private static BmSDK.Function __fn_GetGRI;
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

    private static BmSDK.Function __fn_GetRGI;
    public unsafe virtual BmSDK.BmGame.RGameInfo GetRGI()
    {
        if (__fn_GetRGI?.IsValid != true) __fn_GetRGI = this.FindFunction("GetRGI", true);
        var funcManaged = __fn_GetRGI;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameInfo>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_ShowGuideUI;
    public unsafe virtual void Live_ShowGuideUI()
    {
        if (__fn_Live_ShowGuideUI?.IsValid != true) __fn_Live_ShowGuideUI = this.FindFunction("Live_ShowGuideUI", true);
        var funcManaged = __fn_Live_ShowGuideUI;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_CreateInfoCast;
    public unsafe virtual void Live_CreateInfoCast()
    {
        if (__fn_Live_CreateInfoCast?.IsValid != true) __fn_Live_CreateInfoCast = this.FindFunction("Live_CreateInfoCast", true);
        var funcManaged = __fn_Live_CreateInfoCast;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyNewInfocast;
    public unsafe virtual void NotifyNewInfocast(BmSDK.FString infocastmessage)
    {
        if (__fn_NotifyNewInfocast?.IsValid != true) __fn_NotifyNewInfocast = this.FindFunction("NotifyNewInfocast", true);
        var funcManaged = __fn_NotifyNewInfocast;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(infocastmessage, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetInfocastMsg;
    public unsafe virtual BmSDK.FString GetInfocastMsg()
    {
        if (__fn_GetInfocastMsg?.IsValid != true) __fn_GetInfocastMsg = this.FindFunction("GetInfocastMsg", true);
        var funcManaged = __fn_GetInfocastMsg;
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

    private static BmSDK.Function __fn_SetInfocastMsg;
    public unsafe virtual void SetInfocastMsg(BmSDK.FString msg)
    {
        if (__fn_SetInfocastMsg?.IsValid != true) __fn_SetInfocastMsg = this.FindFunction("SetInfocastMsg", true);
        var funcManaged = __fn_SetInfocastMsg;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(msg, paramsPtr + 0);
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

    private static BmSDK.FName __name_ClearOnlineDelegates;
    public unsafe override void ClearOnlineDelegates()
    {
        if (__name_ClearOnlineDelegates.Index == 0) __name_ClearOnlineDelegates = new("ClearOnlineDelegates");
        var funcManaged = this.FindFunction(__name_ClearOnlineDelegates, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RegisterOnlineDelegates;
    public unsafe override void RegisterOnlineDelegates()
    {
        if (__name_RegisterOnlineDelegates.Index == 0) __name_RegisterOnlineDelegates = new("RegisterOnlineDelegates");
        var funcManaged = this.FindFunction(__name_RegisterOnlineDelegates, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetDownloadedContentCounts;
    public unsafe virtual bool GetDownloadedContentCounts(out int NumNewDownloads, out int NumGotDownloads, out int NumTotalDownloads)
    {
        if (__fn_GetDownloadedContentCounts?.IsValid != true) __fn_GetDownloadedContentCounts = this.FindFunction("GetDownloadedContentCounts", true);
        var funcManaged = __fn_GetDownloadedContentCounts;
        byte* paramsPtr = stackalloc byte[44];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out NumNewDownloads);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumNewDownloads, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out NumGotDownloads);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumGotDownloads, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out NumTotalDownloads);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumTotalDownloads, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        NumNewDownloads = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        NumGotDownloads = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
        NumTotalDownloads = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_OpenMarketplaceUI;
    public unsafe virtual void OpenMarketplaceUI()
    {
        if (__fn_OpenMarketplaceUI?.IsValid != true) __fn_OpenMarketplaceUI = this.FindFunction("OpenMarketplaceUI", true);
        var funcManaged = __fn_OpenMarketplaceUI;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OpenMarketplaceUISteam;
    public unsafe virtual int OpenMarketplaceUISteam()
    {
        if (__name_OpenMarketplaceUISteam.Index == 0) __name_OpenMarketplaceUISteam = new("OpenMarketplaceUISteam");
        var funcManaged = this.FindFunction(__name_OpenMarketplaceUISteam, false);
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsSteamPresent;
    public unsafe virtual bool IsSteamPresent()
    {
        if (__name_IsSteamPresent.Index == 0) __name_IsSteamPresent = new("IsSteamPresent");
        var funcManaged = this.FindFunction(__name_IsSteamPresent, false);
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

    private static BmSDK.Function __fn_OnDLCContentReady;
    public unsafe virtual void OnDLCContentReady(bool bWasSuccessful)
    {
        if (__fn_OnDLCContentReady?.IsValid != true) __fn_OnDLCContentReady = this.FindFunction("OnDLCContentReady", true);
        var funcManaged = __fn_OnDLCContentReady;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_StopMonitorDLCDownloads;
    public unsafe virtual void Live_StopMonitorDLCDownloads()
    {
        if (__fn_Live_StopMonitorDLCDownloads?.IsValid != true) __fn_Live_StopMonitorDLCDownloads = this.FindFunction("Live_StopMonitorDLCDownloads", true);
        var funcManaged = __fn_Live_StopMonitorDLCDownloads;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_StartMonitorDLCDownloads;
    public unsafe virtual void Live_StartMonitorDLCDownloads()
    {
        if (__fn_Live_StartMonitorDLCDownloads?.IsValid != true) __fn_Live_StartMonitorDLCDownloads = this.FindFunction("Live_StartMonitorDLCDownloads", true);
        var funcManaged = __fn_Live_StartMonitorDLCDownloads;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_ShowTokenRedemptionUI;
    public unsafe virtual bool Live_ShowTokenRedemptionUI()
    {
        if (__fn_Live_ShowTokenRedemptionUI?.IsValid != true) __fn_Live_ShowTokenRedemptionUI = this.FindFunction("Live_ShowTokenRedemptionUI", true);
        var funcManaged = __fn_Live_ShowTokenRedemptionUI;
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

    private static BmSDK.Function __fn_Live_ShowGamerCard;
    public unsafe virtual void Live_ShowGamerCard(int FriendIndex)
    {
        if (__fn_Live_ShowGamerCard?.IsValid != true) __fn_Live_ShowGamerCard = this.FindFunction("Live_ShowGamerCard", true);
        var funcManaged = __fn_Live_ShowGamerCard;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FriendIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_CanShowGamerCard;
    public unsafe virtual bool Live_CanShowGamerCard(int FriendIndex)
    {
        if (__fn_Live_CanShowGamerCard?.IsValid != true) __fn_Live_CanShowGamerCard = this.FindFunction("Live_CanShowGamerCard", true);
        var funcManaged = __fn_Live_CanShowGamerCard;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FriendIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Live_IsFriend;
    public unsafe virtual bool Live_IsFriend(int FriendIndex)
    {
        if (__fn_Live_IsFriend?.IsValid != true) __fn_Live_IsFriend = this.FindFunction("Live_IsFriend", true);
        var funcManaged = __fn_Live_IsFriend;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FriendIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Live_FetchMyRank;
    public unsafe virtual void Live_FetchMyRank()
    {
        if (__fn_Live_FetchMyRank?.IsValid != true) __fn_Live_FetchMyRank = this.FindFunction("Live_FetchMyRank", true);
        var funcManaged = __fn_Live_FetchMyRank;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnStatsReadComplete;
    public unsafe virtual void OnStatsReadComplete(bool bWasSuccessful)
    {
        if (__fn_OnStatsReadComplete?.IsValid != true) __fn_OnStatsReadComplete = this.FindFunction("OnStatsReadComplete", true);
        var funcManaged = __fn_OnStatsReadComplete;
        byte* paramsPtr = stackalloc byte[104];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_FetchStats;
    public unsafe virtual int Live_FetchStats(int LeaderboardId, BmSDK.Engine.UIDataStore_OnlineStats.EStatsFetchType StatsFetchType)
    {
        if (__fn_Live_FetchStats?.IsValid != true) __fn_Live_FetchStats = this.FindFunction("Live_FetchStats", true);
        var funcManaged = __fn_Live_FetchStats;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LeaderboardId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StatsFetchType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_OnDestroyOnlineGameComplete;
    public unsafe virtual void OnDestroyOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__fn_OnDestroyOnlineGameComplete?.IsValid != true) __fn_OnDestroyOnlineGameComplete = this.FindFunction("OnDestroyOnlineGameComplete", true);
        var funcManaged = __fn_OnDestroyOnlineGameComplete;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_DeleteSession;
    public unsafe virtual bool Live_DeleteSession()
    {
        if (__fn_Live_DeleteSession?.IsValid != true) __fn_Live_DeleteSession = this.FindFunction("Live_DeleteSession", true);
        var funcManaged = __fn_Live_DeleteSession;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OnGameCreated;
    public unsafe virtual void OnGameCreated(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__fn_OnGameCreated?.IsValid != true) __fn_OnGameCreated = this.FindFunction("OnGameCreated", true);
        var funcManaged = __fn_OnGameCreated;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_CreateSession;
    public unsafe virtual bool Live_CreateSession(bool bTwoPlayer, bool bPrivate, bool bLan)
    {
        if (__fn_Live_CreateSession?.IsValid != true) __fn_Live_CreateSession = this.FindFunction("Live_CreateSession", true);
        var funcManaged = __fn_Live_CreateSession;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTwoPlayer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPrivate, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLan, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_TestQueryAll;
    public unsafe virtual void TestQueryAll()
    {
        if (__fn_TestQueryAll?.IsValid != true) __fn_TestQueryAll = this.FindFunction("TestQueryAll", true);
        var funcManaged = __fn_TestQueryAll;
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

    private static BmSDK.Function __fn_TestQuery;
    public unsafe virtual void TestQuery(BmSDK.FString Filename)
    {
        if (__fn_TestQuery?.IsValid != true) __fn_TestQuery = this.FindFunction("TestQuery", true);
        var funcManaged = __fn_TestQuery;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Filename, paramsPtr + 0);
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

    private static BmSDK.Function __fn_TestLoad;
    public unsafe virtual void TestLoad(BmSDK.FString Filename)
    {
        if (__fn_TestLoad?.IsValid != true) __fn_TestLoad = this.FindFunction("TestLoad", true);
        var funcManaged = __fn_TestLoad;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Filename, paramsPtr + 0);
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

    private static BmSDK.Function __fn_TestSave;
    public unsafe virtual void TestSave(BmSDK.FString Filename)
    {
        if (__fn_TestSave?.IsValid != true) __fn_TestSave = this.FindFunction("TestSave", true);
        var funcManaged = __fn_TestSave;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Filename, paramsPtr + 0);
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

    private static BmSDK.Function __fn_Live_RequestSaveInfo;
    public unsafe virtual bool Live_RequestSaveInfo()
    {
        if (__fn_Live_RequestSaveInfo?.IsValid != true) __fn_Live_RequestSaveInfo = this.FindFunction("Live_RequestSaveInfo", true);
        var funcManaged = __fn_Live_RequestSaveInfo;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_SetInitialAchievementsDisabled;
    public unsafe virtual void Live_SetInitialAchievementsDisabled()
    {
        if (__fn_Live_SetInitialAchievementsDisabled?.IsValid != true) __fn_Live_SetInitialAchievementsDisabled = this.FindFunction("Live_SetInitialAchievementsDisabled", true);
        var funcManaged = __fn_Live_SetInitialAchievementsDisabled;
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

    private static BmSDK.Function __fn_Live_GetLocationName;
    public unsafe virtual BmSDK.FString Live_GetLocationName(int Id)
    {
        if (__fn_Live_GetLocationName?.IsValid != true) __fn_Live_GetLocationName = this.FindFunction("Live_GetLocationName", true);
        var funcManaged = __fn_Live_GetLocationName;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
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

    private static BmSDK.Function __fn_Live_GetSaveSlotDate;
    public unsafe virtual BmSDK.FString Live_GetSaveSlotDate(int Id)
    {
        if (__fn_Live_GetSaveSlotDate?.IsValid != true) __fn_Live_GetSaveSlotDate = this.FindFunction("Live_GetSaveSlotDate", true);
        var funcManaged = __fn_Live_GetSaveSlotDate;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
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

    private static BmSDK.Function __fn_Live_IsPS3AndUsingFastLoad;
    public unsafe virtual bool Live_IsPS3AndUsingFastLoad()
    {
        if (__fn_Live_IsPS3AndUsingFastLoad?.IsValid != true) __fn_Live_IsPS3AndUsingFastLoad = this.FindFunction("Live_IsPS3AndUsingFastLoad", true);
        var funcManaged = __fn_Live_IsPS3AndUsingFastLoad;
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

    private static BmSDK.Function __fn_Live_DoesSaveExist;
    public unsafe virtual bool Live_DoesSaveExist(int Id)
    {
        if (__fn_Live_DoesSaveExist?.IsValid != true) __fn_Live_DoesSaveExist = this.FindFunction("Live_DoesSaveExist", true);
        var funcManaged = __fn_Live_DoesSaveExist;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Live_StoreSaveInfo;
    public unsafe virtual void Live_StoreSaveInfo(int Id, BmSDK.FString Difficulty, BmSDK.FString Percentage, BmSDK.FString TimePlayed, BmSDK.FString roomName, BmSDK.FString ChallengeStr, BmSDK.FString RiddlerStr, BmSDK.FString UpgradesStr, BmSDK.FString BioStr)
    {
        if (__fn_Live_StoreSaveInfo?.IsValid != true) __fn_Live_StoreSaveInfo = this.FindFunction("Live_StoreSaveInfo", true);
        var funcManaged = __fn_Live_StoreSaveInfo;
        byte* paramsPtr = stackalloc byte[100];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Difficulty, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Percentage, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TimePlayed, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(roomName, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChallengeStr, paramsPtr + 52);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RiddlerStr, paramsPtr + 64);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpgradesStr, paramsPtr + 76);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BioStr, paramsPtr + 88);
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

    private static BmSDK.Function __fn_Live_DecompressToPersistentData;
    public unsafe virtual void Live_DecompressToPersistentData()
    {
        if (__fn_Live_DecompressToPersistentData?.IsValid != true) __fn_Live_DecompressToPersistentData = this.FindFunction("Live_DecompressToPersistentData", true);
        var funcManaged = __fn_Live_DecompressToPersistentData;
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

    private static BmSDK.Function __fn_Live_DeleteSavedGame;
    public unsafe virtual bool Live_DeleteSavedGame(int Id)
    {
        if (__fn_Live_DeleteSavedGame?.IsValid != true) __fn_Live_DeleteSavedGame = this.FindFunction("Live_DeleteSavedGame", true);
        var funcManaged = __fn_Live_DeleteSavedGame;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Live_LoadSavedGameFast;
    public unsafe virtual int Live_LoadSavedGameFast(int Id)
    {
        if (__fn_Live_LoadSavedGameFast?.IsValid != true) __fn_Live_LoadSavedGameFast = this.FindFunction("Live_LoadSavedGameFast", true);
        var funcManaged = __fn_Live_LoadSavedGameFast;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Live_LoadSavedGame;
    public unsafe virtual int Live_LoadSavedGame(int Id)
    {
        if (__fn_Live_LoadSavedGame?.IsValid != true) __fn_Live_LoadSavedGame = this.FindFunction("Live_LoadSavedGame", true);
        var funcManaged = __fn_Live_LoadSavedGame;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Live_HaveValidSavedStoryData;
    public unsafe virtual bool Live_HaveValidSavedStoryData()
    {
        if (__fn_Live_HaveValidSavedStoryData?.IsValid != true) __fn_Live_HaveValidSavedStoryData = this.FindFunction("Live_HaveValidSavedStoryData", true);
        var funcManaged = __fn_Live_HaveValidSavedStoryData;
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

    private static BmSDK.Function __fn_Live_GetActiveSaveID;
    public unsafe virtual int Live_GetActiveSaveID()
    {
        if (__fn_Live_GetActiveSaveID?.IsValid != true) __fn_Live_GetActiveSaveID = this.FindFunction("Live_GetActiveSaveID", true);
        var funcManaged = __fn_Live_GetActiveSaveID;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_SetActiveSave;
    public unsafe virtual void Live_SetActiveSave(int Id)
    {
        if (__fn_Live_SetActiveSave?.IsValid != true) __fn_Live_SetActiveSave = this.FindFunction("Live_SetActiveSave", true);
        var funcManaged = __fn_Live_SetActiveSave;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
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

    private static BmSDK.Function __fn_CheckActiveSaveDeviceFreeSpace;
    public unsafe virtual bool CheckActiveSaveDeviceFreeSpace(int SizeNeeded)
    {
        if (__fn_CheckActiveSaveDeviceFreeSpace?.IsValid != true) __fn_CheckActiveSaveDeviceFreeSpace = this.FindFunction("CheckActiveSaveDeviceFreeSpace", true);
        var funcManaged = __fn_CheckActiveSaveDeviceFreeSpace;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SizeNeeded, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetActiveSaveDeviceName;
    public unsafe virtual BmSDK.FString GetActiveSaveDeviceName()
    {
        if (__fn_GetActiveSaveDeviceName?.IsValid != true) __fn_GetActiveSaveDeviceName = this.FindFunction("GetActiveSaveDeviceName", true);
        var funcManaged = __fn_GetActiveSaveDeviceName;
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

    private static BmSDK.Function __fn_GetActiveSaveDevice;
    public unsafe virtual int GetActiveSaveDevice()
    {
        if (__fn_GetActiveSaveDevice?.IsValid != true) __fn_GetActiveSaveDevice = this.FindFunction("GetActiveSaveDevice", true);
        var funcManaged = __fn_GetActiveSaveDevice;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetActiveSaveDevice;
    public unsafe virtual void SetActiveSaveDevice(int InDeviceID, BmSDK.FString InDeviceName)
    {
        if (__fn_SetActiveSaveDevice?.IsValid != true) __fn_SetActiveSaveDevice = this.FindFunction("SetActiveSaveDevice", true);
        var funcManaged = __fn_SetActiveSaveDevice;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InDeviceID, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InDeviceName, paramsPtr + 4);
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

    private static BmSDK.Function __fn_Live_InvalidateStoryData;
    public unsafe virtual void Live_InvalidateStoryData()
    {
        if (__fn_Live_InvalidateStoryData?.IsValid != true) __fn_Live_InvalidateStoryData = this.FindFunction("Live_InvalidateStoryData", true);
        var funcManaged = __fn_Live_InvalidateStoryData;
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

    private static BmSDK.Function __fn_Live_InvalidateMemorySave;
    public unsafe virtual void Live_InvalidateMemorySave()
    {
        if (__fn_Live_InvalidateMemorySave?.IsValid != true) __fn_Live_InvalidateMemorySave = this.FindFunction("Live_InvalidateMemorySave", true);
        var funcManaged = __fn_Live_InvalidateMemorySave;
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

    private static BmSDK.Function __fn_Live_InvalidateMemorySaveAndStorageDevice;
    public unsafe virtual void Live_InvalidateMemorySaveAndStorageDevice()
    {
        if (__fn_Live_InvalidateMemorySaveAndStorageDevice?.IsValid != true) __fn_Live_InvalidateMemorySaveAndStorageDevice = this.FindFunction("Live_InvalidateMemorySaveAndStorageDevice", true);
        var funcManaged = __fn_Live_InvalidateMemorySaveAndStorageDevice;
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

    private static BmSDK.Function __fn_Live_IsSavingEnabled;
    public unsafe virtual bool Live_IsSavingEnabled()
    {
        if (__fn_Live_IsSavingEnabled?.IsValid != true) __fn_Live_IsSavingEnabled = this.FindFunction("Live_IsSavingEnabled", true);
        var funcManaged = __fn_Live_IsSavingEnabled;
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

    private static BmSDK.Function __fn_Live_SlotWasSelected;
    public unsafe virtual bool Live_SlotWasSelected()
    {
        if (__fn_Live_SlotWasSelected?.IsValid != true) __fn_Live_SlotWasSelected = this.FindFunction("Live_SlotWasSelected", true);
        var funcManaged = __fn_Live_SlotWasSelected;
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

    private static BmSDK.Function __fn_Live_SetSavingEnabledState;
    public unsafe virtual void Live_SetSavingEnabledState(bool bState)
    {
        if (__fn_Live_SetSavingEnabledState?.IsValid != true) __fn_Live_SetSavingEnabledState = this.FindFunction("Live_SetSavingEnabledState", true);
        var funcManaged = __fn_Live_SetSavingEnabledState;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bState, paramsPtr + 0);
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

    private static BmSDK.Function __fn_Live_EnableSaving;
    public unsafe virtual void Live_EnableSaving()
    {
        if (__fn_Live_EnableSaving?.IsValid != true) __fn_Live_EnableSaving = this.FindFunction("Live_EnableSaving", true);
        var funcManaged = __fn_Live_EnableSaving;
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

    private static BmSDK.Function __fn_Live_DisableSaving;
    public unsafe virtual void Live_DisableSaving()
    {
        if (__fn_Live_DisableSaving?.IsValid != true) __fn_Live_DisableSaving = this.FindFunction("Live_DisableSaving", true);
        var funcManaged = __fn_Live_DisableSaving;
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

    private static BmSDK.Function __fn_GetActiveSaveDeviceNameTrunc;
    public unsafe virtual BmSDK.FString GetActiveSaveDeviceNameTrunc()
    {
        if (__fn_GetActiveSaveDeviceNameTrunc?.IsValid != true) __fn_GetActiveSaveDeviceNameTrunc = this.FindFunction("GetActiveSaveDeviceNameTrunc", true);
        var funcManaged = __fn_GetActiveSaveDeviceNameTrunc;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_CheckActiveSaveDeviceFreeSpace;
    public unsafe virtual bool Live_CheckActiveSaveDeviceFreeSpace()
    {
        if (__fn_Live_CheckActiveSaveDeviceFreeSpace?.IsValid != true) __fn_Live_CheckActiveSaveDeviceFreeSpace = this.FindFunction("Live_CheckActiveSaveDeviceFreeSpace", true);
        var funcManaged = __fn_Live_CheckActiveSaveDeviceFreeSpace;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_IsSpecifiedDeviceValid;
    public unsafe virtual bool Live_IsSpecifiedDeviceValid(int DeviceID)
    {
        if (__fn_Live_IsSpecifiedDeviceValid?.IsValid != true) __fn_Live_IsSpecifiedDeviceValid = this.FindFunction("Live_IsSpecifiedDeviceValid", true);
        var funcManaged = __fn_Live_IsSpecifiedDeviceValid;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeviceID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Live_IsDeviceValid;
    public unsafe virtual bool Live_IsDeviceValid()
    {
        if (__fn_Live_IsDeviceValid?.IsValid != true) __fn_Live_IsDeviceValid = this.FindFunction("Live_IsDeviceValid", true);
        var funcManaged = __fn_Live_IsDeviceValid;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_GetStorageSelected;
    public unsafe virtual int Live_GetStorageSelected()
    {
        if (__fn_Live_GetStorageSelected?.IsValid != true) __fn_Live_GetStorageSelected = this.FindFunction("Live_GetStorageSelected", true);
        var funcManaged = __fn_Live_GetStorageSelected;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_IsStorageSelect;
    public unsafe virtual bool Live_IsStorageSelect()
    {
        if (__fn_Live_IsStorageSelect?.IsValid != true) __fn_Live_IsStorageSelect = this.FindFunction("Live_IsStorageSelect", true);
        var funcManaged = __fn_Live_IsStorageSelect;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ReOpenStorageSelectPrompt;
    public unsafe virtual void ReOpenStorageSelectPrompt()
    {
        if (__fn_ReOpenStorageSelectPrompt?.IsValid != true) __fn_ReOpenStorageSelectPrompt = this.FindFunction("ReOpenStorageSelectPrompt", true);
        var funcManaged = __fn_ReOpenStorageSelectPrompt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnDeviceSelectionComplete;
    public unsafe virtual void OnDeviceSelectionComplete(bool bWasSuccessful)
    {
        if (__fn_OnDeviceSelectionComplete?.IsValid != true) __fn_OnDeviceSelectionComplete = this.FindFunction("OnDeviceSelectionComplete", true);
        var funcManaged = __fn_OnDeviceSelectionComplete;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_BeginStorageSelect;
    public unsafe virtual bool Live_BeginStorageSelect(bool bForceShow = default, bool bRetryUI = default, bool bCheckExists = default)
    {
        if (__fn_Live_BeginStorageSelect?.IsValid != true) __fn_Live_BeginStorageSelect = this.FindFunction("Live_BeginStorageSelect", true);
        var funcManaged = __fn_Live_BeginStorageSelect;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceShow, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRetryUI, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckExists, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_Live_IsStorageSelectPending;
    public unsafe virtual bool Live_IsStorageSelectPending()
    {
        if (__fn_Live_IsStorageSelectPending?.IsValid != true) __fn_Live_IsStorageSelectPending = this.FindFunction("Live_IsStorageSelectPending", true);
        var funcManaged = __fn_Live_IsStorageSelectPending;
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

    private static BmSDK.Function __fn_Live_SetStorageSelectPending;
    public unsafe virtual void Live_SetStorageSelectPending(bool bState)
    {
        if (__fn_Live_SetStorageSelectPending?.IsValid != true) __fn_Live_SetStorageSelectPending = this.FindFunction("Live_SetStorageSelectPending", true);
        var funcManaged = __fn_Live_SetStorageSelectPending;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bState, paramsPtr + 0);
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

    private static BmSDK.Function __fn_Live_OpenStorageSelection;
    public unsafe virtual void Live_OpenStorageSelection()
    {
        if (__fn_Live_OpenStorageSelection?.IsValid != true) __fn_Live_OpenStorageSelection = this.FindFunction("Live_OpenStorageSelection", true);
        var funcManaged = __fn_Live_OpenStorageSelection;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyStorageDeviceChanged;
    public unsafe virtual void NotifyStorageDeviceChanged()
    {
        if (__fn_NotifyStorageDeviceChanged?.IsValid != true) __fn_NotifyStorageDeviceChanged = this.FindFunction("NotifyStorageDeviceChanged", true);
        var funcManaged = __fn_NotifyStorageDeviceChanged;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckIfDLCDeviceMountStillValid;
    public unsafe virtual bool CheckIfDLCDeviceMountStillValid()
    {
        if (__fn_CheckIfDLCDeviceMountStillValid?.IsValid != true) __fn_CheckIfDLCDeviceMountStillValid = this.FindFunction("CheckIfDLCDeviceMountStillValid", true);
        var funcManaged = __fn_CheckIfDLCDeviceMountStillValid;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FlushDLCAndReload;
    public unsafe virtual void FlushDLCAndReload()
    {
        if (__fn_FlushDLCAndReload?.IsValid != true) __fn_FlushDLCAndReload = this.FindFunction("FlushDLCAndReload", true);
        var funcManaged = __fn_FlushDLCAndReload;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FlushDLC;
    public unsafe virtual void FlushDLC()
    {
        if (__fn_FlushDLC?.IsValid != true) __fn_FlushDLC = this.FindFunction("FlushDLC", true);
        var funcManaged = __fn_FlushDLC;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckIfDLCNeedsRemoval;
    public unsafe virtual void CheckIfDLCNeedsRemoval()
    {
        if (__fn_CheckIfDLCNeedsRemoval?.IsValid != true) __fn_CheckIfDLCNeedsRemoval = this.FindFunction("CheckIfDLCNeedsRemoval", true);
        var funcManaged = __fn_CheckIfDLCNeedsRemoval;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnContentChange;
    public unsafe virtual void OnContentChange()
    {
        if (__fn_OnContentChange?.IsValid != true) __fn_OnContentChange = this.FindFunction("OnContentChange", true);
        var funcManaged = __fn_OnContentChange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveStorageDelegates;
    public unsafe virtual void RemoveStorageDelegates()
    {
        if (__fn_RemoveStorageDelegates?.IsValid != true) __fn_RemoveStorageDelegates = this.FindFunction("RemoveStorageDelegates", true);
        var funcManaged = __fn_RemoveStorageDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddStorageDelegates;
    public unsafe virtual void AddStorageDelegates()
    {
        if (__fn_AddStorageDelegates?.IsValid != true) __fn_AddStorageDelegates = this.FindFunction("AddStorageDelegates", true);
        var funcManaged = __fn_AddStorageDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnFriendsChange;
    public unsafe virtual void OnFriendsChange()
    {
        if (__fn_OnFriendsChange?.IsValid != true) __fn_OnFriendsChange = this.FindFunction("OnFriendsChange", true);
        var funcManaged = __fn_OnFriendsChange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnFriendsReadComplete;
    public unsafe virtual void OnFriendsReadComplete(bool bWasSuccessful)
    {
        if (__fn_OnFriendsReadComplete?.IsValid != true) __fn_OnFriendsReadComplete = this.FindFunction("OnFriendsReadComplete", true);
        var funcManaged = __fn_OnFriendsReadComplete;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_EndGetFriends;
    public unsafe virtual void Live_EndGetFriends()
    {
        if (__fn_Live_EndGetFriends?.IsValid != true) __fn_Live_EndGetFriends = this.FindFunction("Live_EndGetFriends", true);
        var funcManaged = __fn_Live_EndGetFriends;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_BeginGetFriends;
    public unsafe virtual void Live_BeginGetFriends()
    {
        if (__fn_Live_BeginGetFriends?.IsValid != true) __fn_Live_BeginGetFriends = this.FindFunction("Live_BeginGetFriends", true);
        var funcManaged = __fn_Live_BeginGetFriends;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientSetOnlineStatus;
    public unsafe override void ClientSetOnlineStatus()
    {
        if (__name_ClientSetOnlineStatus.Index == 0) __name_ClientSetOnlineStatus = new("ClientSetOnlineStatus");
        var funcManaged = this.FindFunction(__name_ClientSetOnlineStatus, false);
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetCachedPlayerProfile;
    public unsafe virtual BmSDK.Engine.OnlineProfileSettings GetCachedPlayerProfile()
    {
        if (__fn_GetCachedPlayerProfile?.IsValid != true) __fn_GetCachedPlayerProfile = this.FindFunction("GetCachedPlayerProfile", true);
        var funcManaged = __fn_GetCachedPlayerProfile;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineProfileSettings>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetOnlineSetting;
    public unsafe virtual BmSDK.FName GetOnlineSetting(BmSDK.Engine.OnlineProfileSettings.EProfileSettingID Id)
    {
        if (__fn_GetOnlineSetting?.IsValid != true) __fn_GetOnlineSetting = this.FindFunction("GetOnlineSetting", true);
        var funcManaged = __fn_GetOnlineSetting;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Live_GetNickName;
    public unsafe virtual BmSDK.FString Live_GetNickName()
    {
        if (__fn_Live_GetNickName?.IsValid != true) __fn_Live_GetNickName = this.FindFunction("Live_GetNickName", true);
        var funcManaged = __fn_Live_GetNickName;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OnLoginExternalUIChanged;
    public unsafe virtual void OnLoginExternalUIChanged(bool bIsOpening)
    {
        if (__fn_OnLoginExternalUIChanged?.IsValid != true) __fn_OnLoginExternalUIChanged = this.FindFunction("OnLoginExternalUIChanged", true);
        var funcManaged = __fn_OnLoginExternalUIChanged;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsOpening, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoginCancelled;
    public unsafe virtual void OnLoginCancelled()
    {
        if (__fn_OnLoginCancelled?.IsValid != true) __fn_OnLoginCancelled = this.FindFunction("OnLoginCancelled", true);
        var funcManaged = __fn_OnLoginCancelled;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoginChanged;
    public unsafe virtual void OnLoginChanged(byte LocalUserNum)
    {
        if (__fn_OnLoginChanged?.IsValid != true) __fn_OnLoginChanged = this.FindFunction("OnLoginChanged", true);
        var funcManaged = __fn_OnLoginChanged;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_BeginSignIn;
    public unsafe virtual bool Live_BeginSignIn()
    {
        if (__fn_Live_BeginSignIn?.IsValid != true) __fn_Live_BeginSignIn = this.FindFunction("Live_BeginSignIn", true);
        var funcManaged = __fn_Live_BeginSignIn;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClearLoginDelegates;
    public unsafe virtual void ClearLoginDelegates()
    {
        if (__fn_ClearLoginDelegates?.IsValid != true) __fn_ClearLoginDelegates = this.FindFunction("ClearLoginDelegates", true);
        var funcManaged = __fn_ClearLoginDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestLoginStatus;
    public unsafe virtual void TestLoginStatus()
    {
        if (__fn_TestLoginStatus?.IsValid != true) __fn_TestLoginStatus = this.FindFunction("TestLoginStatus", true);
        var funcManaged = __fn_TestLoginStatus;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_IsSignedInOnline;
    public unsafe virtual bool Live_IsSignedInOnline()
    {
        if (__fn_Live_IsSignedInOnline?.IsValid != true) __fn_Live_IsSignedInOnline = this.FindFunction("Live_IsSignedInOnline", true);
        var funcManaged = __fn_Live_IsSignedInOnline;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_IsSignedIn;
    public unsafe virtual bool Live_IsSignedIn()
    {
        if (__fn_Live_IsSignedIn?.IsValid != true) __fn_Live_IsSignedIn = this.FindFunction("Live_IsSignedIn", true);
        var funcManaged = __fn_Live_IsSignedIn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_IsSigningIn;
    public unsafe virtual bool Live_IsSigningIn()
    {
        if (__fn_Live_IsSigningIn?.IsValid != true) __fn_Live_IsSigningIn = this.FindFunction("Live_IsSigningIn", true);
        var funcManaged = __fn_Live_IsSigningIn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TestPrivs;
    public unsafe virtual void TestPrivs()
    {
        if (__fn_TestPrivs?.IsValid != true) __fn_TestPrivs = this.FindFunction("TestPrivs", true);
        var funcManaged = __fn_TestPrivs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_CanShowPresenceInformation;
    public unsafe virtual bool Live_CanShowPresenceInformation()
    {
        if (__fn_Live_CanShowPresenceInformation?.IsValid != true) __fn_Live_CanShowPresenceInformation = this.FindFunction("Live_CanShowPresenceInformation", true);
        var funcManaged = __fn_Live_CanShowPresenceInformation;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_CanPlayOnline;
    public unsafe virtual bool Live_CanPlayOnline()
    {
        if (__fn_Live_CanPlayOnline?.IsValid != true) __fn_Live_CanPlayOnline = this.FindFunction("Live_CanPlayOnline", true);
        var funcManaged = __fn_Live_CanPlayOnline;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_SetRequestOnline;
    public unsafe virtual void Live_SetRequestOnline(bool State)
    {
        if (__fn_Live_SetRequestOnline?.IsValid != true) __fn_Live_SetRequestOnline = this.FindFunction("Live_SetRequestOnline", true);
        var funcManaged = __fn_Live_SetRequestOnline;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(State, paramsPtr + 0);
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

    private static BmSDK.Function __fn_Live_IsRequestOnline;
    public unsafe virtual bool Live_IsRequestOnline()
    {
        if (__fn_Live_IsRequestOnline?.IsValid != true) __fn_Live_IsRequestOnline = this.FindFunction("Live_IsRequestOnline", true);
        var funcManaged = __fn_Live_IsRequestOnline;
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

    private static BmSDK.Function __fn_Live_CanViewProfiles;
    public unsafe virtual int Live_CanViewProfiles()
    {
        if (__fn_Live_CanViewProfiles?.IsValid != true) __fn_Live_CanViewProfiles = this.FindFunction("Live_CanViewProfiles", true);
        var funcManaged = __fn_Live_CanViewProfiles;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_HandleLoginStatusError;
    public unsafe virtual void Live_HandleLoginStatusError()
    {
        if (__fn_Live_HandleLoginStatusError?.IsValid != true) __fn_Live_HandleLoginStatusError = this.FindFunction("Live_HandleLoginStatusError", true);
        var funcManaged = __fn_Live_HandleLoginStatusError;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Live_IsLoginStatusError;
    public unsafe virtual BmSDK.BmGame.RGameInfo.ELive_LiveError Live_IsLoginStatusError()
    {
        if (__fn_Live_IsLoginStatusError?.IsValid != true) __fn_Live_IsLoginStatusError = this.FindFunction("Live_IsLoginStatusError", true);
        var funcManaged = __fn_Live_IsLoginStatusError;
        byte* paramsPtr = stackalloc byte[1];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameInfo.ELive_LiveError>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_Live_SetLoginStatusError;
    public unsafe virtual void Live_SetLoginStatusError(BmSDK.BmGame.RGameInfo.ELive_LiveError State)
    {
        if (__fn_Live_SetLoginStatusError?.IsValid != true) __fn_Live_SetLoginStatusError = this.FindFunction("Live_SetLoginStatusError", true);
        var funcManaged = __fn_Live_SetLoginStatusError;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(State, paramsPtr + 0);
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

    private static BmSDK.Function __fn_OnReadStorageComplete;
    public unsafe virtual void OnReadStorageComplete(byte LocalUserNum, bool bWasSuccessful)
    {
        if (__fn_OnReadStorageComplete?.IsValid != true) __fn_OnReadStorageComplete = this.FindFunction("OnReadStorageComplete", true);
        var funcManaged = __fn_OnReadStorageComplete;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyLoginStatusChanged;
    public unsafe virtual void NotifyLoginStatusChanged(byte LocalUserNum)
    {
        if (__fn_NotifyLoginStatusChanged?.IsValid != true) __fn_NotifyLoginStatusChanged = this.FindFunction("NotifyLoginStatusChanged", true);
        var funcManaged = __fn_NotifyLoginStatusChanged;
        byte* paramsPtr = stackalloc byte[84];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyOnlineServiceStatusChanged;
    public unsafe virtual void NotifyOnlineServiceStatusChanged(BmSDK.Engine.OnlineSubsystem.EOnlineServerConnectionStatus NewConnectionStatus)
    {
        if (__fn_NotifyOnlineServiceStatusChanged?.IsValid != true) __fn_NotifyOnlineServiceStatusChanged = this.FindFunction("NotifyOnlineServiceStatusChanged", true);
        var funcManaged = __fn_NotifyOnlineServiceStatusChanged;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewConnectionStatus, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveLoginDelegates;
    public unsafe virtual void RemoveLoginDelegates()
    {
        if (__fn_RemoveLoginDelegates?.IsValid != true) __fn_RemoveLoginDelegates = this.FindFunction("RemoveLoginDelegates", true);
        var funcManaged = __fn_RemoveLoginDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddLoginDelegates;
    public unsafe virtual void AddLoginDelegates()
    {
        if (__fn_AddLoginDelegates?.IsValid != true) __fn_AddLoginDelegates = this.FindFunction("AddLoginDelegates", true);
        var funcManaged = __fn_AddLoginDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateWBIDLogin;
    public unsafe virtual void UpdateWBIDLogin()
    {
        if (__fn_UpdateWBIDLogin?.IsValid != true) __fn_UpdateWBIDLogin = this.FindFunction("UpdateWBIDLogin", true);
        var funcManaged = __fn_UpdateWBIDLogin;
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

    private static BmSDK.Function __fn_ClearWBIDLogin;
    public unsafe virtual void ClearWBIDLogin()
    {
        if (__fn_ClearWBIDLogin?.IsValid != true) __fn_ClearWBIDLogin = this.FindFunction("ClearWBIDLogin", true);
        var funcManaged = __fn_ClearWBIDLogin;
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

    private static BmSDK.Function __fn_StopAllTelephoneAndTapes;
    public unsafe virtual void StopAllTelephoneAndTapes()
    {
        if (__fn_StopAllTelephoneAndTapes?.IsValid != true) __fn_StopAllTelephoneAndTapes = this.FindFunction("StopAllTelephoneAndTapes", true);
        var funcManaged = __fn_StopAllTelephoneAndTapes;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AutoJezLogic;
    public unsafe virtual void AutoJezLogic()
    {
        if (__fn_AutoJezLogic?.IsValid != true) __fn_AutoJezLogic = this.FindFunction("AutoJezLogic", true);
        var funcManaged = __fn_AutoJezLogic;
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

    private static BmSDK.Function __fn_AutoJezBeginRoomLoad;
    public unsafe virtual void AutoJezBeginRoomLoad()
    {
        if (__fn_AutoJezBeginRoomLoad?.IsValid != true) __fn_AutoJezBeginRoomLoad = this.FindFunction("AutoJezBeginRoomLoad", true);
        var funcManaged = __fn_AutoJezBeginRoomLoad;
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

    private static BmSDK.Function __fn_AutoJezBuildRoomList;
    public unsafe virtual void AutoJezBuildRoomList()
    {
        if (__fn_AutoJezBuildRoomList?.IsValid != true) __fn_AutoJezBuildRoomList = this.FindFunction("AutoJezBuildRoomList", true);
        var funcManaged = __fn_AutoJezBuildRoomList;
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

    private static BmSDK.Function __fn_AutoJezStartupCheck;
    public unsafe virtual bool AutoJezStartupCheck()
    {
        if (__fn_AutoJezStartupCheck?.IsValid != true) __fn_AutoJezStartupCheck = this.FindFunction("AutoJezStartupCheck", true);
        var funcManaged = __fn_AutoJezStartupCheck;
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

    private static BmSDK.Function __fn_AutoJezNextRoom;
    public unsafe virtual void AutoJezNextRoom()
    {
        if (__fn_AutoJezNextRoom?.IsValid != true) __fn_AutoJezNextRoom = this.FindFunction("AutoJezNextRoom", true);
        var funcManaged = __fn_AutoJezNextRoom;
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

    private static BmSDK.Function __fn_AutoJezStop;
    public unsafe virtual void AutoJezStop()
    {
        if (__fn_AutoJezStop?.IsValid != true) __fn_AutoJezStop = this.FindFunction("AutoJezStop", true);
        var funcManaged = __fn_AutoJezStop;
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

    private static BmSDK.Function __fn_AutoJez;
    public unsafe virtual void AutoJez(BmSDK.FString PathName = default)
    {
        if (__fn_AutoJez?.IsValid != true) __fn_AutoJez = this.FindFunction("AutoJez", true);
        var funcManaged = __fn_AutoJez;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PathName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_StealthModeModifyPlayerMovement;
    public unsafe virtual float StealthModeModifyPlayerMovement(out System.Numerics.Vector3 MoveDirection, float DeltaTime)
    {
        if (__fn_StealthModeModifyPlayerMovement?.IsValid != true) __fn_StealthModeModifyPlayerMovement = this.FindFunction("StealthModeModifyPlayerMovement", true);
        var funcManaged = __fn_StealthModeModifyPlayerMovement;
        byte* paramsPtr = stackalloc byte[20];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MoveDirection);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDirection, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        MoveDirection = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_AmIInSoftCover;
    public unsafe virtual bool AmIInSoftCover(float DeltaTime)
    {
        if (__fn_AmIInSoftCover?.IsValid != true) __fn_AmIInSoftCover = this.FindFunction("AmIInSoftCover", true);
        var funcManaged = __fn_AmIInSoftCover;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_DoesntWantToCrouch;
    public unsafe virtual void DoesntWantToCrouch()
    {
        if (__name_DoesntWantToCrouch.Index == 0) __name_DoesntWantToCrouch = new("DoesntWantToCrouch");
        var funcManaged = this.FindFunction(__name_DoesntWantToCrouch, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndCrouchCape;
    public unsafe virtual void EndCrouchCape()
    {
        if (__fn_EndCrouchCape?.IsValid != true) __fn_EndCrouchCape = this.FindFunction("EndCrouchCape", true);
        var funcManaged = __fn_EndCrouchCape;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetCoverCornerType;
    public unsafe virtual BmSDK.BmGame.RInventoryGadget.CoverCornerType GetCoverCornerType()
    {
        if (__fn_GetCoverCornerType?.IsValid != true) __fn_GetCoverCornerType = this.FindFunction("GetCoverCornerType", true);
        var funcManaged = __fn_GetCoverCornerType;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RInventoryGadget.CoverCornerType>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckForGlideAttackTarget;
    public unsafe virtual void CheckForGlideAttackTarget(BmSDK.Engine.Actor MyTarget = default, BmSDK.BmGame.RPlayerController.EGlideAttackTargettingType TargettingType = default)
    {
        if (__fn_CheckForGlideAttackTarget?.IsValid != true) __fn_CheckForGlideAttackTarget = this.FindFunction("CheckForGlideAttackTarget", true);
        var funcManaged = __fn_CheckForGlideAttackTarget;
        byte* paramsPtr = stackalloc byte[5];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MyTarget, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargettingType, paramsPtr + 4);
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

    private static BmSDK.Function __fn_CheckSpaceToJump;
    public unsafe virtual BmSDK.BmGame.RPlayerController.JumpSpaceResult CheckSpaceToJump(System.Numerics.Vector3 StickDirection, out System.Numerics.Vector3 JumpDir)
    {
        if (__fn_CheckSpaceToJump?.IsValid != true) __fn_CheckSpaceToJump = this.FindFunction("CheckSpaceToJump", true);
        var funcManaged = __fn_CheckSpaceToJump;
        byte* paramsPtr = stackalloc byte[25];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StickDirection, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out JumpDir);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(JumpDir, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        JumpDir = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.JumpSpaceResult>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_IsInHangAttackPosition;
    public unsafe virtual bool IsInHangAttackPosition()
    {
        if (__fn_IsInHangAttackPosition?.IsValid != true) __fn_IsInHangAttackPosition = this.FindFunction("IsInHangAttackPosition", true);
        var funcManaged = __fn_IsInHangAttackPosition;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetVantagePointCamera;
    public unsafe virtual void SetVantagePointCamera()
    {
        if (__name_SetVantagePointCamera.Index == 0) __name_SetVantagePointCamera = new("SetVantagePointCamera");
        var funcManaged = this.FindFunction(__name_SetVantagePointCamera, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinaleCamera;
    public unsafe virtual void FinaleCamera()
    {
        if (__fn_FinaleCamera?.IsValid != true) __fn_FinaleCamera = this.FindFunction("FinaleCamera", true);
        var funcManaged = __fn_FinaleCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateCapeState;
    public unsafe virtual void UpdateCapeState()
    {
        if (__fn_UpdateCapeState?.IsValid != true) __fn_UpdateCapeState = this.FindFunction("UpdateCapeState", true);
        var funcManaged = __fn_UpdateCapeState;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PickRunCamera;
    public unsafe virtual BmSDK.FName PickRunCamera()
    {
        if (__fn_PickRunCamera?.IsValid != true) __fn_PickRunCamera = this.FindFunction("PickRunCamera", true);
        var funcManaged = __fn_PickRunCamera;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckToDropOffLedgeForLowFloor;
    public unsafe virtual bool CheckToDropOffLedgeForLowFloor()
    {
        if (__fn_CheckToDropOffLedgeForLowFloor?.IsValid != true) __fn_CheckToDropOffLedgeForLowFloor = this.FindFunction("CheckToDropOffLedgeForLowFloor", true);
        var funcManaged = __fn_CheckToDropOffLedgeForLowFloor;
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

    private static BmSDK.Function __fn_CheckForClimbingVolume;
    public unsafe virtual bool CheckForClimbingVolume(System.Numerics.Vector3 TestPosition)
    {
        if (__fn_CheckForClimbingVolume?.IsValid != true) __fn_CheckForClimbingVolume = this.FindFunction("CheckForClimbingVolume", true);
        var funcManaged = __fn_CheckForClimbingVolume;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPosition, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_HudPromptTimeout;
    public unsafe virtual void HudPromptTimeout()
    {
        if (__name_HudPromptTimeout.Index == 0) __name_HudPromptTimeout = new("HudPromptTimeout");
        var funcManaged = this.FindFunction(__name_HudPromptTimeout, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetLedgeClimbMove;
    public unsafe virtual BmSDK.BmGame.RSpecialMoveConfig GetLedgeClimbMove()
    {
        if (__name_GetLedgeClimbMove.Index == 0) __name_GetLedgeClimbMove = new("GetLedgeClimbMove");
        var funcManaged = this.FindFunction(__name_GetLedgeClimbMove, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveConfig>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ShouldAutoClimbAfterGrapple;
    public unsafe virtual bool ShouldAutoClimbAfterGrapple(System.Numerics.Vector3 ApproxClimbLoc)
    {
        if (__fn_ShouldAutoClimbAfterGrapple?.IsValid != true) __fn_ShouldAutoClimbAfterGrapple = this.FindFunction("ShouldAutoClimbAfterGrapple", true);
        var funcManaged = __fn_ShouldAutoClimbAfterGrapple;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ApproxClimbLoc, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_GrappleFromSmokeScreen;
    public unsafe virtual void GrappleFromSmokeScreen()
    {
        if (__name_GrappleFromSmokeScreen.Index == 0) __name_GrappleFromSmokeScreen = new("GrappleFromSmokeScreen");
        var funcManaged = this.FindFunction(__name_GrappleFromSmokeScreen, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckSpaceForGrappleLaunch;
    public unsafe virtual bool CheckSpaceForGrappleLaunch(out BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator Loc)
    {
        if (__fn_CheckSpaceForGrappleLaunch?.IsValid != true) __fn_CheckSpaceForGrappleLaunch = this.FindFunction("CheckSpaceForGrappleLaunch", true);
        var funcManaged = __fn_CheckSpaceForGrappleLaunch;
        byte* paramsPtr = stackalloc byte[116];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Loc);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 112);
    }

    private static BmSDK.Function __fn_NativeStartGrappleMovement;
    public unsafe virtual void NativeStartGrappleMovement()
    {
        if (__fn_NativeStartGrappleMovement?.IsValid != true) __fn_NativeStartGrappleMovement = this.FindFunction("NativeStartGrappleMovement", true);
        var funcManaged = __fn_NativeStartGrappleMovement;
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

    private static BmSDK.Function __fn_DoGrappleMovement;
    public unsafe virtual void DoGrappleMovement(float DeltaTime)
    {
        if (__fn_DoGrappleMovement?.IsValid != true) __fn_DoGrappleMovement = this.FindFunction("DoGrappleMovement", true);
        var funcManaged = __fn_DoGrappleMovement;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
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

    private static BmSDK.Function __fn_GrappleCollideWorldOn;
    public unsafe virtual void GrappleCollideWorldOn()
    {
        if (__fn_GrappleCollideWorldOn?.IsValid != true) __fn_GrappleCollideWorldOn = this.FindFunction("GrappleCollideWorldOn", true);
        var funcManaged = __fn_GrappleCollideWorldOn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GrappleStopCollidingWorld;
    public unsafe virtual void GrappleStopCollidingWorld()
    {
        if (__fn_GrappleStopCollidingWorld?.IsValid != true) __fn_GrappleStopCollidingWorld = this.FindFunction("GrappleStopCollidingWorld", true);
        var funcManaged = __fn_GrappleStopCollidingWorld;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ExitAgilityMode;
    public unsafe virtual void ExitAgilityMode()
    {
        if (__name_ExitAgilityMode.Index == 0) __name_ExitAgilityMode = new("ExitAgilityMode");
        var funcManaged = this.FindFunction(__name_ExitAgilityMode, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GrappleStopSound;
    public unsafe virtual void GrappleStopSound()
    {
        if (__fn_GrappleStopSound?.IsValid != true) __fn_GrappleStopSound = this.FindFunction("GrappleStopSound", true);
        var funcManaged = __fn_GrappleStopSound;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GrappleStartSoundLoop;
    public unsafe virtual void GrappleStartSoundLoop()
    {
        if (__fn_GrappleStartSoundLoop?.IsValid != true) __fn_GrappleStartSoundLoop = this.FindFunction("GrappleStartSoundLoop", true);
        var funcManaged = __fn_GrappleStartSoundLoop;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartCatwomanSwingPoses;
    public unsafe virtual bool StartCatwomanSwingPoses()
    {
        if (__fn_StartCatwomanSwingPoses?.IsValid != true) __fn_StartCatwomanSwingPoses = this.FindFunction("StartCatwomanSwingPoses", true);
        var funcManaged = __fn_StartCatwomanSwingPoses;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckToCapeGlideFromFall;
    public unsafe virtual bool CheckToCapeGlideFromFall(bool CanDoGlideKick = default)
    {
        if (__fn_CheckToCapeGlideFromFall?.IsValid != true) __fn_CheckToCapeGlideFromFall = this.FindFunction("CheckToCapeGlideFromFall", true);
        var funcManaged = __fn_CheckToCapeGlideFromFall;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CanDoGlideKick, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_UpdateFallAnim;
    public unsafe virtual void UpdateFallAnim(float DeltaTime, float FallScale = default)
    {
        if (__fn_UpdateFallAnim?.IsValid != true) __fn_UpdateFallAnim = this.FindFunction("UpdateFallAnim", true);
        var funcManaged = __fn_UpdateFallAnim;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FallScale, paramsPtr + 4);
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

    private static BmSDK.Function __fn_HaveRoomToCapeGlide;
    public unsafe virtual bool HaveRoomToCapeGlide(System.Numerics.Vector3 MoveDir = default)
    {
        if (__fn_HaveRoomToCapeGlide?.IsValid != true) __fn_HaveRoomToCapeGlide = this.FindFunction("HaveRoomToCapeGlide", true);
        var funcManaged = __fn_HaveRoomToCapeGlide;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDir, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GetFallingAttackTarget;
    public unsafe virtual BmSDK.BmGame.RPawnVillain GetFallingAttackTarget()
    {
        if (__fn_GetFallingAttackTarget?.IsValid != true) __fn_GetFallingAttackTarget = this.FindFunction("GetFallingAttackTarget", true);
        var funcManaged = __fn_GetFallingAttackTarget;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ResetFallingGravity;
    public unsafe virtual void ResetFallingGravity()
    {
        if (__fn_ResetFallingGravity?.IsValid != true) __fn_ResetFallingGravity = this.FindFunction("ResetFallingGravity", true);
        var funcManaged = __fn_ResetFallingGravity;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsCriticalFallingHeight;
    public unsafe virtual bool IsCriticalFallingHeight()
    {
        if (__fn_IsCriticalFallingHeight?.IsValid != true) __fn_IsCriticalFallingHeight = this.FindFunction("IsCriticalFallingHeight", true);
        var funcManaged = __fn_IsCriticalFallingHeight;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DebugCamera2PadActivate;
    public unsafe virtual void DebugCamera2PadActivate(bool bHighResMovieCapture)
    {
        if (__fn_DebugCamera2PadActivate?.IsValid != true) __fn_DebugCamera2PadActivate = this.FindFunction("DebugCamera2PadActivate", true);
        var funcManaged = __fn_DebugCamera2PadActivate;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bHighResMovieCapture, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SuppressVenomCamera;
    public unsafe virtual bool SuppressVenomCamera()
    {
        if (__name_SuppressVenomCamera.Index == 0) __name_SuppressVenomCamera = new("SuppressVenomCamera");
        var funcManaged = this.FindFunction(__name_SuppressVenomCamera, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SuppressCombatCamera;
    public unsafe virtual bool SuppressCombatCamera()
    {
        if (__name_SuppressCombatCamera.Index == 0) __name_SuppressCombatCamera = new("SuppressCombatCamera");
        var funcManaged = this.FindFunction(__name_SuppressCombatCamera, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsInCombat;
    public unsafe override bool IsInCombat(bool bForceCheck = default)
    {
        if (__name_IsInCombat.Index == 0) __name_IsInCombat = new("IsInCombat");
        var funcManaged = this.FindFunction(__name_IsInCombat, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceCheck, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_FindNextSuperGlideTarget;
    public unsafe virtual bool FindNextSuperGlideTarget()
    {
        if (__fn_FindNextSuperGlideTarget?.IsValid != true) __fn_FindNextSuperGlideTarget = this.FindFunction("FindNextSuperGlideTarget", true);
        var funcManaged = __fn_FindNextSuperGlideTarget;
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

    private static BmSDK.Function __fn_WillIHitCapeGlideTarget;
    public unsafe virtual bool WillIHitCapeGlideTarget()
    {
        if (__fn_WillIHitCapeGlideTarget?.IsValid != true) __fn_WillIHitCapeGlideTarget = this.FindFunction("WillIHitCapeGlideTarget", true);
        var funcManaged = __fn_WillIHitCapeGlideTarget;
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

    private static BmSDK.Function __fn_CapeGlideSlideOffWall;
    public unsafe virtual void CapeGlideSlideOffWall(System.Numerics.Vector3 HitNormal)
    {
        if (__fn_CapeGlideSlideOffWall?.IsValid != true) __fn_CapeGlideSlideOffWall = this.FindFunction("CapeGlideSlideOffWall", true);
        var funcManaged = __fn_CapeGlideSlideOffWall;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 0);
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

    private static BmSDK.Function __fn_ShouldIKickOffWall;
    public unsafe virtual bool ShouldIKickOffWall(BmSDK.Engine.Actor HitWall, System.Numerics.Vector3 HitNormal, BmSDK.Engine.PrimitiveComponent HitComponent, bool bHardLand = default)
    {
        if (__fn_ShouldIKickOffWall?.IsValid != true) __fn_ShouldIKickOffWall = this.FindFunction("ShouldIKickOffWall", true);
        var funcManaged = __fn_ShouldIKickOffWall;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitWall, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitComponent, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bHardLand, paramsPtr + 20);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_ShouldIReallyLand;
    public unsafe virtual bool ShouldIReallyLand(BmSDK.Engine.Actor HitFloor, out System.Numerics.Vector3 HitNormal)
    {
        if (__fn_ShouldIReallyLand?.IsValid != true) __fn_ShouldIReallyLand = this.FindFunction("ShouldIReallyLand", true);
        var funcManaged = __fn_ShouldIReallyLand;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitFloor, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitNormal);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 4);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_FindCapeKickCameraRotation;
    public unsafe virtual BmSDK.Rotator FindCapeKickCameraRotation()
    {
        if (__fn_FindCapeKickCameraRotation?.IsValid != true) __fn_FindCapeKickCameraRotation = this.FindFunction("FindCapeKickCameraRotation", true);
        var funcManaged = __fn_FindCapeKickCameraRotation;
        byte* paramsPtr = stackalloc byte[12];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetAerialKickTarget;
    public unsafe virtual BmSDK.Engine.Actor GetAerialKickTarget()
    {
        if (__fn_GetAerialKickTarget?.IsValid != true) __fn_GetAerialKickTarget = this.FindFunction("GetAerialKickTarget", true);
        var funcManaged = __fn_GetAerialKickTarget;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PullUpAssistOff;
    public unsafe virtual void PullUpAssistOff()
    {
        if (__fn_PullUpAssistOff?.IsValid != true) __fn_PullUpAssistOff = this.FindFunction("PullUpAssistOff", true);
        var funcManaged = __fn_PullUpAssistOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReBoostGlide;
    public unsafe virtual void ReBoostGlide()
    {
        if (__name_ReBoostGlide.Index == 0) __name_ReBoostGlide = new("ReBoostGlide");
        var funcManaged = this.FindFunction(__name_ReBoostGlide, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SteerUD;
    public unsafe virtual void SteerUD()
    {
        if (__fn_SteerUD?.IsValid != true) __fn_SteerUD = this.FindFunction("SteerUD", true);
        var funcManaged = __fn_SteerUD;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SteerLR;
    public unsafe virtual void SteerLR()
    {
        if (__fn_SteerLR?.IsValid != true) __fn_SteerLR = this.FindFunction("SteerLR", true);
        var funcManaged = __fn_SteerLR;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanTriggerGlideDirectorCamera;
    public unsafe virtual void CanTriggerGlideDirectorCamera()
    {
        if (__name_CanTriggerGlideDirectorCamera.Index == 0) __name_CanTriggerGlideDirectorCamera = new("CanTriggerGlideDirectorCamera");
        var funcManaged = this.FindFunction(__name_CanTriggerGlideDirectorCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerBeginCapeGlide;
    public unsafe virtual void ServerBeginCapeGlide()
    {
        if (__fn_ServerBeginCapeGlide?.IsValid != true) __fn_ServerBeginCapeGlide = this.FindFunction("ServerBeginCapeGlide", true);
        var funcManaged = __fn_ServerBeginCapeGlide;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishCapeGlideCamera;
    public unsafe virtual void FinishCapeGlideCamera(bool IntoCombat = default)
    {
        if (__fn_FinishCapeGlideCamera?.IsValid != true) __fn_FinishCapeGlideCamera = this.FindFunction("FinishCapeGlideCamera", true);
        var funcManaged = __fn_FinishCapeGlideCamera;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IntoCombat, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SlowTimeCameraForCapeKick;
    public unsafe virtual void SlowTimeCameraForCapeKick()
    {
        if (__fn_SlowTimeCameraForCapeKick?.IsValid != true) __fn_SlowTimeCameraForCapeKick = this.FindFunction("SlowTimeCameraForCapeKick", true);
        var funcManaged = __fn_SlowTimeCameraForCapeKick;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopCapeTrails;
    public unsafe virtual void StopCapeTrails()
    {
        if (__fn_StopCapeTrails?.IsValid != true) __fn_StopCapeTrails = this.FindFunction("StopCapeTrails", true);
        var funcManaged = __fn_StopCapeTrails;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartCapeTrails;
    public unsafe virtual void StartCapeTrails()
    {
        if (__name_StartCapeTrails.Index == 0) __name_StartCapeTrails = new("StartCapeTrails");
        var funcManaged = this.FindFunction(__name_StartCapeTrails, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoCapeGlideLandAnimation;
    public unsafe virtual void DoCapeGlideLandAnimation()
    {
        if (__fn_DoCapeGlideLandAnimation?.IsValid != true) __fn_DoCapeGlideLandAnimation = this.FindFunction("DoCapeGlideLandAnimation", true);
        var funcManaged = __fn_DoCapeGlideLandAnimation;
        byte* paramsPtr = stackalloc byte[180];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetGlideKickPosition;
    public unsafe virtual System.Numerics.Vector3 GetGlideKickPosition(BmSDK.BmGame.RBMPawnAI DesiredKickTarget)
    {
        if (__fn_GetGlideKickPosition?.IsValid != true) __fn_GetGlideKickPosition = this.FindFunction("GetGlideKickPosition", true);
        var funcManaged = __fn_GetGlideKickPosition;
        byte* paramsPtr = stackalloc byte[128];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredKickTarget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_InKickRange;
    public unsafe virtual void InKickRange(BmSDK.Engine.Actor DesiredKickTarget, bool CanHitTarget)
    {
        if (__name_InKickRange.Index == 0) __name_InKickRange = new("InKickRange");
        var funcManaged = this.FindFunction(__name_InKickRange, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredKickTarget, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CanHitTarget, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndInitialBoostDive;
    public unsafe virtual void EndInitialBoostDive()
    {
        if (__fn_EndInitialBoostDive?.IsValid != true) __fn_EndInitialBoostDive = this.FindFunction("EndInitialBoostDive", true);
        var funcManaged = __fn_EndInitialBoostDive;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetCurrentGadget;
    public unsafe virtual BmSDK.BmGame.RInventoryGadget GetCurrentGadget()
    {
        if (__fn_GetCurrentGadget?.IsValid != true) __fn_GetCurrentGadget = this.FindFunction("GetCurrentGadget", true);
        var funcManaged = __fn_GetCurrentGadget;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RInventoryGadget>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetCurrentBatarang;
    public unsafe virtual BmSDK.BmGame.RBatarang GetCurrentBatarang()
    {
        if (__fn_GetCurrentBatarang?.IsValid != true) __fn_GetCurrentBatarang = this.FindFunction("GetCurrentBatarang", true);
        var funcManaged = __fn_GetCurrentBatarang;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBatarang>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PickWalkCamera;
    public unsafe virtual BmSDK.FName PickWalkCamera()
    {
        if (__fn_PickWalkCamera?.IsValid != true) __fn_PickWalkCamera = this.FindFunction("PickWalkCamera", true);
        var funcManaged = __fn_PickWalkCamera;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_WallEvadeCamTimer;
    public unsafe virtual void WallEvadeCamTimer()
    {
        if (__name_WallEvadeCamTimer.Index == 0) __name_WallEvadeCamTimer = new("WallEvadeCamTimer");
        var funcManaged = this.FindFunction(__name_WallEvadeCamTimer, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForAboveTakedownTarget;
    public unsafe virtual void CheckForAboveTakedownTarget(System.Numerics.Vector3 Direction)
    {
        if (__fn_CheckForAboveTakedownTarget?.IsValid != true) __fn_CheckForAboveTakedownTarget = this.FindFunction("CheckForAboveTakedownTarget", true);
        var funcManaged = __fn_CheckForAboveTakedownTarget;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Direction, paramsPtr + 0);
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

    private static BmSDK.Function __fn_TriggerWalkingSpecialMove;
    public unsafe virtual void TriggerWalkingSpecialMove(float DeltaTime, System.Numerics.Vector3 MoveDirection)
    {
        if (__fn_TriggerWalkingSpecialMove?.IsValid != true) __fn_TriggerWalkingSpecialMove = this.FindFunction("TriggerWalkingSpecialMove", true);
        var funcManaged = __fn_TriggerWalkingSpecialMove;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDirection, paramsPtr + 4);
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

    private static BmSDK.Function __fn_WalkingPlayerMovement;
    public unsafe virtual void WalkingPlayerMovement(float DeltaTime)
    {
        if (__fn_WalkingPlayerMovement?.IsValid != true) __fn_WalkingPlayerMovement = this.FindFunction("WalkingPlayerMovement", true);
        var funcManaged = __fn_WalkingPlayerMovement;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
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

    private static BmSDK.Function __fn_CheckForGlassAttackTarget;
    public unsafe virtual void CheckForGlassAttackTarget()
    {
        if (__fn_CheckForGlassAttackTarget?.IsValid != true) __fn_CheckForGlassAttackTarget = this.FindFunction("CheckForGlassAttackTarget", true);
        var funcManaged = __fn_CheckForGlassAttackTarget;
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

    private static BmSDK.Function __fn_AmIStandingNextToFeature;
    public unsafe virtual bool AmIStandingNextToFeature(BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveTypesContainer FeatureType, float Distance, out System.Numerics.Vector3 FeatureNormal)
    {
        if (__fn_AmIStandingNextToFeature?.IsValid != true) __fn_AmIStandingNextToFeature = this.FindFunction("AmIStandingNextToFeature", true);
        var funcManaged = __fn_AmIStandingNextToFeature;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FeatureType, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Distance, paramsPtr + 8);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out FeatureNormal);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FeatureNormal, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        FeatureNormal = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_PerchOnLedge;
    public unsafe virtual void PerchOnLedge()
    {
        if (__fn_PerchOnLedge?.IsValid != true) __fn_PerchOnLedge = this.FindFunction("PerchOnLedge", true);
        var funcManaged = __fn_PerchOnLedge;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HoppedOffRailing;
    public unsafe virtual void HoppedOffRailing()
    {
        if (__name_HoppedOffRailing.Index == 0) __name_HoppedOffRailing = new("HoppedOffRailing");
        var funcManaged = this.FindFunction(__name_HoppedOffRailing, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LandOnRailing;
    public unsafe virtual bool LandOnRailing(bool bActuallyLanding = default)
    {
        if (__fn_LandOnRailing?.IsValid != true) __fn_LandOnRailing = this.FindFunction("LandOnRailing", true);
        var funcManaged = __fn_LandOnRailing;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bActuallyLanding, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_UpdateGlideAttackTarget;
    public unsafe virtual void UpdateGlideAttackTarget()
    {
        if (__fn_UpdateGlideAttackTarget?.IsValid != true) __fn_UpdateGlideAttackTarget = this.FindFunction("UpdateGlideAttackTarget", true);
        var funcManaged = __fn_UpdateGlideAttackTarget;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanGlideAttack;
    public unsafe virtual bool CanGlideAttack()
    {
        if (__name_CanGlideAttack.Index == 0) __name_CanGlideAttack = new("CanGlideAttack");
        var funcManaged = this.FindFunction(__name_CanGlideAttack, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_WantsToBeMirrored;
    public unsafe virtual bool WantsToBeMirrored(BmSDK.BmGame.RAnimUtil.EMirrorChoice MirroredChoice = default)
    {
        if (__fn_WantsToBeMirrored?.IsValid != true) __fn_WantsToBeMirrored = this.FindFunction("WantsToBeMirrored", true);
        var funcManaged = __fn_WantsToBeMirrored;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MirroredChoice, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_WantsToBeInMovementStance;
    public unsafe virtual void WantsToBeInMovementStance(BmSDK.FName StanceName, BmSDK.BmGame.RAnimUtil.EMirrorChoice MirroredChoice = default)
    {
        if (__fn_WantsToBeInMovementStance?.IsValid != true) __fn_WantsToBeInMovementStance = this.FindFunction("WantsToBeInMovementStance", true);
        var funcManaged = __fn_WantsToBeInMovementStance;
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StanceName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MirroredChoice, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ModifyPlayerMovement;
    public unsafe virtual void ModifyPlayerMovement(out System.Numerics.Vector3 MoveDirection, float DeltaTime)
    {
        if (__name_ModifyPlayerMovement.Index == 0) __name_ModifyPlayerMovement = new("ModifyPlayerMovement");
        var funcManaged = this.FindFunction(__name_ModifyPlayerMovement, false);
        byte* paramsPtr = stackalloc byte[16];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MoveDirection);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDirection, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        MoveDirection = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return;
    }

    private static BmSDK.FName __name_IsLookInputIgnored;
    public unsafe override bool IsLookInputIgnored()
    {
        if (__name_IsLookInputIgnored.Index == 0) __name_IsLookInputIgnored = new("IsLookInputIgnored");
        var funcManaged = this.FindFunction(__name_IsLookInputIgnored, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsMoveInputIgnored;
    public unsafe override bool IsMoveInputIgnored()
    {
        if (__name_IsMoveInputIgnored.Index == 0) __name_IsMoveInputIgnored = new("IsMoveInputIgnored");
        var funcManaged = this.FindFunction(__name_IsMoveInputIgnored, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_HangAttackTimer;
    public unsafe virtual void HangAttackTimer()
    {
        if (__fn_HangAttackTimer?.IsValid != true) __fn_HangAttackTimer = this.FindFunction("HangAttackTimer", true);
        var funcManaged = __fn_HangAttackTimer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PerformedHangAttack;
    public unsafe virtual void PerformedHangAttack()
    {
        if (__fn_PerformedHangAttack?.IsValid != true) __fn_PerformedHangAttack = this.FindFunction("PerformedHangAttack", true);
        var funcManaged = __fn_PerformedHangAttack;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AllowKismetHelpText;
    public unsafe virtual bool AllowKismetHelpText(BmSDK.BmGame.RSeqAct_HelpText HelpAction)
    {
        if (__name_AllowKismetHelpText.Index == 0) __name_AllowKismetHelpText = new("AllowKismetHelpText");
        var funcManaged = this.FindFunction(__name_AllowKismetHelpText, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HelpAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CheckForAllGadgetsAchievement;
    public unsafe virtual void CheckForAllGadgetsAchievement()
    {
        if (__fn_CheckForAllGadgetsAchievement?.IsValid != true) __fn_CheckForAllGadgetsAchievement = this.FindFunction("CheckForAllGadgetsAchievement", true);
        var funcManaged = __fn_CheckForAllGadgetsAchievement;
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

    private static BmSDK.Function __fn_IncCheat;
    public unsafe virtual void IncCheat(byte CheatPress)
    {
        if (__fn_IncCheat?.IsValid != true) __fn_IncCheat = this.FindFunction("IncCheat", true);
        var funcManaged = __fn_IncCheat;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CheatPress, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheatDown;
    public unsafe override void CheatDown()
    {
        if (__name_CheatDown.Index == 0) __name_CheatDown = new("CheatDown");
        var funcManaged = this.FindFunction(__name_CheatDown, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheatUp;
    public unsafe override void CheatUp()
    {
        if (__name_CheatUp.Index == 0) __name_CheatUp = new("CheatUp");
        var funcManaged = this.FindFunction(__name_CheatUp, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheatRight;
    public unsafe override void CheatRight()
    {
        if (__name_CheatRight.Index == 0) __name_CheatRight = new("CheatRight");
        var funcManaged = this.FindFunction(__name_CheatRight, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheatLeft;
    public unsafe override void CheatLeft()
    {
        if (__name_CheatLeft.Index == 0) __name_CheatLeft = new("CheatLeft");
        var funcManaged = this.FindFunction(__name_CheatLeft, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CharacterSelectCheat;
    public unsafe virtual void CharacterSelectCheat()
    {
        if (__fn_CharacterSelectCheat?.IsValid != true) __fn_CharacterSelectCheat = this.FindFunction("CharacterSelectCheat", true);
        var funcManaged = __fn_CharacterSelectCheat;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BigHeadMode;
    public unsafe virtual void BigHeadMode()
    {
        if (__fn_BigHeadMode?.IsValid != true) __fn_BigHeadMode = this.FindFunction("BigHeadMode", true);
        var funcManaged = __fn_BigHeadMode;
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

    private static BmSDK.FName __name_CanShowFailedGadget;
    public unsafe virtual bool CanShowFailedGadget()
    {
        if (__name_CanShowFailedGadget.Index == 0) __name_CanShowFailedGadget = new("CanShowFailedGadget");
        var funcManaged = this.FindFunction(__name_CanShowFailedGadget, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PlayerSpotted;
    public unsafe virtual void PlayerSpotted(BmSDK.BmGame.RPawnVillain Spotee)
    {
        if (__fn_PlayerSpotted?.IsValid != true) __fn_PlayerSpotted = this.FindFunction("PlayerSpotted", true);
        var funcManaged = __fn_PlayerSpotted;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Spotee, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetActualStickDir2d;
    public unsafe virtual System.Numerics.Vector3 GetActualStickDir2d()
    {
        if (__fn_GetActualStickDir2d?.IsValid != true) __fn_GetActualStickDir2d = this.FindFunction("GetActualStickDir2d", true);
        var funcManaged = __fn_GetActualStickDir2d;
        byte* paramsPtr = stackalloc byte[12];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_KnockOutSmashPerformedTimeout;
    public unsafe virtual void KnockOutSmashPerformedTimeout()
    {
        if (__fn_KnockOutSmashPerformedTimeout?.IsValid != true) __fn_KnockOutSmashPerformedTimeout = this.FindFunction("KnockOutSmashPerformedTimeout", true);
        var funcManaged = __fn_KnockOutSmashPerformedTimeout;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KnockOutSmashPerformed;
    public unsafe virtual void KnockOutSmashPerformed()
    {
        if (__fn_KnockOutSmashPerformed?.IsValid != true) __fn_KnockOutSmashPerformed = this.FindFunction("KnockOutSmashPerformed", true);
        var funcManaged = __fn_KnockOutSmashPerformed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsOnCeiling;
    public unsafe virtual bool IsOnCeiling()
    {
        if (__name_IsOnCeiling.Index == 0) __name_IsOnCeiling = new("IsOnCeiling");
        var funcManaged = this.FindFunction(__name_IsOnCeiling, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsDangling;
    public unsafe virtual bool IsDangling()
    {
        if (__fn_IsDangling?.IsValid != true) __fn_IsDangling = this.FindFunction("IsDangling", true);
        var funcManaged = __fn_IsDangling;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsInAir;
    public unsafe virtual bool IsInAir()
    {
        if (__fn_IsInAir?.IsValid != true) __fn_IsInAir = this.FindFunction("IsInAir", true);
        var funcManaged = __fn_IsInAir;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_WillEndUpInState;
    public unsafe virtual bool WillEndUpInState(BmSDK.FName StateName)
    {
        if (__fn_WillEndUpInState?.IsValid != true) __fn_WillEndUpInState = this.FindFunction("WillEndUpInState", true);
        var funcManaged = __fn_WillEndUpInState;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StateName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_SpawnFinishedCombatMove;
    public unsafe virtual void SpawnFinishedCombatMove()
    {
        if (__name_SpawnFinishedCombatMove.Index == 0) __name_SpawnFinishedCombatMove = new("SpawnFinishedCombatMove");
        var funcManaged = this.FindFunction(__name_SpawnFinishedCombatMove, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckAndResetForCinematicCam;
    public unsafe virtual bool CheckAndResetForCinematicCam()
    {
        if (__fn_CheckAndResetForCinematicCam?.IsValid != true) __fn_CheckAndResetForCinematicCam = this.FindFunction("CheckAndResetForCinematicCam", true);
        var funcManaged = __fn_CheckAndResetForCinematicCam;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClearTriggerCinematicCam;
    public unsafe virtual void ClearTriggerCinematicCam()
    {
        if (__fn_ClearTriggerCinematicCam?.IsValid != true) __fn_ClearTriggerCinematicCam = this.FindFunction("ClearTriggerCinematicCam", true);
        var funcManaged = __fn_ClearTriggerCinematicCam;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpunController;
    public unsafe virtual void SpunController()
    {
        if (__name_SpunController.Index == 0) __name_SpunController = new("SpunController");
        var funcManaged = this.FindFunction(__name_SpunController, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNumOctTreePrimitives;
    public unsafe virtual int GetNumOctTreePrimitives()
    {
        if (__fn_GetNumOctTreePrimitives?.IsValid != true) __fn_GetNumOctTreePrimitives = this.FindFunction("GetNumOctTreePrimitives", true);
        var funcManaged = __fn_GetNumOctTreePrimitives;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_Bug;
    public unsafe virtual void Bug(BmSDK.FString BugText = default)
    {
        if (__name_Bug.Index == 0) __name_Bug = new("Bug");
        var funcManaged = this.FindFunction(__name_Bug, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BugText, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UsingPS3GadgetControls;
    public unsafe virtual bool UsingPS3GadgetControls()
    {
        if (__fn_UsingPS3GadgetControls?.IsValid != true) __fn_UsingPS3GadgetControls = this.FindFunction("UsingPS3GadgetControls", true);
        var funcManaged = __fn_UsingPS3GadgetControls;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsAtStreetLevel;
    public unsafe virtual bool IsAtStreetLevel()
    {
        if (__fn_IsAtStreetLevel?.IsValid != true) __fn_IsAtStreetLevel = this.FindFunction("IsAtStreetLevel", true);
        var funcManaged = __fn_IsAtStreetLevel;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsOnRooftops;
    public unsafe virtual bool IsOnRooftops()
    {
        if (__fn_IsOnRooftops?.IsValid != true) __fn_IsOnRooftops = this.FindFunction("IsOnRooftops", true);
        var funcManaged = __fn_IsOnRooftops;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OverrideGrappleFireMove;
    public unsafe virtual BmSDK.BmGame.RSpecialMoveConfig OverrideGrappleFireMove()
    {
        if (__name_OverrideGrappleFireMove.Index == 0) __name_OverrideGrappleFireMove = new("OverrideGrappleFireMove");
        var funcManaged = this.FindFunction(__name_OverrideGrappleFireMove, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveConfig>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_AllowOffScreenGrapplePoints;
    public unsafe virtual bool AllowOffScreenGrapplePoints()
    {
        if (__name_AllowOffScreenGrapplePoints.Index == 0) __name_AllowOffScreenGrapplePoints = new("AllowOffScreenGrapplePoints");
        var funcManaged = this.FindFunction(__name_AllowOffScreenGrapplePoints, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckSpaceOnEithSide;
    public unsafe virtual void CheckSpaceOnEithSide(out int LeftClear, out int RightClear)
    {
        if (__fn_CheckSpaceOnEithSide?.IsValid != true) __fn_CheckSpaceOnEithSide = this.FindFunction("CheckSpaceOnEithSide", true);
        var funcManaged = __fn_CheckSpaceOnEithSide;
        byte* paramsPtr = stackalloc byte[8];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out LeftClear);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LeftClear, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out RightClear);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RightClear, paramsPtr + 4);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        LeftClear = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        RightClear = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_CheckForSwingWallLand;
    public unsafe virtual void CheckForSwingWallLand(float DeltaTime)
    {
        if (__fn_CheckForSwingWallLand?.IsValid != true) __fn_CheckForSwingWallLand = this.FindFunction("CheckForSwingWallLand", true);
        var funcManaged = __fn_CheckForSwingWallLand;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryWallLand;
    public unsafe virtual void TryWallLand(System.Numerics.Vector3 HitNormal, BmSDK.Engine.Actor Wall, BmSDK.Engine.PrimitiveComponent HitComponent)
    {
        if (__fn_TryWallLand?.IsValid != true) __fn_TryWallLand = this.FindFunction("TryWallLand", true);
        var funcManaged = __fn_TryWallLand;
        byte* paramsPtr = stackalloc byte[204];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Wall, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitComponent, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HasUpgrade;
    public unsafe virtual bool HasUpgrade(BmSDK.FString UpgradeFlag)
    {
        if (__fn_HasUpgrade?.IsValid != true) __fn_HasUpgrade = this.FindFunction("HasUpgrade", true);
        var funcManaged = __fn_HasUpgrade;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpgradeFlag, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_CapeGlideTargetOutOfGlideKickAngle;
    public unsafe virtual bool CapeGlideTargetOutOfGlideKickAngle()
    {
        if (__fn_CapeGlideTargetOutOfGlideKickAngle?.IsValid != true) __fn_CapeGlideTargetOutOfGlideKickAngle = this.FindFunction("CapeGlideTargetOutOfGlideKickAngle", true);
        var funcManaged = __fn_CapeGlideTargetOutOfGlideKickAngle;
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

    private static BmSDK.FName __name_QuickGadgetTimer;
    public unsafe virtual void QuickGadgetTimer()
    {
        if (__name_QuickGadgetTimer.Index == 0) __name_QuickGadgetTimer = new("QuickGadgetTimer");
        var funcManaged = this.FindFunction(__name_QuickGadgetTimer, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_QuickGadgetYTimeout;
    public unsafe virtual void QuickGadgetYTimeout()
    {
        if (__name_QuickGadgetYTimeout.Index == 0) __name_QuickGadgetYTimeout = new("QuickGadgetYTimeout");
        var funcManaged = this.FindFunction(__name_QuickGadgetYTimeout, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_QuickGadgetXTimeout;
    public unsafe virtual void QuickGadgetXTimeout()
    {
        if (__name_QuickGadgetXTimeout.Index == 0) __name_QuickGadgetXTimeout = new("QuickGadgetXTimeout");
        var funcManaged = this.FindFunction(__name_QuickGadgetXTimeout, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_QuickGadgetBTimeout;
    public unsafe virtual void QuickGadgetBTimeout()
    {
        if (__name_QuickGadgetBTimeout.Index == 0) __name_QuickGadgetBTimeout = new("QuickGadgetBTimeout");
        var funcManaged = this.FindFunction(__name_QuickGadgetBTimeout, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_QuickGadgetATimeout;
    public unsafe virtual void QuickGadgetATimeout()
    {
        if (__name_QuickGadgetATimeout.Index == 0) __name_QuickGadgetATimeout = new("QuickGadgetATimeout");
        var funcManaged = this.FindFunction(__name_QuickGadgetATimeout, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FireQuickGadget;
    public unsafe virtual void FireQuickGadget(BmSDK.BmGame.RInventoryGadget QuickGadget, bool OverrideCombatMove = default)
    {
        if (__fn_FireQuickGadget?.IsValid != true) __fn_FireQuickGadget = this.FindFunction("FireQuickGadget", true);
        var funcManaged = __fn_FireQuickGadget;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(QuickGadget, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OverrideCombatMove, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FireQuickGadgetType;
    public unsafe virtual void FireQuickGadgetType(BmSDK.BmGame.RPawnPlayer.EQuickGadgetType GadgetType, bool OverrideCombatMove = default)
    {
        if (__fn_FireQuickGadgetType?.IsValid != true) __fn_FireQuickGadgetType = this.FindFunction("FireQuickGadgetType", true);
        var funcManaged = __fn_FireQuickGadgetType;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetType, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OverrideCombatMove, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanFireQuickGadgetType;
    public unsafe virtual bool CanFireQuickGadgetType(BmSDK.BmGame.RPawnPlayer.EQuickGadgetType GadgetType)
    {
        if (__fn_CanFireQuickGadgetType?.IsValid != true) __fn_CanFireQuickGadgetType = this.FindFunction("CanFireQuickGadgetType", true);
        var funcManaged = __fn_CanFireQuickGadgetType;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PrepareForPlayerSwitch;
    public unsafe virtual void PrepareForPlayerSwitch()
    {
        if (__fn_PrepareForPlayerSwitch?.IsValid != true) __fn_PrepareForPlayerSwitch = this.FindFunction("PrepareForPlayerSwitch", true);
        var funcManaged = __fn_PrepareForPlayerSwitch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceCombatCamera;
    public unsafe virtual void ForceCombatCamera()
    {
        if (__fn_ForceCombatCamera?.IsValid != true) __fn_ForceCombatCamera = this.FindFunction("ForceCombatCamera", true);
        var funcManaged = __fn_ForceCombatCamera;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCurrentHidePoint;
    public unsafe virtual void SetCurrentHidePoint(BmSDK.BmGame.RHidePoint NewHidePoint)
    {
        if (__fn_SetCurrentHidePoint?.IsValid != true) __fn_SetCurrentHidePoint = this.FindFunction("SetCurrentHidePoint", true);
        var funcManaged = __fn_SetCurrentHidePoint;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewHidePoint, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerSetCurrentHidePoint;
    public unsafe virtual void ServerSetCurrentHidePoint(BmSDK.BmGame.RHidePoint NewHidePoint)
    {
        if (__fn_ServerSetCurrentHidePoint?.IsValid != true) __fn_ServerSetCurrentHidePoint = this.FindFunction("ServerSetCurrentHidePoint", true);
        var funcManaged = __fn_ServerSetCurrentHidePoint;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewHidePoint, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InformVillainsOfCeilingMoveEnd;
    public unsafe virtual void InformVillainsOfCeilingMoveEnd()
    {
        if (__fn_InformVillainsOfCeilingMoveEnd?.IsValid != true) __fn_InformVillainsOfCeilingMoveEnd = this.FindFunction("InformVillainsOfCeilingMoveEnd", true);
        var funcManaged = __fn_InformVillainsOfCeilingMoveEnd;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InformVillainsOfCeilingMoveStart;
    public unsafe virtual void InformVillainsOfCeilingMoveStart(System.Numerics.Vector3 CeilingLandLocation, bool bForcingBatmanHidden = default)
    {
        if (__fn_InformVillainsOfCeilingMoveStart?.IsValid != true) __fn_InformVillainsOfCeilingMoveStart = this.FindFunction("InformVillainsOfCeilingMoveStart", true);
        var funcManaged = __fn_InformVillainsOfCeilingMoveStart;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CeilingLandLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForcingBatmanHidden, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InformVillainsOfGrapple;
    public unsafe virtual void InformVillainsOfGrapple(BmSDK.BmGame.RHidePoint TargetHidePoint, bool bSwitchHidePointConcealment = default, bool bForcingBatmanHidden = default)
    {
        if (__fn_InformVillainsOfGrapple?.IsValid != true) __fn_InformVillainsOfGrapple = this.FindFunction("InformVillainsOfGrapple", true);
        var funcManaged = __fn_InformVillainsOfGrapple;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetHidePoint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSwitchHidePointConcealment, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForcingBatmanHidden, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TraceKillVolume;
    public unsafe virtual bool TraceKillVolume(out System.Numerics.Vector3 HitLocation, System.Numerics.Vector3 End, System.Numerics.Vector3 Start, BmSDK.Engine.Volume VolumeActor)
    {
        if (__fn_TraceKillVolume?.IsValid != true) __fn_TraceKillVolume = this.FindFunction("TraceKillVolume", true);
        var funcManaged = __fn_TraceKillVolume;
        byte* paramsPtr = stackalloc byte[44];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitLocation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(End, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Start, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(VolumeActor, paramsPtr + 36);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        HitLocation = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 40);
    }

    private static BmSDK.Function __fn_TraceWaterVolume;
    public unsafe virtual bool TraceWaterVolume(out System.Numerics.Vector3 HitLocation, System.Numerics.Vector3 End, System.Numerics.Vector3 Start)
    {
        if (__fn_TraceWaterVolume?.IsValid != true) __fn_TraceWaterVolume = this.FindFunction("TraceWaterVolume", true);
        var funcManaged = __fn_TraceWaterVolume;
        byte* paramsPtr = stackalloc byte[40];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HitLocation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(End, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Start, paramsPtr + 24);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        HitLocation = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 36);
    }

    private static BmSDK.FName __name_GetStealthPose;
    public unsafe virtual BmSDK.FName GetStealthPose()
    {
        if (__name_GetStealthPose.Index == 0) __name_GetStealthPose = new("GetStealthPose");
        var funcManaged = this.FindFunction(__name_GetStealthPose, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetRailingLeftTurnAnim;
    public unsafe virtual BmSDK.FName GetRailingLeftTurnAnim()
    {
        if (__name_GetRailingLeftTurnAnim.Index == 0) __name_GetRailingLeftTurnAnim = new("GetRailingLeftTurnAnim");
        var funcManaged = this.FindFunction(__name_GetRailingLeftTurnAnim, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetRailingRightTurnAnim;
    public unsafe virtual BmSDK.FName GetRailingRightTurnAnim()
    {
        if (__name_GetRailingRightTurnAnim.Index == 0) __name_GetRailingRightTurnAnim = new("GetRailingRightTurnAnim");
        var funcManaged = this.FindFunction(__name_GetRailingRightTurnAnim, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsRailingOrWire;
    public unsafe virtual bool IsRailingOrWire()
    {
        if (__fn_IsRailingOrWire?.IsValid != true) __fn_IsRailingOrWire = this.FindFunction("IsRailingOrWire", true);
        var funcManaged = __fn_IsRailingOrWire;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsRadioBAPlaying;
    public unsafe virtual bool IsRadioBAPlaying()
    {
        if (__fn_IsRadioBAPlaying?.IsValid != true) __fn_IsRadioBAPlaying = this.FindFunction("IsRadioBAPlaying", true);
        var funcManaged = __fn_IsRadioBAPlaying;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AkRadioBAOnVocalFinishedTimer;
    public unsafe virtual void AkRadioBAOnVocalFinishedTimer()
    {
        if (__fn_AkRadioBAOnVocalFinishedTimer?.IsValid != true) __fn_AkRadioBAOnVocalFinishedTimer = this.FindFunction("AkRadioBAOnVocalFinishedTimer", true);
        var funcManaged = __fn_AkRadioBAOnVocalFinishedTimer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AkRadioBAOnVocalFinished;
    public unsafe virtual void AkRadioBAOnVocalFinished(int CallbackFlags, BmSDK.Engine.AkWwise.FAkSoundHandle SoundHandle, int MarkerID)
    {
        if (__fn_AkRadioBAOnVocalFinished?.IsValid != true) __fn_AkRadioBAOnVocalFinished = this.FindFunction("AkRadioBAOnVocalFinished", true);
        var funcManaged = __fn_AkRadioBAOnVocalFinished;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CallbackFlags, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SoundHandle, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerID, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RadioBAStart;
    public unsafe virtual void RadioBAStart(BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_RadioBAStart?.IsValid != true) __fn_RadioBAStart = this.FindFunction("RadioBAStart", true);
        var funcManaged = __fn_RadioBAStart;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RadioBAStop;
    public unsafe virtual void RadioBAStop()
    {
        if (__fn_RadioBAStop?.IsValid != true) __fn_RadioBAStop = this.FindFunction("RadioBAStop", true);
        var funcManaged = __fn_RadioBAStop;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ForcedStopAllSpeakingCalled;
    public unsafe virtual void ForcedStopAllSpeakingCalled()
    {
        if (__name_ForcedStopAllSpeakingCalled.Index == 0) __name_ForcedStopAllSpeakingCalled = new("ForcedStopAllSpeakingCalled");
        var funcManaged = this.FindFunction(__name_ForcedStopAllSpeakingCalled, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsRadioPlaying;
    public unsafe virtual bool IsRadioPlaying()
    {
        if (__fn_IsRadioPlaying?.IsValid != true) __fn_IsRadioPlaying = this.FindFunction("IsRadioPlaying", true);
        var funcManaged = __fn_IsRadioPlaying;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AkRadioOnVocalFinishedTimer;
    public unsafe virtual void AkRadioOnVocalFinishedTimer()
    {
        if (__fn_AkRadioOnVocalFinishedTimer?.IsValid != true) __fn_AkRadioOnVocalFinishedTimer = this.FindFunction("AkRadioOnVocalFinishedTimer", true);
        var funcManaged = __fn_AkRadioOnVocalFinishedTimer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AkRadioOnVocalFinished;
    public unsafe virtual void AkRadioOnVocalFinished(int CallbackFlags, BmSDK.Engine.AkWwise.FAkSoundHandle SoundHandle, int MarkerID)
    {
        if (__fn_AkRadioOnVocalFinished?.IsValid != true) __fn_AkRadioOnVocalFinished = this.FindFunction("AkRadioOnVocalFinished", true);
        var funcManaged = __fn_AkRadioOnVocalFinished;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CallbackFlags, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SoundHandle, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerID, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopSpeaking;
    public unsafe virtual void StopSpeaking()
    {
        if (__fn_StopSpeaking?.IsValid != true) __fn_StopSpeaking = this.FindFunction("StopSpeaking", true);
        var funcManaged = __fn_StopSpeaking;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActualRadioStart;
    public unsafe virtual void ActualRadioStart(BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_ActualRadioStart?.IsValid != true) __fn_ActualRadioStart = this.FindFunction("ActualRadioStart", true);
        var funcManaged = __fn_ActualRadioStart;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RadioStart;
    public unsafe virtual void RadioStart(BmSDK.Engine.RDialogueLine DialogueLine, bool LoadThisBank)
    {
        if (__fn_RadioStart?.IsValid != true) __fn_RadioStart = this.FindFunction("RadioStart", true);
        var funcManaged = __fn_RadioStart;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LoadThisBank, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RadioStop;
    public unsafe virtual void RadioStop()
    {
        if (__fn_RadioStop?.IsValid != true) __fn_RadioStop = this.FindFunction("RadioStop", true);
        var funcManaged = __fn_RadioStop;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetRailingPosition;
    public unsafe virtual System.Numerics.Vector3 GetRailingPosition(System.Numerics.Vector3 CheckPos)
    {
        if (__fn_GetRailingPosition?.IsValid != true) __fn_GetRailingPosition = this.FindFunction("GetRailingPosition", true);
        var funcManaged = __fn_GetRailingPosition;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CheckPos, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_GetPerchRotation;
    public unsafe virtual BmSDK.Rotator GetPerchRotation()
    {
        if (__name_GetPerchRotation.Index == 0) __name_GetPerchRotation = new("GetPerchRotation");
        var funcManaged = this.FindFunction(__name_GetPerchRotation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_NotifyEncroachedBy;
    public unsafe virtual void NotifyEncroachedBy(BmSDK.Engine.Actor Other)
    {
        if (__name_NotifyEncroachedBy.Index == 0) __name_NotifyEncroachedBy = new("NotifyEncroachedBy");
        var funcManaged = this.FindFunction(__name_NotifyEncroachedBy, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHealthMultiplayer;
    public unsafe virtual void UpdateHealthMultiplayer()
    {
        if (__fn_UpdateHealthMultiplayer?.IsValid != true) __fn_UpdateHealthMultiplayer = this.FindFunction("UpdateHealthMultiplayer", true);
        var funcManaged = __fn_UpdateHealthMultiplayer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetOtherPlayerHealth;
    public unsafe virtual void SetOtherPlayerHealth(int health_current, int health_max)
    {
        if (__fn_SetOtherPlayerHealth?.IsValid != true) __fn_SetOtherPlayerHealth = this.FindFunction("SetOtherPlayerHealth", true);
        var funcManaged = __fn_SetOtherPlayerHealth;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(health_current, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(health_max, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MarkChallengeResultsDismissed;
    public unsafe virtual void MarkChallengeResultsDismissed(bool dismissed)
    {
        if (__fn_MarkChallengeResultsDismissed?.IsValid != true) __fn_MarkChallengeResultsDismissed = this.FindFunction("MarkChallengeResultsDismissed", true);
        var funcManaged = __fn_MarkChallengeResultsDismissed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dismissed, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReplicatedEvent;
    public unsafe override void ReplicatedEvent(BmSDK.FName VarName)
    {
        if (__name_ReplicatedEvent.Index == 0) __name_ReplicatedEvent = new("ReplicatedEvent");
        var funcManaged = this.FindFunction(__name_ReplicatedEvent, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(VarName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetOtherPlayer;
    public unsafe virtual BmSDK.BmGame.RPlayerController GetOtherPlayer()
    {
        if (__fn_GetOtherPlayer?.IsValid != true) __fn_GetOtherPlayer = this.FindFunction("GetOtherPlayer", true);
        var funcManaged = __fn_GetOtherPlayer;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetMultiplayerIndex;
    public unsafe virtual int GetMultiplayerIndex()
    {
        if (__fn_GetMultiplayerIndex?.IsValid != true) __fn_GetMultiplayerIndex = this.FindFunction("GetMultiplayerIndex", true);
        var funcManaged = __fn_GetMultiplayerIndex;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetPlayerViewPoint;
    public unsafe override void GetPlayerViewPoint(out System.Numerics.Vector3 out_Location, out BmSDK.Rotator out_Rotation)
    {
        if (__name_GetPlayerViewPoint.Index == 0) __name_GetPlayerViewPoint = new("GetPlayerViewPoint");
        var funcManaged = this.FindFunction(__name_GetPlayerViewPoint, false);
        byte* paramsPtr = stackalloc byte[28];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_Location);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_Location, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_Rotation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_Rotation, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_Location = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        out_Rotation = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 12);
        return;
    }

    private static BmSDK.FName __name_ClientSetViewTarget;
    public unsafe override void ClientSetViewTarget(BmSDK.Engine.Actor A, BmSDK.Engine.Camera.FViewTargetTransitionParams TransitionParams = default)
    {
        if (__name_ClientSetViewTarget.Index == 0) __name_ClientSetViewTarget = new("ClientSetViewTarget");
        var funcManaged = this.FindFunction(__name_ClientSetViewTarget, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(A, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TransitionParams, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetJammedDetectiveModeGlitched;
    public unsafe virtual void SetJammedDetectiveModeGlitched(bool is_glitched)
    {
        if (__fn_SetJammedDetectiveModeGlitched?.IsValid != true) __fn_SetJammedDetectiveModeGlitched = this.FindFunction("SetJammedDetectiveModeGlitched", true);
        var funcManaged = __fn_SetJammedDetectiveModeGlitched;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_glitched, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetDetectiveModeJammed;
    public unsafe virtual void SetDetectiveModeJammed(bool is_jammed, bool update_hud_elements = default)
    {
        if (__fn_SetDetectiveModeJammed?.IsValid != true) __fn_SetDetectiveModeJammed = this.FindFunction("SetDetectiveModeJammed", true);
        var funcManaged = __fn_SetDetectiveModeJammed;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_jammed, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(update_hud_elements, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetDetectiveModeJammedHudElements;
    public unsafe virtual void SetDetectiveModeJammedHudElements(bool is_jammed)
    {
        if (__fn_SetDetectiveModeJammedHudElements?.IsValid != true) __fn_SetDetectiveModeJammedHudElements = this.FindFunction("SetDetectiveModeJammedHudElements", true);
        var funcManaged = __fn_SetDetectiveModeJammedHudElements;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_jammed, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsDetectiveModeJammed;
    public unsafe virtual bool IsDetectiveModeJammed()
    {
        if (__fn_IsDetectiveModeJammed?.IsValid != true) __fn_IsDetectiveModeJammed = this.FindFunction("IsDetectiveModeJammed", true);
        var funcManaged = __fn_IsDetectiveModeJammed;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetJammedDetectiveHud;
    public unsafe virtual BmSDK.GFxUI.SwfMovie GetJammedDetectiveHud()
    {
        if (__fn_GetJammedDetectiveHud?.IsValid != true) __fn_GetJammedDetectiveHud = this.FindFunction("GetJammedDetectiveHud", true);
        var funcManaged = __fn_GetJammedDetectiveHud;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FindDefaultJammedDetectiveHud;
    public unsafe virtual BmSDK.GFxUI.SwfMovie FindDefaultJammedDetectiveHud()
    {
        if (__fn_FindDefaultJammedDetectiveHud?.IsValid != true) __fn_FindDefaultJammedDetectiveHud = this.FindFunction("FindDefaultJammedDetectiveHud", true);
        var funcManaged = __fn_FindDefaultJammedDetectiveHud;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_WillBossAllowCamera;
    public unsafe virtual bool WillBossAllowCamera(BmSDK.BmGame.RSpecialMoveConfig SpecialMove)
    {
        if (__fn_WillBossAllowCamera?.IsValid != true) __fn_WillBossAllowCamera = this.FindFunction("WillBossAllowCamera", true);
        var funcManaged = __fn_WillBossAllowCamera;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpecialMove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetRailingAlignedAimDir;
    public unsafe virtual bool GetRailingAlignedAimDir(out System.Numerics.Vector3 AimDirection)
    {
        if (__fn_GetRailingAlignedAimDir?.IsValid != true) __fn_GetRailingAlignedAimDir = this.FindFunction("GetRailingAlignedAimDir", true);
        var funcManaged = __fn_GetRailingAlignedAimDir;
        byte* paramsPtr = stackalloc byte[16];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out AimDirection);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AimDirection, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        AimDirection = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_PreferSwingingTakedown;
    public unsafe virtual bool PreferSwingingTakedown()
    {
        if (__fn_PreferSwingingTakedown?.IsValid != true) __fn_PreferSwingingTakedown = this.FindFunction("PreferSwingingTakedown", true);
        var funcManaged = __fn_PreferSwingingTakedown;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PreferCapeGlide;
    public unsafe virtual bool PreferCapeGlide()
    {
        if (__fn_PreferCapeGlide?.IsValid != true) __fn_PreferCapeGlide = this.FindFunction("PreferCapeGlide", true);
        var funcManaged = __fn_PreferCapeGlide;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckForDiveOffEdge;
    public unsafe virtual bool CheckForDiveOffEdge(System.Numerics.Vector3 Direction)
    {
        if (__fn_CheckForDiveOffEdge?.IsValid != true) __fn_CheckForDiveOffEdge = this.FindFunction("CheckForDiveOffEdge", true);
        var funcManaged = __fn_CheckForDiveOffEdge;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Direction, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_OverrideEvadeMove;
    public unsafe virtual bool OverrideEvadeMove(System.Numerics.Vector3 Direction)
    {
        if (__fn_OverrideEvadeMove?.IsValid != true) __fn_OverrideEvadeMove = this.FindFunction("OverrideEvadeMove", true);
        var funcManaged = __fn_OverrideEvadeMove;
        byte* paramsPtr = stackalloc byte[157];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Direction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_UpdateAudioForSmokeScreens;
    public unsafe virtual void UpdateAudioForSmokeScreens()
    {
        if (__fn_UpdateAudioForSmokeScreens?.IsValid != true) __fn_UpdateAudioForSmokeScreens = this.FindFunction("UpdateAudioForSmokeScreens", true);
        var funcManaged = __fn_UpdateAudioForSmokeScreens;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetJammedDetectiveModeAudioLevel;
    public unsafe virtual void SetJammedDetectiveModeAudioLevel(float AudioLevel)
    {
        if (__fn_SetJammedDetectiveModeAudioLevel?.IsValid != true) __fn_SetJammedDetectiveModeAudioLevel = this.FindFunction("SetJammedDetectiveModeAudioLevel", true);
        var funcManaged = __fn_SetJammedDetectiveModeAudioLevel;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AudioLevel, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoTaunt;
    public unsafe virtual void DoTaunt()
    {
        if (__name_DoTaunt.Index == 0) __name_DoTaunt = new("DoTaunt");
        var funcManaged = this.FindFunction(__name_DoTaunt, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ProcessLoadingBankDialogue;
    public unsafe virtual void ProcessLoadingBankDialogue()
    {
        if (__fn_ProcessLoadingBankDialogue?.IsValid != true) __fn_ProcessLoadingBankDialogue = this.FindFunction("ProcessLoadingBankDialogue", true);
        var funcManaged = __fn_ProcessLoadingBankDialogue;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Tick;
    public unsafe override void Tick(float DeltaTime)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DeathEvent;
    public unsafe virtual void DeathEvent()
    {
        if (__fn_DeathEvent?.IsValid != true) __fn_DeathEvent = this.FindFunction("DeathEvent", true);
        var funcManaged = __fn_DeathEvent;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FireSequenceEventObject;
    public unsafe virtual void FireSequenceEventObject(BmSDK.Engine.SequenceEvent TheSeqEvent, int ActivateIndex)
    {
        if (__fn_FireSequenceEventObject?.IsValid != true) __fn_FireSequenceEventObject = this.FindFunction("FireSequenceEventObject", true);
        var funcManaged = __fn_FireSequenceEventObject;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheSeqEvent, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ActivateIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FireSequenceEvent;
    public unsafe virtual void FireSequenceEvent(BmSDK.Class InEventClass, int ActivateIndex = default)
    {
        if (__fn_FireSequenceEvent?.IsValid != true) __fn_FireSequenceEvent = this.FindFunction("FireSequenceEvent", true);
        var funcManaged = __fn_FireSequenceEvent;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InEventClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ActivateIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindRiddlerProgressEvent;
    public unsafe virtual bool FindRiddlerProgressEvent()
    {
        if (__fn_FindRiddlerProgressEvent?.IsValid != true) __fn_FindRiddlerProgressEvent = this.FindFunction("FindRiddlerProgressEvent", true);
        var funcManaged = __fn_FindRiddlerProgressEvent;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RiddlerProgressAdvanced;
    public unsafe virtual void RiddlerProgressAdvanced()
    {
        if (__fn_RiddlerProgressAdvanced?.IsValid != true) __fn_RiddlerProgressAdvanced = this.FindFunction("RiddlerProgressAdvanced", true);
        var funcManaged = __fn_RiddlerProgressAdvanced;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangedLevelTestForRiddlerComplete;
    public unsafe virtual void ChangedLevelTestForRiddlerComplete()
    {
        if (__fn_ChangedLevelTestForRiddlerComplete?.IsValid != true) __fn_ChangedLevelTestForRiddlerComplete = this.FindFunction("ChangedLevelTestForRiddlerComplete", true);
        var funcManaged = __fn_ChangedLevelTestForRiddlerComplete;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PossessedCharacterTestForRiddlerUnlocks;
    public unsafe virtual void PossessedCharacterTestForRiddlerUnlocks()
    {
        if (__fn_PossessedCharacterTestForRiddlerUnlocks?.IsValid != true) __fn_PossessedCharacterTestForRiddlerUnlocks = this.FindFunction("PossessedCharacterTestForRiddlerUnlocks", true);
        var funcManaged = __fn_PossessedCharacterTestForRiddlerUnlocks;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckRiddlerProgression;
    public unsafe virtual void CheckRiddlerProgression()
    {
        if (__fn_CheckRiddlerProgression?.IsValid != true) __fn_CheckRiddlerProgression = this.FindFunction("CheckRiddlerProgression", true);
        var funcManaged = __fn_CheckRiddlerProgression;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyCombatFinished;
    public unsafe virtual void NotifyCombatFinished(bool BatmanWasVictorious)
    {
        if (__fn_NotifyCombatFinished?.IsValid != true) __fn_NotifyCombatFinished = this.FindFunction("NotifyCombatFinished", true);
        var funcManaged = __fn_NotifyCombatFinished;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BatmanWasVictorious, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerSpecialMove;
    public unsafe virtual void TriggerSpecialMove(BmSDK.BmGame.RSpecialMoveConfig SpecMove, BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator Loc, bool ForceReplicateToClient = default)
    {
        if (__fn_TriggerSpecialMove?.IsValid != true) __fn_TriggerSpecialMove = this.FindFunction("TriggerSpecialMove", true);
        var funcManaged = __fn_TriggerSpecialMove;
        byte* paramsPtr = stackalloc byte[120];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpecMove, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceReplicateToClient, paramsPtr + 116);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PawnPoseChanged;
    public unsafe virtual void PawnPoseChanged(BmSDK.FName NewPose)
    {
        if (__fn_PawnPoseChanged?.IsValid != true) __fn_PawnPoseChanged = this.FindFunction("PawnPoseChanged", true);
        var funcManaged = __fn_PawnPoseChanged;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPose, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MoveAutonomous;
    public unsafe override void MoveAutonomous(float DeltaTime, byte CompressedFlags, System.Numerics.Vector3 newAccel, BmSDK.Rotator DeltaRot)
    {
        if (__name_MoveAutonomous.Index == 0) __name_MoveAutonomous = new("MoveAutonomous");
        var funcManaged = this.FindFunction(__name_MoveAutonomous, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CompressedFlags, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newAccel, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaRot, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReplicateLastMove;
    public unsafe virtual void ReplicateLastMove(float DeltaTime, out System.Numerics.Vector3 MoveVelocity)
    {
        if (__name_ReplicateLastMove.Index == 0) __name_ReplicateLastMove = new("ReplicateLastMove");
        var funcManaged = this.FindFunction(__name_ReplicateLastMove, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MoveVelocity);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveVelocity, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DisableCapeStun;
    public unsafe virtual void DisableCapeStun()
    {
        if (__name_DisableCapeStun.Index == 0) __name_DisableCapeStun = new("DisableCapeStun");
        var funcManaged = this.FindFunction(__name_DisableCapeStun, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnSkippedCutscene;
    public unsafe override void OnSkippedCutscene()
    {
        if (__name_OnSkippedCutscene.Index == 0) __name_OnSkippedCutscene = new("OnSkippedCutscene");
        var funcManaged = this.FindFunction(__name_OnSkippedCutscene, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSaveLocation;
    public unsafe virtual void SetSaveLocation(System.Numerics.Vector3 Loc, BmSDK.Rotator Rot)
    {
        if (__fn_SetSaveLocation?.IsValid != true) __fn_SetSaveLocation = this.FindFunction("SetSaveLocation", true);
        var funcManaged = __fn_SetSaveLocation;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Rot, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostFallingPhysicsCallback;
    public unsafe virtual void PostFallingPhysicsCallback()
    {
        if (__name_PostFallingPhysicsCallback.Index == 0) __name_PostFallingPhysicsCallback = new("PostFallingPhysicsCallback");
        var funcManaged = this.FindFunction(__name_PostFallingPhysicsCallback, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateGrateCollision;
    public unsafe virtual void UpdateGrateCollision()
    {
        if (__fn_UpdateGrateCollision?.IsValid != true) __fn_UpdateGrateCollision = this.FindFunction("UpdateGrateCollision", true);
        var funcManaged = __fn_UpdateGrateCollision;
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

    private static BmSDK.Function __fn_ReenableGadgets;
    public unsafe virtual void ReenableGadgets()
    {
        if (__fn_ReenableGadgets?.IsValid != true) __fn_ReenableGadgets = this.FindFunction("ReenableGadgets", true);
        var funcManaged = __fn_ReenableGadgets;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableGadgets;
    public unsafe virtual void DisableGadgets(float DisableTime = default)
    {
        if (__fn_DisableGadgets?.IsValid != true) __fn_DisableGadgets = this.FindFunction("DisableGadgets", true);
        var funcManaged = __fn_DisableGadgets;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisableTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlinkWBIDNative;
    public unsafe virtual void UnlinkWBIDNative()
    {
        if (__fn_UnlinkWBIDNative?.IsValid != true) __fn_UnlinkWBIDNative = this.FindFunction("UnlinkWBIDNative", true);
        var funcManaged = __fn_UnlinkWBIDNative;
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

    private static BmSDK.Function __fn_PlayerWtfNative;
    public unsafe virtual void PlayerWtfNative()
    {
        if (__fn_PlayerWtfNative?.IsValid != true) __fn_PlayerWtfNative = this.FindFunction("PlayerWtfNative", true);
        var funcManaged = __fn_PlayerWtfNative;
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

    private static BmSDK.Function __fn_CanShowHints;
    public unsafe virtual bool CanShowHints()
    {
        if (__fn_CanShowHints?.IsValid != true) __fn_CanShowHints = this.FindFunction("CanShowHints", true);
        var funcManaged = __fn_CanShowHints;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CanShowAutomaticTutorialText;
    public unsafe virtual bool CanShowAutomaticTutorialText()
    {
        if (__fn_CanShowAutomaticTutorialText?.IsValid != true) __fn_CanShowAutomaticTutorialText = this.FindFunction("CanShowAutomaticTutorialText", true);
        var funcManaged = __fn_CanShowAutomaticTutorialText;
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

    private static BmSDK.FName __name_CanShowTutorialText;
    public unsafe virtual bool CanShowTutorialText()
    {
        if (__name_CanShowTutorialText.Index == 0) __name_CanShowTutorialText = new("CanShowTutorialText");
        var funcManaged = this.FindFunction(__name_CanShowTutorialText, false);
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

    private static BmSDK.Function __fn_GetGroundTakedownPromptPriority;
    public unsafe virtual int GetGroundTakedownPromptPriority(out BmSDK.BmGame.RPersistentData.ETutorialType TempTutorial)
    {
        if (__fn_GetGroundTakedownPromptPriority?.IsValid != true) __fn_GetGroundTakedownPromptPriority = this.FindFunction("GetGroundTakedownPromptPriority", true);
        var funcManaged = __fn_GetGroundTakedownPromptPriority;
        byte* paramsPtr = stackalloc byte[16];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out TempTutorial);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TempTutorial, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        TempTutorial = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData.ETutorialType>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_OnSetFaceFXRegister;
    public unsafe virtual void OnSetFaceFXRegister(BmSDK.BmGame.RSeqAct_SetFaceFXRegister SeqAct)
    {
        if (__fn_OnSetFaceFXRegister?.IsValid != true) __fn_OnSetFaceFXRegister = this.FindFunction("OnSetFaceFXRegister", true);
        var funcManaged = __fn_OnSetFaceFXRegister;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SeqAct, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PawnDied;
    public unsafe override void PawnDied(BmSDK.Engine.Pawn inPawn)
    {
        if (__name_PawnDied.Index == 0) __name_PawnDied = new("PawnDied");
        var funcManaged = this.FindFunction(__name_PawnDied, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOffGadgetHud;
    public unsafe virtual void TurnOffGadgetHud()
    {
        if (__fn_TurnOffGadgetHud?.IsValid != true) __fn_TurnOffGadgetHud = this.FindFunction("TurnOffGadgetHud", true);
        var funcManaged = __fn_TurnOffGadgetHud;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FadeOutHud;
    public unsafe virtual void FadeOutHud()
    {
        if (__fn_FadeOutHud?.IsValid != true) __fn_FadeOutHud = this.FindFunction("FadeOutHud", true);
        var funcManaged = __fn_FadeOutHud;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GadgetsUpdated;
    public unsafe virtual void GadgetsUpdated()
    {
        if (__fn_GadgetsUpdated?.IsValid != true) __fn_GadgetsUpdated = this.FindFunction("GadgetsUpdated", true);
        var funcManaged = __fn_GadgetsUpdated;
        byte* paramsPtr = stackalloc byte[96];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_JoyPadGadgetToKeyboard;
    public unsafe virtual int JoyPadGadgetToKeyboard(BmSDK.BmGame.RInventoryManager InvMan, int joypad_index)
    {
        if (__fn_JoyPadGadgetToKeyboard?.IsValid != true) __fn_JoyPadGadgetToKeyboard = this.FindFunction("JoyPadGadgetToKeyboard", true);
        var funcManaged = __fn_JoyPadGadgetToKeyboard;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InvMan, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(joypad_index, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_CanStagger;
    public unsafe virtual bool CanStagger()
    {
        if (__name_CanStagger.Index == 0) __name_CanStagger = new("CanStagger");
        var funcManaged = this.FindFunction(__name_CanStagger, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OnRoomChange;
    public unsafe virtual void OnRoomChange()
    {
        if (__name_OnRoomChange.Index == 0) __name_OnRoomChange = new("OnRoomChange");
        var funcManaged = this.FindFunction(__name_OnRoomChange, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpecialMoveCheatAction;
    public unsafe virtual void SpecialMoveCheatAction()
    {
        if (__name_SpecialMoveCheatAction.Index == 0) __name_SpecialMoveCheatAction = new("SpecialMoveCheatAction");
        var funcManaged = this.FindFunction(__name_SpecialMoveCheatAction, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnhideFromVantagePoint;
    public unsafe virtual void UnhideFromVantagePoint()
    {
        if (__fn_UnhideFromVantagePoint?.IsValid != true) __fn_UnhideFromVantagePoint = this.FindFunction("UnhideFromVantagePoint", true);
        var funcManaged = __fn_UnhideFromVantagePoint;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetCurrentHidePoint;
    public unsafe virtual BmSDK.BmGame.RHidePoint GetCurrentHidePoint()
    {
        if (__fn_GetCurrentHidePoint?.IsValid != true) __fn_GetCurrentHidePoint = this.FindFunction("GetCurrentHidePoint", true);
        var funcManaged = __fn_GetCurrentHidePoint;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetPendingHidePoint;
    public unsafe virtual BmSDK.BmGame.RHidePoint GetPendingHidePoint()
    {
        if (__name_GetPendingHidePoint.Index == 0) __name_GetPendingHidePoint = new("GetPendingHidePoint");
        var funcManaged = this.FindFunction(__name_GetPendingHidePoint, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CreateRope;
    public unsafe virtual void CreateRope()
    {
        if (__fn_CreateRope?.IsValid != true) __fn_CreateRope = this.FindFunction("CreateRope", true);
        var funcManaged = __fn_CreateRope;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MatchAboutToStart;
    public unsafe virtual void MatchAboutToStart()
    {
        if (__name_MatchAboutToStart.Index == 0) __name_MatchAboutToStart = new("MatchAboutToStart");
        var funcManaged = this.FindFunction(__name_MatchAboutToStart, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientMatchStarting;
    public unsafe virtual void ClientMatchStarting()
    {
        if (__fn_ClientMatchStarting?.IsValid != true) __fn_ClientMatchStarting = this.FindFunction("ClientMatchStarting", true);
        var funcManaged = __fn_ClientMatchStarting;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MatchStarting;
    public unsafe override void MatchStarting()
    {
        if (__name_MatchStarting.Index == 0) __name_MatchStarting = new("MatchStarting");
        var funcManaged = this.FindFunction(__name_MatchStarting, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReceivedPlayer;
    public unsafe override void ReceivedPlayer()
    {
        if (__name_ReceivedPlayer.Index == 0) __name_ReceivedPlayer = new("ReceivedPlayer");
        var funcManaged = this.FindFunction(__name_ReceivedPlayer, false);
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetNameForChurchAndCourtSecrets;
    public unsafe virtual BmSDK.FString GetNameForChurchAndCourtSecrets(BmSDK.FString RealLoc, BmSDK.FString ItemType, BmSDK.FString Index)
    {
        if (__name_GetNameForChurchAndCourtSecrets.Index == 0) __name_GetNameForChurchAndCourtSecrets = new("GetNameForChurchAndCourtSecrets");
        var funcManaged = this.FindFunction(__name_GetNameForChurchAndCourtSecrets, false);
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RealLoc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemType, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 36);
    }

    private static BmSDK.FName __name_RiddlerRevealNearMe;
    public unsafe virtual void RiddlerRevealNearMe(int Count = default)
    {
        if (__name_RiddlerRevealNearMe.Index == 0) __name_RiddlerRevealNearMe = new("RiddlerRevealNearMe");
        var funcManaged = this.FindFunction(__name_RiddlerRevealNearMe, false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetControllerTiltActive;
    public unsafe override void SetControllerTiltActive(bool bActive)
    {
        if (__name_SetControllerTiltActive.Index == 0) __name_SetControllerTiltActive = new("SetControllerTiltActive");
        var funcManaged = this.FindFunction(__name_SetControllerTiltActive, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bActive, paramsPtr + 0);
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

    private static BmSDK.FName __name_SetControllerTiltDesiredIfAvailable;
    public unsafe override void SetControllerTiltDesiredIfAvailable(bool bActive)
    {
        if (__name_SetControllerTiltDesiredIfAvailable.Index == 0) __name_SetControllerTiltDesiredIfAvailable = new("SetControllerTiltDesiredIfAvailable");
        var funcManaged = this.FindFunction(__name_SetControllerTiltDesiredIfAvailable, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bActive, paramsPtr + 0);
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

    private static BmSDK.Function __fn_DrawCornerPoints;
    public unsafe virtual void DrawCornerPoints()
    {
        if (__fn_DrawCornerPoints?.IsValid != true) __fn_DrawCornerPoints = this.FindFunction("DrawCornerPoints", true);
        var funcManaged = __fn_DrawCornerPoints;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InstantTurnOffInvestigate;
    public unsafe virtual void InstantTurnOffInvestigate()
    {
        if (__fn_InstantTurnOffInvestigate?.IsValid != true) __fn_InstantTurnOffInvestigate = this.FindFunction("InstantTurnOffInvestigate", true);
        var funcManaged = __fn_InstantTurnOffInvestigate;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceOffInvestigate;
    public unsafe virtual void ForceOffInvestigate()
    {
        if (__fn_ForceOffInvestigate?.IsValid != true) __fn_ForceOffInvestigate = this.FindFunction("ForceOffInvestigate", true);
        var funcManaged = __fn_ForceOffInvestigate;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOnTomMillerDebugging;
    public unsafe virtual void TurnOnTomMillerDebugging()
    {
        if (__fn_TurnOnTomMillerDebugging?.IsValid != true) __fn_TurnOnTomMillerDebugging = this.FindFunction("TurnOnTomMillerDebugging", true);
        var funcManaged = __fn_TurnOnTomMillerDebugging;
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

    private static BmSDK.Function __fn_TurnOnInteractDebugging;
    public unsafe virtual void TurnOnInteractDebugging()
    {
        if (__fn_TurnOnInteractDebugging?.IsValid != true) __fn_TurnOnInteractDebugging = this.FindFunction("TurnOnInteractDebugging", true);
        var funcManaged = __fn_TurnOnInteractDebugging;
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

    private static BmSDK.Function __fn_TurnOnObstructionDebugging;
    public unsafe virtual void TurnOnObstructionDebugging()
    {
        if (__fn_TurnOnObstructionDebugging?.IsValid != true) __fn_TurnOnObstructionDebugging = this.FindFunction("TurnOnObstructionDebugging", true);
        var funcManaged = __fn_TurnOnObstructionDebugging;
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

    private static BmSDK.FName __name_ToggleLockCamera;
    public unsafe virtual void ToggleLockCamera()
    {
        if (__name_ToggleLockCamera.Index == 0) __name_ToggleLockCamera = new("ToggleLockCamera");
        var funcManaged = this.FindFunction(__name_ToggleLockCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AllowPlayerToFallOffEdges;
    public unsafe virtual void AllowPlayerToFallOffEdges()
    {
        if (__fn_AllowPlayerToFallOffEdges?.IsValid != true) __fn_AllowPlayerToFallOffEdges = this.FindFunction("AllowPlayerToFallOffEdges", true);
        var funcManaged = __fn_AllowPlayerToFallOffEdges;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReEnableRun;
    public unsafe virtual void ReEnableRun()
    {
        if (__fn_ReEnableRun?.IsValid != true) __fn_ReEnableRun = this.FindFunction("ReEnableRun", true);
        var funcManaged = __fn_ReEnableRun;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableRun;
    public unsafe virtual void DisableRun(float DisableTime = default)
    {
        if (__fn_DisableRun?.IsValid != true) __fn_DisableRun = this.FindFunction("DisableRun", true);
        var funcManaged = __fn_DisableRun;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisableTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanExitToCinematicMode;
    public unsafe virtual bool CanExitToCinematicMode()
    {
        if (__name_CanExitToCinematicMode.Index == 0) __name_CanExitToCinematicMode = new("CanExitToCinematicMode");
        var funcManaged = this.FindFunction(__name_CanExitToCinematicMode, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_QuickStrikeReleased;
    public unsafe virtual void QuickStrikeReleased()
    {
        if (__name_QuickStrikeReleased.Index == 0) __name_QuickStrikeReleased = new("QuickStrikeReleased");
        var funcManaged = this.FindFunction(__name_QuickStrikeReleased, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerQuickStrike;
    public unsafe virtual void TriggerQuickStrike()
    {
        if (__name_TriggerQuickStrike.Index == 0) __name_TriggerQuickStrike = new("TriggerQuickStrike");
        var funcManaged = this.FindFunction(__name_TriggerQuickStrike, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanPlayDamageOverlay;
    public unsafe virtual bool CanPlayDamageOverlay()
    {
        if (__name_CanPlayDamageOverlay.Index == 0) __name_CanPlayDamageOverlay = new("CanPlayDamageOverlay");
        var funcManaged = this.FindFunction(__name_CanPlayDamageOverlay, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetForensicsDevice;
    public unsafe virtual void SetForensicsDevice(BmSDK.BmGame.RPawnPlayer NewPawn)
    {
        if (__fn_SetForensicsDevice?.IsValid != true) __fn_SetForensicsDevice = this.FindFunction("SetForensicsDevice", true);
        var funcManaged = __fn_SetForensicsDevice;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Possess;
    public unsafe override void Possess(BmSDK.Engine.Pawn aPawn, bool bVehicleTransition)
    {
        if (__name_Possess.Index == 0) __name_Possess = new("Possess");
        var funcManaged = this.FindFunction(__name_Possess, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(aPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVehicleTransition, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnPossess;
    public unsafe override void OnPossess(BmSDK.Engine.SeqAct_Possess inAction)
    {
        if (__name_OnPossess.Index == 0) __name_OnPossess = new("OnPossess");
        var funcManaged = this.FindFunction(__name_OnPossess, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UnPossess;
    public unsafe override void UnPossess()
    {
        if (__name_UnPossess.Index == 0) __name_UnPossess = new("UnPossess");
        var funcManaged = this.FindFunction(__name_UnPossess, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ToggleLookInvertControls;
    public unsafe override void ToggleLookInvertControls()
    {
        if (__name_ToggleLookInvertControls.Index == 0) __name_ToggleLookInvertControls = new("ToggleLookInvertControls");
        var funcManaged = this.FindFunction(__name_ToggleLookInvertControls, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetLeftRightAxis;
    public unsafe virtual System.Numerics.Vector3 GetLeftRightAxis(out System.Numerics.Vector3 MoveDirection, int NumDirections = default)
    {
        if (__fn_GetLeftRightAxis?.IsValid != true) __fn_GetLeftRightAxis = this.FindFunction("GetLeftRightAxis", true);
        var funcManaged = __fn_GetLeftRightAxis;
        byte* paramsPtr = stackalloc byte[28];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MoveDirection);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDirection, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumDirections, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 16);
    }

    private static BmSDK.FName __name_SkipCutscene;
    public unsafe override void SkipCutscene()
    {
        if (__name_SkipCutscene.Index == 0) __name_SkipCutscene = new("SkipCutscene");
        var funcManaged = this.FindFunction(__name_SkipCutscene, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SkipCutsceneTriggered;
    public unsafe virtual void SkipCutsceneTriggered()
    {
        if (__fn_SkipCutsceneTriggered?.IsValid != true) __fn_SkipCutsceneTriggered = this.FindFunction("SkipCutsceneTriggered", true);
        var funcManaged = __fn_SkipCutsceneTriggered;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsCutsceneImmediatelySkippable;
    public unsafe virtual bool IsCutsceneImmediatelySkippable()
    {
        if (__fn_IsCutsceneImmediatelySkippable?.IsValid != true) __fn_IsCutsceneImmediatelySkippable = this.FindFunction("IsCutsceneImmediatelySkippable", true);
        var funcManaged = __fn_IsCutsceneImmediatelySkippable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SkipCutsceneFadedDown;
    public unsafe virtual void SkipCutsceneFadedDown()
    {
        if (__fn_SkipCutsceneFadedDown?.IsValid != true) __fn_SkipCutsceneFadedDown = this.FindFunction("SkipCutsceneFadedDown", true);
        var funcManaged = __fn_SkipCutsceneFadedDown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoSkipCutscene;
    public unsafe virtual void DoSkipCutscene()
    {
        if (__fn_DoSkipCutscene?.IsValid != true) __fn_DoSkipCutscene = this.FindFunction("DoSkipCutscene", true);
        var funcManaged = __fn_DoSkipCutscene;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowCutscenePrompt;
    public unsafe virtual void ShowCutscenePrompt()
    {
        if (__fn_ShowCutscenePrompt?.IsValid != true) __fn_ShowCutscenePrompt = this.FindFunction("ShowCutscenePrompt", true);
        var funcManaged = __fn_ShowCutscenePrompt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnforceCinematicMode;
    public unsafe virtual void UnforceCinematicMode()
    {
        if (__fn_UnforceCinematicMode?.IsValid != true) __fn_UnforceCinematicMode = this.FindFunction("UnforceCinematicMode", true);
        var funcManaged = __fn_UnforceCinematicMode;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceCinematicMode;
    public unsafe virtual void ForceCinematicMode(float CinematicTime = default)
    {
        if (__fn_ForceCinematicMode?.IsValid != true) __fn_ForceCinematicMode = this.FindFunction("ForceCinematicMode", true);
        var funcManaged = __fn_ForceCinematicMode;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CinematicTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CancelBatarangCamera;
    public unsafe virtual void CancelBatarangCamera()
    {
        if (__fn_CancelBatarangCamera?.IsValid != true) __fn_CancelBatarangCamera = this.FindFunction("CancelBatarangCamera", true);
        var funcManaged = __fn_CancelBatarangCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PreProcessInput;
    public unsafe virtual void PreProcessInput(float DeltaTime)
    {
        if (__fn_PreProcessInput?.IsValid != true) __fn_PreProcessInput = this.FindFunction("PreProcessInput", true);
        var funcManaged = __fn_PreProcessInput;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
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

    private static BmSDK.FName __name_GetTakedownPrompt;
    public unsafe virtual BmSDK.FString GetTakedownPrompt()
    {
        if (__name_GetTakedownPrompt.Index == 0) __name_GetTakedownPrompt = new("GetTakedownPrompt");
        var funcManaged = this.FindFunction(__name_GetTakedownPrompt, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckInterrogateTutorial;
    public unsafe virtual void CheckInterrogateTutorial()
    {
        if (__fn_CheckInterrogateTutorial?.IsValid != true) __fn_CheckInterrogateTutorial = this.FindFunction("CheckInterrogateTutorial", true);
        var funcManaged = __fn_CheckInterrogateTutorial;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerInterrogateTutorialEvent;
    public unsafe virtual void TriggerInterrogateTutorialEvent(int Output)
    {
        if (__fn_TriggerInterrogateTutorialEvent?.IsValid != true) __fn_TriggerInterrogateTutorialEvent = this.FindFunction("TriggerInterrogateTutorialEvent", true);
        var funcManaged = __fn_TriggerInterrogateTutorialEvent;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Output, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanTriggerTakedownTargetInterrogation;
    public unsafe virtual bool CanTriggerTakedownTargetInterrogation(bool bCheckValidContext = default)
    {
        if (__fn_CanTriggerTakedownTargetInterrogation?.IsValid != true) __fn_CanTriggerTakedownTargetInterrogation = this.FindFunction("CanTriggerTakedownTargetInterrogation", true);
        var funcManaged = __fn_CanTriggerTakedownTargetInterrogation;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckValidContext, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_IgnoreHitReaction;
    public unsafe virtual bool IgnoreHitReaction()
    {
        if (__name_IgnoreHitReaction.Index == 0) __name_IgnoreHitReaction = new("IgnoreHitReaction");
        var funcManaged = this.FindFunction(__name_IgnoreHitReaction, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OverrideHitReaction;
    public unsafe virtual bool OverrideHitReaction(BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo)
    {
        if (__name_OverrideHitReaction.Index == 0) __name_OverrideHitReaction = new("OverrideHitReaction");
        var funcManaged = this.FindFunction(__name_OverrideHitReaction, false);
        byte* paramsPtr = stackalloc byte[248];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgInfo, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 244);
    }

    private static BmSDK.Function __fn_YankMe;
    public unsafe virtual void YankMe(BmSDK.BmGame.RPawnVillain Victim)
    {
        if (__fn_YankMe?.IsValid != true) __fn_YankMe = this.FindFunction("YankMe", true);
        var funcManaged = __fn_YankMe;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnlockCover;
    public unsafe virtual void UnlockCover()
    {
        if (__fn_UnlockCover?.IsValid != true) __fn_UnlockCover = this.FindFunction("UnlockCover", true);
        var funcManaged = __fn_UnlockCover;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LockCover;
    public unsafe virtual void LockCover(float Duration = default)
    {
        if (__fn_LockCover?.IsValid != true) __fn_LockCover = this.FindFunction("LockCover", true);
        var funcManaged = __fn_LockCover;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Duration, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AttachConstraint;
    public unsafe virtual void AttachConstraint()
    {
        if (__name_AttachConstraint.Index == 0) __name_AttachConstraint = new("AttachConstraint");
        var funcManaged = this.FindFunction(__name_AttachConstraint, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetCapeGlideWeights;
    public unsafe virtual void ResetCapeGlideWeights()
    {
        if (__fn_ResetCapeGlideWeights?.IsValid != true) __fn_ResetCapeGlideWeights = this.FindFunction("ResetCapeGlideWeights", true);
        var funcManaged = __fn_ResetCapeGlideWeights;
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

    private static BmSDK.FName __name_GetYawAnchorRotation;
    public unsafe virtual BmSDK.Rotator GetYawAnchorRotation()
    {
        if (__name_GetYawAnchorRotation.Index == 0) __name_GetYawAnchorRotation = new("GetYawAnchorRotation");
        var funcManaged = this.FindFunction(__name_GetYawAnchorRotation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanAimGadget;
    public unsafe virtual bool CanAimGadget(BmSDK.BmGame.RInventoryGadget Gadget)
    {
        if (__name_CanAimGadget.Index == 0) __name_CanAimGadget = new("CanAimGadget");
        var funcManaged = this.FindFunction(__name_CanAimGadget, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Gadget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_ReleasedContextSensitive;
    public unsafe virtual void ReleasedContextSensitive()
    {
        if (__name_ReleasedContextSensitive.Index == 0) __name_ReleasedContextSensitive = new("ReleasedContextSensitive");
        var funcManaged = this.FindFunction(__name_ReleasedContextSensitive, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PressedContextSensitive;
    public unsafe virtual void PressedContextSensitive()
    {
        if (__name_PressedContextSensitive.Index == 0) __name_PressedContextSensitive = new("PressedContextSensitive");
        var funcManaged = this.FindFunction(__name_PressedContextSensitive, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DummyFunc;
    public unsafe virtual void DummyFunc()
    {
        if (__name_DummyFunc.Index == 0) __name_DummyFunc = new("DummyFunc");
        var funcManaged = this.FindFunction(__name_DummyFunc, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SkipMiniCutscenes;
    public unsafe virtual void SkipMiniCutscenes()
    {
        if (__fn_SkipMiniCutscenes?.IsValid != true) __fn_SkipMiniCutscenes = this.FindFunction("SkipMiniCutscenes", true);
        var funcManaged = __fn_SkipMiniCutscenes;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ContextSensitiveAction;
    public unsafe virtual void ContextSensitiveAction()
    {
        if (__name_ContextSensitiveAction.Index == 0) __name_ContextSensitiveAction = new("ContextSensitiveAction");
        var funcManaged = this.FindFunction(__name_ContextSensitiveAction, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShouldAutoAdjustCamera;
    public unsafe virtual bool ShouldAutoAdjustCamera()
    {
        if (__name_ShouldAutoAdjustCamera.Index == 0) __name_ShouldAutoAdjustCamera = new("ShouldAutoAdjustCamera");
        var funcManaged = this.FindFunction(__name_ShouldAutoAdjustCamera, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ImAboutToFallOffAnEdge;
    public unsafe virtual bool ImAboutToFallOffAnEdge(BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator Loc)
    {
        if (__name_ImAboutToFallOffAnEdge.Index == 0) __name_ImAboutToFallOffAnEdge = new("ImAboutToFallOffAnEdge");
        var funcManaged = this.FindFunction(__name_ImAboutToFallOffAnEdge, false);
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 112);
    }

    private static BmSDK.FName __name_GetPostLandPose;
    public unsafe virtual BmSDK.FName GetPostLandPose()
    {
        if (__name_GetPostLandPose.Index == 0) __name_GetPostLandPose = new("GetPostLandPose");
        var funcManaged = this.FindFunction(__name_GetPostLandPose, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanAimGrapple;
    public unsafe virtual bool CanAimGrapple()
    {
        if (__name_CanAimGrapple.Index == 0) __name_CanAimGrapple = new("CanAimGrapple");
        var funcManaged = this.FindFunction(__name_CanAimGrapple, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanUseGrapple;
    public unsafe virtual bool CanUseGrapple()
    {
        if (__name_CanUseGrapple.Index == 0) __name_CanUseGrapple = new("CanUseGrapple");
        var funcManaged = this.FindFunction(__name_CanUseGrapple, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StopDialogueWalk;
    public unsafe virtual void StopDialogueWalk()
    {
        if (__fn_StopDialogueWalk?.IsValid != true) __fn_StopDialogueWalk = this.FindFunction("StopDialogueWalk", true);
        var funcManaged = __fn_StopDialogueWalk;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DropOffDamageEffect;
    public unsafe virtual void DropOffDamageEffect()
    {
        if (__fn_DropOffDamageEffect?.IsValid != true) __fn_DropOffDamageEffect = this.FindFunction("DropOffDamageEffect", true);
        var funcManaged = __fn_DropOffDamageEffect;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DontDisplayGrateHiddenTutorialTurorialPeriod;
    public unsafe virtual void DontDisplayGrateHiddenTutorialTurorialPeriod()
    {
        if (__name_DontDisplayGrateHiddenTutorialTurorialPeriod.Index == 0) __name_DontDisplayGrateHiddenTutorialTurorialPeriod = new("DontDisplayGrateHiddenTutorialTurorialPeriod");
        var funcManaged = this.FindFunction(__name_DontDisplayGrateHiddenTutorialTurorialPeriod, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CeilingHiddenTutorialOff;
    public unsafe virtual void CeilingHiddenTutorialOff()
    {
        if (__fn_CeilingHiddenTutorialOff?.IsValid != true) __fn_CeilingHiddenTutorialOff = this.FindFunction("CeilingHiddenTutorialOff", true);
        var funcManaged = __fn_CeilingHiddenTutorialOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GrateHiddenTutorialOff;
    public unsafe virtual void GrateHiddenTutorialOff()
    {
        if (__fn_GrateHiddenTutorialOff?.IsValid != true) __fn_GrateHiddenTutorialOff = this.FindFunction("GrateHiddenTutorialOff", true);
        var funcManaged = __fn_GrateHiddenTutorialOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DontDisplayEscapeTurorialPeriod;
    public unsafe virtual void DontDisplayEscapeTurorialPeriod()
    {
        if (__name_DontDisplayEscapeTurorialPeriod.Index == 0) __name_DontDisplayEscapeTurorialPeriod = new("DontDisplayEscapeTurorialPeriod");
        var funcManaged = this.FindFunction(__name_DontDisplayEscapeTurorialPeriod, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SilentPredatorEscapeTurorialOff;
    public unsafe virtual void SilentPredatorEscapeTurorialOff()
    {
        if (__fn_SilentPredatorEscapeTurorialOff?.IsValid != true) __fn_SilentPredatorEscapeTurorialOff = this.FindFunction("SilentPredatorEscapeTurorialOff", true);
        var funcManaged = __fn_SilentPredatorEscapeTurorialOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AttackEventFinished;
    public unsafe virtual void AttackEventFinished()
    {
        if (__fn_AttackEventFinished?.IsValid != true) __fn_AttackEventFinished = this.FindFunction("AttackEventFinished", true);
        var funcManaged = __fn_AttackEventFinished;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnderFireOff;
    public unsafe virtual void UnderFireOff()
    {
        if (__fn_UnderFireOff?.IsValid != true) __fn_UnderFireOff = this.FindFunction("UnderFireOff", true);
        var funcManaged = __fn_UnderFireOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckUnderFireOff;
    public unsafe virtual void CheckUnderFireOff()
    {
        if (__fn_CheckUnderFireOff?.IsValid != true) __fn_CheckUnderFireOff = this.FindFunction("CheckUnderFireOff", true);
        var funcManaged = __fn_CheckUnderFireOff;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnderFireOn;
    public unsafe virtual void UnderFireOn()
    {
        if (__fn_UnderFireOn?.IsValid != true) __fn_UnderFireOn = this.FindFunction("UnderFireOn", true);
        var funcManaged = __fn_UnderFireOn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsUnderFire;
    public unsafe virtual bool IsUnderFire()
    {
        if (__name_IsUnderFire.Index == 0) __name_IsUnderFire = new("IsUnderFire");
        var funcManaged = this.FindFunction(__name_IsUnderFire, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GroundTakedownTutorialOff;
    public unsafe virtual void GroundTakedownTutorialOff()
    {
        if (__fn_GroundTakedownTutorialOff?.IsValid != true) __fn_GroundTakedownTutorialOff = this.FindFunction("GroundTakedownTutorialOff", true);
        var funcManaged = __fn_GroundTakedownTutorialOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DownedEnemy;
    public unsafe virtual void DownedEnemy(BmSDK.BmGame.RPawnVillain Villain)
    {
        if (__fn_DownedEnemy?.IsValid != true) __fn_DownedEnemy = this.FindFunction("DownedEnemy", true);
        var funcManaged = __fn_DownedEnemy;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SonicBatarangFailedTurorialOff;
    public unsafe virtual void SonicBatarangFailedTurorialOff()
    {
        if (__fn_SonicBatarangFailedTurorialOff?.IsValid != true) __fn_SonicBatarangFailedTurorialOff = this.FindFunction("SonicBatarangFailedTurorialOff", true);
        var funcManaged = __fn_SonicBatarangFailedTurorialOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SonicBatarangFailedMessage;
    public unsafe virtual void SonicBatarangFailedMessage()
    {
        if (__fn_SonicBatarangFailedMessage?.IsValid != true) __fn_SonicBatarangFailedMessage = this.FindFunction("SonicBatarangFailedMessage", true);
        var funcManaged = __fn_SonicBatarangFailedMessage;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChopperGrappleFailedTurorialOff;
    public unsafe virtual void ChopperGrappleFailedTurorialOff()
    {
        if (__fn_ChopperGrappleFailedTurorialOff?.IsValid != true) __fn_ChopperGrappleFailedTurorialOff = this.FindFunction("ChopperGrappleFailedTurorialOff", true);
        var funcManaged = __fn_ChopperGrappleFailedTurorialOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChopperGrappleFailedMessage;
    public unsafe virtual void ChopperGrappleFailedMessage()
    {
        if (__fn_ChopperGrappleFailedMessage?.IsValid != true) __fn_ChopperGrappleFailedMessage = this.FindFunction("ChopperGrappleFailedMessage", true);
        var funcManaged = __fn_ChopperGrappleFailedMessage;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShootingAtBatman;
    public unsafe virtual void ShootingAtBatman(BmSDK.BmGame.RPawnVillain shooter)
    {
        if (__fn_ShootingAtBatman?.IsValid != true) __fn_ShootingAtBatman = this.FindFunction("ShootingAtBatman", true);
        var funcManaged = __fn_ShootingAtBatman;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(shooter, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyTakeDamageWhileInCinematicMode;
    public unsafe virtual void NotifyTakeDamageWhileInCinematicMode()
    {
        if (__name_NotifyTakeDamageWhileInCinematicMode.Index == 0) __name_NotifyTakeDamageWhileInCinematicMode = new("NotifyTakeDamageWhileInCinematicMode");
        var funcManaged = this.FindFunction(__name_NotifyTakeDamageWhileInCinematicMode, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyTakeDamage;
    public unsafe virtual void NotifyTakeDamage(int Damage, BmSDK.Engine.Controller InstigatedBy, System.Numerics.Vector3 HitLocation, System.Numerics.Vector3 Momentum, BmSDK.Class DamageType, BmSDK.Engine.Actor.FTraceHitInfo HitInfo = default, BmSDK.Engine.Actor DamageCauser = default)
    {
        if (__name_NotifyTakeDamage.Index == 0) __name_NotifyTakeDamage = new("NotifyTakeDamage");
        var funcManaged = this.FindFunction(__name_NotifyTakeDamage, false);
        byte* paramsPtr = stackalloc byte[80];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Damage, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InstigatedBy, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Momentum, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitInfo, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageCauser, paramsPtr + 72);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayForceFeedBack;
    public unsafe virtual void PlayForceFeedBack(BmSDK.Engine.ForceFeedbackWaveform FFWaveform)
    {
        if (__fn_PlayForceFeedBack?.IsValid != true) __fn_PlayForceFeedBack = this.FindFunction("PlayForceFeedBack", true);
        var funcManaged = __fn_PlayForceFeedBack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FFWaveform, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateControllerStateFromGadget;
    public unsafe virtual void UpdateControllerStateFromGadget()
    {
        if (__name_UpdateControllerStateFromGadget.Index == 0) __name_UpdateControllerStateFromGadget = new("UpdateControllerStateFromGadget");
        var funcManaged = this.FindFunction(__name_UpdateControllerStateFromGadget, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BatarangCanTargetOffscreen;
    public unsafe virtual bool BatarangCanTargetOffscreen()
    {
        if (__fn_BatarangCanTargetOffscreen?.IsValid != true) __fn_BatarangCanTargetOffscreen = this.FindFunction("BatarangCanTargetOffscreen", true);
        var funcManaged = __fn_BatarangCanTargetOffscreen;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsInExternalCamera;
    public unsafe virtual bool IsInExternalCamera()
    {
        if (__fn_IsInExternalCamera?.IsValid != true) __fn_IsInExternalCamera = this.FindFunction("IsInExternalCamera", true);
        var funcManaged = __fn_IsInExternalCamera;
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

    private static BmSDK.Function __fn_DecrementCrawlSpaceCount;
    public unsafe virtual void DecrementCrawlSpaceCount()
    {
        if (__fn_DecrementCrawlSpaceCount?.IsValid != true) __fn_DecrementCrawlSpaceCount = this.FindFunction("DecrementCrawlSpaceCount", true);
        var funcManaged = __fn_DecrementCrawlSpaceCount;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IncrementCrawlSpaceCount;
    public unsafe virtual void IncrementCrawlSpaceCount()
    {
        if (__fn_IncrementCrawlSpaceCount?.IsValid != true) __fn_IncrementCrawlSpaceCount = this.FindFunction("IncrementCrawlSpaceCount", true);
        var funcManaged = __fn_IncrementCrawlSpaceCount;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLevelChange;
    public unsafe virtual void OnLevelChange()
    {
        if (__fn_OnLevelChange?.IsValid != true) __fn_OnLevelChange = this.FindFunction("OnLevelChange", true);
        var funcManaged = __fn_OnLevelChange;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Rescue;
    public unsafe virtual bool Rescue()
    {
        if (__fn_Rescue?.IsValid != true) __fn_Rescue = this.FindFunction("Rescue", true);
        var funcManaged = __fn_Rescue;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_EnableHideMove;
    public unsafe virtual void EnableHideMove()
    {
        if (__fn_EnableHideMove?.IsValid != true) __fn_EnableHideMove = this.FindFunction("EnableHideMove", true);
        var funcManaged = __fn_EnableHideMove;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableRunInstantTurn;
    public unsafe virtual void EnableRunInstantTurn()
    {
        if (__fn_EnableRunInstantTurn?.IsValid != true) __fn_EnableRunInstantTurn = this.FindFunction("EnableRunInstantTurn", true);
        var funcManaged = __fn_EnableRunInstantTurn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableRunInstantTurn;
    public unsafe virtual void DisableRunInstantTurn(float Timer = default)
    {
        if (__fn_DisableRunInstantTurn?.IsValid != true) __fn_DisableRunInstantTurn = this.FindFunction("DisableRunInstantTurn", true);
        var funcManaged = __fn_DisableRunInstantTurn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Timer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartOptionsCamera;
    public unsafe virtual void StartOptionsCamera()
    {
        if (__name_StartOptionsCamera.Index == 0) __name_StartOptionsCamera = new("StartOptionsCamera");
        var funcManaged = this.FindFunction(__name_StartOptionsCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ChangeDialogueCamera;
    public unsafe virtual void ChangeDialogueCamera(bool IsBatmanTalking, bool newTalker)
    {
        if (__name_ChangeDialogueCamera.Index == 0) __name_ChangeDialogueCamera = new("ChangeDialogueCamera");
        var funcManaged = this.FindFunction(__name_ChangeDialogueCamera, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IsBatmanTalking, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newTalker, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AmIUnderATunnelGrate;
    public unsafe virtual bool AmIUnderATunnelGrate(bool CheckForCamera = default)
    {
        if (__fn_AmIUnderATunnelGrate?.IsValid != true) __fn_AmIUnderATunnelGrate = this.FindFunction("AmIUnderATunnelGrate", true);
        var funcManaged = __fn_AmIUnderATunnelGrate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CheckForCamera, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GadgetChanged;
    public unsafe virtual void GadgetChanged()
    {
        if (__fn_GadgetChanged?.IsValid != true) __fn_GadgetChanged = this.FindFunction("GadgetChanged", true);
        var funcManaged = __fn_GadgetChanged;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanCycleGadgets;
    public unsafe virtual bool CanCycleGadgets()
    {
        if (__name_CanCycleGadgets.Index == 0) __name_CanCycleGadgets = new("CanCycleGadgets");
        var funcManaged = this.FindFunction(__name_CanCycleGadgets, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_DontQuickThrowBatarang;
    public unsafe virtual void DontQuickThrowBatarang()
    {
        if (__name_DontQuickThrowBatarang.Index == 0) __name_DontQuickThrowBatarang = new("DontQuickThrowBatarang");
        var funcManaged = this.FindFunction(__name_DontQuickThrowBatarang, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GadgetSelectRight;
    public unsafe virtual void GadgetSelectRight()
    {
        if (__fn_GadgetSelectRight?.IsValid != true) __fn_GadgetSelectRight = this.FindFunction("GadgetSelectRight", true);
        var funcManaged = __fn_GadgetSelectRight;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GadgetSelectLeft;
    public unsafe virtual void GadgetSelectLeft()
    {
        if (__fn_GadgetSelectLeft?.IsValid != true) __fn_GadgetSelectLeft = this.FindFunction("GadgetSelectLeft", true);
        var funcManaged = __fn_GadgetSelectLeft;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KeyboardQuickGadgetTimer;
    public unsafe virtual void KeyboardQuickGadgetTimer()
    {
        if (__fn_KeyboardQuickGadgetTimer?.IsValid != true) __fn_KeyboardQuickGadgetTimer = this.FindFunction("KeyboardQuickGadgetTimer", true);
        var funcManaged = __fn_KeyboardQuickGadgetTimer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SelectGadget;
    public unsafe virtual void SelectGadget(int Gadget)
    {
        if (__fn_SelectGadget?.IsValid != true) __fn_SelectGadget = this.FindFunction("SelectGadget", true);
        var funcManaged = __fn_SelectGadget;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Gadget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnEvade;
    public unsafe virtual void SpawnEvade(bool bCanQueue = default)
    {
        if (__name_SpawnEvade.Index == 0) __name_SpawnEvade = new("SpawnEvade");
        var funcManaged = this.FindFunction(__name_SpawnEvade, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCanQueue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_QueuedEvadeTimeout;
    public unsafe virtual void QueuedEvadeTimeout()
    {
        if (__fn_QueuedEvadeTimeout?.IsValid != true) __fn_QueuedEvadeTimeout = this.FindFunction("QueuedEvadeTimeout", true);
        var funcManaged = __fn_QueuedEvadeTimeout;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReadyBatarang;
    public unsafe virtual void ReadyBatarang()
    {
        if (__name_ReadyBatarang.Index == 0) __name_ReadyBatarang = new("ReadyBatarang");
        var funcManaged = this.FindFunction(__name_ReadyBatarang, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GadgetReleased;
    public unsafe virtual void GadgetReleased()
    {
        if (__name_GadgetReleased.Index == 0) __name_GadgetReleased = new("GadgetReleased");
        var funcManaged = this.FindFunction(__name_GadgetReleased, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SecondaryFireReleased;
    public unsafe virtual void SecondaryFireReleased()
    {
        if (__fn_SecondaryFireReleased?.IsValid != true) __fn_SecondaryFireReleased = this.FindFunction("SecondaryFireReleased", true);
        var funcManaged = __fn_SecondaryFireReleased;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SecondaryFireGadget;
    public unsafe virtual void SecondaryFireGadget()
    {
        if (__name_SecondaryFireGadget.Index == 0) __name_SecondaryFireGadget = new("SecondaryFireGadget");
        var funcManaged = this.FindFunction(__name_SecondaryFireGadget, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GadgetPressed;
    public unsafe virtual void GadgetPressed()
    {
        if (__name_GadgetPressed.Index == 0) __name_GadgetPressed = new("GadgetPressed");
        var funcManaged = this.FindFunction(__name_GadgetPressed, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AllowTurn;
    public unsafe virtual void AllowTurn()
    {
        if (__name_AllowTurn.Index == 0) __name_AllowTurn = new("AllowTurn");
        var funcManaged = this.FindFunction(__name_AllowTurn, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GameOver;
    public unsafe virtual void GameOver(BmSDK.FString MovieName)
    {
        if (__fn_GameOver?.IsValid != true) __fn_GameOver = this.FindFunction("GameOver", true);
        var funcManaged = __fn_GameOver;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovieName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePostProcessEffects;
    public unsafe virtual void UpdatePostProcessEffects(float DeltaTime)
    {
        if (__fn_UpdatePostProcessEffects?.IsValid != true) __fn_UpdatePostProcessEffects = this.FindFunction("UpdatePostProcessEffects", true);
        var funcManaged = __fn_UpdatePostProcessEffects;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CapeGlideMovement;
    public unsafe virtual void CapeGlideMovement(BmSDK.Engine.Actor AttackTarget, float DeltaTime)
    {
        if (__fn_CapeGlideMovement?.IsValid != true) __fn_CapeGlideMovement = this.FindFunction("CapeGlideMovement", true);
        var funcManaged = __fn_CapeGlideMovement;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackTarget, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 4);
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

    private static BmSDK.Function __fn_UnForcePawnRotationToFollowCamera;
    public unsafe virtual void UnForcePawnRotationToFollowCamera()
    {
        if (__fn_UnForcePawnRotationToFollowCamera?.IsValid != true) __fn_UnForcePawnRotationToFollowCamera = this.FindFunction("UnForcePawnRotationToFollowCamera", true);
        var funcManaged = __fn_UnForcePawnRotationToFollowCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsFreeSpot;
    public unsafe virtual bool IsFreeSpot(out System.Numerics.Vector3 Loc, BmSDK.Rotator Rot, BmSDK.GameObject.FBox Bounds, bool FindFreeSpot, float maxOffset = default, float fRayTestZOffset = default)
    {
        if (__fn_IsFreeSpot?.IsValid != true) __fn_IsFreeSpot = this.FindFunction("IsFreeSpot", true);
        var funcManaged = __fn_IsFreeSpot;
        byte* paramsPtr = stackalloc byte[68];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Loc);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Rot, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Bounds, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FindFreeSpot, paramsPtr + 52);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(maxOffset, paramsPtr + 56);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(fRayTestZOffset, paramsPtr + 60);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        Loc = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 64);
    }

    private static BmSDK.Function __fn_GetTimeOfLastRagdollNotify;
    public unsafe virtual float GetTimeOfLastRagdollNotify(BmSDK.Engine.AnimSequence AnimSeq)
    {
        if (__fn_GetTimeOfLastRagdollNotify?.IsValid != true) __fn_GetTimeOfLastRagdollNotify = this.FindFunction("GetTimeOfLastRagdollNotify", true);
        var funcManaged = __fn_GetTimeOfLastRagdollNotify;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimSeq, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetAnimSpaceToWorldSpaceTransform;
    public unsafe virtual void GetAnimSpaceToWorldSpaceTransform(out System.Numerics.Vector3 animLoc, out BmSDK.Rotator AnimRot, BmSDK.Engine.SkeletalMeshComponent SkelMeshComp, BmSDK.Engine.AnimSequence AnimSeq, bool Mirrored, System.Numerics.Vector3 referenceLoc, BmSDK.Rotator referenceRot)
    {
        if (__fn_GetAnimSpaceToWorldSpaceTransform?.IsValid != true) __fn_GetAnimSpaceToWorldSpaceTransform = this.FindFunction("GetAnimSpaceToWorldSpaceTransform", true);
        var funcManaged = __fn_GetAnimSpaceToWorldSpaceTransform;
        byte* paramsPtr = stackalloc byte[60];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out animLoc);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(animLoc, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out AnimRot);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimRot, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SkelMeshComp, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimSeq, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Mirrored, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(referenceLoc, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(referenceRot, paramsPtr + 48);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        animLoc = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        AnimRot = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 12);
        return;
    }

    private static BmSDK.Function __fn_GetAnimationLocalBoundsAtTime;
    public unsafe virtual BmSDK.GameObject.FBox GetAnimationLocalBoundsAtTime(BmSDK.Engine.SkeletalMeshComponent SkelMeshComp, BmSDK.Engine.AnimSequence AnimSeq, float Time)
    {
        if (__fn_GetAnimationLocalBoundsAtTime?.IsValid != true) __fn_GetAnimationLocalBoundsAtTime = this.FindFunction("GetAnimationLocalBoundsAtTime", true);
        var funcManaged = __fn_GetAnimationLocalBoundsAtTime;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SkelMeshComp, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimSeq, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Time, paramsPtr + 8);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GameObject.FBox>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_FindFreeSpot;
    public unsafe virtual bool FindFreeSpot(System.Numerics.Vector3 BoxExtent, out System.Numerics.Vector3 SpotLocation, bool bCheckActors = default)
    {
        if (__fn_FindFreeSpot?.IsValid != true) __fn_FindFreeSpot = this.FindFunction("FindFreeSpot", true);
        var funcManaged = __fn_FindFreeSpot;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BoxExtent, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out SpotLocation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpotLocation, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckActors, paramsPtr + 24);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        SpotLocation = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_CheckTargetBehindGrate;
    public unsafe virtual bool CheckTargetBehindGrate(BmSDK.BmGame.RRemoveableGrate Grate)
    {
        if (__fn_CheckTargetBehindGrate?.IsValid != true) __fn_CheckTargetBehindGrate = this.FindFunction("CheckTargetBehindGrate", true);
        var funcManaged = __fn_CheckTargetBehindGrate;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Grate, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CheckTargetAboveGrate;
    public unsafe virtual bool CheckTargetAboveGrate()
    {
        if (__fn_CheckTargetAboveGrate?.IsValid != true) __fn_CheckTargetAboveGrate = this.FindFunction("CheckTargetAboveGrate", true);
        var funcManaged = __fn_CheckTargetAboveGrate;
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

    private static BmSDK.Function __fn_CheckStealthAttackTargetNative;
    public unsafe virtual bool CheckStealthAttackTargetNative(BmSDK.BmGame.RPawnVillain Villain, float DistSqr, float AttackRadiusSqr, bool NeedsReachCheck, bool bAllowedToAttackFlooredEnemies, bool bAllowAwareEnemies, out System.Numerics.Vector3 AttackCheckPos, BmSDK.Class TakedownDamageType, float ReachCheckRadius, bool bCheckVillainInFrontLookAway, out BmSDK.Engine.Actor FractureWall, bool Debug, bool DisallowSilentTakedowns)
    {
        if (__fn_CheckStealthAttackTargetNative?.IsValid != true) __fn_CheckStealthAttackTargetNative = this.FindFunction("CheckStealthAttackTargetNative", true);
        var funcManaged = __fn_CheckStealthAttackTargetNative;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DistSqr, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackRadiusSqr, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NeedsReachCheck, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAllowedToAttackFlooredEnemies, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAllowAwareEnemies, paramsPtr + 20);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out AttackCheckPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackCheckPos, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TakedownDamageType, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ReachCheckRadius, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckVillainInFrontLookAway, paramsPtr + 44);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out FractureWall);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FractureWall, paramsPtr + 48);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Debug, paramsPtr + 52);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisallowSilentTakedowns, paramsPtr + 56);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        FractureWall = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 48);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 60);
    }

    private static BmSDK.Function __fn_FindDoubleStealthAttackTargetNative;
    public unsafe virtual void FindDoubleStealthAttackTargetNative(out System.Numerics.Vector3 AttackSearchPos, float AttackSearchRadius, float Attack2ndTargetSearchRadius, float AttackDoubleTakedownDistance, out System.Numerics.Vector3 AttackCheckPos, bool NeedsReachCheck, bool bAllowedToAttackFlooredEnemies, BmSDK.Class TakedownDamageType, out BmSDK.BmGame.RPawnVillain Villain1, out BmSDK.BmGame.RPawnVillain Villain2, out BmSDK.Engine.Actor FractureWall)
    {
        if (__fn_FindDoubleStealthAttackTargetNative?.IsValid != true) __fn_FindDoubleStealthAttackTargetNative = this.FindFunction("FindDoubleStealthAttackTargetNative", true);
        var funcManaged = __fn_FindDoubleStealthAttackTargetNative;
        byte* paramsPtr = stackalloc byte[60];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out AttackSearchPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackSearchPos, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackSearchRadius, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attack2ndTargetSearchRadius, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackDoubleTakedownDistance, paramsPtr + 20);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out AttackCheckPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackCheckPos, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NeedsReachCheck, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAllowedToAttackFlooredEnemies, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TakedownDamageType, paramsPtr + 44);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Villain1);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain1, paramsPtr + 48);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Villain2);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain2, paramsPtr + 52);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out FractureWall);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FractureWall, paramsPtr + 56);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        Villain1 = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(paramsPtr + 48);
        Villain2 = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(paramsPtr + 52);
        FractureWall = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 56);
        return;
    }

    private static BmSDK.Function __fn_FindStealthAttackTargetNative;
    public unsafe virtual BmSDK.BmGame.RPawnVillain FindStealthAttackTargetNative(out System.Numerics.Vector3 AttackSearchPos, float AttackSearchRadius, out System.Numerics.Vector3 AttackCheckPos, bool NeedsReachCheck, bool bAllowedToAttackFlooredEnemies, BmSDK.Class TakedownDamageType, bool bCheckForInterrogation, out BmSDK.Engine.Actor FractureWall)
    {
        if (__fn_FindStealthAttackTargetNative?.IsValid != true) __fn_FindStealthAttackTargetNative = this.FindFunction("FindStealthAttackTargetNative", true);
        var funcManaged = __fn_FindStealthAttackTargetNative;
        byte* paramsPtr = stackalloc byte[52];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out AttackSearchPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackSearchPos, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackSearchRadius, paramsPtr + 12);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out AttackCheckPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackCheckPos, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NeedsReachCheck, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAllowedToAttackFlooredEnemies, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TakedownDamageType, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckForInterrogation, paramsPtr + 40);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out FractureWall);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FractureWall, paramsPtr + 44);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        FractureWall = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 44);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(paramsPtr + 48);
    }

    private static BmSDK.Function __fn_GetFractureWallBase;
    public unsafe virtual void GetFractureWallBase(BmSDK.BmGame.RFractureWallBase Wall, out System.Numerics.Vector3 PointA, out System.Numerics.Vector3 PointB)
    {
        if (__fn_GetFractureWallBase?.IsValid != true) __fn_GetFractureWallBase = this.FindFunction("GetFractureWallBase", true);
        var funcManaged = __fn_GetFractureWallBase;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Wall, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PointA);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PointA, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out PointB);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PointB, paramsPtr + 16);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        PointA = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
        PointB = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 16);
        return;
    }

    private static BmSDK.FName __name_UpdateStealthAttackTarget;
    public unsafe virtual void UpdateStealthAttackTarget()
    {
        if (__name_UpdateStealthAttackTarget.Index == 0) __name_UpdateStealthAttackTarget = new("UpdateStealthAttackTarget");
        var funcManaged = this.FindFunction(__name_UpdateStealthAttackTarget, false);
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FinalFilterOutStealthAttackTargets;
    public unsafe virtual void FinalFilterOutStealthAttackTargets(out BmSDK.BmGame.RPawnVillain Target1, out BmSDK.BmGame.RPawnVillain Target2)
    {
        if (__name_FinalFilterOutStealthAttackTargets.Index == 0) __name_FinalFilterOutStealthAttackTargets = new("FinalFilterOutStealthAttackTargets");
        var funcManaged = this.FindFunction(__name_FinalFilterOutStealthAttackTargets, false);
        byte* paramsPtr = stackalloc byte[8];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Target1);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Target1, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Target2);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Target2, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Target1 = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(paramsPtr + 0);
        Target2 = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(paramsPtr + 4);
        return;
    }

    private static BmSDK.FName __name_GetAllowFloorTakedown;
    public unsafe virtual bool GetAllowFloorTakedown()
    {
        if (__name_GetAllowFloorTakedown.Index == 0) __name_GetAllowFloorTakedown = new("GetAllowFloorTakedown");
        var funcManaged = this.FindFunction(__name_GetAllowFloorTakedown, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ActivateCapeTargetEffect;
    public unsafe virtual void ActivateCapeTargetEffect(BmSDK.BmGame.RBMPawnAIAnim NewTarget)
    {
        if (__name_ActivateCapeTargetEffect.Index == 0) __name_ActivateCapeTargetEffect = new("ActivateCapeTargetEffect");
        var funcManaged = this.FindFunction(__name_ActivateCapeTargetEffect, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTarget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AllowDoubleStealthAttack;
    public unsafe virtual bool AllowDoubleStealthAttack()
    {
        if (__name_AllowDoubleStealthAttack.Index == 0) __name_AllowDoubleStealthAttack = new("AllowDoubleStealthAttack");
        var funcManaged = this.FindFunction(__name_AllowDoubleStealthAttack, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_AllowStealthAttack;
    public unsafe virtual bool AllowStealthAttack()
    {
        if (__name_AllowStealthAttack.Index == 0) __name_AllowStealthAttack = new("AllowStealthAttack");
        var funcManaged = this.FindFunction(__name_AllowStealthAttack, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetAttackNeedsReachCheck;
    public unsafe virtual bool GetAttackNeedsReachCheck()
    {
        if (__name_GetAttackNeedsReachCheck.Index == 0) __name_GetAttackNeedsReachCheck = new("GetAttackNeedsReachCheck");
        var funcManaged = this.FindFunction(__name_GetAttackNeedsReachCheck, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetAttackTestLocation;
    public unsafe virtual System.Numerics.Vector3 GetAttackTestLocation()
    {
        if (__name_GetAttackTestLocation.Index == 0) __name_GetAttackTestLocation = new("GetAttackTestLocation");
        var funcManaged = this.FindFunction(__name_GetAttackTestLocation, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetAttackDoubleTakedownDistance;
    public unsafe virtual float GetAttackDoubleTakedownDistance()
    {
        if (__name_GetAttackDoubleTakedownDistance.Index == 0) __name_GetAttackDoubleTakedownDistance = new("GetAttackDoubleTakedownDistance");
        var funcManaged = this.FindFunction(__name_GetAttackDoubleTakedownDistance, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetSecondTargetAttackRadius;
    public unsafe virtual float GetSecondTargetAttackRadius()
    {
        if (__name_GetSecondTargetAttackRadius.Index == 0) __name_GetSecondTargetAttackRadius = new("GetSecondTargetAttackRadius");
        var funcManaged = this.FindFunction(__name_GetSecondTargetAttackRadius, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetAttackRadius;
    public unsafe virtual float GetAttackRadius()
    {
        if (__name_GetAttackRadius.Index == 0) __name_GetAttackRadius = new("GetAttackRadius");
        var funcManaged = this.FindFunction(__name_GetAttackRadius, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetDoubleAttackLocation;
    public unsafe virtual System.Numerics.Vector3 GetDoubleAttackLocation()
    {
        if (__name_GetDoubleAttackLocation.Index == 0) __name_GetDoubleAttackLocation = new("GetDoubleAttackLocation");
        var funcManaged = this.FindFunction(__name_GetDoubleAttackLocation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetAttackLocation;
    public unsafe virtual System.Numerics.Vector3 GetAttackLocation()
    {
        if (__name_GetAttackLocation.Index == 0) __name_GetAttackLocation = new("GetAttackLocation");
        var funcManaged = this.FindFunction(__name_GetAttackLocation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CancelGadget;
    public unsafe virtual void CancelGadget()
    {
        if (__name_CancelGadget.Index == 0) __name_CancelGadget = new("CancelGadget");
        var funcManaged = this.FindFunction(__name_CancelGadget, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnPlayerHasBeenMoved;
    public unsafe override void OnPlayerHasBeenMoved()
    {
        if (__name_OnPlayerHasBeenMoved.Index == 0) __name_OnPlayerHasBeenMoved = new("OnPlayerHasBeenMoved");
        var funcManaged = this.FindFunction(__name_OnPlayerHasBeenMoved, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReplicateTeleport;
    public unsafe virtual void ReplicateTeleport(System.Numerics.Vector3 NewLocation, BmSDK.Rotator NewRotation)
    {
        if (__fn_ReplicateTeleport?.IsValid != true) __fn_ReplicateTeleport = this.FindFunction("ReplicateTeleport", true);
        var funcManaged = __fn_ReplicateTeleport;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewRotation, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnTeleport;
    public unsafe override void OnTeleport(BmSDK.Engine.SeqAct_Teleport Action)
    {
        if (__name_OnTeleport.Index == 0) __name_OnTeleport = new("OnTeleport");
        var funcManaged = this.FindFunction(__name_OnTeleport, false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeechCombined;
    public unsafe virtual void PlaySpeechCombined(BmSDK.BmGame.RSeqAct_PlaySpeechCombined SpeechAction)
    {
        if (__fn_PlaySpeechCombined?.IsValid != true) __fn_PlaySpeechCombined = this.FindFunction("PlaySpeechCombined", true);
        var funcManaged = __fn_PlaySpeechCombined;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnPlaySpeech;
    public unsafe virtual void OnPlaySpeech(BmSDK.BmGame.RBMSeqAct_PlaySpeech SpeechAction)
    {
        if (__fn_OnPlaySpeech?.IsValid != true) __fn_OnPlaySpeech = this.FindFunction("OnPlaySpeech", true);
        var funcManaged = __fn_OnPlaySpeech;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetDialogueManager;
    public unsafe virtual BmSDK.BmGame.RDialogueManager GetDialogueManager()
    {
        if (__fn_GetDialogueManager?.IsValid != true) __fn_GetDialogueManager = this.FindFunction("GetDialogueManager", true);
        var funcManaged = __fn_GetDialogueManager;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDialogueManager>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PlaySpeechGeneric;
    public unsafe virtual void PlaySpeechGeneric(BmSDK.Engine.RDialogueLine Cue, bool bInterruptCurrentSpeech, BmSDK.BmGame.RSeqAct_PlaySpeechBase SpeechAction)
    {
        if (__fn_PlaySpeechGeneric?.IsValid != true) __fn_PlaySpeechGeneric = this.FindFunction("PlaySpeechGeneric", true);
        var funcManaged = __fn_PlaySpeechGeneric;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Cue, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInterruptCurrentSpeech, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechAction, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnAwardXP;
    public unsafe virtual void OnAwardXP(BmSDK.BmGame.RSeqAct_AwardXP Action)
    {
        if (__fn_OnAwardXP?.IsValid != true) __fn_OnAwardXP = this.FindFunction("OnAwardXP", true);
        var funcManaged = __fn_OnAwardXP;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LevelUp;
    public unsafe virtual void LevelUp()
    {
        if (__fn_LevelUp?.IsValid != true) __fn_LevelUp = this.FindFunction("LevelUp", true);
        var funcManaged = __fn_LevelUp;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheckWhetherLevelupAllowed;
    public unsafe virtual bool CheckWhetherLevelupAllowed()
    {
        if (__name_CheckWhetherLevelupAllowed.Index == 0) __name_CheckWhetherLevelupAllowed = new("CheckWhetherLevelupAllowed");
        var funcManaged = this.FindFunction(__name_CheckWhetherLevelupAllowed, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetNumberCurrentlyAvailableUpgrades;
    public unsafe virtual int GetNumberCurrentlyAvailableUpgrades()
    {
        if (__name_GetNumberCurrentlyAvailableUpgrades.Index == 0) __name_GetNumberCurrentlyAvailableUpgrades = new("GetNumberCurrentlyAvailableUpgrades");
        var funcManaged = this.FindFunction(__name_GetNumberCurrentlyAvailableUpgrades, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CountTotalNeededWayneTechPoints;
    public unsafe virtual void CountTotalNeededWayneTechPoints(out int Total, out int TotalBatman, out int TotalCatwoman)
    {
        if (__fn_CountTotalNeededWayneTechPoints?.IsValid != true) __fn_CountTotalNeededWayneTechPoints = this.FindFunction("CountTotalNeededWayneTechPoints", true);
        var funcManaged = __fn_CountTotalNeededWayneTechPoints;
        byte* paramsPtr = stackalloc byte[24];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Total);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Total, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out TotalBatman);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TotalBatman, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out TotalCatwoman);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TotalCatwoman, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Total = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        TotalBatman = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
        TotalCatwoman = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
        return;
    }

    private static BmSDK.Function __fn_LevelUpImminent;
    public unsafe virtual void LevelUpImminent()
    {
        if (__fn_LevelUpImminent?.IsValid != true) __fn_LevelUpImminent = this.FindFunction("LevelUpImminent", true);
        var funcManaged = __fn_LevelUpImminent;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipGelSpray;
    public unsafe virtual void UnequipGelSpray()
    {
        if (__fn_UnequipGelSpray?.IsValid != true) __fn_UnequipGelSpray = this.FindFunction("UnequipGelSpray", true);
        var funcManaged = __fn_UnequipGelSpray;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipGelSpray;
    public unsafe virtual void EquipGelSpray()
    {
        if (__fn_EquipGelSpray?.IsValid != true) __fn_EquipGelSpray = this.FindFunction("EquipGelSpray", true);
        var funcManaged = __fn_EquipGelSpray;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReleaseBatTrackers;
    public unsafe virtual void ReleaseBatTrackers()
    {
        if (__name_ReleaseBatTrackers.Index == 0) __name_ReleaseBatTrackers = new("ReleaseBatTrackers");
        var funcManaged = this.FindFunction(__name_ReleaseBatTrackers, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ThrowSword;
    public unsafe virtual void ThrowSword()
    {
        if (__fn_ThrowSword?.IsValid != true) __fn_ThrowSword = this.FindFunction("ThrowSword", true);
        var funcManaged = __fn_ThrowSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ThrowBatarangLHand;
    public unsafe virtual void ThrowBatarangLHand()
    {
        if (__fn_ThrowBatarangLHand?.IsValid != true) __fn_ThrowBatarangLHand = this.FindFunction("ThrowBatarangLHand", true);
        var funcManaged = __fn_ThrowBatarangLHand;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ThrowBatarang;
    public unsafe virtual void ThrowBatarang()
    {
        if (__fn_ThrowBatarang?.IsValid != true) __fn_ThrowBatarang = this.FindFunction("ThrowBatarang", true);
        var funcManaged = __fn_ThrowBatarang;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipJammerGadget;
    public unsafe virtual void UnequipJammerGadget()
    {
        if (__fn_UnequipJammerGadget?.IsValid != true) __fn_UnequipJammerGadget = this.FindFunction("UnequipJammerGadget", true);
        var funcManaged = __fn_UnequipJammerGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipJammerGadget;
    public unsafe virtual void EquipJammerGadget()
    {
        if (__fn_EquipJammerGadget?.IsValid != true) __fn_EquipJammerGadget = this.FindFunction("EquipJammerGadget", true);
        var funcManaged = __fn_EquipJammerGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipFreezeJammer;
    public unsafe virtual void UnequipFreezeJammer()
    {
        if (__fn_UnequipFreezeJammer?.IsValid != true) __fn_UnequipFreezeJammer = this.FindFunction("UnequipFreezeJammer", true);
        var funcManaged = __fn_UnequipFreezeJammer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipFreezeJammer;
    public unsafe virtual void EquipFreezeJammer()
    {
        if (__fn_EquipFreezeJammer?.IsValid != true) __fn_EquipFreezeJammer = this.FindFunction("EquipFreezeJammer", true);
        var funcManaged = __fn_EquipFreezeJammer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipFreezeBlast;
    public unsafe virtual void UnequipFreezeBlast()
    {
        if (__fn_UnequipFreezeBlast?.IsValid != true) __fn_UnequipFreezeBlast = this.FindFunction("UnequipFreezeBlast", true);
        var funcManaged = __fn_UnequipFreezeBlast;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipFreezeBlast;
    public unsafe virtual void EquipFreezeBlast()
    {
        if (__fn_EquipFreezeBlast?.IsValid != true) __fn_EquipFreezeBlast = this.FindFunction("EquipFreezeBlast", true);
        var funcManaged = __fn_EquipFreezeBlast;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipMagneticBlast;
    public unsafe virtual void UnequipMagneticBlast()
    {
        if (__fn_UnequipMagneticBlast?.IsValid != true) __fn_UnequipMagneticBlast = this.FindFunction("UnequipMagneticBlast", true);
        var funcManaged = __fn_UnequipMagneticBlast;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipMagneticBlast;
    public unsafe virtual void EquipMagneticBlast()
    {
        if (__fn_EquipMagneticBlast?.IsValid != true) __fn_EquipMagneticBlast = this.FindFunction("EquipMagneticBlast", true);
        var funcManaged = __fn_EquipMagneticBlast;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipResonator;
    public unsafe virtual void UnequipResonator()
    {
        if (__fn_UnequipResonator?.IsValid != true) __fn_UnequipResonator = this.FindFunction("UnequipResonator", true);
        var funcManaged = __fn_UnequipResonator;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipResonator;
    public unsafe virtual void EquipResonator()
    {
        if (__fn_EquipResonator?.IsValid != true) __fn_EquipResonator = this.FindFunction("EquipResonator", true);
        var funcManaged = __fn_EquipResonator;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipSword;
    public unsafe virtual void UnequipSword()
    {
        if (__fn_UnequipSword?.IsValid != true) __fn_UnequipSword = this.FindFunction("UnequipSword", true);
        var funcManaged = __fn_UnequipSword;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipSword;
    public unsafe virtual void EquipSword()
    {
        if (__fn_EquipSword?.IsValid != true) __fn_EquipSword = this.FindFunction("EquipSword", true);
        var funcManaged = __fn_EquipSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipBatarang;
    public unsafe virtual void UnequipBatarang()
    {
        if (__fn_UnequipBatarang?.IsValid != true) __fn_UnequipBatarang = this.FindFunction("UnequipBatarang", true);
        var funcManaged = __fn_UnequipBatarang;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipBatarangLHand;
    public unsafe virtual void EquipBatarangLHand()
    {
        if (__fn_EquipBatarangLHand?.IsValid != true) __fn_EquipBatarangLHand = this.FindFunction("EquipBatarangLHand", true);
        var funcManaged = __fn_EquipBatarangLHand;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipBatarang;
    public unsafe virtual void EquipBatarang()
    {
        if (__fn_EquipBatarang?.IsValid != true) __fn_EquipBatarang = this.FindFunction("EquipBatarang", true);
        var funcManaged = __fn_EquipBatarang;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipHarpoonGun;
    public unsafe virtual void UnequipHarpoonGun()
    {
        if (__fn_UnequipHarpoonGun?.IsValid != true) __fn_UnequipHarpoonGun = this.FindFunction("UnequipHarpoonGun", true);
        var funcManaged = __fn_UnequipHarpoonGun;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipHarpoonGun;
    public unsafe virtual void EquipHarpoonGun()
    {
        if (__fn_EquipHarpoonGun?.IsValid != true) __fn_EquipHarpoonGun = this.FindFunction("EquipHarpoonGun", true);
        var funcManaged = __fn_EquipHarpoonGun;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipGadget;
    public unsafe virtual void UnequipGadget()
    {
        if (__fn_UnequipGadget?.IsValid != true) __fn_UnequipGadget = this.FindFunction("UnequipGadget", true);
        var funcManaged = __fn_UnequipGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipGadget;
    public unsafe virtual void EquipGadget()
    {
        if (__fn_EquipGadget?.IsValid != true) __fn_EquipGadget = this.FindFunction("EquipGadget", true);
        var funcManaged = __fn_EquipGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UnequipExplodingGoo;
    public unsafe virtual void UnequipExplodingGoo()
    {
        if (__name_UnequipExplodingGoo.Index == 0) __name_UnequipExplodingGoo = new("UnequipExplodingGoo");
        var funcManaged = this.FindFunction(__name_UnequipExplodingGoo, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EquipExplodingGoo;
    public unsafe virtual void EquipExplodingGoo()
    {
        if (__name_EquipExplodingGoo.Index == 0) __name_EquipExplodingGoo = new("EquipExplodingGoo");
        var funcManaged = this.FindFunction(__name_EquipExplodingGoo, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnequipGrappleGun;
    public unsafe virtual void UnequipGrappleGun()
    {
        if (__fn_UnequipGrappleGun?.IsValid != true) __fn_UnequipGrappleGun = this.FindFunction("UnequipGrappleGun", true);
        var funcManaged = __fn_UnequipGrappleGun;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EquipGrappleGun;
    public unsafe virtual void EquipGrappleGun()
    {
        if (__fn_EquipGrappleGun?.IsValid != true) __fn_EquipGrappleGun = this.FindFunction("EquipGrappleGun", true);
        var funcManaged = __fn_EquipGrappleGun;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableTunnelGrates;
    public unsafe virtual void EnableTunnelGrates()
    {
        if (__fn_EnableTunnelGrates?.IsValid != true) __fn_EnableTunnelGrates = this.FindFunction("EnableTunnelGrates", true);
        var funcManaged = __fn_EnableTunnelGrates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableTunnelGrates;
    public unsafe virtual void DisableTunnelGrates(float DisableTime = default)
    {
        if (__fn_DisableTunnelGrates?.IsValid != true) __fn_DisableTunnelGrates = this.FindFunction("DisableTunnelGrates", true);
        var funcManaged = __fn_DisableTunnelGrates;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisableTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableLedgeGrab;
    public unsafe virtual void EnableLedgeGrab()
    {
        if (__fn_EnableLedgeGrab?.IsValid != true) __fn_EnableLedgeGrab = this.FindFunction("EnableLedgeGrab", true);
        var funcManaged = __fn_EnableLedgeGrab;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableLedgeGrab;
    public unsafe virtual void DisableLedgeGrab(float DisableTime = default)
    {
        if (__fn_DisableLedgeGrab?.IsValid != true) __fn_DisableLedgeGrab = this.FindFunction("DisableLedgeGrab", true);
        var funcManaged = __fn_DisableLedgeGrab;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisableTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableCapeGlide;
    public unsafe virtual void EnableCapeGlide()
    {
        if (__fn_EnableCapeGlide?.IsValid != true) __fn_EnableCapeGlide = this.FindFunction("EnableCapeGlide", true);
        var funcManaged = __fn_EnableCapeGlide;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableCapeGlide;
    public unsafe virtual void DisableCapeGlide(float DisableTime = default)
    {
        if (__fn_DisableCapeGlide?.IsValid != true) __fn_DisableCapeGlide = this.FindFunction("DisableCapeGlide", true);
        var funcManaged = __fn_DisableCapeGlide;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DisableTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ProcessViewRotation;
    public unsafe override void ProcessViewRotation(float DeltaTime, out BmSDK.Rotator out_ViewRotation, BmSDK.Rotator DeltaRot)
    {
        if (__name_ProcessViewRotation.Index == 0) __name_ProcessViewRotation = new("ProcessViewRotation");
        var funcManaged = this.FindFunction(__name_ProcessViewRotation, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_ViewRotation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_ViewRotation, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaRot, paramsPtr + 16);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        out_ViewRotation = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_UpdateControllerRotationFast;
    public unsafe virtual void UpdateControllerRotationFast(float DeltaTime, out System.Numerics.Vector3 MoveDirection)
    {
        if (__fn_UpdateControllerRotationFast?.IsValid != true) __fn_UpdateControllerRotationFast = this.FindFunction("UpdateControllerRotationFast", true);
        var funcManaged = __fn_UpdateControllerRotationFast;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MoveDirection);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDirection, paramsPtr + 4);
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

    private static BmSDK.FName __name_UpdateControllerRotation;
    public unsafe virtual void UpdateControllerRotation(float DeltaTime, System.Numerics.Vector3 MoveDirection)
    {
        if (__name_UpdateControllerRotation.Index == 0) __name_UpdateControllerRotation = new("UpdateControllerRotation");
        var funcManaged = this.FindFunction(__name_UpdateControllerRotation, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDirection, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebounceButtons;
    public unsafe virtual void DebounceButtons()
    {
        if (__fn_DebounceButtons?.IsValid != true) __fn_DebounceButtons = this.FindFunction("DebounceButtons", true);
        var funcManaged = __fn_DebounceButtons;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CoverReleased;
    public unsafe virtual void CoverReleased()
    {
        if (__fn_CoverReleased?.IsValid != true) __fn_CoverReleased = this.FindFunction("CoverReleased", true);
        var funcManaged = __fn_CoverReleased;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CoverPressed;
    public unsafe virtual void CoverPressed()
    {
        if (__name_CoverPressed.Index == 0) __name_CoverPressed = new("CoverPressed");
        var funcManaged = this.FindFunction(__name_CoverPressed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GrabReleased;
    public unsafe virtual void GrabReleased()
    {
        if (__name_GrabReleased.Index == 0) __name_GrabReleased = new("GrabReleased");
        var funcManaged = this.FindFunction(__name_GrabReleased, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerGroundTakedown;
    public unsafe virtual bool TriggerGroundTakedown(bool bOverrideCurrentMove = default)
    {
        if (__name_TriggerGroundTakedown.Index == 0) __name_TriggerGroundTakedown = new("TriggerGroundTakedown");
        var funcManaged = this.FindFunction(__name_TriggerGroundTakedown, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOverrideCurrentMove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_DoubleTapGrabTimeout;
    public unsafe virtual void DoubleTapGrabTimeout()
    {
        if (__name_DoubleTapGrabTimeout.Index == 0) __name_DoubleTapGrabTimeout = new("DoubleTapGrabTimeout");
        var funcManaged = this.FindFunction(__name_DoubleTapGrabTimeout, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GrabPressed;
    public unsafe virtual void GrabPressed()
    {
        if (__name_GrabPressed.Index == 0) __name_GrabPressed = new("GrabPressed");
        var funcManaged = this.FindFunction(__name_GrabPressed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetMovementAxes;
    public unsafe virtual void GetMovementAxes(out System.Numerics.Vector3 X, out System.Numerics.Vector3 Y, out System.Numerics.Vector3 Z)
    {
        if (__name_GetMovementAxes.Index == 0) __name_GetMovementAxes = new("GetMovementAxes");
        var funcManaged = this.FindFunction(__name_GetMovementAxes, false);
        byte* paramsPtr = stackalloc byte[36];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out X);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(X, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Y);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Y, paramsPtr + 12);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Z);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Z, paramsPtr + 24);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        X = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        Y = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
        Z = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 24);
        return;
    }

    private static BmSDK.FName __name_AerialStealthAttack;
    public unsafe virtual void AerialStealthAttack(BmSDK.Engine.Actor AttackTarget)
    {
        if (__name_AerialStealthAttack.Index == 0) __name_AerialStealthAttack = new("AerialStealthAttack");
        var funcManaged = this.FindFunction(__name_AerialStealthAttack, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackTarget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopDialogueCamera;
    public unsafe virtual void StopDialogueCamera(bool bRevertCamera = default, float BlendTime = default)
    {
        if (__fn_StopDialogueCamera?.IsValid != true) __fn_StopDialogueCamera = this.FindFunction("StopDialogueCamera", true);
        var funcManaged = __fn_StopDialogueCamera;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRevertCamera, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BlendTime, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopSilentPredatorCamera;
    public unsafe virtual void StopSilentPredatorCamera(bool bRevertCamera = default)
    {
        if (__fn_StopSilentPredatorCamera?.IsValid != true) __fn_StopSilentPredatorCamera = this.FindFunction("StopSilentPredatorCamera", true);
        var funcManaged = __fn_StopSilentPredatorCamera;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRevertCamera, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CancelSilentPredatorCamera;
    public unsafe virtual void CancelSilentPredatorCamera()
    {
        if (__fn_CancelSilentPredatorCamera?.IsValid != true) __fn_CancelSilentPredatorCamera = this.FindFunction("CancelSilentPredatorCamera", true);
        var funcManaged = __fn_CancelSilentPredatorCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ToggleSilentPredatorCamera;
    public unsafe virtual void ToggleSilentPredatorCamera()
    {
        if (__name_ToggleSilentPredatorCamera.Index == 0) __name_ToggleSilentPredatorCamera = new("ToggleSilentPredatorCamera");
        var funcManaged = this.FindFunction(__name_ToggleSilentPredatorCamera, false);
        byte* paramsPtr = stackalloc byte[100];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnForceCrouch;
    public unsafe virtual void UnForceCrouch()
    {
        if (__fn_UnForceCrouch?.IsValid != true) __fn_UnForceCrouch = this.FindFunction("UnForceCrouch", true);
        var funcManaged = __fn_UnForceCrouch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyBlendToInGameCinematicCam;
    public unsafe virtual void NotifyBlendToInGameCinematicCam()
    {
        if (__fn_NotifyBlendToInGameCinematicCam?.IsValid != true) __fn_NotifyBlendToInGameCinematicCam = this.FindFunction("NotifyBlendToInGameCinematicCam", true);
        var funcManaged = __fn_NotifyBlendToInGameCinematicCam;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetCinematicMode;
    public unsafe override void SetCinematicMode(bool bInCinematicMode, bool bHidePlayer, bool bAffectsHUD, bool bAffectsMovement, bool bAffectsTurning, bool bAffectsButtons, bool bCheckMovieFinishedForPause)
    {
        if (__name_SetCinematicMode.Index == 0) __name_SetCinematicMode = new("SetCinematicMode");
        var funcManaged = this.FindFunction(__name_SetCinematicMode, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInCinematicMode, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bHidePlayer, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsHUD, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsMovement, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsTurning, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAffectsButtons, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckMovieFinishedForPause, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartCutsceneCamera;
    public unsafe virtual void StartCutsceneCamera()
    {
        if (__fn_StartCutsceneCamera?.IsValid != true) __fn_StartCutsceneCamera = this.FindFunction("StartCutsceneCamera", true);
        var funcManaged = __fn_StartCutsceneCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerRequestHitVillainByWhip;
    public unsafe virtual void ServerRequestHitVillainByWhip(BmSDK.BmGame.RPawnVillain Villain, int Damage, BmSDK.Engine.Controller InstigatedBy, System.Numerics.Vector3 HitLocation, System.Numerics.Vector3 Momentum, BmSDK.Class DamageType, BmSDK.FName BoneName, BmSDK.FName BoneName2)
    {
        if (__fn_ServerRequestHitVillainByWhip?.IsValid != true) __fn_ServerRequestHitVillainByWhip = this.FindFunction("ServerRequestHitVillainByWhip", true);
        var funcManaged = __fn_ServerRequestHitVillainByWhip;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Damage, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InstigatedBy, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Momentum, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BoneName, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BoneName2, paramsPtr + 48);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerRequestMulticastDamagedBy;
    public unsafe virtual void ServerRequestMulticastDamagedBy(BmSDK.BmGame.RPawnVillain Villain, BmSDK.BmGame.RPawnCombat.FDamageInfo Info)
    {
        if (__fn_ServerRequestMulticastDamagedBy?.IsValid != true) __fn_ServerRequestMulticastDamagedBy = this.FindFunction("ServerRequestMulticastDamagedBy", true);
        var funcManaged = __fn_ServerRequestMulticastDamagedBy;
        byte* paramsPtr = stackalloc byte[248];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Info, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TryToStartCombatTakeDown;
    public unsafe virtual bool TryToStartCombatTakeDown()
    {
        if (__name_TryToStartCombatTakeDown.Index == 0) __name_TryToStartCombatTakeDown = new("TryToStartCombatTakeDown");
        var funcManaged = this.FindFunction(__name_TryToStartCombatTakeDown, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_RejectStealthTakeDown;
    public unsafe virtual void RejectStealthTakeDown()
    {
        if (__name_RejectStealthTakeDown.Index == 0) __name_RejectStealthTakeDown = new("RejectStealthTakeDown");
        var funcManaged = this.FindFunction(__name_RejectStealthTakeDown, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ConfirmStealthTakeDown;
    public unsafe virtual void ConfirmStealthTakeDown(BmSDK.BmGame.RPlayerController.FPlayerTakedownInfo Info, BmSDK.BmGame.RPawnVillain Villain, BmSDK.BmGame.RPawnVillain Villain2, BmSDK.Class TakeDownClass, System.Numerics.Vector3 RootPos, BmSDK.Rotator RootRot, int RandomChoice, bool bNotFirstStage = default)
    {
        if (__fn_ConfirmStealthTakeDown?.IsValid != true) __fn_ConfirmStealthTakeDown = this.FindFunction("ConfirmStealthTakeDown", true);
        var funcManaged = __fn_ConfirmStealthTakeDown;
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Info, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain2, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TakeDownClass, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RootPos, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RootRot, paramsPtr + 48);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RandomChoice, paramsPtr + 60);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNotFirstStage, paramsPtr + 64);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerDoStealthTakeDown;
    public unsafe virtual void ServerDoStealthTakeDown(BmSDK.BmGame.RPlayerController.FPlayerTakedownInfo Info, BmSDK.BmGame.RPawnVillain Villain, BmSDK.BmGame.RPawnVillain Villain2, float AttackRadiusSqr, float DoubleAttackRadiusSqr, bool NeedsReachCheck, bool bAllowedToAttackFlooredEnemies, System.Numerics.Vector3 AttackCheckPos, BmSDK.FName ClientStateName, bool bCrouchPressed, BmSDK.Class TakedownDamageType)
    {
        if (__fn_ServerDoStealthTakeDown?.IsValid != true) __fn_ServerDoStealthTakeDown = this.FindFunction("ServerDoStealthTakeDown", true);
        var funcManaged = __fn_ServerDoStealthTakeDown;
        byte* paramsPtr = stackalloc byte[96];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Info, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain2, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackRadiusSqr, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DoubleAttackRadiusSqr, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NeedsReachCheck, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAllowedToAttackFlooredEnemies, paramsPtr + 44);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AttackCheckPos, paramsPtr + 48);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClientStateName, paramsPtr + 60);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCrouchPressed, paramsPtr + 68);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TakedownDamageType, paramsPtr + 72);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetTakedownDamageType;
    public unsafe virtual BmSDK.Class GetTakedownDamageType()
    {
        if (__name_GetTakedownDamageType.Index == 0) __name_GetTakedownDamageType = new("GetTakedownDamageType");
        var funcManaged = this.FindFunction(__name_GetTakedownDamageType, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClientDoStealthTakeDown;
    public unsafe virtual void ClientDoStealthTakeDown(BmSDK.BmGame.RPlayerController.FPlayerTakedownInfo Info, BmSDK.BmGame.RPawnVillain Villain, BmSDK.BmGame.RPawnVillain Villain2, bool bCrouchPressed)
    {
        if (__fn_ClientDoStealthTakeDown?.IsValid != true) __fn_ClientDoStealthTakeDown = this.FindFunction("ClientDoStealthTakeDown", true);
        var funcManaged = __fn_ClientDoStealthTakeDown;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Info, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Villain2, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCrouchPressed, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerInterrogationMove;
    public unsafe virtual void TriggerInterrogationMove(BmSDK.BmGame.RPawnVillain Target, BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator Loc)
    {
        if (__fn_TriggerInterrogationMove?.IsValid != true) __fn_TriggerInterrogationMove = this.FindFunction("TriggerInterrogationMove", true);
        var funcManaged = __fn_TriggerInterrogationMove;
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Target, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryTriggerInterrogation;
    public unsafe virtual bool TryTriggerInterrogation()
    {
        if (__fn_TryTriggerInterrogation?.IsValid != true) __fn_TryTriggerInterrogation = this.FindFunction("TryTriggerInterrogation", true);
        var funcManaged = __fn_TryTriggerInterrogation;
        byte* paramsPtr = stackalloc byte[121];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsInterrogationLoaded;
    public unsafe virtual bool IsInterrogationLoaded()
    {
        if (__fn_IsInterrogationLoaded?.IsValid != true) __fn_IsInterrogationLoaded = this.FindFunction("IsInterrogationLoaded", true);
        var funcManaged = __fn_IsInterrogationLoaded;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsSafeToInterrogate;
    public unsafe virtual bool IsSafeToInterrogate()
    {
        if (__fn_IsSafeToInterrogate?.IsValid != true) __fn_IsSafeToInterrogate = this.FindFunction("IsSafeToInterrogate", true);
        var funcManaged = __fn_IsSafeToInterrogate;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AreAnyCombatPawnsBlockingInterrogation;
    public unsafe virtual bool AreAnyCombatPawnsBlockingInterrogation(out BmSDK.BmGame.RPawnVillain ClosestPawn)
    {
        if (__fn_AreAnyCombatPawnsBlockingInterrogation?.IsValid != true) __fn_AreAnyCombatPawnsBlockingInterrogation = this.FindFunction("AreAnyCombatPawnsBlockingInterrogation", true);
        var funcManaged = __fn_AreAnyCombatPawnsBlockingInterrogation;
        byte* paramsPtr = stackalloc byte[28];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ClosestPawn);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClosestPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ClosestPawn = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_UpdateInterrogatablePredatorThug;
    public unsafe virtual void UpdateInterrogatablePredatorThug()
    {
        if (__fn_UpdateInterrogatablePredatorThug?.IsValid != true) __fn_UpdateInterrogatablePredatorThug = this.FindFunction("UpdateInterrogatablePredatorThug", true);
        var funcManaged = __fn_UpdateInterrogatablePredatorThug;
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

    private static BmSDK.Function __fn_FindClosestPawnFromList;
    public unsafe virtual bool FindClosestPawnFromList(BmSDK.TArray<BmSDK.BmGame.RPawnVillain> TestPawnList, out float ClosestDist, out BmSDK.BmGame.RPawnVillain ClosestPawn)
    {
        if (__fn_FindClosestPawnFromList?.IsValid != true) __fn_FindClosestPawnFromList = this.FindFunction("FindClosestPawnFromList", true);
        var funcManaged = __fn_FindClosestPawnFromList;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawnList, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ClosestDist);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClosestDist, paramsPtr + 12);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ClosestPawn);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClosestPawn, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ClosestDist = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 12);
        ClosestPawn = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(paramsPtr + 16);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_IsValidInterrogationContext;
    public unsafe virtual bool IsValidInterrogationContext()
    {
        if (__fn_IsValidInterrogationContext?.IsValid != true) __fn_IsValidInterrogationContext = this.FindFunction("IsValidInterrogationContext", true);
        var funcManaged = __fn_IsValidInterrogationContext;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetCM;
    public unsafe virtual BmSDK.BmGame.RBMCombatManager GetCM()
    {
        if (__name_GetCM.Index == 0) __name_GetCM = new("GetCM");
        var funcManaged = this.FindFunction(__name_GetCM, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMCombatManager>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TriggerStealthTakeDown;
    public unsafe virtual bool TriggerStealthTakeDown(BmSDK.BmGame.RPawnVillain Victim, BmSDK.BmGame.RPawnVillain Victim2)
    {
        if (__fn_TriggerStealthTakeDown?.IsValid != true) __fn_TriggerStealthTakeDown = this.FindFunction("TriggerStealthTakeDown", true);
        var funcManaged = __fn_TriggerStealthTakeDown;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim2, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_GetTakedownInfo;
    public unsafe virtual BmSDK.BmGame.RPlayerController.FPlayerTakedownInfo GetTakedownInfo()
    {
        if (__fn_GetTakedownInfo?.IsValid != true) __fn_GetTakedownInfo = this.FindFunction("GetTakedownInfo", true);
        var funcManaged = __fn_GetTakedownInfo;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.FPlayerTakedownInfo>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TryPickPocket;
    public unsafe virtual bool TryPickPocket(BmSDK.BmGame.RPawnVillain Victim)
    {
        if (__fn_TryPickPocket?.IsValid != true) __fn_TryPickPocket = this.FindFunction("TryPickPocket", true);
        var funcManaged = __fn_TryPickPocket;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_TryToStartStealthTakeDown;
    public unsafe virtual bool TryToStartStealthTakeDown(BmSDK.BmGame.RPlayerController.FPlayerTakedownInfo Info, BmSDK.BmGame.RPawnVillain Victim, BmSDK.BmGame.RPawnVillain Victim2, bool bCrouchPressed, BmSDK.FName StateName = default)
    {
        if (__name_TryToStartStealthTakeDown.Index == 0) __name_TryToStartStealthTakeDown = new("TryToStartStealthTakeDown");
        var funcManaged = this.FindFunction(__name_TryToStartStealthTakeDown, false);
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Info, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim2, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCrouchPressed, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StateName, paramsPtr + 36);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 44);
    }

    private static BmSDK.Function __fn_SpawnAboveTakedown;
    public unsafe virtual BmSDK.BmGame.RStealthTakeDownStage SpawnAboveTakedown(BmSDK.BmGame.RPlayerController.FPlayerTakedownInfo Info, BmSDK.BmGame.RPawnVillain Victim)
    {
        if (__fn_SpawnAboveTakedown?.IsValid != true) __fn_SpawnAboveTakedown = this.FindFunction("SpawnAboveTakedown", true);
        var funcManaged = __fn_SpawnAboveTakedown;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Info, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RStealthTakeDownStage>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_SpawnTakedownAgainst;
    public unsafe virtual BmSDK.BmGame.RStealthTakeDownStage SpawnTakedownAgainst(BmSDK.BmGame.RPawnPlayer.EStealthTakeDownStages takedown, BmSDK.BmGame.RPawnVillain Victim)
    {
        if (__fn_SpawnTakedownAgainst?.IsValid != true) __fn_SpawnTakedownAgainst = this.FindFunction("SpawnTakedownAgainst", true);
        var funcManaged = __fn_SpawnTakedownAgainst;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(takedown, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RStealthTakeDownStage>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_TryToStartBossTakeDown;
    public unsafe virtual bool TryToStartBossTakeDown(BmSDK.BmGame.RPawnVillain Victim, BmSDK.BmGame.RPawnPlayer.EStealthTakeDownStages takedown)
    {
        if (__fn_TryToStartBossTakeDown?.IsValid != true) __fn_TryToStartBossTakeDown = this.FindFunction("TryToStartBossTakeDown", true);
        var funcManaged = __fn_TryToStartBossTakeDown;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(takedown, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_ForceSearch;
    public unsafe virtual void ForceSearch()
    {
        if (__fn_ForceSearch?.IsValid != true) __fn_ForceSearch = this.FindFunction("ForceSearch", true);
        var funcManaged = __fn_ForceSearch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SimplePause;
    public unsafe virtual void SimplePause()
    {
        if (__fn_SimplePause?.IsValid != true) __fn_SimplePause = this.FindFunction("SimplePause", true);
        var funcManaged = __fn_SimplePause;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheckForDelayedPause;
    public unsafe override bool CheckForDelayedPause()
    {
        if (__name_CheckForDelayedPause.Index == 0) __name_CheckForDelayedPause = new("CheckForDelayedPause");
        var funcManaged = this.FindFunction(__name_CheckForDelayedPause, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ActualPause;
    public unsafe virtual void ActualPause()
    {
        if (__name_ActualPause.Index == 0) __name_ActualPause = new("ActualPause");
        var funcManaged = this.FindFunction(__name_ActualPause, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Pause;
    public unsafe override void Pause()
    {
        if (__name_Pause.Index == 0) __name_Pause = new("Pause");
        var funcManaged = this.FindFunction(__name_Pause, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UserPause;
    public unsafe virtual void UserPause()
    {
        if (__name_UserPause.Index == 0) __name_UserPause = new("UserPause");
        var funcManaged = this.FindFunction(__name_UserPause, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PauseEvent;
    public unsafe virtual void PauseEvent()
    {
        if (__fn_PauseEvent?.IsValid != true) __fn_PauseEvent = this.FindFunction("PauseEvent", true);
        var funcManaged = __fn_PauseEvent;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldBeDodged;
    public unsafe virtual bool ShouldBeDodged()
    {
        if (__fn_ShouldBeDodged?.IsValid != true) __fn_ShouldBeDodged = this.FindFunction("ShouldBeDodged", true);
        var funcManaged = __fn_ShouldBeDodged;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_TriggerFootstepReaction;
    public unsafe virtual void TriggerFootstepReaction()
    {
        if (__name_TriggerFootstepReaction.Index == 0) __name_TriggerFootstepReaction = new("TriggerFootstepReaction");
        var funcManaged = this.FindFunction(__name_TriggerFootstepReaction, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoLandSFX;
    public unsafe virtual void DoLandSFX()
    {
        if (__fn_DoLandSFX?.IsValid != true) __fn_DoLandSFX = this.FindFunction("DoLandSFX", true);
        var funcManaged = __fn_DoLandSFX;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RegisterGameAction;
    public unsafe virtual void RegisterGameAction(BmSDK.BmGame.RGameInfo.EGameAction Action, BmSDK.Engine.Actor XPTarget = default, int XPAmount = default)
    {
        if (__name_RegisterGameAction.Index == 0) __name_RegisterGameAction = new("RegisterGameAction");
        var funcManaged = this.FindFunction(__name_RegisterGameAction, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPTarget, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(XPAmount, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Metrics;
    public unsafe virtual void Metrics(int PlayerResponse)
    {
        if (__fn_Metrics?.IsValid != true) __fn_Metrics = this.FindFunction("Metrics", true);
        var funcManaged = __fn_Metrics;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerResponse, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MetricsMenu;
    public unsafe virtual void MetricsMenu()
    {
        if (__name_MetricsMenu.Index == 0) __name_MetricsMenu = new("MetricsMenu");
        var funcManaged = this.FindFunction(__name_MetricsMenu, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RecordSpeechMetrics;
    public unsafe virtual void RecordSpeechMetrics(BmSDK.Engine.RDialogueLine DialogueLine, BmSDK.FName ScriptName)
    {
        if (__fn_RecordSpeechMetrics?.IsValid != true) __fn_RecordSpeechMetrics = this.FindFunction("RecordSpeechMetrics", true);
        var funcManaged = __fn_RecordSpeechMetrics;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScriptName, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RecordActionMetrics;
    public unsafe virtual void RecordActionMetrics(BmSDK.FString ActionGroup, BmSDK.FString ActionType, BmSDK.FString ChopOff = default)
    {
        if (__fn_RecordActionMetrics?.IsValid != true) __fn_RecordActionMetrics = this.FindFunction("RecordActionMetrics", true);
        var funcManaged = __fn_RecordActionMetrics;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ActionGroup, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ActionType, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChopOff, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RecordMetrics;
    public unsafe virtual void RecordMetrics(BmSDK.FString Table, BmSDK.FString ParamNames = default, BmSDK.FString Params = default)
    {
        if (__fn_RecordMetrics?.IsValid != true) __fn_RecordMetrics = this.FindFunction("RecordMetrics", true);
        var funcManaged = __fn_RecordMetrics;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Table, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ParamNames, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Params, paramsPtr + 24);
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

    private static BmSDK.Function __fn_ChopOffFront;
    public unsafe virtual BmSDK.FString ChopOffFront(BmSDK.FString Data, BmSDK.FString ChopOff, bool QuoteIt = default)
    {
        if (__fn_ChopOffFront?.IsValid != true) __fn_ChopOffFront = this.FindFunction("ChopOffFront", true);
        var funcManaged = __fn_ChopOffFront;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Data, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChopOff, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(QuoteIt, paramsPtr + 24);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_SetMetricsEnabled;
    public unsafe virtual void SetMetricsEnabled(bool Enabled)
    {
        if (__fn_SetMetricsEnabled?.IsValid != true) __fn_SetMetricsEnabled = this.FindFunction("SetMetricsEnabled", true);
        var funcManaged = __fn_SetMetricsEnabled;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Enabled, paramsPtr + 0);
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

    private static BmSDK.Function __fn_IsMetricsEnabled;
    public unsafe virtual bool IsMetricsEnabled()
    {
        if (__fn_IsMetricsEnabled?.IsValid != true) __fn_IsMetricsEnabled = this.FindFunction("IsMetricsEnabled", true);
        var funcManaged = __fn_IsMetricsEnabled;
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

    private static BmSDK.Function __fn_ClearOverridePrompt;
    public unsafe virtual void ClearOverridePrompt()
    {
        if (__fn_ClearOverridePrompt?.IsValid != true) __fn_ClearOverridePrompt = this.FindFunction("ClearOverridePrompt", true);
        var funcManaged = __fn_ClearOverridePrompt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetOverridePrompt;
    public unsafe virtual void SetOverridePrompt(BmSDK.FString Text, BmSDK.BmGame.RHUDPrompt.EControlIcon Icon = default, float screen_duration = default)
    {
        if (__fn_SetOverridePrompt?.IsValid != true) __fn_SetOverridePrompt = this.FindFunction("SetOverridePrompt", true);
        var funcManaged = __fn_SetOverridePrompt;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Text, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Icon, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(screen_duration, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetOverridePromptForAggressiveHelicopter;
    public unsafe virtual void SetOverridePromptForAggressiveHelicopter()
    {
        if (__fn_SetOverridePromptForAggressiveHelicopter?.IsValid != true) __fn_SetOverridePromptForAggressiveHelicopter = this.FindFunction("SetOverridePromptForAggressiveHelicopter", true);
        var funcManaged = __fn_SetOverridePromptForAggressiveHelicopter;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PersistentMapChanged;
    public unsafe virtual void PersistentMapChanged()
    {
        if (__fn_PersistentMapChanged?.IsValid != true) __fn_PersistentMapChanged = this.FindFunction("PersistentMapChanged", true);
        var funcManaged = __fn_PersistentMapChanged;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOnHud;
    public unsafe virtual void TurnOnHud()
    {
        if (__fn_TurnOnHud?.IsValid != true) __fn_TurnOnHud = this.FindFunction("TurnOnHud", true);
        var funcManaged = __fn_TurnOnHud;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LoadPlayerClasses;
    public unsafe virtual void LoadPlayerClasses(BmSDK.FString URL)
    {
        if (__fn_LoadPlayerClasses?.IsValid != true) __fn_LoadPlayerClasses = this.FindFunction("LoadPlayerClasses", true);
        var funcManaged = __fn_LoadPlayerClasses;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(URL, paramsPtr + 0);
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

    private static BmSDK.FName __name_PreClientTravel;
    public unsafe override void PreClientTravel(BmSDK.FString PendingURL, BmSDK.Engine.Actor.ETravelType TravelType, bool bIsSeamlessTravel)
    {
        if (__name_PreClientTravel.Index == 0) __name_PreClientTravel = new("PreClientTravel");
        var funcManaged = this.FindFunction(__name_PreClientTravel, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PendingURL, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TravelType, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsSeamlessTravel, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerConfirmMapChange;
    public unsafe virtual void ServerConfirmMapChange()
    {
        if (__fn_ServerConfirmMapChange?.IsValid != true) __fn_ServerConfirmMapChange = this.FindFunction("ServerConfirmMapChange", true);
        var funcManaged = __fn_ServerConfirmMapChange;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClientReady;
    public unsafe virtual void ClientReady()
    {
        if (__fn_ClientReady?.IsValid != true) __fn_ClientReady = this.FindFunction("ClientReady", true);
        var funcManaged = __fn_ClientReady;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientCommitMapChange;
    public unsafe override void ClientCommitMapChange()
    {
        if (__name_ClientCommitMapChange.Index == 0) __name_ClientCommitMapChange = new("ClientCommitMapChange");
        var funcManaged = this.FindFunction(__name_ClientCommitMapChange, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerConfirmPrepareChange;
    public unsafe virtual void ServerConfirmPrepareChange()
    {
        if (__fn_ServerConfirmPrepareChange?.IsValid != true) __fn_ServerConfirmPrepareChange = this.FindFunction("ServerConfirmPrepareChange", true);
        var funcManaged = __fn_ServerConfirmPrepareChange;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClientPrepareMapChange;
    public unsafe override void ClientPrepareMapChange(BmSDK.FName LevelName, bool bFirst, bool bLast)
    {
        if (__name_ClientPrepareMapChange.Index == 0) __name_ClientPrepareMapChange = new("ClientPrepareMapChange");
        var funcManaged = this.FindFunction(__name_ClientPrepareMapChange, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LevelName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFirst, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLast, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostBeginPlay;
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Destroyed;
    public unsafe override void Destroyed()
    {
        if (__name_Destroyed.Index == 0) __name_Destroyed = new("Destroyed");
        var funcManaged = this.FindFunction(__name_Destroyed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetDialogueCineModeLock;
    public unsafe virtual void ResetDialogueCineModeLock()
    {
        if (__fn_ResetDialogueCineModeLock?.IsValid != true) __fn_ResetDialogueCineModeLock = this.FindFunction("ResetDialogueCineModeLock", true);
        var funcManaged = __fn_ResetDialogueCineModeLock;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitGamePadSettings;
    public unsafe virtual void InitGamePadSettings()
    {
        if (__fn_InitGamePadSettings?.IsValid != true) __fn_InitGamePadSettings = this.FindFunction("InitGamePadSettings", true);
        var funcManaged = __fn_InitGamePadSettings;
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

    private static BmSDK.FName __name_InitInputSystem;
    public unsafe override void InitInputSystem()
    {
        if (__name_InitInputSystem.Index == 0) __name_InitInputSystem = new("InitInputSystem");
        var funcManaged = this.FindFunction(__name_InitInputSystem, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetForensicPP;
    public unsafe virtual void ResetForensicPP()
    {
        if (__fn_ResetForensicPP?.IsValid != true) __fn_ResetForensicPP = this.FindFunction("ResetForensicPP", true);
        var funcManaged = __fn_ResetForensicPP;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MoveAwayFromSpeaker;
    public unsafe virtual void MoveAwayFromSpeaker()
    {
        if (__name_MoveAwayFromSpeaker.Index == 0) __name_MoveAwayFromSpeaker = new("MoveAwayFromSpeaker");
        var funcManaged = this.FindFunction(__name_MoveAwayFromSpeaker, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SaveGameHere;
    public unsafe virtual void SaveGameHere()
    {
        if (__fn_SaveGameHere?.IsValid != true) __fn_SaveGameHere = this.FindFunction("SaveGameHere", true);
        var funcManaged = __fn_SaveGameHere;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateRoomEntryPosition;
    public unsafe virtual void UpdateRoomEntryPosition(System.Numerics.Vector3 PlayerLocation, int PlayerRotation, bool bForceUpdate = default)
    {
        if (__fn_UpdateRoomEntryPosition?.IsValid != true) __fn_UpdateRoomEntryPosition = this.FindFunction("UpdateRoomEntryPosition", true);
        var funcManaged = __fn_UpdateRoomEntryPosition;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerRotation, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceUpdate, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SaveGameProgress;
    public unsafe virtual void SaveGameProgress(bool bOptionsOnly = default, bool bSavingOnDeathScreen = default)
    {
        if (__fn_SaveGameProgress?.IsValid != true) __fn_SaveGameProgress = this.FindFunction("SaveGameProgress", true);
        var funcManaged = __fn_SaveGameProgress;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOptionsOnly, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSavingOnDeathScreen, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReloadGame;
    public unsafe virtual void ReloadGame()
    {
        if (__fn_ReloadGame?.IsValid != true) __fn_ReloadGame = this.FindFunction("ReloadGame", true);
        var funcManaged = __fn_ReloadGame;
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

    private static BmSDK.Function __fn_SaveGameOptionsToMemory;
    public unsafe virtual bool SaveGameOptionsToMemory()
    {
        if (__fn_SaveGameOptionsToMemory?.IsValid != true) __fn_SaveGameOptionsToMemory = this.FindFunction("SaveGameOptionsToMemory", true);
        var funcManaged = __fn_SaveGameOptionsToMemory;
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

    private static BmSDK.Function __fn_SaveGame;
    public unsafe virtual bool SaveGame(BmSDK.FString Filename = default, bool bMidRoom = default)
    {
        if (__fn_SaveGame?.IsValid != true) __fn_SaveGame = this.FindFunction("SaveGame", true);
        var funcManaged = __fn_SaveGame;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Filename, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bMidRoom, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_LoadGame;
    public unsafe virtual bool LoadGame(BmSDK.FString Filename = default, BmSDK.FString Params = default)
    {
        if (__fn_LoadGame?.IsValid != true) __fn_LoadGame = this.FindFunction("LoadGame", true);
        var funcManaged = __fn_LoadGame;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Filename, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Params, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_DelayedSavePoll;
    public unsafe virtual void DelayedSavePoll()
    {
        if (__fn_DelayedSavePoll?.IsValid != true) __fn_DelayedSavePoll = this.FindFunction("DelayedSavePoll", true);
        var funcManaged = __fn_DelayedSavePoll;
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

    private static BmSDK.Function __fn_GetSaveGameManager;
    public unsafe virtual BmSDK.BmGame.RSaveGameManager GetSaveGameManager()
    {
        if (__fn_GetSaveGameManager?.IsValid != true) __fn_GetSaveGameManager = this.FindFunction("GetSaveGameManager", true);
        var funcManaged = __fn_GetSaveGameManager;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSaveGameManager>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CombatTick;
    public unsafe virtual void CombatTick(float DeltaTime)
    {
        if (__name_CombatTick.Index == 0) __name_CombatTick = new("CombatTick");
        var funcManaged = this.FindFunction(__name_CombatTick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetTunnelSpeed;
    public unsafe virtual void ResetTunnelSpeed()
    {
        if (__fn_ResetTunnelSpeed?.IsValid != true) __fn_ResetTunnelSpeed = this.FindFunction("ResetTunnelSpeed", true);
        var funcManaged = __fn_ResetTunnelSpeed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GadgetDelay;
    public unsafe virtual void GadgetDelay()
    {
        if (__name_GadgetDelay.Index == 0) __name_GadgetDelay = new("GadgetDelay");
        var funcManaged = this.FindFunction(__name_GadgetDelay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateModeButtons;
    public unsafe virtual void UpdateModeButtons()
    {
        if (__fn_UpdateModeButtons?.IsValid != true) __fn_UpdateModeButtons = this.FindFunction("UpdateModeButtons", true);
        var funcManaged = __fn_UpdateModeButtons;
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

    private static BmSDK.Function __fn_WasGrappleUsedRecently;
    public unsafe virtual bool WasGrappleUsedRecently()
    {
        if (__fn_WasGrappleUsedRecently?.IsValid != true) __fn_WasGrappleUsedRecently = this.FindFunction("WasGrappleUsedRecently", true);
        var funcManaged = __fn_WasGrappleUsedRecently;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_WasGadgetUsedRecently;
    public unsafe virtual bool WasGadgetUsedRecently()
    {
        if (__fn_WasGadgetUsedRecently?.IsValid != true) __fn_WasGadgetUsedRecently = this.FindFunction("WasGadgetUsedRecently", true);
        var funcManaged = __fn_WasGadgetUsedRecently;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_EnemyDied;
    public unsafe virtual void EnemyDied()
    {
        if (__fn_EnemyDied?.IsValid != true) __fn_EnemyDied = this.FindFunction("EnemyDied", true);
        var funcManaged = __fn_EnemyDied;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnPoisonPlayer;
    public unsafe virtual void UnPoisonPlayer()
    {
        if (__fn_UnPoisonPlayer?.IsValid != true) __fn_UnPoisonPlayer = this.FindFunction("UnPoisonPlayer", true);
        var funcManaged = __fn_UnPoisonPlayer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PoisonPlayer;
    public unsafe virtual void PoisonPlayer(float NewPoisonRate = default, float KOHealthRegainAmount = default)
    {
        if (__fn_PoisonPlayer?.IsValid != true) __fn_PoisonPlayer = this.FindFunction("PoisonPlayer", true);
        var funcManaged = __fn_PoisonPlayer;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPoisonRate, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KOHealthRegainAmount, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowArmourBar;
    public unsafe virtual void ShowArmourBar(BmSDK.BmGame.RPawnPlayer.EArmourType armour_type, int armour, int Maximum)
    {
        if (__fn_ShowArmourBar?.IsValid != true) __fn_ShowArmourBar = this.FindFunction("ShowArmourBar", true);
        var funcManaged = __fn_ShowArmourBar;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(armour_type, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(armour, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Maximum, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowPoisonedHealth;
    public unsafe virtual void ShowPoisonedHealth()
    {
        if (__fn_ShowPoisonedHealth?.IsValid != true) __fn_ShowPoisonedHealth = this.FindFunction("ShowPoisonedHealth", true);
        var funcManaged = __fn_ShowPoisonedHealth;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHealthBarPoisoned;
    public unsafe virtual void SetHealthBarPoisoned(BmSDK.BmGame.RPlayerController.EBatmanPoisonLevel poison_level, float ChangePeriod)
    {
        if (__fn_SetHealthBarPoisoned?.IsValid != true) __fn_SetHealthBarPoisoned = this.FindFunction("SetHealthBarPoisoned", true);
        var funcManaged = __fn_SetHealthBarPoisoned;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(poison_level, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChangePeriod, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanReplenishHealth;
    public unsafe virtual bool CanReplenishHealth()
    {
        if (__fn_CanReplenishHealth?.IsValid != true) __fn_CanReplenishHealth = this.FindFunction("CanReplenishHealth", true);
        var funcManaged = __fn_CanReplenishHealth;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_HideHealthBar;
    public unsafe virtual void HideHealthBar(int side_index)
    {
        if (__fn_HideHealthBar?.IsValid != true) __fn_HideHealthBar = this.FindFunction("HideHealthBar", true);
        var funcManaged = __fn_HideHealthBar;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(side_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHealthBarIfNotMax;
    public unsafe virtual void ShowHealthBarIfNotMax()
    {
        if (__fn_ShowHealthBarIfNotMax?.IsValid != true) __fn_ShowHealthBarIfNotMax = this.FindFunction("ShowHealthBarIfNotMax", true);
        var funcManaged = __fn_ShowHealthBarIfNotMax;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHealthBar;
    public unsafe virtual void ShowHealthBar(int side_index)
    {
        if (__fn_ShowHealthBar?.IsValid != true) __fn_ShowHealthBar = this.FindFunction("ShowHealthBar", true);
        var funcManaged = __fn_ShowHealthBar;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(side_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InstantUpdateHealth;
    public unsafe virtual void InstantUpdateHealth()
    {
        if (__fn_InstantUpdateHealth?.IsValid != true) __fn_InstantUpdateHealth = this.FindFunction("InstantUpdateHealth", true);
        var funcManaged = __fn_InstantUpdateHealth;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHealthBar;
    public unsafe virtual void UpdateHealthBar(float DeltaTime)
    {
        if (__fn_UpdateHealthBar?.IsValid != true) __fn_UpdateHealthBar = this.FindFunction("UpdateHealthBar", true);
        var funcManaged = __fn_UpdateHealthBar;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowCharacterNameAndHoldOnscreen;
    public unsafe virtual void ShowCharacterNameAndHoldOnscreen(float fHoldDuration)
    {
        if (__fn_ShowCharacterNameAndHoldOnscreen?.IsValid != true) __fn_ShowCharacterNameAndHoldOnscreen = this.FindFunction("ShowCharacterNameAndHoldOnscreen", true);
        var funcManaged = __fn_ShowCharacterNameAndHoldOnscreen;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(fHoldDuration, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateGrenadeWarning;
    public unsafe virtual void UpdateGrenadeWarning()
    {
        if (__fn_UpdateGrenadeWarning?.IsValid != true) __fn_UpdateGrenadeWarning = this.FindFunction("UpdateGrenadeWarning", true);
        var funcManaged = __fn_UpdateGrenadeWarning;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayerTick;
    public unsafe override void PlayerTick(float DeltaTime)
    {
        if (__name_PlayerTick.Index == 0) __name_PlayerTick = new("PlayerTick");
        var funcManaged = this.FindFunction(__name_PlayerTick, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePhotoPP;
    public unsafe virtual void UpdatePhotoPP(float DeltaTime)
    {
        if (__fn_UpdatePhotoPP?.IsValid != true) __fn_UpdatePhotoPP = this.FindFunction("UpdatePhotoPP", true);
        var funcManaged = __fn_UpdatePhotoPP;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateBackScreenPP;
    public unsafe virtual void UpdateBackScreenPP(float DeltaTime)
    {
        if (__fn_UpdateBackScreenPP?.IsValid != true) __fn_UpdateBackScreenPP = this.FindFunction("UpdateBackScreenPP", true);
        var funcManaged = __fn_UpdateBackScreenPP;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateCartoonPP;
    public unsafe virtual void UpdateCartoonPP(float DeltaTime)
    {
        if (__fn_UpdateCartoonPP?.IsValid != true) __fn_UpdateCartoonPP = this.FindFunction("UpdateCartoonPP", true);
        var funcManaged = __fn_UpdateCartoonPP;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsMatineePlaing;
    public unsafe virtual bool IsMatineePlaing()
    {
        if (__fn_IsMatineePlaing?.IsValid != true) __fn_IsMatineePlaing = this.FindFunction("IsMatineePlaing", true);
        var funcManaged = __fn_IsMatineePlaing;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_NotifyDirectorControl;
    public unsafe override void NotifyDirectorControl(bool bNowControlling)
    {
        if (__name_NotifyDirectorControl.Index == 0) __name_NotifyDirectorControl = new("NotifyDirectorControl");
        var funcManaged = this.FindFunction(__name_NotifyDirectorControl, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNowControlling, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateForensicModes;
    public unsafe virtual void UpdateForensicModes()
    {
        if (__fn_UpdateForensicModes?.IsValid != true) __fn_UpdateForensicModes = this.FindFunction("UpdateForensicModes", true);
        var funcManaged = __fn_UpdateForensicModes;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindInteractableItem;
    public unsafe virtual BmSDK.Engine.Actor FindInteractableItem(out System.Numerics.Vector3 IILocation)
    {
        if (__fn_FindInteractableItem?.IsValid != true) __fn_FindInteractableItem = this.FindFunction("FindInteractableItem", true);
        var funcManaged = __fn_FindInteractableItem;
        byte* paramsPtr = stackalloc byte[16];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out IILocation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IILocation, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        IILocation = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_CanReachItem;
    public unsafe virtual bool CanReachItem(BmSDK.Engine.Actor CheckActor)
    {
        if (__fn_CanReachItem?.IsValid != true) __fn_CanReachItem = this.FindFunction("CanReachItem", true);
        var funcManaged = __fn_CanReachItem;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CheckActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CheckInteractableItem;
    public unsafe virtual bool CheckInteractableItem(BmSDK.Engine.Actor CheckActor, out System.Numerics.Vector3 LocationOffset, out float HeightRange, out float Range2D, out float FovRange, out float Priority)
    {
        if (__fn_CheckInteractableItem?.IsValid != true) __fn_CheckInteractableItem = this.FindFunction("CheckInteractableItem", true);
        var funcManaged = __fn_CheckInteractableItem;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CheckActor, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out LocationOffset);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocationOffset, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out HeightRange);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HeightRange, paramsPtr + 16);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Range2D);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Range2D, paramsPtr + 20);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out FovRange);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FovRange, paramsPtr + 24);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Priority);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Priority, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        LocationOffset = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
        HeightRange = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 16);
        Range2D = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 20);
        FovRange = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 24);
        Priority = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 28);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 32);
    }

    private static BmSDK.FName __name_CheckForInteractableItem;
    public unsafe virtual void CheckForInteractableItem()
    {
        if (__name_CheckForInteractableItem.Index == 0) __name_CheckForInteractableItem = new("CheckForInteractableItem");
        var funcManaged = this.FindFunction(__name_CheckForInteractableItem, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableAmbientOcclusion;
    public unsafe virtual void DisableAmbientOcclusion(bool Disable)
    {
        if (__fn_DisableAmbientOcclusion?.IsValid != true) __fn_DisableAmbientOcclusion = this.FindFunction("DisableAmbientOcclusion", true);
        var funcManaged = __fn_DisableAmbientOcclusion;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Disable, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawPlayerWaypoint;
    public unsafe virtual void DrawPlayerWaypoint()
    {
        if (__fn_DrawPlayerWaypoint?.IsValid != true) __fn_DrawPlayerWaypoint = this.FindFunction("DrawPlayerWaypoint", true);
        var funcManaged = __fn_DrawPlayerWaypoint;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePlayerWaypoint;
    public unsafe virtual void UpdatePlayerWaypoint()
    {
        if (__fn_UpdatePlayerWaypoint?.IsValid != true) __fn_UpdatePlayerWaypoint = this.FindFunction("UpdatePlayerWaypoint", true);
        var funcManaged = __fn_UpdatePlayerWaypoint;
        byte* paramsPtr = stackalloc byte[25];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckMarkerLogic;
    public unsafe virtual bool CheckMarkerLogic()
    {
        if (__fn_CheckMarkerLogic?.IsValid != true) __fn_CheckMarkerLogic = this.FindFunction("CheckMarkerLogic", true);
        var funcManaged = __fn_CheckMarkerLogic;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetObjectiveMarkerLocation;
    public unsafe virtual bool GetObjectiveMarkerLocation(out System.Numerics.Vector3 MarkerLocation, BmSDK.BmGame.RGameInfo RGI)
    {
        if (__fn_GetObjectiveMarkerLocation?.IsValid != true) __fn_GetObjectiveMarkerLocation = this.FindFunction("GetObjectiveMarkerLocation", true);
        var funcManaged = __fn_GetObjectiveMarkerLocation;
        byte* paramsPtr = stackalloc byte[20];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MarkerLocation);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RGI, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        MarkerLocation = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_SendMarkerInformation;
    public unsafe virtual void SendMarkerInformation(BmSDK.Engine.Canvas Canvas, int MarkerIndex, System.Numerics.Vector3 MarkerLocation, bool IsZsaszPhone = default)
    {
        if (__fn_SendMarkerInformation?.IsValid != true) __fn_SendMarkerInformation = this.FindFunction("SendMarkerInformation", true);
        var funcManaged = __fn_SendMarkerInformation;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerIndex, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerLocation, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IsZsaszPhone, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawCompassComponents;
    public unsafe virtual void DrawCompassComponents(BmSDK.Engine.Canvas Canvas, bool ShowCompass)
    {
        if (__fn_DrawCompassComponents?.IsValid != true) __fn_DrawCompassComponents = this.FindFunction("DrawCompassComponents", true);
        var funcManaged = __fn_DrawCompassComponents;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ShowCompass, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerEnygmaCooldownEvent;
    public unsafe virtual void TriggerEnygmaCooldownEvent()
    {
        if (__fn_TriggerEnygmaCooldownEvent?.IsValid != true) __fn_TriggerEnygmaCooldownEvent = this.FindFunction("TriggerEnygmaCooldownEvent", true);
        var funcManaged = __fn_TriggerEnygmaCooldownEvent;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawHUD;
    public unsafe override void DrawHUD(BmSDK.Engine.HUD H)
    {
        if (__name_DrawHUD.Index == 0) __name_DrawHUD = new("DrawHUD");
        var funcManaged = this.FindFunction(__name_DrawHUD, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(H, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetTabAction;
    public unsafe virtual void SetTabAction(BmSDK.BmGame.RPlayerController.MapKeyType Mode, float Duration, BmSDK.FString Params = default)
    {
        if (__fn_SetTabAction?.IsValid != true) __fn_SetTabAction = this.FindFunction("SetTabAction", true);
        var funcManaged = __fn_SetTabAction;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Mode, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Duration, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Params, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearTabAction;
    public unsafe virtual void ClearTabAction()
    {
        if (__fn_ClearTabAction?.IsValid != true) __fn_ClearTabAction = this.FindFunction("ClearTabAction", true);
        var funcManaged = __fn_ClearTabAction;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckLive;
    public unsafe virtual void CheckLive()
    {
        if (__fn_CheckLive?.IsValid != true) __fn_CheckLive = this.FindFunction("CheckLive", true);
        var funcManaged = __fn_CheckLive;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MonitorGamerTagForChanges;
    public unsafe virtual void MonitorGamerTagForChanges()
    {
        if (__fn_MonitorGamerTagForChanges?.IsValid != true) __fn_MonitorGamerTagForChanges = this.FindFunction("MonitorGamerTagForChanges", true);
        var funcManaged = __fn_MonitorGamerTagForChanges;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ServerSetGamerTag;
    public unsafe virtual void ServerSetGamerTag(BmSDK.FString Gamertag)
    {
        if (__fn_ServerSetGamerTag?.IsValid != true) __fn_ServerSetGamerTag = this.FindFunction("ServerSetGamerTag", true);
        var funcManaged = __fn_ServerSetGamerTag;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Gamertag, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MakeBatmanLookAtInterestingItems;
    public unsafe virtual void MakeBatmanLookAtInterestingItems(bool bReset = default)
    {
        if (__fn_MakeBatmanLookAtInterestingItems?.IsValid != true) __fn_MakeBatmanLookAtInterestingItems = this.FindFunction("MakeBatmanLookAtInterestingItems", true);
        var funcManaged = __fn_MakeBatmanLookAtInterestingItems;
        byte* paramsPtr = stackalloc byte[84];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bReset, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MakeBatmanLookAtEnemy;
    public unsafe virtual bool MakeBatmanLookAtEnemy(bool bReset = default)
    {
        if (__name_MakeBatmanLookAtEnemy.Index == 0) __name_MakeBatmanLookAtEnemy = new("MakeBatmanLookAtEnemy");
        var funcManaged = this.FindFunction(__name_MakeBatmanLookAtEnemy, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bReset, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_MakeBatmanLookAtInteractableItems;
    public unsafe virtual void MakeBatmanLookAtInteractableItems(System.Numerics.Vector3 Loc, bool bReset = default)
    {
        if (__fn_MakeBatmanLookAtInteractableItems?.IsValid != true) __fn_MakeBatmanLookAtInteractableItems = this.FindFunction("MakeBatmanLookAtInteractableItems", true);
        var funcManaged = __fn_MakeBatmanLookAtInteractableItems;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bReset, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShouldPushStateForSpecialMove;
    public unsafe virtual bool ShouldPushStateForSpecialMove(BmSDK.Engine.Pawn Starter, BmSDK.FName SpecialMoveStateName)
    {
        if (__name_ShouldPushStateForSpecialMove.Index == 0) __name_ShouldPushStateForSpecialMove = new("ShouldPushStateForSpecialMove");
        var funcManaged = this.FindFunction(__name_ShouldPushStateForSpecialMove, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Starter, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpecialMoveStateName, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GetProjectileHelpPrompt;
    public unsafe virtual void GetProjectileHelpPrompt(BmSDK.BmGame.RHUDPrompt HelpPrompt, bool bKismetHelpOn)
    {
        if (__fn_GetProjectileHelpPrompt?.IsValid != true) __fn_GetProjectileHelpPrompt = this.FindFunction("GetProjectileHelpPrompt", true);
        var funcManaged = __fn_GetProjectileHelpPrompt;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HelpPrompt, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKismetHelpOn, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetHelpPrompt;
    public unsafe virtual void GetHelpPrompt(BmSDK.BmGame.RHUDPrompt HelpPrompt, bool bKismetHelpOn)
    {
        if (__name_GetHelpPrompt.Index == 0) __name_GetHelpPrompt = new("GetHelpPrompt");
        var funcManaged = this.FindFunction(__name_GetHelpPrompt, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HelpPrompt, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKismetHelpOn, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishHostageTakenHelpPrompts;
    public unsafe virtual void FinishHostageTakenHelpPrompts()
    {
        if (__fn_FinishHostageTakenHelpPrompts?.IsValid != true) __fn_FinishHostageTakenHelpPrompts = this.FindFunction("FinishHostageTakenHelpPrompts", true);
        var funcManaged = __fn_FinishHostageTakenHelpPrompts;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowHostageTakenHelpPrompts;
    public unsafe virtual void ShowHostageTakenHelpPrompts()
    {
        if (__fn_ShowHostageTakenHelpPrompts?.IsValid != true) __fn_ShowHostageTakenHelpPrompts = this.FindFunction("ShowHostageTakenHelpPrompts", true);
        var funcManaged = __fn_ShowHostageTakenHelpPrompts;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_QuickBatClaw;
    public unsafe virtual void QuickBatClaw()
    {
        if (__fn_QuickBatClaw?.IsValid != true) __fn_QuickBatClaw = this.FindFunction("QuickBatClaw", true);
        var funcManaged = __fn_QuickBatClaw;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_QuickFireBatarang;
    public unsafe virtual void QuickFireBatarang()
    {
        if (__fn_QuickFireBatarang?.IsValid != true) __fn_QuickFireBatarang = this.FindFunction("QuickFireBatarang", true);
        var funcManaged = __fn_QuickFireBatarang;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_QuickBatarang;
    public unsafe virtual void QuickBatarang()
    {
        if (__fn_QuickBatarang?.IsValid != true) __fn_QuickBatarang = this.FindFunction("QuickBatarang", true);
        var funcManaged = __fn_QuickBatarang;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnReadyGadget;
    public unsafe virtual void UnReadyGadget()
    {
        if (__fn_UnReadyGadget?.IsValid != true) __fn_UnReadyGadget = this.FindFunction("UnReadyGadget", true);
        var funcManaged = __fn_UnReadyGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawHUDLines;
    public unsafe virtual bool DrawHUDLines()
    {
        if (__fn_DrawHUDLines?.IsValid != true) __fn_DrawHUDLines = this.FindFunction("DrawHUDLines", true);
        var funcManaged = __fn_DrawHUDLines;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_AutoSelectBatarang;
    public unsafe virtual void AutoSelectBatarang()
    {
        if (__name_AutoSelectBatarang.Index == 0) __name_AutoSelectBatarang = new("AutoSelectBatarang");
        var funcManaged = this.FindFunction(__name_AutoSelectBatarang, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReadyGadgetOrCounterPressed;
    public unsafe virtual void ReadyGadgetOrCounterPressed()
    {
        if (__name_ReadyGadgetOrCounterPressed.Index == 0) __name_ReadyGadgetOrCounterPressed = new("ReadyGadgetOrCounterPressed");
        var funcManaged = this.FindFunction(__name_ReadyGadgetOrCounterPressed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReadyGadget;
    public unsafe virtual void ReadyGadget(bool CantQuickThrow = default)
    {
        if (__fn_ReadyGadget?.IsValid != true) __fn_ReadyGadget = this.FindFunction("ReadyGadget", true);
        var funcManaged = __fn_ReadyGadget;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CantQuickThrow, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AimGadget;
    public unsafe virtual void AimGadget()
    {
        if (__fn_AimGadget?.IsValid != true) __fn_AimGadget = this.FindFunction("AimGadget", true);
        var funcManaged = __fn_AimGadget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ZoomOutView;
    public unsafe virtual void ZoomOutView()
    {
        if (__name_ZoomOutView.Index == 0) __name_ZoomOutView = new("ZoomOutView");
        var funcManaged = this.FindFunction(__name_ZoomOutView, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ZoomInView;
    public unsafe virtual void ZoomInView()
    {
        if (__name_ZoomInView.Index == 0) __name_ZoomInView = new("ZoomInView");
        var funcManaged = this.FindFunction(__name_ZoomInView, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Zoom;
    public unsafe virtual void Zoom()
    {
        if (__name_Zoom.Index == 0) __name_Zoom = new("Zoom");
        var funcManaged = this.FindFunction(__name_Zoom, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ToggleCameraZoom;
    public unsafe virtual void ToggleCameraZoom()
    {
        if (__name_ToggleCameraZoom.Index == 0) __name_ToggleCameraZoom = new("ToggleCameraZoom");
        var funcManaged = this.FindFunction(__name_ToggleCameraZoom, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetScanModeActive;
    public unsafe virtual void SetScanModeActive(bool set_active)
    {
        if (__fn_SetScanModeActive?.IsValid != true) __fn_SetScanModeActive = this.FindFunction("SetScanModeActive", true);
        var funcManaged = __fn_SetScanModeActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(set_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsScanModeActive;
    public unsafe virtual bool IsScanModeActive()
    {
        if (__fn_IsScanModeActive?.IsValid != true) __fn_IsScanModeActive = this.FindFunction("IsScanModeActive", true);
        var funcManaged = __fn_IsScanModeActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetInteractIcon;
    public unsafe virtual BmSDK.BmGame.RHUDPrompt.EControlIcon GetInteractIcon()
    {
        if (__fn_GetInteractIcon?.IsValid != true) __fn_GetInteractIcon = this.FindFunction("GetInteractIcon", true);
        var funcManaged = __fn_GetInteractIcon;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHUDPrompt.EControlIcon>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClientConfirmInteractableItem;
    public unsafe virtual void ClientConfirmInteractableItem(BmSDK.Engine.Actor Item)
    {
        if (__fn_ClientConfirmInteractableItem?.IsValid != true) __fn_ClientConfirmInteractableItem = this.FindFunction("ClientConfirmInteractableItem", true);
        var funcManaged = __fn_ClientConfirmInteractableItem;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Item, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryToTriggerInteractableItem;
    public unsafe virtual void TryToTriggerInteractableItem(BmSDK.Engine.Actor Item)
    {
        if (__fn_TryToTriggerInteractableItem?.IsValid != true) __fn_TryToTriggerInteractableItem = this.FindFunction("TryToTriggerInteractableItem", true);
        var funcManaged = __fn_TryToTriggerInteractableItem;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Item, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerInteractableItem;
    public unsafe virtual bool TriggerInteractableItem()
    {
        if (__name_TriggerInteractableItem.Index == 0) __name_TriggerInteractableItem = new("TriggerInteractableItem");
        var funcManaged = this.FindFunction(__name_TriggerInteractableItem, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_InteractableItemAvailableToUse;
    public unsafe virtual bool InteractableItemAvailableToUse()
    {
        if (__fn_InteractableItemAvailableToUse?.IsValid != true) __fn_InteractableItemAvailableToUse = this.FindFunction("InteractableItemAvailableToUse", true);
        var funcManaged = __fn_InteractableItemAvailableToUse;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsCrouched;
    public unsafe virtual bool IsCrouched()
    {
        if (__fn_IsCrouched?.IsValid != true) __fn_IsCrouched = this.FindFunction("IsCrouched", true);
        var funcManaged = __fn_IsCrouched;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_AllowThisInteractableItem;
    public unsafe virtual bool AllowThisInteractableItem(BmSDK.Engine.Actor A)
    {
        if (__name_AllowThisInteractableItem.Index == 0) __name_AllowThisInteractableItem = new("AllowThisInteractableItem");
        var funcManaged = this.FindFunction(__name_AllowThisInteractableItem, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(A, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsPlayerInvisibleToHelicopters;
    public unsafe virtual bool IsPlayerInvisibleToHelicopters()
    {
        if (__fn_IsPlayerInvisibleToHelicopters?.IsValid != true) __fn_IsPlayerInvisibleToHelicopters = this.FindFunction("IsPlayerInvisibleToHelicopters", true);
        var funcManaged = __fn_IsPlayerInvisibleToHelicopters;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DoesAggressiveHelicopterPreventAction;
    public unsafe virtual bool DoesAggressiveHelicopterPreventAction()
    {
        if (__fn_DoesAggressiveHelicopterPreventAction?.IsValid != true) __fn_DoesAggressiveHelicopterPreventAction = this.FindFunction("DoesAggressiveHelicopterPreventAction", true);
        var funcManaged = __fn_DoesAggressiveHelicopterPreventAction;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TriggerInterrogateStartedEvent;
    public unsafe virtual void TriggerInterrogateStartedEvent(int Output = default)
    {
        if (__fn_TriggerInterrogateStartedEvent?.IsValid != true) __fn_TriggerInterrogateStartedEvent = this.FindFunction("TriggerInterrogateStartedEvent", true);
        var funcManaged = __fn_TriggerInterrogateStartedEvent;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Output, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsInterrogating;
    public unsafe virtual bool IsInterrogating()
    {
        if (__fn_IsInterrogating?.IsValid != true) __fn_IsInterrogating = this.FindFunction("IsInterrogating", true);
        var funcManaged = __fn_IsInterrogating;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetInterrogationInvisibleToHelicopters;
    public unsafe virtual void SetInterrogationInvisibleToHelicopters(bool bMakeInvisible)
    {
        if (__fn_SetInterrogationInvisibleToHelicopters?.IsValid != true) __fn_SetInterrogationInvisibleToHelicopters = this.FindFunction("SetInterrogationInvisibleToHelicopters", true);
        var funcManaged = __fn_SetInterrogationInvisibleToHelicopters;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bMakeInvisible, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInvisibleToHelicopters;
    public unsafe virtual void SetInvisibleToHelicopters(bool bMakeInvisible, bool ForceCountToZero = default)
    {
        if (__fn_SetInvisibleToHelicopters?.IsValid != true) __fn_SetInvisibleToHelicopters = this.FindFunction("SetInvisibleToHelicopters", true);
        var funcManaged = __fn_SetInvisibleToHelicopters;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bMakeInvisible, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceCountToZero, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindAggroEvent;
    public unsafe virtual bool FindAggroEvent()
    {
        if (__fn_FindAggroEvent?.IsValid != true) __fn_FindAggroEvent = this.FindFunction("FindAggroEvent", true);
        var funcManaged = __fn_FindAggroEvent;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetCurrentAggressiveHelicopter;
    public unsafe virtual void SetCurrentAggressiveHelicopter(BmSDK.BmGame.RHelicopterBase AggressiveHelicopter)
    {
        if (__fn_SetCurrentAggressiveHelicopter?.IsValid != true) __fn_SetCurrentAggressiveHelicopter = this.FindFunction("SetCurrentAggressiveHelicopter", true);
        var funcManaged = __fn_SetCurrentAggressiveHelicopter;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AggressiveHelicopter, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHelicopterGrapplePointsEnabled;
    public unsafe virtual void SetHelicopterGrapplePointsEnabled(bool make_enabled)
    {
        if (__fn_SetHelicopterGrapplePointsEnabled?.IsValid != true) __fn_SetHelicopterGrapplePointsEnabled = this.FindFunction("SetHelicopterGrapplePointsEnabled", true);
        var funcManaged = __fn_SetHelicopterGrapplePointsEnabled;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(make_enabled, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HelicopterFlightControlNative;
    public unsafe virtual void HelicopterFlightControlNative(BmSDK.BmGame.RHelicopterBase RequestingHelicopter, float deltaT)
    {
        if (__fn_HelicopterFlightControlNative?.IsValid != true) __fn_HelicopterFlightControlNative = this.FindFunction("HelicopterFlightControlNative", true);
        var funcManaged = __fn_HelicopterFlightControlNative;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RequestingHelicopter, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(deltaT, paramsPtr + 4);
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

    private static BmSDK.Function __fn_HelicopterFlightControl;
    public unsafe virtual void HelicopterFlightControl(BmSDK.BmGame.RHelicopterBase RequestingHelicopter, float deltaT)
    {
        if (__fn_HelicopterFlightControl?.IsValid != true) __fn_HelicopterFlightControl = this.FindFunction("HelicopterFlightControl", true);
        var funcManaged = __fn_HelicopterFlightControl;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RequestingHelicopter, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(deltaT, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindHelicopters;
    public unsafe virtual void FindHelicopters()
    {
        if (__fn_FindHelicopters?.IsValid != true) __fn_FindHelicopters = this.FindFunction("FindHelicopters", true);
        var funcManaged = __fn_FindHelicopters;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindCustomBackscreenEvent;
    public unsafe virtual void FindCustomBackscreenEvent()
    {
        if (__fn_FindCustomBackscreenEvent?.IsValid != true) __fn_FindCustomBackscreenEvent = this.FindFunction("FindCustomBackscreenEvent", true);
        var funcManaged = __fn_FindCustomBackscreenEvent;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HasCustomBackscreenEvent;
    public unsafe virtual bool HasCustomBackscreenEvent()
    {
        if (__fn_HasCustomBackscreenEvent?.IsValid != true) __fn_HasCustomBackscreenEvent = this.FindFunction("HasCustomBackscreenEvent", true);
        var funcManaged = __fn_HasCustomBackscreenEvent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ToggleForensicMode;
    public unsafe virtual void ToggleForensicMode()
    {
        if (__name_ToggleForensicMode.Index == 0) __name_ToggleForensicMode = new("ToggleForensicMode");
        var funcManaged = this.FindFunction(__name_ToggleForensicMode, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldChangeToScanMode;
    public unsafe virtual bool ShouldChangeToScanMode()
    {
        if (__fn_ShouldChangeToScanMode?.IsValid != true) __fn_ShouldChangeToScanMode = this.FindFunction("ShouldChangeToScanMode", true);
        var funcManaged = __fn_ShouldChangeToScanMode;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SelectForensicModeReleased;
    public unsafe virtual void SelectForensicModeReleased()
    {
        if (__name_SelectForensicModeReleased.Index == 0) __name_SelectForensicModeReleased = new("SelectForensicModeReleased");
        var funcManaged = this.FindFunction(__name_SelectForensicModeReleased, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SelectForensicModePressed;
    public unsafe virtual void SelectForensicModePressed()
    {
        if (__name_SelectForensicModePressed.Index == 0) __name_SelectForensicModePressed = new("SelectForensicModePressed");
        var funcManaged = this.FindFunction(__name_SelectForensicModePressed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HoldForensics;
    public unsafe virtual void HoldForensics()
    {
        if (__fn_HoldForensics?.IsValid != true) __fn_HoldForensics = this.FindFunction("HoldForensics", true);
        var funcManaged = __fn_HoldForensics;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchToScanMode;
    public unsafe virtual void SwitchToScanMode()
    {
        if (__fn_SwitchToScanMode?.IsValid != true) __fn_SwitchToScanMode = this.FindFunction("SwitchToScanMode", true);
        var funcManaged = __fn_SwitchToScanMode;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TakePhoto;
    public unsafe virtual void TakePhoto()
    {
        if (__name_TakePhoto.Index == 0) __name_TakePhoto = new("TakePhoto");
        var funcManaged = this.FindFunction(__name_TakePhoto, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayTakePhotoEffect;
    public unsafe virtual void PlayTakePhotoEffect()
    {
        if (__fn_PlayTakePhotoEffect?.IsValid != true) __fn_PlayTakePhotoEffect = this.FindFunction("PlayTakePhotoEffect", true);
        var funcManaged = __fn_PlayTakePhotoEffect;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AutoInformantScan;
    public unsafe virtual void AutoInformantScan(BmSDK.BmGame.RPawnVillain initiating_pawn)
    {
        if (__fn_AutoInformantScan?.IsValid != true) __fn_AutoInformantScan = this.FindFunction("AutoInformantScan", true);
        var funcManaged = __fn_AutoInformantScan;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(initiating_pawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePickupScan;
    public unsafe virtual bool UpdatePickupScan(bool new_scan)
    {
        if (__fn_UpdatePickupScan?.IsValid != true) __fn_UpdatePickupScan = this.FindFunction("UpdatePickupScan", true);
        var funcManaged = __fn_UpdatePickupScan;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_scan, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_LaunchPickupScanMovie;
    public unsafe virtual void LaunchPickupScanMovie()
    {
        if (__fn_LaunchPickupScanMovie?.IsValid != true) __fn_LaunchPickupScanMovie = this.FindFunction("LaunchPickupScanMovie", true);
        var funcManaged = __fn_LaunchPickupScanMovie;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsPickupOnscreen;
    public unsafe virtual bool IsPickupOnscreen(BmSDK.Engine.Actor ThePickup, System.Numerics.Vector3 world_location)
    {
        if (__fn_IsPickupOnscreen?.IsValid != true) __fn_IsPickupOnscreen = this.FindFunction("IsPickupOnscreen", true);
        var funcManaged = __fn_IsPickupOnscreen;
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ThePickup, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(world_location, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_AddScannedPickupToMap;
    public unsafe virtual void AddScannedPickupToMap()
    {
        if (__fn_AddScannedPickupToMap?.IsValid != true) __fn_AddScannedPickupToMap = this.FindFunction("AddScannedPickupToMap", true);
        var funcManaged = __fn_AddScannedPickupToMap;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendRiddlerPickupPosition;
    public unsafe virtual void SendRiddlerPickupPosition(BmSDK.Engine.Canvas Canvas)
    {
        if (__fn_SendRiddlerPickupPosition?.IsValid != true) __fn_SendRiddlerPickupPosition = this.FindFunction("SendRiddlerPickupPosition", true);
        var funcManaged = __fn_SendRiddlerPickupPosition;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_VectorToScreen;
    public unsafe virtual System.Numerics.Vector3 VectorToScreen(System.Numerics.Vector3 WorldPosition, BmSDK.Engine.Canvas the_canvas)
    {
        if (__fn_VectorToScreen?.IsValid != true) __fn_VectorToScreen = this.FindFunction("VectorToScreen", true);
        var funcManaged = __fn_VectorToScreen;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WorldPosition, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_canvas, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_SendInformantPositions;
    public unsafe virtual void SendInformantPositions(BmSDK.Engine.Canvas Canvas)
    {
        if (__fn_SendInformantPositions?.IsValid != true) __fn_SendInformantPositions = this.FindFunction("SendInformantPositions", true);
        var funcManaged = __fn_SendInformantPositions;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateInformantScan;
    public unsafe virtual bool UpdateInformantScan(bool new_scan)
    {
        if (__fn_UpdateInformantScan?.IsValid != true) __fn_UpdateInformantScan = this.FindFunction("UpdateInformantScan", true);
        var funcManaged = __fn_UpdateInformantScan;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_scan, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_EndDeviceScan;
    public unsafe virtual void EndDeviceScan(BmSDK.BmGame.RPlayerController.EDeviceScanResult EndReason)
    {
        if (__fn_EndDeviceScan?.IsValid != true) __fn_EndDeviceScan = this.FindFunction("EndDeviceScan", true);
        var funcManaged = __fn_EndDeviceScan;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndReason, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartDeviceScan;
    public unsafe virtual void StartDeviceScan(BmSDK.Engine.Actor RobotTarget, bool WithinRange = default)
    {
        if (__fn_StartDeviceScan?.IsValid != true) __fn_StartDeviceScan = this.FindFunction("StartDeviceScan", true);
        var funcManaged = __fn_StartDeviceScan;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RobotTarget, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WithinRange, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartDeviceScanPrivateHelicopter;
    public unsafe virtual void StartDeviceScanPrivateHelicopter(BmSDK.BmGame.RHelicopterBase HelicopterTarget, bool WithinRange = default)
    {
        if (__fn_StartDeviceScanPrivateHelicopter?.IsValid != true) __fn_StartDeviceScanPrivateHelicopter = this.FindFunction("StartDeviceScanPrivateHelicopter", true);
        var funcManaged = __fn_StartDeviceScanPrivateHelicopter;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HelicopterTarget, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WithinRange, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartDeviceScanPrivateRobot;
    public unsafe virtual void StartDeviceScanPrivateRobot(BmSDK.BmGame.RPawnFriendlyRobotBase RobotTarget)
    {
        if (__fn_StartDeviceScanPrivateRobot?.IsValid != true) __fn_StartDeviceScanPrivateRobot = this.FindFunction("StartDeviceScanPrivateRobot", true);
        var funcManaged = __fn_StartDeviceScanPrivateRobot;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RobotTarget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickDeviceScan;
    public unsafe virtual void TickDeviceScan(float DeltaTime)
    {
        if (__fn_TickDeviceScan?.IsValid != true) __fn_TickDeviceScan = this.FindFunction("TickDeviceScan", true);
        var funcManaged = __fn_TickDeviceScan;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetCurrentDeviceScanActor;
    public unsafe virtual BmSDK.Engine.Actor GetCurrentDeviceScanActor()
    {
        if (__fn_GetCurrentDeviceScanActor?.IsValid != true) __fn_GetCurrentDeviceScanActor = this.FindFunction("GetCurrentDeviceScanActor", true);
        var funcManaged = __fn_GetCurrentDeviceScanActor;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SendDeviceScanPosition;
    public unsafe virtual void SendDeviceScanPosition(BmSDK.Engine.Canvas Canvas)
    {
        if (__fn_SendDeviceScanPosition?.IsValid != true) __fn_SendDeviceScanPosition = this.FindFunction("SendDeviceScanPosition", true);
        var funcManaged = __fn_SendDeviceScanPosition;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetRobotScanPosition;
    public unsafe virtual System.Numerics.Vector3 GetRobotScanPosition(BmSDK.BmGame.RPawnFriendlyRobotBase TestRobot)
    {
        if (__fn_GetRobotScanPosition?.IsValid != true) __fn_GetRobotScanPosition = this.FindFunction("GetRobotScanPosition", true);
        var funcManaged = __fn_GetRobotScanPosition;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestRobot, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_TickAlerts;
    public unsafe virtual void TickAlerts(float DeltaTime)
    {
        if (__fn_TickAlerts?.IsValid != true) __fn_TickAlerts = this.FindFunction("TickAlerts", true);
        var funcManaged = __fn_TickAlerts;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetSurveillancePhoneDetails;
    public unsafe virtual void SetSurveillancePhoneDetails()
    {
        if (__name_SetSurveillancePhoneDetails.Index == 0) __name_SetSurveillancePhoneDetails = new("SetSurveillancePhoneDetails");
        var funcManaged = this.FindFunction(__name_SetSurveillancePhoneDetails, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DamageKnocksPlayerOutOfDeviceScan;
    public unsafe virtual void DamageKnocksPlayerOutOfDeviceScan()
    {
        if (__fn_DamageKnocksPlayerOutOfDeviceScan?.IsValid != true) __fn_DamageKnocksPlayerOutOfDeviceScan = this.FindFunction("DamageKnocksPlayerOutOfDeviceScan", true);
        var funcManaged = __fn_DamageKnocksPlayerOutOfDeviceScan;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOnInformantHighlight;
    public unsafe virtual void TurnOnInformantHighlight()
    {
        if (__fn_TurnOnInformantHighlight?.IsValid != true) __fn_TurnOnInformantHighlight = this.FindFunction("TurnOnInformantHighlight", true);
        var funcManaged = __fn_TurnOnInformantHighlight;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsOnscreenForInterrogation;
    public unsafe virtual bool IsOnscreenForInterrogation(BmSDK.Engine.Actor NPC)
    {
        if (__fn_IsOnscreenForInterrogation?.IsValid != true) __fn_IsOnscreenForInterrogation = this.FindFunction("IsOnscreenForInterrogation", true);
        var funcManaged = __fn_IsOnscreenForInterrogation;
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NPC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_SetCurrentEvidenceTrail;
    public unsafe virtual void SetCurrentEvidenceTrail(BmSDK.FString trail_name)
    {
        if (__fn_SetCurrentEvidenceTrail?.IsValid != true) __fn_SetCurrentEvidenceTrail = this.FindFunction("SetCurrentEvidenceTrail", true);
        var funcManaged = __fn_SetCurrentEvidenceTrail;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(trail_name, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendBroadcastInfo;
    public unsafe virtual void SendBroadcastInfo(bool SendToHud)
    {
        if (__fn_SendBroadcastInfo?.IsValid != true) __fn_SendBroadcastInfo = this.FindFunction("SendBroadcastInfo", true);
        var funcManaged = __fn_SendBroadcastInfo;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SendToHud, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopBroadcastInfo;
    public unsafe virtual void StopBroadcastInfo()
    {
        if (__fn_StopBroadcastInfo?.IsValid != true) __fn_StopBroadcastInfo = this.FindFunction("StopBroadcastInfo", true);
        var funcManaged = __fn_StopBroadcastInfo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetBroadcastIntercept;
    public unsafe virtual void SetBroadcastIntercept(BmSDK.GameObject activeobject, BmSDK.FString radio_station, BmSDK.FString current_speaker, BmSDK.FString subtitle_char = default)
    {
        if (__fn_SetBroadcastIntercept?.IsValid != true) __fn_SetBroadcastIntercept = this.FindFunction("SetBroadcastIntercept", true);
        var funcManaged = __fn_SetBroadcastIntercept;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(activeobject, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(radio_station, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(current_speaker, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(subtitle_char, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RadioScannerAudioCallback;
    public unsafe virtual void RadioScannerAudioCallback(int CallbackFlags, BmSDK.Engine.AkWwise.FAkSoundHandle SoundHandle, int MarkerID)
    {
        if (__fn_RadioScannerAudioCallback?.IsValid != true) __fn_RadioScannerAudioCallback = this.FindFunction("RadioScannerAudioCallback", true);
        var funcManaged = __fn_RadioScannerAudioCallback;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CallbackFlags, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SoundHandle, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerID, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RadioScannerAudioMarker;
    public unsafe virtual void RadioScannerAudioMarker(BmSDK.Engine.AkWwise.FAkSoundHandle SoundHandle, int MarkerID)
    {
        if (__fn_RadioScannerAudioMarker?.IsValid != true) __fn_RadioScannerAudioMarker = this.FindFunction("RadioScannerAudioMarker", true);
        var funcManaged = __fn_RadioScannerAudioMarker;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SoundHandle, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerID, paramsPtr + 12);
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

    private static BmSDK.FName __name_FindRadioScanner;
    public unsafe virtual void FindRadioScanner()
    {
        if (__name_FindRadioScanner.Index == 0) __name_FindRadioScanner = new("FindRadioScanner");
        var funcManaged = this.FindFunction(__name_FindRadioScanner, false);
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

    private static BmSDK.Function __fn_SetInterceptEffectOnActor;
    public unsafe virtual void SetInterceptEffectOnActor(BmSDK.Engine.Actor the_actor, bool bMakeVisible)
    {
        if (__fn_SetInterceptEffectOnActor?.IsValid != true) __fn_SetInterceptEffectOnActor = this.FindFunction("SetInterceptEffectOnActor", true);
        var funcManaged = __fn_SetInterceptEffectOnActor;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_actor, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bMakeVisible, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearSurveillanceActor;
    public unsafe virtual void ClearSurveillanceActor()
    {
        if (__fn_ClearSurveillanceActor?.IsValid != true) __fn_ClearSurveillanceActor = this.FindFunction("ClearSurveillanceActor", true);
        var funcManaged = __fn_ClearSurveillanceActor;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSurveillanceInterceptActor;
    public unsafe virtual void SetSurveillanceInterceptActor(BmSDK.Engine.Actor speaking_actor, BmSDK.FString intercept_title = default)
    {
        if (__fn_SetSurveillanceInterceptActor?.IsValid != true) __fn_SetSurveillanceInterceptActor = this.FindFunction("SetSurveillanceInterceptActor", true);
        var funcManaged = __fn_SetSurveillanceInterceptActor;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(speaking_actor, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(intercept_title, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearInterceptHudElements;
    public unsafe virtual void ClearInterceptHudElements()
    {
        if (__fn_ClearInterceptHudElements?.IsValid != true) __fn_ClearInterceptHudElements = this.FindFunction("ClearInterceptHudElements", true);
        var funcManaged = __fn_ClearInterceptHudElements;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsInterceptHudActive;
    public unsafe virtual bool IsInterceptHudActive()
    {
        if (__fn_IsInterceptHudActive?.IsValid != true) __fn_IsInterceptHudActive = this.FindFunction("IsInterceptHudActive", true);
        var funcManaged = __fn_IsInterceptHudActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_TellOfNewSecretsRevealed;
    public unsafe virtual void TellOfNewSecretsRevealed()
    {
        if (__name_TellOfNewSecretsRevealed.Index == 0) __name_TellOfNewSecretsRevealed = new("TellOfNewSecretsRevealed");
        var funcManaged = this.FindFunction(__name_TellOfNewSecretsRevealed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StealthOrQuickBatclawPressed;
    public unsafe virtual void StealthOrQuickBatclawPressed()
    {
        if (__name_StealthOrQuickBatclawPressed.Index == 0) __name_StealthOrQuickBatclawPressed = new("StealthOrQuickBatclawPressed");
        var funcManaged = this.FindFunction(__name_StealthOrQuickBatclawPressed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StealthOrGadgetPressed;
    public unsafe virtual void StealthOrGadgetPressed()
    {
        if (__name_StealthOrGadgetPressed.Index == 0) __name_StealthOrGadgetPressed = new("StealthOrGadgetPressed");
        var funcManaged = this.FindFunction(__name_StealthOrGadgetPressed, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GrappleOrGadgetPressed;
    public unsafe virtual void GrappleOrGadgetPressed()
    {
        if (__name_GrappleOrGadgetPressed.Index == 0) __name_GrappleOrGadgetPressed = new("GrappleOrGadgetPressed");
        var funcManaged = this.FindFunction(__name_GrappleOrGadgetPressed, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AimGrapple;
    public unsafe virtual void AimGrapple()
    {
        if (__name_AimGrapple.Index == 0) __name_AimGrapple = new("AimGrapple");
        var funcManaged = this.FindFunction(__name_AimGrapple, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EscapeGrapple;
    public unsafe virtual void EscapeGrapple()
    {
        if (__fn_EscapeGrapple?.IsValid != true) __fn_EscapeGrapple = this.FindFunction("EscapeGrapple", true);
        var funcManaged = __fn_EscapeGrapple;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CentreCamera;
    public unsafe virtual void CentreCamera()
    {
        if (__name_CentreCamera.Index == 0) __name_CentreCamera = new("CentreCamera");
        var funcManaged = this.FindFunction(__name_CentreCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GrappleReleased;
    public unsafe virtual void GrappleReleased()
    {
        if (__name_GrappleReleased.Index == 0) __name_GrappleReleased = new("GrappleReleased");
        var funcManaged = this.FindFunction(__name_GrappleReleased, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GrapplePressed;
    public unsafe virtual void GrapplePressed()
    {
        if (__name_GrapplePressed.Index == 0) __name_GrapplePressed = new("GrapplePressed");
        var funcManaged = this.FindFunction(__name_GrapplePressed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FireGrapple;
    public unsafe virtual void FireGrapple()
    {
        if (__name_FireGrapple.Index == 0) __name_FireGrapple = new("FireGrapple");
        var funcManaged = this.FindFunction(__name_FireGrapple, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndStealthMove;
    public unsafe virtual void EndStealthMove()
    {
        if (__fn_EndStealthMove?.IsValid != true) __fn_EndStealthMove = this.FindFunction("EndStealthMove", true);
        var funcManaged = __fn_EndStealthMove;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DelayedCrouch;
    public unsafe virtual void DelayedCrouch()
    {
        if (__name_DelayedCrouch.Index == 0) __name_DelayedCrouch = new("DelayedCrouch");
        var funcManaged = this.FindFunction(__name_DelayedCrouch, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DontAutoFireHarpoonGun;
    public unsafe virtual void DontAutoFireHarpoonGun()
    {
        if (__name_DontAutoFireHarpoonGun.Index == 0) __name_DontAutoFireHarpoonGun = new("DontAutoFireHarpoonGun");
        var funcManaged = this.FindFunction(__name_DontAutoFireHarpoonGun, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EmergencyFireGadget;
    public unsafe virtual void EmergencyFireGadget()
    {
        if (__name_EmergencyFireGadget.Index == 0) __name_EmergencyFireGadget = new("EmergencyFireGadget");
        var funcManaged = this.FindFunction(__name_EmergencyFireGadget, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartStealthMove;
    public unsafe virtual void StartStealthMove()
    {
        if (__name_StartStealthMove.Index == 0) __name_StartStealthMove = new("StartStealthMove");
        var funcManaged = this.FindFunction(__name_StartStealthMove, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndGadgetMode;
    public unsafe virtual void EndGadgetMode()
    {
        if (__fn_EndGadgetMode?.IsValid != true) __fn_EndGadgetMode = this.FindFunction("EndGadgetMode", true);
        var funcManaged = __fn_EndGadgetMode;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartGadgetMode;
    public unsafe virtual void StartGadgetMode()
    {
        if (__fn_StartGadgetMode?.IsValid != true) __fn_StartGadgetMode = this.FindFunction("StartGadgetMode", true);
        var funcManaged = __fn_StartGadgetMode;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoubleTapRun;
    public unsafe virtual void DoubleTapRun()
    {
        if (__name_DoubleTapRun.Index == 0) __name_DoubleTapRun = new("DoubleTapRun");
        var funcManaged = this.FindFunction(__name_DoubleTapRun, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoubleTapRunTimer;
    public unsafe virtual void DoubleTapRunTimer()
    {
        if (__name_DoubleTapRunTimer.Index == 0) __name_DoubleTapRunTimer = new("DoubleTapRunTimer");
        var funcManaged = this.FindFunction(__name_DoubleTapRunTimer, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndRun;
    public unsafe virtual void EndRun()
    {
        if (__fn_EndRun?.IsValid != true) __fn_EndRun = this.FindFunction("EndRun", true);
        var funcManaged = __fn_EndRun;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HoldToTauntReleased;
    public unsafe virtual void HoldToTauntReleased()
    {
        if (__fn_HoldToTauntReleased?.IsValid != true) __fn_HoldToTauntReleased = this.FindFunction("HoldToTauntReleased", true);
        var funcManaged = __fn_HoldToTauntReleased;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HoldToTauntPressed;
    public unsafe virtual void HoldToTauntPressed()
    {
        if (__fn_HoldToTauntPressed?.IsValid != true) __fn_HoldToTauntPressed = this.FindFunction("HoldToTauntPressed", true);
        var funcManaged = __fn_HoldToTauntPressed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartRun;
    public unsafe virtual void StartRun()
    {
        if (__name_StartRun.Index == 0) __name_StartRun = new("StartRun");
        var funcManaged = this.FindFunction(__name_StartRun, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerSlide;
    public unsafe virtual void TriggerSlide()
    {
        if (__name_TriggerSlide.Index == 0) __name_TriggerSlide = new("TriggerSlide");
        var funcManaged = this.FindFunction(__name_TriggerSlide, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwapThumbSticks;
    public unsafe virtual void SwapThumbSticks()
    {
        if (__fn_SwapThumbSticks?.IsValid != true) __fn_SwapThumbSticks = this.FindFunction("SwapThumbSticks", true);
        var funcManaged = __fn_SwapThumbSticks;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DeactivateBatarangCamera;
    public unsafe virtual void DeactivateBatarangCamera()
    {
        if (__fn_DeactivateBatarangCamera?.IsValid != true) __fn_DeactivateBatarangCamera = this.FindFunction("DeactivateBatarangCamera", true);
        var funcManaged = __fn_DeactivateBatarangCamera;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFlourishCamera;
    public unsafe virtual bool TriggerFlourishCamera()
    {
        if (__fn_TriggerFlourishCamera?.IsValid != true) __fn_TriggerFlourishCamera = this.FindFunction("TriggerFlourishCamera", true);
        var funcManaged = __fn_TriggerFlourishCamera;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TurnOffMenuPP;
    public unsafe virtual void TurnOffMenuPP()
    {
        if (__fn_TurnOffMenuPP?.IsValid != true) __fn_TurnOffMenuPP = this.FindFunction("TurnOffMenuPP", true);
        var funcManaged = __fn_TurnOffMenuPP;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOnMenuPP;
    public unsafe virtual void TurnOnMenuPP()
    {
        if (__fn_TurnOnMenuPP?.IsValid != true) __fn_TurnOnMenuPP = this.FindFunction("TurnOnMenuPP", true);
        var funcManaged = __fn_TurnOnMenuPP;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FlourishCamera;
    public unsafe virtual void FlourishCamera()
    {
        if (__name_FlourishCamera.Index == 0) __name_FlourishCamera = new("FlourishCamera");
        var funcManaged = this.FindFunction(__name_FlourishCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanSetDialogueMode;
    public unsafe virtual bool CanSetDialogueMode(bool On, BmSDK.BmGame.RSeqAct_PlaySpeechBase Act)
    {
        if (__name_CanSetDialogueMode.Index == 0) __name_CanSetDialogueMode = new("CanSetDialogueMode");
        var funcManaged = this.FindFunction(__name_CanSetDialogueMode, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(On, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Act, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_SetDialogueMode;
    public unsafe virtual void SetDialogueMode(bool On)
    {
        if (__name_SetDialogueMode.Index == 0) __name_SetDialogueMode = new("SetDialogueMode");
        var funcManaged = this.FindFunction(__name_SetDialogueMode, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(On, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AcceptConversation;
    public unsafe virtual void AcceptConversation()
    {
        if (__name_AcceptConversation.Index == 0) __name_AcceptConversation = new("AcceptConversation");
        var funcManaged = this.FindFunction(__name_AcceptConversation, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_LevelStreamingStatusChanged;
    public unsafe override void LevelStreamingStatusChanged(BmSDK.Engine.LevelStreaming LevelObject, bool bNewShouldBeLoaded, bool bNewShouldBeVisible, bool bNewShouldBlockOnLoad)
    {
        if (__name_LevelStreamingStatusChanged.Index == 0) __name_LevelStreamingStatusChanged = new("LevelStreamingStatusChanged");
        var funcManaged = this.FindFunction(__name_LevelStreamingStatusChanged, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LevelObject, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBeLoaded, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBeVisible, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewShouldBlockOnLoad, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoadedSaveGame;
    public unsafe virtual void OnLoadedSaveGame()
    {
        if (__fn_OnLoadedSaveGame?.IsValid != true) __fn_OnLoadedSaveGame = this.FindFunction("OnLoadedSaveGame", true);
        var funcManaged = __fn_OnLoadedSaveGame;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TakeBossAttack;
    public unsafe virtual void TakeBossAttack()
    {
        if (__name_TakeBossAttack.Index == 0) __name_TakeBossAttack = new("TakeBossAttack");
        var funcManaged = this.FindFunction(__name_TakeBossAttack, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AllowOpenMap;
    public unsafe virtual bool AllowOpenMap()
    {
        if (__name_AllowOpenMap.Index == 0) __name_AllowOpenMap = new("AllowOpenMap");
        var funcManaged = this.FindFunction(__name_AllowOpenMap, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StartBatmanCutscene;
    public unsafe virtual void StartBatmanCutscene(BmSDK.BmGame.RPawn FocusPawn, BmSDK.BmGame.RBmBatmanCutscene.BatmanCutsceneType CutsceneType)
    {
        if (__fn_StartBatmanCutscene?.IsValid != true) __fn_StartBatmanCutscene = this.FindFunction("StartBatmanCutscene", true);
        var funcManaged = __fn_StartBatmanCutscene;
        byte* paramsPtr = stackalloc byte[5];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FocusPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CutsceneType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartDeathCutscene;
    public unsafe virtual void StartDeathCutscene(BmSDK.BmGame.RPawn FocusPawn, BmSDK.BmGame.RPawn KillerPawn, BmSDK.BmGame.RPawnPlayerCombat.FStrikeInfo StrikeInfo, BmSDK.Class CutsceneCam, float TimeUntilImpact = default)
    {
        if (__fn_StartDeathCutscene?.IsValid != true) __fn_StartDeathCutscene = this.FindFunction("StartDeathCutscene", true);
        var funcManaged = __fn_StartDeathCutscene;
        byte* paramsPtr = stackalloc byte[140];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FocusPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KillerPawn, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StrikeInfo, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CutsceneCam, paramsPtr + 132);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TimeUntilImpact, paramsPtr + 136);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckConditionalRiddlerSpeech;
    public unsafe virtual bool CheckConditionalRiddlerSpeech(int Count, int CountRequired, BmSDK.FString RiddleName)
    {
        if (__fn_CheckConditionalRiddlerSpeech?.IsValid != true) __fn_CheckConditionalRiddlerSpeech = this.FindFunction("CheckConditionalRiddlerSpeech", true);
        var funcManaged = __fn_CheckConditionalRiddlerSpeech;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CountRequired, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RiddleName, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_ConditionalRiddlerSpeech;
    public unsafe virtual void ConditionalRiddlerSpeech(int Count, int CountRequired, BmSDK.FString RiddleName)
    {
        if (__fn_ConditionalRiddlerSpeech?.IsValid != true) __fn_ConditionalRiddlerSpeech = this.FindFunction("ConditionalRiddlerSpeech", true);
        var funcManaged = __fn_ConditionalRiddlerSpeech;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Count, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CountRequired, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RiddleName, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFailedGlideMove;
    public unsafe virtual void TriggerFailedGlideMove()
    {
        if (__fn_TriggerFailedGlideMove?.IsValid != true) __fn_TriggerFailedGlideMove = this.FindFunction("TriggerFailedGlideMove", true);
        var funcManaged = __fn_TriggerFailedGlideMove;
        byte* paramsPtr = stackalloc byte[120];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FirstTrophyCollected;
    public unsafe virtual void FirstTrophyCollected()
    {
        if (__name_FirstTrophyCollected.Index == 0) __name_FirstTrophyCollected = new("FirstTrophyCollected");
        var funcManaged = this.FindFunction(__name_FirstTrophyCollected, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayRiddlerCaptureSpecialAnimation;
    public unsafe virtual void PlayRiddlerCaptureSpecialAnimation()
    {
        if (__name_PlayRiddlerCaptureSpecialAnimation.Index == 0) __name_PlayRiddlerCaptureSpecialAnimation = new("PlayRiddlerCaptureSpecialAnimation");
        var funcManaged = this.FindFunction(__name_PlayRiddlerCaptureSpecialAnimation, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CountSecretsMapsFound;
    public unsafe virtual int CountSecretsMapsFound()
    {
        if (__fn_CountSecretsMapsFound?.IsValid != true) __fn_CountSecretsMapsFound = this.FindFunction("CountSecretsMapsFound", true);
        var funcManaged = __fn_CountSecretsMapsFound;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CountJokerTeethDestroyed;
    public unsafe virtual int CountJokerTeethDestroyed()
    {
        if (__fn_CountJokerTeethDestroyed?.IsValid != true) __fn_CountJokerTeethDestroyed = this.FindFunction("CountJokerTeethDestroyed", true);
        var funcManaged = __fn_CountJokerTeethDestroyed;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CountTrophiesCollected;
    public unsafe virtual int CountTrophiesCollected()
    {
        if (__fn_CountTrophiesCollected?.IsValid != true) __fn_CountTrophiesCollected = this.FindFunction("CountTrophiesCollected", true);
        var funcManaged = __fn_CountTrophiesCollected;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CountTapesCollected;
    public unsafe virtual int CountTapesCollected()
    {
        if (__fn_CountTapesCollected?.IsValid != true) __fn_CountTapesCollected = this.FindFunction("CountTapesCollected", true);
        var funcManaged = __fn_CountTapesCollected;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CountRiddlesComplete;
    public unsafe virtual int CountRiddlesComplete()
    {
        if (__fn_CountRiddlesComplete?.IsValid != true) __fn_CountRiddlesComplete = this.FindFunction("CountRiddlesComplete", true);
        var funcManaged = __fn_CountRiddlesComplete;
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_FireFirstTrophyCollectedEvent;
    public unsafe virtual void FireFirstTrophyCollectedEvent()
    {
        if (__name_FireFirstTrophyCollectedEvent.Index == 0) __name_FireFirstTrophyCollectedEvent = new("FireFirstTrophyCollectedEvent");
        var funcManaged = this.FindFunction(__name_FireFirstTrophyCollectedEvent, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_QueueUpRiddlersChallengeCountCheck;
    public unsafe virtual void QueueUpRiddlersChallengeCountCheck(BmSDK.FName RiddleType, int ExtraDelay = default)
    {
        if (__fn_QueueUpRiddlersChallengeCountCheck?.IsValid != true) __fn_QueueUpRiddlersChallengeCountCheck = this.FindFunction("QueueUpRiddlersChallengeCountCheck", true);
        var funcManaged = __fn_QueueUpRiddlersChallengeCountCheck;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RiddleType, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExtraDelay, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RefreshCrimeSceneCompletion;
    public unsafe virtual void RefreshCrimeSceneCompletion()
    {
        if (__fn_RefreshCrimeSceneCompletion?.IsValid != true) __fn_RefreshCrimeSceneCompletion = this.FindFunction("RefreshCrimeSceneCompletion", true);
        var funcManaged = __fn_RefreshCrimeSceneCompletion;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCurrentCrimeScene;
    public unsafe virtual void SetCurrentCrimeScene(BmSDK.BmGame.RCrimeSceneAsset _CurrentCrimeScene)
    {
        if (__fn_SetCurrentCrimeScene?.IsValid != true) __fn_SetCurrentCrimeScene = this.FindFunction("SetCurrentCrimeScene", true);
        var funcManaged = __fn_SetCurrentCrimeScene;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_CurrentCrimeScene, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RecordAndResetWalkDistance;
    public unsafe virtual void RecordAndResetWalkDistance()
    {
        if (__fn_RecordAndResetWalkDistance?.IsValid != true) __fn_RecordAndResetWalkDistance = this.FindFunction("RecordAndResetWalkDistance", true);
        var funcManaged = __fn_RecordAndResetWalkDistance;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RecordAndResetGlideDistance;
    public unsafe virtual void RecordAndResetGlideDistance()
    {
        if (__fn_RecordAndResetGlideDistance?.IsValid != true) __fn_RecordAndResetGlideDistance = this.FindFunction("RecordAndResetGlideDistance", true);
        var funcManaged = __fn_RecordAndResetGlideDistance;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MuteTimer;
    public unsafe virtual void MuteTimer()
    {
        if (__name_MuteTimer.Index == 0) __name_MuteTimer = new("MuteTimer");
        var funcManaged = this.FindFunction(__name_MuteTimer, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoubleTapToMute;
    public unsafe virtual void DoubleTapToMute()
    {
        if (__fn_DoubleTapToMute?.IsValid != true) __fn_DoubleTapToMute = this.FindFunction("DoubleTapToMute", true);
        var funcManaged = __fn_DoubleTapToMute;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleAudioMute;
    public unsafe virtual void ToggleAudioMute()
    {
        if (__fn_ToggleAudioMute?.IsValid != true) __fn_ToggleAudioMute = this.FindFunction("ToggleAudioMute", true);
        var funcManaged = __fn_ToggleAudioMute;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EraseSavedBoostHeight;
    public unsafe virtual void EraseSavedBoostHeight()
    {
        if (__fn_EraseSavedBoostHeight?.IsValid != true) __fn_EraseSavedBoostHeight = this.FindFunction("EraseSavedBoostHeight", true);
        var funcManaged = __fn_EraseSavedBoostHeight;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsHidden;
    public unsafe virtual bool IsHidden()
    {
        if (__name_IsHidden.Index == 0) __name_IsHidden = new("IsHidden");
        var funcManaged = this.FindFunction(__name_IsHidden, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_NavMeshLineCheck;
    public unsafe virtual bool NavMeshLineCheck(System.Numerics.Vector3 Start, System.Numerics.Vector3 End, System.Numerics.Vector3 Extent)
    {
        if (__fn_NavMeshLineCheck?.IsValid != true) __fn_NavMeshLineCheck = this.FindFunction("NavMeshLineCheck", true);
        var funcManaged = __fn_NavMeshLineCheck;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Start, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(End, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Extent, paramsPtr + 24);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 36);
    }

    private static BmSDK.Function __fn_NativeBreakPoint;
    public unsafe virtual void NativeBreakPoint()
    {
        if (__fn_NativeBreakPoint?.IsValid != true) __fn_NativeBreakPoint = this.FindFunction("NativeBreakPoint", true);
        var funcManaged = __fn_NativeBreakPoint;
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

    private static BmSDK.Function __fn_IsAutoCapture;
    public unsafe virtual bool IsAutoCapture()
    {
        if (__fn_IsAutoCapture?.IsValid != true) __fn_IsAutoCapture = this.FindFunction("IsAutoCapture", true);
        var funcManaged = __fn_IsAutoCapture;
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

    private static BmSDK.Function __fn_DebugRenderOverworldNavigationTarget;
    public unsafe virtual void DebugRenderOverworldNavigationTarget()
    {
        if (__fn_DebugRenderOverworldNavigationTarget?.IsValid != true) __fn_DebugRenderOverworldNavigationTarget = this.FindFunction("DebugRenderOverworldNavigationTarget", true);
        var funcManaged = __fn_DebugRenderOverworldNavigationTarget;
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

    private static BmSDK.Function __fn_GetOverworldNavigationTarget;
    public unsafe virtual System.Numerics.Vector3 GetOverworldNavigationTarget(System.Numerics.Vector3 toLocation, System.Numerics.Vector3 fromLocation)
    {
        if (__fn_GetOverworldNavigationTarget?.IsValid != true) __fn_GetOverworldNavigationTarget = this.FindFunction("GetOverworldNavigationTarget", true);
        var funcManaged = __fn_GetOverworldNavigationTarget;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(toLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(fromLocation, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_ToggleDLECMode;
    public unsafe virtual void ToggleDLECMode()
    {
        if (__fn_ToggleDLECMode?.IsValid != true) __fn_ToggleDLECMode = this.FindFunction("ToggleDLECMode", true);
        var funcManaged = __fn_ToggleDLECMode;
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

    private static BmSDK.Function __fn_UpdateDownloadableCharacters;
    public unsafe virtual void UpdateDownloadableCharacters()
    {
        if (__fn_UpdateDownloadableCharacters?.IsValid != true) __fn_UpdateDownloadableCharacters = this.FindFunction("UpdateDownloadableCharacters", true);
        var funcManaged = __fn_UpdateDownloadableCharacters;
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

    private static BmSDK.Function __fn_UpdateDownloadableContent;
    public unsafe virtual void UpdateDownloadableContent()
    {
        if (__fn_UpdateDownloadableContent?.IsValid != true) __fn_UpdateDownloadableContent = this.FindFunction("UpdateDownloadableContent", true);
        var funcManaged = __fn_UpdateDownloadableContent;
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

    private static BmSDK.Function __fn_PlayRiddlerCaptureMovie;
    public unsafe virtual void PlayRiddlerCaptureMovie()
    {
        if (__fn_PlayRiddlerCaptureMovie?.IsValid != true) __fn_PlayRiddlerCaptureMovie = this.FindFunction("PlayRiddlerCaptureMovie", true);
        var funcManaged = __fn_PlayRiddlerCaptureMovie;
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

    private static BmSDK.Function __fn_IsMovieCapturingInput;
    public unsafe virtual bool IsMovieCapturingInput()
    {
        if (__fn_IsMovieCapturingInput?.IsValid != true) __fn_IsMovieCapturingInput = this.FindFunction("IsMovieCapturingInput", true);
        var funcManaged = __fn_IsMovieCapturingInput;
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

    private static BmSDK.Function __fn_ToggleMovieRecord;
    public unsafe virtual void ToggleMovieRecord()
    {
        if (__fn_ToggleMovieRecord?.IsValid != true) __fn_ToggleMovieRecord = this.FindFunction("ToggleMovieRecord", true);
        var funcManaged = __fn_ToggleMovieRecord;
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

    private static BmSDK.Function __fn_LoadDebugSphere;
    public unsafe virtual BmSDK.Engine.StaticMesh LoadDebugSphere()
    {
        if (__fn_LoadDebugSphere?.IsValid != true) __fn_LoadDebugSphere = this.FindFunction("LoadDebugSphere", true);
        var funcManaged = __fn_LoadDebugSphere;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.StaticMesh>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DebugUpdateAmbientTree;
    public unsafe virtual void DebugUpdateAmbientTree()
    {
        if (__fn_DebugUpdateAmbientTree?.IsValid != true) __fn_DebugUpdateAmbientTree = this.FindFunction("DebugUpdateAmbientTree", true);
        var funcManaged = __fn_DebugUpdateAmbientTree;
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

    private static BmSDK.Function __fn_IsAutoJezActive;
    public unsafe virtual bool IsAutoJezActive()
    {
        if (__fn_IsAutoJezActive?.IsValid != true) __fn_IsAutoJezActive = this.FindFunction("IsAutoJezActive", true);
        var funcManaged = __fn_IsAutoJezActive;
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

    private static BmSDK.Function __fn_OwnerIsInEndStateCall;
    public unsafe virtual bool OwnerIsInEndStateCall()
    {
        if (__fn_OwnerIsInEndStateCall?.IsValid != true) __fn_OwnerIsInEndStateCall = this.FindFunction("OwnerIsInEndStateCall", true);
        var funcManaged = __fn_OwnerIsInEndStateCall;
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

    private static BmSDK.Function __fn_UnloadBanks;
    public unsafe virtual void UnloadBanks(BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_UnloadBanks?.IsValid != true) __fn_UnloadBanks = this.FindFunction("UnloadBanks", true);
        var funcManaged = __fn_UnloadBanks;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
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

    private static BmSDK.Function __fn_LoadBanks;
    public unsafe virtual void LoadBanks(BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_LoadBanks?.IsValid != true) __fn_LoadBanks = this.FindFunction("LoadBanks", true);
        var funcManaged = __fn_LoadBanks;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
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

    private static BmSDK.Function __fn_BanksLoaded;
    public unsafe virtual bool BanksLoaded(BmSDK.Engine.RDialogueLine DialogueLine)
    {
        if (__fn_BanksLoaded?.IsValid != true) __fn_BanksLoaded = this.FindFunction("BanksLoaded", true);
        var funcManaged = __fn_BanksLoaded;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FMoveNameString
    {
        public unsafe BmSDK.BmGame.RGameInfo.EComboMoveType MoveType
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameInfo.EComboMoveType>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.FString MoveString
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public readonly bool Equals(FMoveNameString other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public enum KismetBatmanStates : byte
    {
        KBS_Walking = 0,
        KBS_Falling = 1,
        KBS_Shimmying = 2,
        KBS_Gliding = 3,
        KBS_GlideBoost = 4,
        KBS_Grappling = 5,
        KBS_VantagePoint = 6,
        KBS_GadgetReady = 7,
        KBS_InCover = 8,
        KBS_CornerCover = 9,
        KBS_LineLaunching = 10,
        KBS_OnRailing = 11,
        KBS_OnWire = 12,
        KBS_SwingAttackCamera = 13,
        KBS_SpecialMove = 14,
        KBS_InVent = 15,
        KBS_Dead = 16,
        KBS_MAX = 17,
    }

    public enum GroundMovementState : byte
    {
        GMS_Walking = 0,
        GMS_RunningMove = 1,
        GMS_StealthMove = 2,
        GMS_LedgePerch = 3,
        GMS_BatarangAim = 4,
        GMS_SilentPredator = 5,
        GMS_Investigating = 6,
        GMS_ChargeStrike = 7,
        GMS_NumMovementStates = 8,
        GMS_MAX = 9,
    }

    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public partial record struct FIntItems
    {
        public unsafe int MaxDistance
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.Engine.Actor Actor
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe bool bCurrentLookAt
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 8); }; }
        }

        public readonly bool Equals(FIntItems other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    public partial record struct FPlayerTakedownInfo
    {
        public unsafe BmSDK.BmGame.RPlayerController.EPlayerTakedownType Type
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.EPlayerTakedownType>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.BmGame.RPlayerController.ETakedownFeature_Type FeatureType
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.ETakedownFeature_Type>(Ptr + 1); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1); }; }
        }

        public unsafe float Floor2FloorHeight
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe System.Numerics.Vector3 AimDirection
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public unsafe BmSDK.Engine.Actor ActorInstance
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public readonly bool Equals(FPlayerTakedownInfo other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public enum ETakedownFeature_Type : byte
    {
        TFT_Railing = 0,
        TFT_OnTopOfRailing = 1,
        TFT_Ledge = 2,
        TFT_OnTopOfRailingWithLedge = 3,
        TFT_MAX = 4,
    }

    public enum EPlayerTakedownType : byte
    {
        TKD_Generic = 0,
        TKD_AboveInFront = 1,
        TKD_AboveBelow = 2,
        TKD_LineLauncherAttack = 3,
        TKD_MAX = 4,
    }

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FAutoJezChapter
    {
        public unsafe BmSDK.FString Name
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe int Chapter
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FAutoJezChapter other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    public partial record struct FAutoJezRoute
    {
        public unsafe BmSDK.FString Name
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.TArray<BmSDK.FString> MapList
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FAutoJezRoute other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 28)]
    public partial record struct FChallengeCombatData
    {
        public unsafe BmSDK.FString sIntroText
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe int iNumberofWaves
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe int iScoreBronze
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        public unsafe int iScoreSilver
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public unsafe int iScoreGold
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public readonly bool Equals(FChallengeCombatData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 20)]
    public partial record struct FHudComboData
    {
        public unsafe int iComboMultiplier
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe int iBaseScore
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe BmSDK.FString ComboMoveString
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public readonly bool Equals(FHudComboData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public enum EDeviceScanType : byte
    {
        DST_WonderAutomaton = 0,
        DST_HelicopterController = 1,
        DST_MAX = 2,
    }

    public enum EDeviceScanResult : byte
    {
        DSR_PlayerAborts = 0,
        DSR_DamageAborts = 1,
        DSR_AlreadyScanned = 2,
        DSR_PartiallyComplete = 3,
        DSR_FullyComplete = 4,
        DSR_FoundOtherHelicopter = 5,
        DSR_FoundControlHelicopter = 6,
        DSR_RepeatOtherHelicopter = 7,
        DSR_RepeatControlHelicopter = 8,
        DSR_HelicopterOutOfRange = 9,
        DSR_MAX = 10,
    }

    public enum EBatmanPoisonLevel : byte
    {
        BPL_NoPoison = 0,
        BPL_PoisonMild = 1,
        BPL_PoisonModerate = 2,
        BPL_PoisonMaximum = 3,
        BPL_MAX = 4,
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    public partial record struct FRiddlerPage
    {
        public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FRiddlerEntry> Items
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FRiddlerEntry>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FRiddlerRowUnlock> RowUnlocks
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FRiddlerRowUnlock>>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FRiddlerPage other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FRiddlerRowUnlock
    {
        public unsafe BmSDK.BmGame.RPlayerController.RiddlerRowType T
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.RiddlerRowType>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.BmGame.RPersistentData.ETapeCharacter TC
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData.ETapeCharacter>(Ptr + 1); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1); }; }
        }

        public unsafe BmSDK.BmGame.RPersistentData.EConceptArt TA
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData.EConceptArt>(Ptr + 2); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2); }; }
        }

        public unsafe byte Pad
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 3); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3); }; }
        }

        public readonly bool Equals(FRiddlerRowUnlock other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FRiddlerEntry
    {
        public unsafe BmSDK.BmGame.RPlayerController.RiddlerType T
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.RiddlerType>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe byte I
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 1); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1); }; }
        }

        public unsafe byte U
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 2); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2); }; }
        }

        public unsafe byte V
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 3); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3); }; }
        }

        public readonly bool Equals(FRiddlerEntry other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public enum RiddlerRowType : byte
    {
        RRT_Tape = 0,
        RRT_Concept = 1,
        RRT_MAX = 2,
    }

    public enum RiddlerType : byte
    {
        RiddlerType_None = 0,
        RiddlerType_Batman = 1,
        RiddlerType_Riddle = 2,
        RiddlerType_Pickup = 3,
        RiddlerType_CWPickup = 4,
        RiddlerType_Tape = 5,
        RiddlerType_CameraHub = 6,
        RiddlerType_Camera = 7,
        RiddlerType_Camera3 = 8,
        RiddlerType_Camera6 = 9,
        RiddlerType_Camera9 = 10,
        RiddlerType_Camera12 = 11,
        RiddlerType_Balloon = 12,
        RiddlerType_Balloon3 = 13,
        RiddlerType_Balloon6 = 14,
        RiddlerType_Balloon9 = 15,
        RiddlerType_Balloon12 = 16,
        RiddlerType_Head = 17,
        RiddlerType_Head3 = 18,
        RiddlerType_Head6 = 19,
        RiddlerType_Head9 = 20,
        RiddlerType_Head12 = 21,
        RiddlerType_Penguin = 22,
        RiddlerType_Penguin3 = 23,
        RiddlerType_Penguin6 = 24,
        RiddlerType_Penguin9 = 25,
        RiddlerType_Penguin12 = 26,
        RiddlerType_Under = 27,
        RiddlerType_Under3 = 28,
        RiddlerType_Under6 = 29,
        RiddlerType_Under9 = 30,
        RiddlerType_Under12 = 31,
        RiddlerType_Cipher = 32,
        RiddlerType_Map = 33,
        RiddlerType_Teeth = 34,
        RiddlerType_Teeth3 = 35,
        RiddlerType_Teeth6 = 36,
        RiddlerType_Teeth9 = 37,
        RiddlerType_Teeth12 = 38,
        RiddlerType_MAX = 39,
    }

    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FRiddleData
    {
        public unsafe BmSDK.FString Zone
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.FString room
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe BmSDK.FString Room2
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public unsafe BmSDK.FString EnableOnFlag
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        public unsafe byte RiddleIndex
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }

        public unsafe byte SpeechChapter
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 49); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 49); }; }
        }

        public readonly bool Equals(FRiddleData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 28)]
    public partial record struct FPlayableCharacterItem
    {
        public unsafe int BaseId
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe int Id
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe BmSDK.FString Name
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public unsafe bool bBad
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 20) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 20); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 20); }; }
        }

        public unsafe int Mask
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public readonly bool Equals(FPlayableCharacterItem other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FUpgradeItem
    {
        public unsafe BmSDK.FString ItemName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.BmGame.RGFxMovieBackScreen.UpgradeItemType ItemType
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieBackScreen.UpgradeItemType>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe BmSDK.FString AfterFlag
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        public unsafe BmSDK.FString PromptList
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        public unsafe byte SlotID
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }

        public unsafe byte Stages
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 41); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 41); }; }
        }

        public unsafe bool Buy
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 44) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 44); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 44); }; }
        }

        public unsafe BmSDK.BmGame.RPersistentData.ETutorialType Tutorial
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData.ETutorialType>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }

        public readonly bool Equals(FUpgradeItem other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 20)]
    public partial record struct FScreenSwitchData
    {
        public unsafe BmSDK.BmGame.RPlayerController.MapKeyType Type
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.MapKeyType>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe int param_int
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe BmSDK.FString param_string
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public readonly bool Equals(FScreenSwitchData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public unsafe BmSDK.BmGame.RPlayerController.EPCCheckFrame CurrentCheckFrame
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.EPCCheckFrame>(Ptr + 1472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1472); }
    }

    public unsafe BmSDK.BmGame.RPlayerController.EDeviceScanType DeviceScanType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.EDeviceScanType>(Ptr + 1473); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1473); }
    }

    public unsafe byte ControllerWasDisconnectedCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 1474); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1474); }
    }

    public unsafe BmSDK.BmGame.RPlayerController.MapKeyType MapKeyActiveType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.MapKeyType>(Ptr + 1475); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1475); }
    }

    public unsafe BmSDK.BmGame.RPersistentData.EBioCharacter LastCharacterBioUnlocked
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData.EBioCharacter>(Ptr + 1476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1476); }
    }

    public unsafe byte ScoreRating
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 1477); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1477); }
    }

    public unsafe BmSDK.Engine.UIDataStore_OnlineStats.EStatsFetchType FriendsListFetchType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataStore_OnlineStats.EStatsFetchType>(Ptr + 1478); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1478); }
    }

    public unsafe BmSDK.BmGame.RGameInfo.EPresenceID PresenceID
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameInfo.EPresenceID>(Ptr + 1479); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1479); }
    }

    public unsafe BmSDK.BmGame.RPersistentData.ECharacterViewer ViewerCharacter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData.ECharacterViewer>(Ptr + 1480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1480); }
    }

    public unsafe BmSDK.BmGame.RPlayerController.ETakedownFeature_Type TakedownFeatureType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.ETakedownFeature_Type>(Ptr + 1481); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1481); }
    }

    public unsafe byte bSavedIgnoreLook
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 1482); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1482); }
    }

    public unsafe byte bSavedIgnoreMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 1483); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1483); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform.EWaveformFunction CapeGlideBoostRumbleFunctionLeft
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform.EWaveformFunction>(Ptr + 1484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1484); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform.EWaveformFunction CapeGlideBoostRumbleFunctionRight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform.EWaveformFunction>(Ptr + 1485); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1485); }
    }

    public unsafe BmSDK.BmGame.RCornerWallMarkerBase.BatmanCoverCorners RealCornerType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCornerWallMarkerBase.BatmanCoverCorners>(Ptr + 1486); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1486); }
    }

    public unsafe BmSDK.BmGame.RCornerWallMarkerBase.BatmanCoverCorners CurrentCornerType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCornerWallMarkerBase.BatmanCoverCorners>(Ptr + 1487); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1487); }
    }

    public unsafe BmSDK.BmGame.RInventoryGadget.CoverCornerType PreferedCoverSide
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RInventoryGadget.CoverCornerType>(Ptr + 1488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1488); }
    }

    public unsafe BmSDK.BmGame.RPlayerController.KismetBatmanStates KismetState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController.KismetBatmanStates>(Ptr + 1489); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1489); }
    }

    public unsafe BmSDK.BmGame.RBM2IdleConfig.EInterrogationPose InterrogationPose
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBM2IdleConfig.EInterrogationPose>(Ptr + 1490); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1490); }
    }

    public unsafe byte CurrentCheatPos
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 1491); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1491); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FUpgradeItem> UpgradeItems
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FUpgradeItem>>(Ptr + 1492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1492); }
    }

    public unsafe BmSDK.TArray<BmSDK.FString> CreditsSectionOrderFull
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 1504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1504); }
    }

    public unsafe BmSDK.TArray<BmSDK.FString> CI_KeyMap
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 1516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1516); }
    }

    public unsafe BmSDK.TArray<BmSDK.FString> CI_KeyboardMap
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 1528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1528); }
    }

    public unsafe BmSDK.TArray<BmSDK.FString> CI_KeyboardMap2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 1540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1540); }
    }

    public unsafe float audio_cover
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1552); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FPlayableCharacterItem> PlayableCharactersV2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FPlayableCharacterItem>>(Ptr + 1556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1556); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FRiddleData> RiddleInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FRiddleData>>(Ptr + 1568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1568); }
    }

    public unsafe BmSDK.FName LastRiddleTypeSolved
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 1580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1580); }
    }

    public unsafe bool bAlwaysShowClimbDownPrompt
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bLevelUpImminent
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool LastPointsState
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bForceStorageUIShow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bRiddlerPickupDebugLabels
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bSpecialDontUnpauseAfterErrorUI
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bInformantScanActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bRiddlerPickupScanActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bDeviceScanActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bIsFinalDeviceScan
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bMostRecentCombatEndedInVictory
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bCustomBackscreenTested
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool CurrentEvidenceTrailActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool CurrentBroadcastInterceptActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool CurrentBroadcastInterceptSentToHud
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool CurrentSurveillanceInterceptActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool CurrentSurveillanceInterceptIsRingingPhone
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bGFxHideHUD
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bPauseExitAction
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bPredatorStatusOpen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bUsingGamepadStored
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bShouldBlockSubtitles
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bOptionsSavePending
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bPauseDelayed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bMusicAtmosPlaying
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bMusicThemePlaying
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bMusicChallengePlaying
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bHeadToHeadSpecialMoveRequested
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bHasDismissedChallengeResults
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bAutomaticallyDisplayScore
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool FadedAudio
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bIntroFinished
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1588); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1588); }
    }

    public unsafe bool bBlockCycleGadgets
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bSigningIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bConnectionDropped
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bReadingStats
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bStorageSelect
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bStorageSelectRetryUI
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bStorageSelectCheckExists
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bDisableLiveChecking
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bInCredits
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool Lobby_bReady
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bStartingCartoonPP
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bAllowCartoonPP
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bStartingBackScreenPP
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bAllowBackScreenPP
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bWasGoodPhoto
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bAutoJezChecked
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bIsLookingAtInteractableItem
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bIsLookingAtInterestingItem
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bCanTurnAndRun
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bGrappleMoving
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bAllowFakeTakedown
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bSpotted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bAbleToHideMove
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bCapeGlideDisabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bLedgeGrabDisabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bTunnelGratesDisabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bJustCrouched
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bIsInCrimeScene
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bHasResetPP
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bInvestigateMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bHideHudGadgets
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bLockForensics
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1592); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1592); }
    }

    public unsafe bool bEnableJokerLaugh
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bIgnoreNextForensicsButtonRelease
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bLockMap
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bAllowedToUseIteractableItems
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bForceBlendOutFinalDialogueCam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bIsMovingToDialoguePoint
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bIgnoreFirstCamCut
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bKilledByPod
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bKilledByThug
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bTravellingToWayPoint
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bReachedWayPoint
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bAimingWithBatarang
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool AttackButtonHeld
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool CoverButtonHeld
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bGadgetButtonHeld
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bForceCrouch
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bForcePawnRotationToFollowCamera
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bDisableRunInstantTurn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bControllerCentered
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bExitScanModeRequested
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bReturnToDetectiveModeOnExit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bTriggerBatarangCamera
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bIsRadioActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bIsRadioBAActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool DisplayFlashingText
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bDisableTakedowns
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bCurrentTakedownTargetIsStunned
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool TakedownVictimWasFrozen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bIsAboveTakedownTarget
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bIsAboveTakedownTargetBelow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool LockGlide
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bInGlideKickPose
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1596); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1596); }
    }

    public unsafe bool bCanTriggerPounce
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bTurnDisablesCameraDrag
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bDamageEffectDroppingOff
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bIgnoreGameOverPromptResult
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool CapeGlideDisabledDueToKickOff
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool UseRailingJumpAssistance
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool HasJustComeOutOfDive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool BoostGlide
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool HasSlowedDownAfterDiveBoost
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool ForceDiveBoost
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool PerformingInitialBoostDive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bJammedDetectiveModeGlitched
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bJammedDetectiveModeAudioActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool MovieShowBoolToRestoreWhenJammingCeases
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bIntiallyHiddenInCeilingMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bBodyDetectedDuringCeilingMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bDebugSpeedometer
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bDebugDrawNumPrimitives
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bDrawSmokeScreenTimer
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool UsedQuickGadget
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool QuickGadgetOnRT
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool UseLedgePerch
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bKeepMovementState
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bGrappleBetweenVantagePoints
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bEnteredVentWithoutBeingSeen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bEnteredVentViaTunnelGrate
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bSwingGrapple
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool InSoftCover
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool LockedToCorner
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool CoverLocked
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bShouldPeerDown
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool ShowingCrossHair
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1600); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1600); }
    }

    public unsafe bool bDebugStealthAttacks
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool AttackGlide
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool ButtonCover
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bOpeningDoor
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bComingOffRightTrigger
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bLeftTriggerBatarang
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool DLCJokerPlayable
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDestroyingPod
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bBeingGrabbed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bTryingToJumpOffRailing
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bPlayingFallSound
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDidCriticalFallCheck
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bIsCriticalFallHeight
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bIsDying
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool CapeGlideFromVantagePoint
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bFallGliding
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bForceCinematicMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bAlignJumpsToAxis
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDisableAutoJumping
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bForceGlide
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool BatarangReadied
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bForce1stPersonLookDirection
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDissalowRun
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bStopPlayerFallingOffEdges
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDoneCapeKickCamera
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDisplaySilentPredatorEscapeInstructions
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDisplayKOSmashInstructions
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bGrateHiddenInstructions
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bCeilingHiddenInstructions
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDisplaySixaxisSteerTutorial
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDisplayChopperGrappleFailedInstructions
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bDisplaySonicBatarangFail
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1604); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1604); }
    }

    public unsafe bool bRenderCornerPointDebug
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bHasGrappleBoostedThisGlide
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bRunOverridesGadget
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool AmIHiddenUnderAGrate
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bAllowPelvisCameraSway
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bDisableUseCover
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bQueuedEvade
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bHangingNearHangRope
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bDisableGadgetSelect
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bDisableGadgets
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bFirstHangFrame
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bUsingToggledCrouch
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bWaitingToDebounceRun
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bWaitingToDebounceCrouch
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bWaitingToDebounceCrouchForSwingCamera
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bTryingToGrappleLaunch
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bAllowOverLook
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bReadyToStartMatch
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bPoisoned
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bGrapplePressed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bAllowDemoMute
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool MuteAudioForDemo
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bAutoClimbFromWallStick
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bNewQuickGadgetControls
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bLookingFromSecondScreen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bAllowSuperGlideAttack
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bHasSpeedMutator
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bHasProjectileMutator
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bSlowdownAllowed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bShowingDoubleLineLauncherTutorial
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bEnygmaScreenTutorial
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bShowHostageTakenHelpPrompt
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1608); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1608); }
    }

    public unsafe bool bAttackFromLineLauncher
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bTriggerCinematicCam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bUnderFire
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bNewGamePlus
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bCatwomanReplay
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool RiddlerUnlockDeferredByCombat
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bInterrogationSetInvisibleToHelicopters
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bUnlockedPhysicalChallenges
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bStartedInterrogateTut
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bRaceInProgress
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bAllowFirstRiddlerTrophySpeech
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bDisableGrappleCancel
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bDisplayedGroundTakedownPrompt
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bCachedIsHidden
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool LoadingBankLineSpoke
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool LoadingBanksLoaded
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bNoDeathRumble
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool AllowHitReactionsInCinematicMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool JustDoneHangAttack
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe bool bFirstGrappleFrame
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1612); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1612); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FRiddlerPage> RiddlerPages
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FRiddlerPage>>(Ptr + 1616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1616); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieChallengeHUD HudMovieChallenge
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieChallengeHUD>(Ptr + 1628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1628); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieChallengeModifiers HudChallengeModifiers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieChallengeModifiers>(Ptr + 1632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1632); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieCampaignProgress HudMovieCampaignProgress
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieCampaignProgress>(Ptr + 1636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1636); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieHudExtendable HudMovieNew
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieHudExtendable>(Ptr + 1640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1640); }
    }

    public unsafe int HudMovieSide
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1644); }
    }

    public unsafe BmSDK.BmGame.RGFxMovie HudMoviePictureInPicture
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovie>(Ptr + 1648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1648); }
    }

    public unsafe BmSDK.BmGame.RGFxMovie TapeSubtitlesToMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovie>(Ptr + 1652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1652); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieBackScreen BackScreenMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieBackScreen>(Ptr + 1656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1656); }
    }

    public unsafe BmSDK.FString QueuedZsaszTapeForBackScreen
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1660); }
    }

    public unsafe float fZsaszInterTowerMovementPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1672); }
    }

    public unsafe float fZsaszPercentAccumulatedPerSecondOnTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1676); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1676); }
    }

    public unsafe float fZsaszTowerActivationMinPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1680); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1680); }
    }

    public unsafe float fZsaszTowerActivationPeriodRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1684); }
    }

    public unsafe float fZsaszTowerMinimumScoreToReach
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1688); }
    }

    public unsafe float fZsaszTowerMaximumScoreToReach
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1692); }
    }

    public unsafe float fZsaszIntroStartTimestamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1696); }
    }

    public unsafe int CurrentlyAvailableUpgradesCached
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1700); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieResonatorMinigame MinigameMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieResonatorMinigame>(Ptr + 1704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1704); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieUI PauseMenuMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieUI>(Ptr + 1708); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1708); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieUI LobbyMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieUI>(Ptr + 1712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1712); }
    }

    public unsafe BmSDK.BmGame.RGFxMovie CreditsMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovie>(Ptr + 1716); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1716); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieGenericError GenericErrorMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieGenericError>(Ptr + 1720); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1720); }
    }

    public unsafe BmSDK.FString saveDelayedFilename
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1724); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1724); }
    }

    public unsafe float CurrentHealthBarValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1736); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1736); }
    }

    public unsafe BmSDK.TArray<bool> bShowHealthBar
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 1740); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1740); }
    }

    public unsafe float TimeSinceDisplayedHealthBar
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1752); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1752); }
    }

    public unsafe float PeriodBeforeHideHealthBar
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1756); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1756); }
    }

    public unsafe int InitialUpgradeDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1760); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1760); }
    }

    public unsafe BmSDK.Engine.Pawn Music_CombatCameraActivePawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 1764); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1764); }
    }

    public unsafe BmSDK.BmGame.RSubtitleLookup RadioScannerSubtitleLookup
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSubtitleLookup>(Ptr + 1768); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1768); }
    }

    public unsafe float OtherPlayerHealthBarValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1772); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1772); }
    }

    public unsafe float TimeSinceDisplayedOtherPlayerHealthBar
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1776); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1776); }
    }

    public unsafe BmSDK.BmGame.RPawnVillain CurrentScanInformant
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 1780); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1780); }
    }

    public unsafe BmSDK.BmGame.RPickupBase RiddlerPickupTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPickupBase>(Ptr + 1784); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1784); }
    }

    public unsafe BmSDK.BmGame.RPawnFriendlyRobotBase CurrentScanRobot
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnFriendlyRobotBase>(Ptr + 1788); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1788); }
    }

    public unsafe BmSDK.BmGame.RHelicopterBase CurrentScanHelicopter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHelicopterBase>(Ptr + 1792); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1792); }
    }

    public unsafe float fDeviceScanInitialDataLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1796); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1796); }
    }

    public unsafe float fDeviceScanDataToGain
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1800); }
    }

    public unsafe float fDeviceScanTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1804); }
    }

    public unsafe float fDeviceScanPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1808); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1808); }
    }

    public unsafe float fDevicePreScanPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1812); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1812); }
    }

    public unsafe int iNumScannedHelicopters
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1816); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1816); }
    }

    public unsafe int NumHelicoptersToScanBeforeFind
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1820); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1820); }
    }

    public unsafe float HelicopterPrescanPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1824); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1824); }
    }

    public unsafe float HelicopterScanPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1828); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1828); }
    }

    public unsafe float HelicopterScanRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1832); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1832); }
    }

    public unsafe float HelicopterScanRangeWhenZoomed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1836); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1836); }
    }

    public unsafe float HelicopterScanRangeTooFar
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1840); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1840); }
    }

    public unsafe BmSDK.BmGame.RHelicopterBase CurrentAggressiveHelicopter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHelicopterBase>(Ptr + 1844); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1844); }
    }

    public unsafe int iInvisibleToHelicoptersCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1848); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1848); }
    }

    public unsafe BmSDK.BmGame.RSeqEvent_HelicopterAggroStateChanged CachedHelicopterAggroEvent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqEvent_HelicopterAggroStateChanged>(Ptr + 1852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1852); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RHelicopterBase> aHelicoptersInLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RHelicopterBase>>(Ptr + 1856); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1856); }
    }

    public unsafe float fHelicopterFlightControlHorizThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1868); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1868); }
    }

    public unsafe float fHelicopterFlightControlVertSeparation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1872); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1872); }
    }

    public unsafe BmSDK.BmGame.RSeqEvent_CustomBackscreenRequested CachedCustomBackscreenEvent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqEvent_CustomBackscreenRequested>(Ptr + 1876); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1876); }
    }

    public unsafe float fOverridePromptDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1880); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1880); }
    }

    public unsafe BmSDK.FString CurrentEvidenceTrail
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1884); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1884); }
    }

    public unsafe float LastTimeEvidenceFound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1896); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1896); }
    }

    public unsafe BmSDK.FString CurrentBroadcastInterceptRadioStation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1900); }
    }

    public unsafe BmSDK.FString CurrentBroadcastInterceptSpeaker
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1912); }
    }

    public unsafe BmSDK.FString CurrentBroadcastInterceptSpeakerLocalised
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1924); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1924); }
    }

    public unsafe BmSDK.GameObject CurrentBroadcastInterceptActor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GameObject>(Ptr + 1936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1936); }
    }

    public unsafe BmSDK.Engine.Actor CurrentSurveillanceInterceptActor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 1940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1940); }
    }

    public unsafe BmSDK.Engine.ParticleSystem SurveillanceParticleEffectTemplate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 1944); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1944); }
    }

    public unsafe BmSDK.FString MapKeyActiveTypeParams
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1948); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1948); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform TestRumble
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 1960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1960); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FScreenSwitchData> ScreenTriggerQueue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FScreenSwitchData>>(Ptr + 1964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1964); }
    }

    public unsafe float PredatorPromptTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1976); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1976); }
    }

    public unsafe BmSDK.FString ActiveScreenName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 1980); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1980); }
    }

    public unsafe BmSDK.BmGame.RGFxMovieScoreHUD HudMovieScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieScoreHUD>(Ptr + 1992); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1992); }
    }

    public unsafe int iHudScoreScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1996); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1996); }
    }

    public unsafe int iHudScoreOpponent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2000); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2000); }
    }

    public unsafe float fClientLastSentTimeValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2004); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2004); }
    }

    public unsafe float fHudScoreTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2008); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2008); }
    }

    public unsafe int iOtherPlayerHealth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2012); }
    }

    public unsafe int iOtherPlayerMaxHealth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2016); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2016); }
    }

    public unsafe BmSDK.BmGame.RPawnPlayer CombatPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayer>(Ptr + 2020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2020); }
    }

    public unsafe ref BmSDK.BmGame.RPlayerController.FHudComboData HudScoreCombo
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPlayerController.FHudComboData>(Ptr + 2024);

    public unsafe int iHead2HeadBank
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2044); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2044); }
    }

    public unsafe ref BmSDK.BmGame.RPlayerController.FChallengeCombatData HudChallengeCombatData
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPlayerController.FChallengeCombatData>(Ptr + 2048);

    public unsafe BmSDK.BmGame.RObjectiveMarker PlayerWaypoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RObjectiveMarker>(Ptr + 2076); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2076); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineFriend> FriendsList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineFriend>>(Ptr + 2080); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2080); }
    }

    public unsafe BmSDK.Engine.OnlineGameSettings GameSettings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameSettings>(Ptr + 2092); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2092); }
    }

    public unsafe BmSDK.BmGame.RProfileSettings ProfileSettings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RProfileSettings>(Ptr + 2096); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2096); }
    }

    public unsafe BmSDK.BmGame.ROnlineStatsRead StatsReadObject
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.ROnlineStatsRead>(Ptr + 2100); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2100); }
    }

    public unsafe int FetchMyRankRetry
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2104); }
    }

    public unsafe int DelayLiveChecking
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2108); }
    }

    public unsafe int Lobby_CharIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2112); }
    }

    public unsafe int Lobby_SkinIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2116); }
    }

    public unsafe BmSDK.FString Lobby_CharacterName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 2120); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2120); }
    }

    public unsafe BmSDK.BmGame.RCharacterViewerCamera ViewerCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCharacterViewerCamera>(Ptr + 2132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2132); }
    }

    public unsafe BmSDK.BmGame.RCartoonViewPostProcess CartoonPP
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCartoonViewPostProcess>(Ptr + 2136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2136); }
    }

    public unsafe float CartoonTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2140); }
    }

    public unsafe float CartoonPPSpeedMulDown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2144); }
    }

    public unsafe float CartoonPPSpeedMulUp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2148); }
    }

    public unsafe BmSDK.BmGame.RBackScreenViewPostProcess BackScreenPP
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBackScreenViewPostProcess>(Ptr + 2152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2152); }
    }

    public unsafe float BackScreenTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2156); }
    }

    public unsafe float BackScreenPPSpeedMulDown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2160); }
    }

    public unsafe float BackScreenPPSpeedMulUp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2164); }
    }

    public unsafe BmSDK.BmGame.RPhotoViewPostProcess PhotoPP
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPhotoViewPostProcess>(Ptr + 2168); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2168); }
    }

    public unsafe float PhotoPPTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2172); }
    }

    public unsafe BmSDK.BmGame.RGadgetSelect GadgetSelect
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGadgetSelect>(Ptr + 2176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2176); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FAutoJezRoute> AutoJezRoutes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FAutoJezRoute>>(Ptr + 2180); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2180); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FAutoJezChapter> AutoJezChapters
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FAutoJezChapter>>(Ptr + 2192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2192); }
    }

    public unsafe BmSDK.FString AutoJezLabel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 2204); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2204); }
    }

    public unsafe BmSDK.FString AutoJezRoomLabel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 2216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2216); }
    }

    public unsafe float HackGrappleEscape
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2228); }
    }

    public unsafe float GrappleAimTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2232); }
    }

    public unsafe float TimeToWaitForGrappleAim
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2236); }
    }

    public unsafe BmSDK.BmGame.RInteractInterface InteractableItem
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RInteractInterface>(Ptr + 2240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2240); }
    }

    public unsafe BmSDK.Engine.Actor InteractableItemActor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 2248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2248); }
    }

    public unsafe int numDroneBombsAlive
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2252); }
    }

    public unsafe int numDroneLODBombsAlive
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2256); }
    }

    public unsafe ref BmSDK.Rotator RunRotation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 2260);

    public unsafe BmSDK.FString LastRoomNameShown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 2272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2272); }
    }

    public unsafe BmSDK.BmGame.RExperienceSystem ExperienceSystem
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RExperienceSystem>(Ptr + 2284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2284); }
    }

    public unsafe BmSDK.BmGame.RHUDPrompt HUDPrompt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHUDPrompt>(Ptr + 2288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2288); }
    }

    public unsafe int CurrTakedowns
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2292); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2292); }
    }

    public unsafe int MaxTakedowns
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2296); }
    }

    public unsafe BmSDK.BmGame.RHidePoint CurrentHidePoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(Ptr + 2300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2300); }
    }

    public unsafe BmSDK.BmGame.RHidePoint PendingHidePoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(Ptr + 2304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2304); }
    }

    public unsafe BmSDK.BmGame.RHidePoint NextHidePoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(Ptr + 2308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2308); }
    }

    public unsafe BmSDK.BmGame.RHidePoint LastHidePoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(Ptr + 2312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2312); }
    }

    public unsafe BmSDK.BmGame.RHidePoint LampPostHidePoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(Ptr + 2316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2316); }
    }

    public unsafe float NextHideTravelTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2320); }
    }

    public unsafe int CurrentHideCamIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2324); }
    }

    public unsafe float CoverMoveTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2328); }
    }

    public unsafe float DelaySpecialMoves
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2332); }
    }

    public unsafe float CapeGlideSlideTurn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2336); }
    }

    public unsafe BmSDK.BmGame.RForensicsDevice CurrentForensicsDevice
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RForensicsDevice>(Ptr + 2340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2340); }
    }

    public unsafe BmSDK.BmGame.RCrimeSceneAsset CurrentCrimeScene
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCrimeSceneAsset>(Ptr + 2344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2344); }
    }

    public unsafe int NumEvidenceInCrimeSceneTotal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2348); }
    }

    public unsafe int NumEvidenceInCrimeSceneCollected
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2352); }
    }

    public unsafe BmSDK.FString CrimeSceneText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 2356); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2356); }
    }

    public unsafe BmSDK.BmGame.RForensicsInvestigator ForensicsInvestigator
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RForensicsInvestigator>(Ptr + 2368); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2368); }
    }

    public unsafe float ForensicsBloomValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2372); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2372); }
    }

    public unsafe float InvestigateOnTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2376); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2376); }
    }

    public unsafe float MapOpenTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2380); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2380); }
    }

    public unsafe float UpgradesOpenTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2384); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2384); }
    }

    public unsafe float RiddlerOpenTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2388); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2388); }
    }

    public unsafe float BioOpenTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2392); }
    }

    public unsafe float ControlledMoveToOldDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2396); }
    }

    public unsafe BmSDK.FName OldCameraState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 2400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2400); }
    }

    public unsafe BmSDK.BmGame.RDialogueCamera DialogueCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDialogueCamera>(Ptr + 2408); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2408); }
    }

    public unsafe float HoldDialogueCameraTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2412); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2412); }
    }

    public unsafe BmSDK.BmGame.RPawn TalkerInRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawn>(Ptr + 2416); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2416); }
    }

    public unsafe int framesSinceMatineeHasEnded
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2420); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2420); }
    }

    public unsafe float TimeInDialogueMode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2424); }
    }

    public unsafe BmSDK.BmGame.RTapePlayer AudioTelephonePlayer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RTapePlayer>(Ptr + 2428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2428); }
    }

    public unsafe BmSDK.BmGame.RRiddlePlayer AudioRiddlePlayer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RRiddlePlayer>(Ptr + 2432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2432); }
    }

    public unsafe BmSDK.BmGame.RNoDeleteCameraActor CinematicModeCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RNoDeleteCameraActor>(Ptr + 2436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2436); }
    }

    public unsafe BmSDK.BmGame.RSeqAct_MovePlayer MoveToAct
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_MovePlayer>(Ptr + 2440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2440); }
    }

    public unsafe BmSDK.BmGame.RSpecialMoveController CurrentSpecialMoveController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveController>(Ptr + 2444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2444); }
    }

    public unsafe BmSDK.BmGame.RSpecialMoveController CurrentAgilitySpecialMoveController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveController>(Ptr + 2448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2448); }
    }

    public unsafe BmSDK.BmGame.RSpecialMoveController CurrentCoverSpecialMoveController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveController>(Ptr + 2452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2452); }
    }

    public unsafe BmSDK.BmGame.RSpecialMoveController LeftMoveController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveController>(Ptr + 2456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2456); }
    }

    public unsafe BmSDK.BmGame.RSpecialMoveController RightMoveController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveController>(Ptr + 2460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2460); }
    }

    public unsafe BmSDK.Class SpecialMoveCameraClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 2464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2464); }
    }

    public unsafe BmSDK.BmGame.RAnimatedCameraActor SpecialMoveCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAnimatedCameraActor>(Ptr + 2468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2468); }
    }

    public unsafe BmSDK.BmGame.RInGameCinematicCam CinematicCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RInGameCinematicCam>(Ptr + 2472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2472); }
    }

    public unsafe BmSDK.BmGame.RVantagePointGrappleCamera VantagePointCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RVantagePointGrappleCamera>(Ptr + 2476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2476); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.AnimSet> SpecialMoveCameraAnimSets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.AnimSet>>(Ptr + 2480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2480); }
    }

    public unsafe BmSDK.BmGame.RAutoRescueCamera RescueCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAutoRescueCamera>(Ptr + 2492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2492); }
    }

    public unsafe BmSDK.BmGame.RDeathCamera DeathCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDeathCamera>(Ptr + 2496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2496); }
    }

    public unsafe BmSDK.BmGame.RBatarangCamera BatarangCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBatarangCamera>(Ptr + 2500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2500); }
    }

    public unsafe BmSDK.BmGame.RMultiTargetCamera MultiTargetCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RMultiTargetCamera>(Ptr + 2504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2504); }
    }

    public unsafe BmSDK.BmGame.RVantagePointMovementCamera VantagePointMovementCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RVantagePointMovementCamera>(Ptr + 2508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2508); }
    }

    public unsafe BmSDK.BmGame.RSpecialMoveConfig AgilitySpecialMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveConfig>(Ptr + 2512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2512); }
    }

    public unsafe ref BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator AgilitySpecialMoveLocator
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator>(Ptr + 2516);

    public unsafe BmSDK.BmGame.RSpecialMoveConfig CoverSpecialMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveConfig>(Ptr + 2628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2628); }
    }

    public unsafe ref BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator CoverSpecialMoveLocator
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator>(Ptr + 2632);

    public unsafe float CapeGlideTerminalVelocity
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2744); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2744); }
    }

    public unsafe float MaxCapeGlideTerminalVelocity
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2748); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2748); }
    }

    public unsafe float CapeGlideAccelRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2752); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2752); }
    }

    public unsafe float CapeGlideMaxLevelOffAlt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2756); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2756); }
    }

    public unsafe float CapeGlideMinLevelOffAlt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2760); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2760); }
    }

    public unsafe float CapeGlideBoostSoundParam
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2764); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2764); }
    }

    public unsafe float GlideBoostSoundParamRampUpTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2768); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2768); }
    }

    public unsafe int BoostGlideMinCameraPitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2772); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2772); }
    }

    public unsafe float CapeGlideCameraTurnSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2776); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2776); }
    }

    public unsafe float LastDesiredRoll
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2780); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2780); }
    }

    public unsafe float LastDesiredPitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2784); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2784); }
    }

    public unsafe BmSDK.BmGame.RAltitudeVolume CurrentAltitudeVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAltitudeVolume>(Ptr + 2788); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2788); }
    }

    public unsafe BmSDK.BmGame.RStealthTakeDownStage CurrentStealthTakeDown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RStealthTakeDownStage>(Ptr + 2792); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2792); }
    }

    public unsafe BmSDK.Engine.Actor InteractingObject
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 2796); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2796); }
    }

    public unsafe BmSDK.BmGame.RSilentPredatorCamera SilentPredatorCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSilentPredatorCamera>(Ptr + 2800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2800); }
    }

    public unsafe float AttackButtonPressedTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2804); }
    }

    public unsafe float TimeForSilentAttack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2808); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2808); }
    }

    public unsafe ref BmSDK.Rotator GlideRotator
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 2812);

    public unsafe float CapeGlideTurnProp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2824); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2824); }
    }

    public unsafe float CapeGlideRollSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2828); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2828); }
    }

    public unsafe float CapeGlideYawRollRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2832); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2832); }
    }

    public unsafe int CapeGlideMaxPitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2836); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2836); }
    }

    public unsafe int CapeGlideMinPitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2840); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2840); }
    }

    public unsafe int CapeBoostMaxPitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2844); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2844); }
    }

    public unsafe float CapeGlidePitchRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2848); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2848); }
    }

    public unsafe float CapeGlidePitchAccel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2852); }
    }

    public unsafe float CapeGlideMinSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2856); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2856); }
    }

    public unsafe float CapeGlideMaxSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2860); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2860); }
    }

    public unsafe float CapeGlideAccel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2864); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2864); }
    }

    public unsafe float CapeGlideDecel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2868); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2868); }
    }

    public unsafe float CapeGlideQuickAccel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2872); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2872); }
    }

    public unsafe float CapeGlideOverworldMinSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2876); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2876); }
    }

    public unsafe float CapeGlideMinDipTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2880); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2880); }
    }

    public unsafe float CapeGlideMaxDipTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2884); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2884); }
    }

    public unsafe int CapeGlideDippedMaxPitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 2888); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2888); }
    }

    public unsafe float CapeSoaringMaxPitchVelocityDiff
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2892); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2892); }
    }

    public unsafe float CapeSoaringMaxPitchPower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2896); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2896); }
    }

    public unsafe float CapeSoaringMaxAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2900); }
    }

    public unsafe float CapeSoaringVelocityPower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2904); }
    }

    public unsafe float CapeSoaringMinSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2908); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2908); }
    }

    public unsafe float CapeSoaringDecelPower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2912); }
    }

    public unsafe float CapeSoaringExtraDecel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2916); }
    }

    public unsafe float CapeGlidePitchPower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2920); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2920); }
    }

    public unsafe float CapeSoaringExtraPullUp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2924); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2924); }
    }

    public unsafe float CapeSoaringPullUpAssist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2928); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2928); }
    }

    public unsafe float CapeSoaringPullUpAssistTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2932); }
    }

    public unsafe float CapeGlideCameraTurnStrength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2936); }
    }

    public unsafe float BoostGlideAccelModifier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2940); }
    }

    public unsafe ref BmSDK.Rotator CapeGlidePawnRotError
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 2944);

    public unsafe float CapeGlideSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2956); }
    }

    public unsafe float CapeGlidePitchSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2960); }
    }

    public unsafe ref BmSDK.Engine.AkWwise.FAkSoundHandle RadioSoundHandle
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.AkWwise.FAkSoundHandle>(Ptr + 2964);

    public unsafe ref BmSDK.Engine.AkWwise.FAkSoundHandle RadioBASoundHandle
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.AkWwise.FAkSoundHandle>(Ptr + 2976);

    public unsafe float DodgeMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 2988); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 2988); }
    }

    public unsafe ref BmSDK.Rotator GlideViewModifier
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 2992);

    public unsafe ref System.Numerics.Vector3 RunDirection
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3004);

    public unsafe BmSDK.BmGame.RViewPostProcess GlidePostProcess
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RViewPostProcess>(Ptr + 3016); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3016); }
    }

    public unsafe BmSDK.BmGame.RViewPostProcess PlayerDamagePostProcess
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RViewPostProcess>(Ptr + 3020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3020); }
    }

    public unsafe float CurrentGlidePPStrength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3024); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3024); }
    }

    public unsafe float DesiredGlidePPStrength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3028); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3028); }
    }

    public unsafe float GlidePPMaxStrength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3032); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3032); }
    }

    public unsafe float CapeGlideCameraRotSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3036); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3036); }
    }

    public unsafe BmSDK.BmGame.RRescuePoint CurrentRescuePoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RRescuePoint>(Ptr + 3040); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3040); }
    }

    public unsafe BmSDK.BmGame.RKillVolume KillZone
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RKillVolume>(Ptr + 3044); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3044); }
    }

    public unsafe int StationaryCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3048); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3048); }
    }

    public unsafe BmSDK.Engine.Pawn CurrentBossPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 3052); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3052); }
    }

    public unsafe BmSDK.Engine.Actor CapeGlideTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 3056); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3056); }
    }

    public unsafe float BestCapeGlideTargetAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3060); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3060); }
    }

    public unsafe int CrawlSpaceCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3064); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3064); }
    }

    public unsafe BmSDK.BmGame.RPawnVillain CurrentTakedownTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 3068); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3068); }
    }

    public unsafe BmSDK.BmGame.RPawnVillain CurrentTakedownTarget2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 3072); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3072); }
    }

    public unsafe BmSDK.Engine.Actor TakedownFractureWall
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 3076); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3076); }
    }

    public unsafe BmSDK.BmGame.RRemoveableGrate TakedownRemoveableGrate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RRemoveableGrate>(Ptr + 3080); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3080); }
    }

    public unsafe ref BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator TakedownBarrier
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator>(Ptr + 3084);

    public unsafe float AboveTakedownTargetFloor2FloorHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3196); }
    }

    public unsafe float AboveTakedownSideDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3200); }
    }

    public unsafe float AboveTakedownExtraCeilingSpace
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3204); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3204); }
    }

    public unsafe float AboveTakedownMaxHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3208); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3208); }
    }

    public unsafe float AboveTakedownHorizontalRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3212); }
    }

    public unsafe ref System.Numerics.Vector3 AboveTakedownRailingDirection
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3216);

    public unsafe BmSDK.Engine.Actor AboveTakedownTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 3228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3228); }
    }

    public unsafe float BestSwingingTargetAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3232); }
    }

    public unsafe BmSDK.Engine.Actor SwingingAttackTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 3236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3236); }
    }

    public unsafe BmSDK.Engine.Actor SwingingAttackFractureWall
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 3240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3240); }
    }

    public unsafe float SwingingFreeLandSpace
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3244); }
    }

    public unsafe float SwingingMinFreeLandSpace
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3248); }
    }

    public unsafe float SwingingFreeRunningLandSpace
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3252); }
    }

    public unsafe ref System.Numerics.Vector3 SwingingFreeSpaceFloorLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3256);

    public unsafe float SwingTargetHorizontalRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3268); }
    }

    public unsafe float FreezeBossWindowTkdExtraRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3272); }
    }

    public unsafe BmSDK.BmGame.RBMPawnAIAnim CurrentCapeAttackTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMPawnAIAnim>(Ptr + 3276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3276); }
    }

    public unsafe BmSDK.BmGame.RPawnVillain LineLauncherTakedownTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 3280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3280); }
    }

    public unsafe BmSDK.BmGame.RPawnVillain InterrogationTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 3284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3284); }
    }

    public unsafe ref BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator CatwalkTakedownLocator
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator>(Ptr + 3288);

    public unsafe BmSDK.TArray<BmSDK.BmGame.RCrawlSpaceVolume> ActiveVolumes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RCrawlSpaceVolume>>(Ptr + 3400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3400); }
    }

    public unsafe BmSDK.TArray<BmSDK.FName> ActiveVolumeNames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 3412); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3412); }
    }

    public unsafe ref System.Numerics.Vector3 PawnVelocity
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3424);

    public unsafe ref System.Numerics.Vector3 LastGoodGrappleLoc
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3436);

    public unsafe ref System.Numerics.Vector3 GrappleLaunchLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3448);

    public unsafe float GrapplePullStrength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3460); }
    }

    public unsafe ref System.Numerics.Vector3 GrapplePullDirection
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3464);

    public unsafe float GrappleLegPullUpSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3476); }
    }

    public unsafe float CapeGlideLeftArmPullIn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3480); }
    }

    public unsafe float CapeGlideRightArmPullIn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3484); }
    }

    public unsafe int CapeGlideFromVantagePointPitchOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3488); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform DiveBombFFWaveForm
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 3492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3492); }
    }

    public unsafe float GlideBoostRumbleDescentMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3496); }
    }

    public unsafe float GlideBoostRumbleDescentMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3500); }
    }

    public unsafe int CapeGlideBoostMaxRumbleLeft
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3504); }
    }

    public unsafe int CapeGlideBoostMaxRumbleRight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3508); }
    }

    public unsafe int CapeGlideCurrentRumbleLeft
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3512); }
    }

    public unsafe int CapeGlideCurrentRumbleRight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3516); }
    }

    public unsafe float OldHealthPct
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3520); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FIntItems> InterestingItems
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FIntItems>>(Ptr + 3524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3524); }
    }

    public unsafe ref System.Numerics.Vector3 CornerLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3536);

    public unsafe ref BmSDK.Rotator CornerRotation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 3548);

    public unsafe float CornerLROffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3560); }
    }

    public unsafe ref System.Numerics.Vector3 LadderTop
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3564);

    public unsafe float FallingAttackHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3576); }
    }

    public unsafe BmSDK.Engine.Actor GlideKickTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 3580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3580); }
    }

    public unsafe float CurrentGlideLevelOff
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3584); }
    }

    public unsafe float DamageEffectTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3588); }
    }

    public unsafe float DamageEffectDropOff
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3592); }
    }

    public unsafe float MaxDamageEffectDamage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3596); }
    }

    public unsafe float DamageEffectDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3600); }
    }

    public unsafe float ShimmyMoveTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3604); }
    }

    public unsafe float fJammedDetectiveModeAudioLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3608); }
    }

    public unsafe BmSDK.GFxUI.SwfMovie MovieInfoToRestoreWhenJammingCeases
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(Ptr + 3612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3612); }
    }

    public unsafe float TimeInRun
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3616); }
    }

    public unsafe BmSDK.TArray<BmSDK.FName> MovementStates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 3620); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3620); }
    }

    public unsafe BmSDK.TArray<bool> MovementStateSelected
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 3632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3632); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMBehaviour> NPCSpeechBehaviour
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMBehaviour>>(Ptr + 3644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3644); }
    }

    public unsafe float MinFallHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3656); }
    }

    public unsafe int AmbRefCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3660); }
    }

    public unsafe BmSDK.BmGame.RBmBatmanCutscene BatmanCutscene
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBmBatmanCutscene>(Ptr + 3664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3664); }
    }

    public unsafe BmSDK.BmGame.RBMDeathCutscene DeathCutscene
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMDeathCutscene>(Ptr + 3668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3668); }
    }

    public unsafe BmSDK.FString DeathTip
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 3672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3672); }
    }

    public unsafe BmSDK.FString DeathMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 3684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3684); }
    }

    public unsafe float SwingGravity
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3696); }
    }

    public unsafe BmSDK.TArray<BmSDK.FName> CapeTrailBones
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 3700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3700); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.ParticleSystemComponent> CapeTrail
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.ParticleSystemComponent>>(Ptr + 3712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3712); }
    }

    public unsafe ref BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveTypesContainer SoftCoverEnvironmentTypes
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveTypesContainer>(Ptr + 3724);

    public unsafe float SoftCoverInDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3732); }
    }

    public unsafe float SoftCoverOutDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3736); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3736); }
    }

    public unsafe float TimeInSoftCover
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3740); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3740); }
    }

    public unsafe float TimeToTriggerSoftCover
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3744); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3744); }
    }

    public unsafe ref BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveTypesContainer PeerCameraType
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveTypesContainer>(Ptr + 3748);

    public unsafe ref BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveTypesContainer GlideDiveEdgeType
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveTypesContainer>(Ptr + 3756);

    public unsafe BmSDK.FName OverridableTransitionCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 3764); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3764); }
    }

    public unsafe float CombatCameraScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3772); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3772); }
    }

    public unsafe float TimeInCapeGlide
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3776); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3776); }
    }

    public unsafe float CapeGlideOrientationBlendTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3780); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3780); }
    }

    public unsafe int CapeGlideProtectionStatus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3784); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3784); }
    }

    public unsafe int MinVantagePointGlidePitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3788); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3788); }
    }

    public unsafe int FallingRescueVolumeCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3792); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3792); }
    }

    public unsafe float KillZoneTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3796); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3796); }
    }

    public unsafe float QuickFireBatarangTrigger
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3800); }
    }

    public unsafe float QuickGadgetTrigger
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3804); }
    }

    public unsafe float FallingTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3808); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3808); }
    }

    public unsafe float FallingStartHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3812); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3812); }
    }

    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId FallingIntoSwingTransition
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 3816);

    public unsafe int FallingIntoSwingPhase
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3820); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3820); }
    }

    public unsafe ref System.Numerics.Vector3 AutoAlignDirection
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3824);

    public unsafe BmSDK.BmGame.RPawnPlayer OriginalBatmanPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayer>(Ptr + 3836); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3836); }
    }

    public unsafe BmSDK.TArray<BmSDK.FName> HangUnfixedBones
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 3840); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3840); }
    }

    public unsafe BmSDK.TArray<BmSDK.FName> DangleUnfixedBones
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 3852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3852); }
    }

    public unsafe BmSDK.FString MovieDumpPath
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 3864); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3864); }
    }

    public unsafe ref BmSDK.Rotator Force1stPersonLookDirection
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 3876);

    public unsafe ref BmSDK.Rotator Force1stPersonLookDirectionOriginalDirection
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 3888);

    public unsafe float StateTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3900); }
    }

    public unsafe BmSDK.FName OverrideWalkCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 3904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3904); }
    }

    public unsafe BmSDK.FName OverrideAllCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 3912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3912); }
    }

    public unsafe BmSDK.FName OverrideVantageCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 3920); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3920); }
    }

    public unsafe BmSDK.FName OverrideCoverCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 3928); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3928); }
    }

    public unsafe BmSDK.Class LastDamageType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3936); }
    }

    public unsafe float BatarangUnequipTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3940); }
    }

    public unsafe ref System.Numerics.Vector3 LastGrappleLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3944);

    public unsafe float MinGrappleLengthThisGrapple
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3956); }
    }

    public unsafe float MinGrappleLengthThisGrappleTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3960); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RHidePoint> QuickGrappleSwings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RHidePoint>>(Ptr + 3964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3964); }
    }

    public unsafe float GargoyleEnteredTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3976); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3976); }
    }

    public unsafe BmSDK.Engine.Actor DisplayGroundTakedownInstructions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 3980); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3980); }
    }

    public unsafe ref System.Numerics.Vector3 GlideStartLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3984);

    public unsafe float GlideStartTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3996); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3996); }
    }

    public unsafe ref System.Numerics.Vector3 GlideOverWaterStartLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4000);

    public unsafe float DiveStartHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4012); }
    }

    public unsafe ref System.Numerics.Vector3 WalkStartLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4016);

    public unsafe BmSDK.BmGame.RAffectPlayerVolume AffectPlayerVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAffectPlayerVolume>(Ptr + 4028); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4028); }
    }

    public unsafe BmSDK.Engine.Volume ForceGlideVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Volume>(Ptr + 4032); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4032); }
    }

    public unsafe BmSDK.BmGame.RDisableEvadeVolume CurrentDisableEvadeVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDisableEvadeVolume>(Ptr + 4036); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4036); }
    }

    public unsafe BmSDK.Engine.Volume OverrideCreviceCameraVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Volume>(Ptr + 4040); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4040); }
    }

    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId CoverTurnTransition
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 4044);

    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId FallingPose
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 4048);

    public unsafe float LastTimeOutOfGrate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4052); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4052); }
    }

    public unsafe int NumKilledByBatclaw
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4056); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4056); }
    }

    public unsafe float LastBatclawKillTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4060); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4060); }
    }

    public unsafe float TunnelSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4064); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4064); }
    }

    public unsafe BmSDK.BmGame.RSeqAct_StartPredatorChallengeBase PredChallengeAction
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_StartPredatorChallengeBase>(Ptr + 4068); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4068); }
    }

    public unsafe BmSDK.Engine.RInteractionClass PredatorAttackTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionClass>(Ptr + 4072); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4072); }
    }

    public unsafe BmSDK.Engine.RInteractionClass GlideAttackTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionClass>(Ptr + 4076); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4076); }
    }

    public unsafe BmSDK.Engine.RInteractionClass InteractableTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionClass>(Ptr + 4080); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4080); }
    }

    public unsafe BmSDK.Engine.RInteractionClass TunnelGrates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionClass>(Ptr + 4084); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4084); }
    }

    public unsafe BmSDK.Engine.RInteractionClass SmashFractureGlassTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionClass>(Ptr + 4088); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4088); }
    }

    public unsafe BmSDK.Engine.RInteractionClass Grenades
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionClass>(Ptr + 4092); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4092); }
    }

    public unsafe BmSDK.Engine.RInteractionClass TakedownRopes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionClass>(Ptr + 4096); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4096); }
    }

    public unsafe BmSDK.Engine.PostProcessEffect AmbientOcclusionEffect
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PostProcessEffect>(Ptr + 4100); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4100); }
    }

    public unsafe BmSDK.BmGame.RBMPawnAI ForcedLookAtEnemy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMPawnAI>(Ptr + 4104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4104); }
    }

    public unsafe BmSDK.BmGame.RLadder LastLadder
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RLadder>(Ptr + 4108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4108); }
    }

    public unsafe BmSDK.BmGame.RCornerWallMarkerBase LastCornerPoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCornerWallMarkerBase>(Ptr + 4112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4112); }
    }

    public unsafe ref System.Numerics.Vector3 SaveGameLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4116);

    public unsafe ref BmSDK.Rotator SaveGameRotation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 4128);

    public unsafe float SaveGameSetTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4140); }
    }

    public unsafe ref System.Numerics.Vector3 SavedMovementRequestDir
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4144);

    public unsafe BmSDK.Engine.SavedMove CurrentSavedMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SavedMove>(Ptr + 4156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4156); }
    }

    public unsafe BmSDK.Engine.SavedMove CurrentLastSavedMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SavedMove>(Ptr + 4160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4160); }
    }

    public unsafe BmSDK.Engine.SavedMove CurrentOldSavedMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SavedMove>(Ptr + 4164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4164); }
    }

    public unsafe ref System.Numerics.Vector3 LastTakedownLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4168);

    public unsafe ref BmSDK.Rotator LastTakedownRotation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 4180);

    public unsafe int LastTakedownRandomChoice
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4192); }
    }

    public unsafe int ForceSilentTakedownIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4196); }
    }

    public unsafe int CheatTakedownIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4200); }
    }

    public unsafe ref System.Numerics.Vector3 InitialGrapplePos
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4204);

    public unsafe float GadgetUsedRecentlyTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4216); }
    }

    public unsafe float GrappleUsedRecentlyTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4220); }
    }

    public unsafe float PoisonRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4224); }
    }

    public unsafe float PoisonDamage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4228); }
    }

    public unsafe float PoisonKORegainAmount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4232); }
    }

    public unsafe BmSDK.BmGame.RSeqAct_HUDTimer ChallengeModifierTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_HUDTimer>(Ptr + 4236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4236); }
    }

    public unsafe ref System.Numerics.Vector3 NPCAvoidanceNPCDir
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4240);

    public unsafe ref System.Numerics.Vector3 NPCAvoidancePoint
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4252);

    public unsafe BmSDK.Engine.Actor NPCAvoidanceLookActor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 4264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4264); }
    }

    public unsafe float InitialTargetLockOnSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4268); }
    }

    public unsafe float AdditionalTargetLockOnSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4272); }
    }

    public unsafe int MaxSuperGlideAttackTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4276); }
    }

    public unsafe float SuperGlideAttackWidth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4280); }
    }

    public unsafe float SuperGlideAttackLength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4284); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPawnVillain> SuperGlideAttackTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPawnVillain>>(Ptr + 4288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4288); }
    }

    public unsafe int CurrentSuperGlideTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4300); }
    }

    public unsafe float CurrentSuperGlideBuildUpTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4304); }
    }

    public unsafe BmSDK.BmGame.RTauntVolume CurrentTauntVol
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RTauntVolume>(Ptr + 4308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4308); }
    }

    public unsafe float SpeedMutatorSpeedScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4312); }
    }

    public unsafe ref BmSDK.Rotator LastLookAround
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 4316);

    public unsafe float CurrentLookAroundBlendTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4328); }
    }

    public unsafe float RunCameraDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4332); }
    }

    public unsafe float RunCameraTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4336); }
    }

    public unsafe int KeyboardQuickGadget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4340); }
    }

    public unsafe BmSDK.Engine.Actor NeedsTickingFirst
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 4344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4344); }
    }

    public unsafe BmSDK.Engine.Pawn deathCamOverridePawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(Ptr + 4348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4348); }
    }

    public unsafe BmSDK.BmGame.RSeqAct_StopPlayerUsingGadgets StopGadgetAction
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_StopPlayerUsingGadgets>(Ptr + 4352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4352); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RPlayerController.FMoveNameString> MoveStrings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPlayerController.FMoveNameString>>(Ptr + 4356); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4356); }
    }

    public unsafe float SavedBoostHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4368); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4368); }
    }

    public unsafe BmSDK.BmGame.RSeqEvent_RiddlerProgressionAdvanced RiddlerProgressEventCached
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqEvent_RiddlerProgressionAdvanced>(Ptr + 4372); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4372); }
    }

    public unsafe int RiddlerProgressTotal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4376); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4376); }
    }

    public unsafe float InterrogationCloseRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4380); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4380); }
    }

    public unsafe float InterrogationCloseRangeDownTolerance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4384); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4384); }
    }

    public unsafe float InterrogationCloseRangeUpTolerance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4388); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4388); }
    }

    public unsafe float InterrogationCombatThugsCheckRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4392); }
    }

    public unsafe float LastInterrogationCheckFrame
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4396); }
    }

    public unsafe int SafeInterrogationFramesInARow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4400); }
    }

    public unsafe BmSDK.BmGame.RPawnVillain InterrogatablePredatorThug
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 4404); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4404); }
    }

    public unsafe BmSDK.TArray<BmSDK.FString> GadgetFlagsForAchievement
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 4408); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4408); }
    }

    public unsafe BmSDK.Engine.RDialogueLine LoadingBanksDialogueLine
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RDialogueLine>(Ptr + 4420); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4420); }
    }

    public unsafe BmSDK.TArray<System.Numerics.Vector3> ValidGrappleBoostDir
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.Numerics.Vector3>>(Ptr + 4424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4424); }
    }

    public unsafe BmSDK.TArray<byte> CheatCode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<byte>>(Ptr + 4436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4436); }
    }

    public unsafe BmSDK.TArray<byte> PCBigHeadModeCheatCode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<byte>>(Ptr + 4448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4448); }
    }

    public enum EGlideAttackTargettingType : byte
    {
        GATT_GlideAndDropAttack = 0,
        GATT_GlideAttackOnly = 1,
        GATT_DropAttackOnly = 2,
        GATT_CatwomanPounceAttack = 3,
        GATT_MAX = 4,
    }

    public enum EPCCheckFrame : byte
    {
        PCCF_InteractableItemFrame = 0,
        PCCF_StealthAttackTargetFrame = 1,
        PCCF_PCCheckFrameMAX = 2,
        PCCF_MAX = 3,
    }

    public enum JumpSpaceResult : byte
    {
        JSR_NoSpace = 0,
        JSR_NoGlide = 1,
        JSR_OK = 2,
        JSR_MAX = 3,
    }

    public enum MapKeyType : byte
    {
        MK_Upgrades = 0,
        MK_Map = 1,
        MK_Riddler = 2,
        MK_Bio = 3,
        MK_Enygma = 4,
        MK_Predator = 5,
        MK_Default = 6,
        MK_MAX = 7,
    }

    public enum StealthAttackType : byte
    {
        SAT_SilentTakedown = 0,
        SAT_FearTakedown = 1,
        SAT_MAX = 2,
    }

    [StructLayout(LayoutKind.Explicit, Size = 32)]
    public partial record struct FUnlockableDefinition
    {
        public unsafe BmSDK.FString Name
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe int Level
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe bool bSecret
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 16); }; }
        }

        public unsafe BmSDK.FString NeedsFlagSet
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public readonly bool Equals(FUnlockableDefinition other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }
}
