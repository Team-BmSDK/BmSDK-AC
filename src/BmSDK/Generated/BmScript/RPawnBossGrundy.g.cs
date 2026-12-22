#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RPawnBossGrundy<br/>
/// (size = 8736)
/// (flags = 10486326)
/// </summary>
public partial class RPawnBossGrundy : BmSDK.BmGame.RPawnBossGrundyBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnBossGrundy", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnBossGrundy.
    /// </summary>
    public static RPawnBossGrundy DefaultObject => (RPawnBossGrundy)StaticClass().DefaultObject;

    internal RPawnBossGrundy() { }

    /// <summary>
    /// Constructs a new RPawnBossGrundy
    /// </summary>
    public RPawnBossGrundy(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnBossGrundy(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossGrundy>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossGrundy>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossGrundy>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossGrundy>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossGrundy>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossGrundy>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossGrundy>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossGrundy>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_CreateBasicWeaponConfig;
    /// <summary>
    /// Function: CreateBasicWeaponConfig
    /// </summary>
    public unsafe override BmSDK.BmGame.RWeaponConfig CreateBasicWeaponConfig(BmSDK.GameObject NewOwner, BmSDK.TArray<BmSDK.Engine.AnimSet> AnimSets, BmSDK.Engine.AnimSet TurnAnimSet = default)
    {
        if (__name_CreateBasicWeaponConfig.Index == 0) __name_CreateBasicWeaponConfig = new("CreateBasicWeaponConfig");
        var funcManaged = this.FindFunction(__name_CreateBasicWeaponConfig, false);
        byte* paramsPtr = stackalloc byte[6900];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewOwner, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimSets, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TurnAnimSet, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RWeaponConfig>(paramsPtr + 20);
    }

    private static BmSDK.FName __name_dbgBlowPadsUp;
    /// <summary>
    /// Function: dbgBlowPadsUp
    /// </summary>
    public unsafe override void dbgBlowPadsUp()
    {
        if (__name_dbgBlowPadsUp.Index == 0) __name_dbgBlowPadsUp = new("dbgBlowPadsUp");
        var funcManaged = this.FindFunction(__name_dbgBlowPadsUp, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetAllPadsDamageStates;
    /// <summary>
    /// Function: SetAllPadsDamageStates
    /// </summary>
    public unsafe virtual void SetAllPadsDamageStates(int State)
    {
        if (__fn_SetAllPadsDamageStates?.IsValid != true) __fn_SetAllPadsDamageStates = this.FindFunction("SetAllPadsDamageStates", true);
        var funcManaged = __fn_SetAllPadsDamageStates;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(State, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetSmashReturnPoint;
    /// <summary>
    /// Function: SetSmashReturnPoint
    /// </summary>
    public unsafe virtual void SetSmashReturnPoint()
    {
        if (__name_SetSmashReturnPoint.Index == 0) __name_SetSmashReturnPoint = new("SetSmashReturnPoint");
        var funcManaged = this.FindFunction(__name_SetSmashReturnPoint, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReturnWeightToThisLocation;
    /// <summary>
    /// Function: ReturnWeightToThisLocation
    /// </summary>
    public unsafe virtual void ReturnWeightToThisLocation()
    {
        if (__name_ReturnWeightToThisLocation.Index == 0) __name_ReturnWeightToThisLocation = new("ReturnWeightToThisLocation");
        var funcManaged = this.FindFunction(__name_ReturnWeightToThisLocation, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EndChainRetraction;
    /// <summary>
    /// Function: EndChainRetraction
    /// </summary>
    public unsafe virtual void EndChainRetraction()
    {
        if (__name_EndChainRetraction.Index == 0) __name_EndChainRetraction = new("EndChainRetraction");
        var funcManaged = this.FindFunction(__name_EndChainRetraction, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsInBeamHitReact;
    /// <summary>
    /// Function: IsInBeamHitReact
    /// </summary>
    public unsafe virtual bool IsInBeamHitReact()
    {
        if (__fn_IsInBeamHitReact?.IsValid != true) __fn_IsInBeamHitReact = this.FindFunction("IsInBeamHitReact", true);
        var funcManaged = __fn_IsInBeamHitReact;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FlashBeamsOn;
    /// <summary>
    /// Function: FlashBeamsOn
    /// </summary>
    public unsafe virtual void FlashBeamsOn()
    {
        if (__fn_FlashBeamsOn?.IsValid != true) __fn_FlashBeamsOn = this.FindFunction("FlashBeamsOn", true);
        var funcManaged = __fn_FlashBeamsOn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FlashBeamsOff;
    /// <summary>
    /// Function: FlashBeamsOff
    /// </summary>
    public unsafe virtual void FlashBeamsOff()
    {
        if (__fn_FlashBeamsOff?.IsValid != true) __fn_FlashBeamsOff = this.FindFunction("FlashBeamsOff", true);
        var funcManaged = __fn_FlashBeamsOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishBeamHitReact;
    /// <summary>
    /// Function: FinishBeamHitReact
    /// </summary>
    public unsafe virtual void FinishBeamHitReact()
    {
        if (__fn_FinishBeamHitReact?.IsValid != true) __fn_FinishBeamHitReact = this.FindFunction("FinishBeamHitReact", true);
        var funcManaged = __fn_FinishBeamHitReact;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerBeamHitReact;
    /// <summary>
    /// Function: TriggerBeamHitReact
    /// </summary>
    public unsafe virtual void TriggerBeamHitReact()
    {
        if (__fn_TriggerBeamHitReact?.IsValid != true) __fn_TriggerBeamHitReact = this.FindFunction("TriggerBeamHitReact", true);
        var funcManaged = __fn_TriggerBeamHitReact;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerRoomShutdownScreenShake;
    /// <summary>
    /// Function: TriggerRoomShutdownScreenShake
    /// </summary>
    public unsafe virtual void TriggerRoomShutdownScreenShake()
    {
        if (__fn_TriggerRoomShutdownScreenShake?.IsValid != true) __fn_TriggerRoomShutdownScreenShake = this.FindFunction("TriggerRoomShutdownScreenShake", true);
        var funcManaged = __fn_TriggerRoomShutdownScreenShake;
        byte* paramsPtr = stackalloc byte[148];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverloadExplosion3;
    /// <summary>
    /// Function: OverloadExplosion3
    /// </summary>
    public unsafe virtual void OverloadExplosion3()
    {
        if (__fn_OverloadExplosion3?.IsValid != true) __fn_OverloadExplosion3 = this.FindFunction("OverloadExplosion3", true);
        var funcManaged = __fn_OverloadExplosion3;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverloadExplosion2;
    /// <summary>
    /// Function: OverloadExplosion2
    /// </summary>
    public unsafe virtual void OverloadExplosion2()
    {
        if (__fn_OverloadExplosion2?.IsValid != true) __fn_OverloadExplosion2 = this.FindFunction("OverloadExplosion2", true);
        var funcManaged = __fn_OverloadExplosion2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverloadExplosion1;
    /// <summary>
    /// Function: OverloadExplosion1
    /// </summary>
    public unsafe virtual void OverloadExplosion1()
    {
        if (__fn_OverloadExplosion1?.IsValid != true) __fn_OverloadExplosion1 = this.FindFunction("OverloadExplosion1", true);
        var funcManaged = __fn_OverloadExplosion1;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GrundyRumbleNotify;
    /// <summary>
    /// Function: GrundyRumbleNotify
    /// </summary>
    public unsafe virtual void GrundyRumbleNotify()
    {
        if (__fn_GrundyRumbleNotify?.IsValid != true) __fn_GrundyRumbleNotify = this.FindFunction("GrundyRumbleNotify", true);
        var funcManaged = __fn_GrundyRumbleNotify;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisablePadSmoke;
    /// <summary>
    /// Function: DisablePadSmoke
    /// </summary>
    public unsafe virtual void DisablePadSmoke()
    {
        if (__fn_DisablePadSmoke?.IsValid != true) __fn_DisablePadSmoke = this.FindFunction("DisablePadSmoke", true);
        var funcManaged = __fn_DisablePadSmoke;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnablePadSmoke;
    /// <summary>
    /// Function: EnablePadSmoke
    /// </summary>
    public unsafe virtual void EnablePadSmoke()
    {
        if (__fn_EnablePadSmoke?.IsValid != true) __fn_EnablePadSmoke = this.FindFunction("EnablePadSmoke", true);
        var funcManaged = __fn_EnablePadSmoke;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopExtraBeams;
    /// <summary>
    /// Function: StopExtraBeams
    /// </summary>
    public unsafe virtual void StopExtraBeams()
    {
        if (__fn_StopExtraBeams?.IsValid != true) __fn_StopExtraBeams = this.FindFunction("StopExtraBeams", true);
        var funcManaged = __fn_StopExtraBeams;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartExtraBeams;
    /// <summary>
    /// Function: StartExtraBeams
    /// </summary>
    public unsafe virtual void StartExtraBeams()
    {
        if (__fn_StartExtraBeams?.IsValid != true) __fn_StartExtraBeams = this.FindFunction("StartExtraBeams", true);
        var funcManaged = __fn_StartExtraBeams;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartRoomBits;
    /// <summary>
    /// Function: StartRoomBits
    /// </summary>
    public unsafe virtual void StartRoomBits()
    {
        if (__fn_StartRoomBits?.IsValid != true) __fn_StartRoomBits = this.FindFunction("StartRoomBits", true);
        var funcManaged = __fn_StartRoomBits;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopFailBeams;
    /// <summary>
    /// Function: StopFailBeams
    /// </summary>
    public unsafe virtual void StopFailBeams()
    {
        if (__fn_StopFailBeams?.IsValid != true) __fn_StopFailBeams = this.FindFunction("StopFailBeams", true);
        var funcManaged = __fn_StopFailBeams;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartFailBeams;
    /// <summary>
    /// Function: StartFailBeams
    /// </summary>
    public unsafe virtual void StartFailBeams()
    {
        if (__fn_StartFailBeams?.IsValid != true) __fn_StartFailBeams = this.FindFunction("StartFailBeams", true);
        var funcManaged = __fn_StartFailBeams;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFailBeams3;
    /// <summary>
    /// Function: TriggerFailBeams3
    /// </summary>
    public unsafe virtual void TriggerFailBeams3()
    {
        if (__fn_TriggerFailBeams3?.IsValid != true) __fn_TriggerFailBeams3 = this.FindFunction("TriggerFailBeams3", true);
        var funcManaged = __fn_TriggerFailBeams3;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFailBeams2;
    /// <summary>
    /// Function: TriggerFailBeams2
    /// </summary>
    public unsafe virtual void TriggerFailBeams2()
    {
        if (__fn_TriggerFailBeams2?.IsValid != true) __fn_TriggerFailBeams2 = this.FindFunction("TriggerFailBeams2", true);
        var funcManaged = __fn_TriggerFailBeams2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFailBeams1;
    /// <summary>
    /// Function: TriggerFailBeams1
    /// </summary>
    public unsafe virtual void TriggerFailBeams1()
    {
        if (__fn_TriggerFailBeams1?.IsValid != true) __fn_TriggerFailBeams1 = this.FindFunction("TriggerFailBeams1", true);
        var funcManaged = __fn_TriggerFailBeams1;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RewindIgniteAnimsToUncutPoint;
    /// <summary>
    /// Function: RewindIgniteAnimsToUncutPoint
    /// </summary>
    public unsafe virtual void RewindIgniteAnimsToUncutPoint()
    {
        if (__fn_RewindIgniteAnimsToUncutPoint?.IsValid != true) __fn_RewindIgniteAnimsToUncutPoint = this.FindFunction("RewindIgniteAnimsToUncutPoint", true);
        var funcManaged = __fn_RewindIgniteAnimsToUncutPoint;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IgniteCameraReturnFromCut;
    /// <summary>
    /// Function: IgniteCameraReturnFromCut
    /// </summary>
    public unsafe virtual void IgniteCameraReturnFromCut()
    {
        if (__fn_IgniteCameraReturnFromCut?.IsValid != true) __fn_IgniteCameraReturnFromCut = this.FindFunction("IgniteCameraReturnFromCut", true);
        var funcManaged = __fn_IgniteCameraReturnFromCut;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IgniteCameraCut;
    /// <summary>
    /// Function: IgniteCameraCut
    /// </summary>
    public unsafe virtual void IgniteCameraCut()
    {
        if (__fn_IgniteCameraCut?.IsValid != true) __fn_IgniteCameraCut = this.FindFunction("IgniteCameraCut", true);
        var funcManaged = __fn_IgniteCameraCut;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PenguinButtonPressed;
    /// <summary>
    /// Function: PenguinButtonPressed
    /// </summary>
    public unsafe virtual void PenguinButtonPressed()
    {
        if (__fn_PenguinButtonPressed?.IsValid != true) __fn_PenguinButtonPressed = this.FindFunction("PenguinButtonPressed", true);
        var funcManaged = __fn_PenguinButtonPressed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableFakeDeathBlockingVolumes;
    /// <summary>
    /// Function: EnableFakeDeathBlockingVolumes
    /// </summary>
    public unsafe virtual void EnableFakeDeathBlockingVolumes(bool bEnabled)
    {
        if (__fn_EnableFakeDeathBlockingVolumes?.IsValid != true) __fn_EnableFakeDeathBlockingVolumes = this.FindFunction("EnableFakeDeathBlockingVolumes", true);
        var funcManaged = __fn_EnableFakeDeathBlockingVolumes;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnabled, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterCrushButtonPress;
    /// <summary>
    /// Function: RegisterCrushButtonPress
    /// </summary>
    public unsafe virtual void RegisterCrushButtonPress()
    {
        if (__fn_RegisterCrushButtonPress?.IsValid != true) __fn_RegisterCrushButtonPress = this.FindFunction("RegisterCrushButtonPress", true);
        var funcManaged = __fn_RegisterCrushButtonPress;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActionPerformed;
    /// <summary>
    /// Function: ActionPerformed
    /// </summary>
    public unsafe override void ActionPerformed(BmSDK.BmGame.RGameInfo.EGameAction Action)
    {
        if (__name_ActionPerformed.Index == 0) __name_ActionPerformed = new("ActionPerformed");
        var funcManaged = this.FindFunction(__name_ActionPerformed, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetHelpTextState;
    /// <summary>
    /// Function: SetHelpTextState
    /// </summary>
    public unsafe virtual void SetHelpTextState()
    {
        if (__fn_SetHelpTextState?.IsValid != true) __fn_SetHelpTextState = this.FindFunction("SetHelpTextState", true);
        var funcManaged = __fn_SetHelpTextState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHelpText;
    /// <summary>
    /// Function: UpdateHelpText
    /// </summary>
    public unsafe virtual void UpdateHelpText(float UpdateTime)
    {
        if (__fn_UpdateHelpText?.IsValid != true) __fn_UpdateHelpText = this.FindFunction("UpdateHelpText", true);
        var funcManaged = __fn_UpdateHelpText;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GelPlaced;
    /// <summary>
    /// Function: GelPlaced
    /// </summary>
    public unsafe virtual bool GelPlaced()
    {
        if (__fn_GelPlaced?.IsValid != true) __fn_GelPlaced = this.FindFunction("GelPlaced", true);
        var funcManaged = __fn_GelPlaced;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RemovePlacedGel;
    /// <summary>
    /// Function: RemovePlacedGel
    /// </summary>
    public unsafe virtual void RemovePlacedGel()
    {
        if (__fn_RemovePlacedGel?.IsValid != true) __fn_RemovePlacedGel = this.FindFunction("RemovePlacedGel", true);
        var funcManaged = __fn_RemovePlacedGel;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateGrundyGlow;
    /// <summary>
    /// Function: UpdateGrundyGlow
    /// </summary>
    public unsafe virtual void UpdateGrundyGlow(float DeltaTime)
    {
        if (__fn_UpdateGrundyGlow?.IsValid != true) __fn_UpdateGrundyGlow = this.FindFunction("UpdateGrundyGlow", true);
        var funcManaged = __fn_UpdateGrundyGlow;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePadGlow;
    /// <summary>
    /// Function: UpdatePadGlow
    /// </summary>
    public unsafe virtual void UpdatePadGlow(float DeltaTime)
    {
        if (__fn_UpdatePadGlow?.IsValid != true) __fn_UpdatePadGlow = this.FindFunction("UpdatePadGlow", true);
        var funcManaged = __fn_UpdatePadGlow;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayHeartBeatAnim;
    /// <summary>
    /// Function: PlayHeartBeatAnim
    /// </summary>
    public unsafe virtual void PlayHeartBeatAnim()
    {
        if (__fn_PlayHeartBeatAnim?.IsValid != true) __fn_PlayHeartBeatAnim = this.FindFunction("PlayHeartBeatAnim", true);
        var funcManaged = __fn_PlayHeartBeatAnim;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeartBeat;
    /// <summary>
    /// Function: HeartBeat
    /// </summary>
    public unsafe virtual void HeartBeat()
    {
        if (__fn_HeartBeat?.IsValid != true) __fn_HeartBeat = this.FindFunction("HeartBeat", true);
        var funcManaged = __fn_HeartBeat;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHeartBeat;
    /// <summary>
    /// Function: UpdateHeartBeat
    /// </summary>
    public unsafe virtual void UpdateHeartBeat(float DeltaTime)
    {
        if (__fn_UpdateHeartBeat?.IsValid != true) __fn_UpdateHeartBeat = this.FindFunction("UpdateHeartBeat", true);
        var funcManaged = __fn_UpdateHeartBeat;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableHeartAnim;
    /// <summary>
    /// Function: EnableHeartAnim
    /// </summary>
    public unsafe virtual void EnableHeartAnim()
    {
        if (__fn_EnableHeartAnim?.IsValid != true) __fn_EnableHeartAnim = this.FindFunction("EnableHeartAnim", true);
        var funcManaged = __fn_EnableHeartAnim;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableHeartAnim;
    /// <summary>
    /// Function: DisableHeartAnim
    /// </summary>
    public unsafe virtual void DisableHeartAnim()
    {
        if (__fn_DisableHeartAnim?.IsValid != true) __fn_DisableHeartAnim = this.FindFunction("DisableHeartAnim", true);
        var funcManaged = __fn_DisableHeartAnim;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearDrumPads;
    /// <summary>
    /// Function: ClearDrumPads
    /// </summary>
    public unsafe virtual void ClearDrumPads()
    {
        if (__fn_ClearDrumPads?.IsValid != true) __fn_ClearDrumPads = this.FindFunction("ClearDrumPads", true);
        var funcManaged = __fn_ClearDrumPads;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartDrumPads;
    /// <summary>
    /// Function: StartDrumPads
    /// </summary>
    public unsafe virtual void StartDrumPads()
    {
        if (__fn_StartDrumPads?.IsValid != true) __fn_StartDrumPads = this.FindFunction("StartDrumPads", true);
        var funcManaged = __fn_StartDrumPads;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeartBeatMarker;
    /// <summary>
    /// Function: HeartBeatMarker
    /// </summary>
    public unsafe virtual void HeartBeatMarker(int CallbackFlags, int MarkerID)
    {
        if (__fn_HeartBeatMarker?.IsValid != true) __fn_HeartBeatMarker = this.FindFunction("HeartBeatMarker", true);
        var funcManaged = __fn_HeartBeatMarker;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CallbackFlags, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MarkerID, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetPadGroupPos;
    /// <summary>
    /// Function: GetPadGroupPos
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetPadGroupPos(int padGroup)
    {
        if (__fn_GetPadGroupPos?.IsValid != true) __fn_GetPadGroupPos = this.FindFunction("GetPadGroupPos", true);
        var funcManaged = __fn_GetPadGroupPos;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(padGroup, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsPadGroupActive;
    /// <summary>
    /// Function: IsPadGroupActive
    /// </summary>
    public unsafe virtual bool IsPadGroupActive(int padGroup)
    {
        if (__fn_IsPadGroupActive?.IsValid != true) __fn_IsPadGroupActive = this.FindFunction("IsPadGroupActive", true);
        var funcManaged = __fn_IsPadGroupActive;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(padGroup, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_TriggerPadDetonateEvent;
    /// <summary>
    /// Function: TriggerPadDetonateEvent
    /// </summary>
    public unsafe virtual void TriggerPadDetonateEvent()
    {
        if (__fn_TriggerPadDetonateEvent?.IsValid != true) __fn_TriggerPadDetonateEvent = this.FindFunction("TriggerPadDetonateEvent", true);
        var funcManaged = __fn_TriggerPadDetonateEvent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawPadDebug;
    /// <summary>
    /// Function: DrawPadDebug
    /// </summary>
    public unsafe virtual void DrawPadDebug()
    {
        if (__fn_DrawPadDebug?.IsValid != true) __fn_DrawPadDebug = this.FindFunction("DrawPadDebug", true);
        var funcManaged = __fn_DrawPadDebug;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BlowUpPadGroup;
    /// <summary>
    /// Function: BlowUpPadGroup
    /// </summary>
    public unsafe virtual void BlowUpPadGroup(int padGroup)
    {
        if (__fn_BlowUpPadGroup?.IsValid != true) __fn_BlowUpPadGroup = this.FindFunction("BlowUpPadGroup", true);
        var funcManaged = __fn_BlowUpPadGroup;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(padGroup, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrumPadExploded;
    /// <summary>
    /// Function: DrumPadExploded
    /// </summary>
    public unsafe virtual void DrumPadExploded(BmSDK.BmScript.RGrundyDrumPad HitPad)
    {
        if (__fn_DrumPadExploded?.IsValid != true) __fn_DrumPadExploded = this.FindFunction("DrumPadExploded", true);
        var funcManaged = __fn_DrumPadExploded;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitPad, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoMachineDisableRumble;
    /// <summary>
    /// Function: DoMachineDisableRumble
    /// </summary>
    public unsafe virtual void DoMachineDisableRumble()
    {
        if (__fn_DoMachineDisableRumble?.IsValid != true) __fn_DoMachineDisableRumble = this.FindFunction("DoMachineDisableRumble", true);
        var funcManaged = __fn_DoMachineDisableRumble;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ElectricPillarsShouldBeOn;
    /// <summary>
    /// Function: ElectricPillarsShouldBeOn
    /// </summary>
    public unsafe virtual bool ElectricPillarsShouldBeOn()
    {
        if (__fn_ElectricPillarsShouldBeOn?.IsValid != true) __fn_ElectricPillarsShouldBeOn = this.FindFunction("ElectricPillarsShouldBeOn", true);
        var funcManaged = __fn_ElectricPillarsShouldBeOn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ArePadsVulnerable;
    /// <summary>
    /// Function: ArePadsVulnerable
    /// </summary>
    public unsafe virtual bool ArePadsVulnerable()
    {
        if (__name_ArePadsVulnerable.Index == 0) __name_ArePadsVulnerable = new("ArePadsVulnerable");
        var funcManaged = this.FindFunction(__name_ArePadsVulnerable, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsOnBeat;
    /// <summary>
    /// Function: IsOnBeat
    /// </summary>
    public unsafe virtual bool IsOnBeat(BmSDK.BmScript.RPawnBossGrundy.eGrundyBeatMatch beatMatchType = default)
    {
        if (__fn_IsOnBeat?.IsValid != true) __fn_IsOnBeat = this.FindFunction("IsOnBeat", true);
        var funcManaged = __fn_IsOnBeat;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(beatMatchType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_StartHUD;
    /// <summary>
    /// Function: StartHUD
    /// </summary>
    public unsafe virtual void StartHUD()
    {
        if (__fn_StartHUD?.IsValid != true) __fn_StartHUD = this.FindFunction("StartHUD", true);
        var funcManaged = __fn_StartHUD;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHud;
    /// <summary>
    /// Function: UpdateHud
    /// </summary>
    public unsafe virtual void UpdateHud(float TimeDelta)
    {
        if (__fn_UpdateHud?.IsValid != true) __fn_UpdateHud = this.FindFunction("UpdateHud", true);
        var funcManaged = __fn_UpdateHud;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TimeDelta, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopElectrics;
    /// <summary>
    /// Function: StopElectrics
    /// </summary>
    public unsafe virtual void StopElectrics()
    {
        if (__fn_StopElectrics?.IsValid != true) __fn_StopElectrics = this.FindFunction("StopElectrics", true);
        var funcManaged = __fn_StopElectrics;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GeneratorPunch;
    /// <summary>
    /// Function: GeneratorPunch
    /// </summary>
    public unsafe virtual void GeneratorPunch()
    {
        if (__fn_GeneratorPunch?.IsValid != true) __fn_GeneratorPunch = this.FindFunction("GeneratorPunch", true);
        var funcManaged = __fn_GeneratorPunch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartElectrics;
    /// <summary>
    /// Function: StartElectrics
    /// </summary>
    public unsafe virtual void StartElectrics()
    {
        if (__fn_StartElectrics?.IsValid != true) __fn_StartElectrics = this.FindFunction("StartElectrics", true);
        var funcManaged = __fn_StartElectrics;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PreStartElectrics;
    /// <summary>
    /// Function: PreStartElectrics
    /// </summary>
    public unsafe virtual void PreStartElectrics()
    {
        if (__fn_PreStartElectrics?.IsValid != true) __fn_PreStartElectrics = this.FindFunction("PreStartElectrics", true);
        var funcManaged = __fn_PreStartElectrics;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayGrundyImpactSound;
    /// <summary>
    /// Function: PlayGrundyImpactSound
    /// </summary>
    public unsafe virtual void PlayGrundyImpactSound(bool bBigBlow)
    {
        if (__fn_PlayGrundyImpactSound?.IsValid != true) __fn_PlayGrundyImpactSound = this.FindFunction("PlayGrundyImpactSound", true);
        var funcManaged = __fn_PlayGrundyImpactSound;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBigBlow, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamageGrundy;
    /// <summary>
    /// Function: DamageGrundy
    /// </summary>
    public unsafe virtual bool DamageGrundy(float DamageAmount, bool canTriggerStageTransition, bool canTriggerDaze = default)
    {
        if (__name_DamageGrundy.Index == 0) __name_DamageGrundy = new("DamageGrundy");
        var funcManaged = this.FindFunction(__name_DamageGrundy, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageAmount, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(canTriggerStageTransition, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(canTriggerDaze, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_CanRepelAttack;
    /// <summary>
    /// Function: CanRepelAttack
    /// </summary>
    public unsafe override bool CanRepelAttack(BmSDK.BmGame.RPawnCombat Attacker, BmSDK.Class DamageType)
    {
        if (__name_CanRepelAttack.Index == 0) __name_CanRepelAttack = new("CanRepelAttack");
        var funcManaged = this.FindFunction(__name_CanRepelAttack, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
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

    private static BmSDK.Function __fn_BatmanInRangeForStomp;
    /// <summary>
    /// Function: BatmanInRangeForStomp
    /// </summary>
    public unsafe virtual bool BatmanInRangeForStomp()
    {
        if (__fn_BatmanInRangeForStomp?.IsValid != true) __fn_BatmanInRangeForStomp = this.FindFunction("BatmanInRangeForStomp", true);
        var funcManaged = __fn_BatmanInRangeForStomp;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_AllowCamera;
    /// <summary>
    /// Function: AllowCamera
    /// </summary>
    public unsafe override bool AllowCamera(BmSDK.BmGame.RSpecialMoveConfig SpecialMove)
    {
        if (__name_AllowCamera.Index == 0) __name_AllowCamera = new("AllowCamera");
        var funcManaged = this.FindFunction(__name_AllowCamera, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpecialMove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PrepareMaterials;
    /// <summary>
    /// Function: PrepareMaterials
    /// </summary>
    public unsafe virtual void PrepareMaterials()
    {
        if (__fn_PrepareMaterials?.IsValid != true) __fn_PrepareMaterials = this.FindFunction("PrepareMaterials", true);
        var funcManaged = __fn_PrepareMaterials;
        byte* paramsPtr = stackalloc byte[8];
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

    private static BmSDK.Function __fn_SpawnMaggots;
    /// <summary>
    /// Function: SpawnMaggots
    /// </summary>
    public unsafe virtual void SpawnMaggots()
    {
        if (__fn_SpawnMaggots?.IsValid != true) __fn_SpawnMaggots = this.FindFunction("SpawnMaggots", true);
        var funcManaged = __fn_SpawnMaggots;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetMaggotDamage;
    /// <summary>
    /// Function: GetMaggotDamage
    /// </summary>
    public unsafe virtual float GetMaggotDamage()
    {
        if (__fn_GetMaggotDamage?.IsValid != true) __fn_GetMaggotDamage = this.FindFunction("GetMaggotDamage", true);
        var funcManaged = __fn_GetMaggotDamage;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetMaggotSpawnSocket;
    /// <summary>
    /// Function: GetMaggotSpawnSocket
    /// </summary>
    public unsafe virtual BmSDK.FName GetMaggotSpawnSocket()
    {
        if (__fn_GetMaggotSpawnSocket?.IsValid != true) __fn_GetMaggotSpawnSocket = this.FindFunction("GetMaggotSpawnSocket", true);
        var funcManaged = __fn_GetMaggotSpawnSocket;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_KeepInView;
    /// <summary>
    /// Function: KeepInView
    /// </summary>
    public unsafe virtual void KeepInView(BmSDK.Engine.Actor Pawn, float MaxYaw = default)
    {
        if (__fn_KeepInView?.IsValid != true) __fn_KeepInView = this.FindFunction("KeepInView", true);
        var funcManaged = __fn_KeepInView;
        byte* paramsPtr = stackalloc byte[88];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxYaw, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateKeepInViewTarget;
    /// <summary>
    /// Function: UpdateKeepInViewTarget
    /// </summary>
    public unsafe virtual void UpdateKeepInViewTarget()
    {
        if (__fn_UpdateKeepInViewTarget?.IsValid != true) __fn_UpdateKeepInViewTarget = this.FindFunction("UpdateKeepInViewTarget", true);
        var funcManaged = __fn_UpdateKeepInViewTarget;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateVFXPositions;
    /// <summary>
    /// Function: UpdateVFXPositions
    /// </summary>
    public unsafe virtual void UpdateVFXPositions()
    {
        if (__fn_UpdateVFXPositions?.IsValid != true) __fn_UpdateVFXPositions = this.FindFunction("UpdateVFXPositions", true);
        var funcManaged = __fn_UpdateVFXPositions;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamagedBy;
    /// <summary>
    /// Function: DamagedBy
    /// </summary>
    public unsafe override BmSDK.BmGame.RPawnCombat.DamageResult DamagedBy(BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo)
    {
        if (__name_DamagedBy.Index == 0) __name_DamagedBy = new("DamagedBy");
        var funcManaged = this.FindFunction(__name_DamagedBy, false);
        byte* paramsPtr = stackalloc byte[245];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgInfo, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat.DamageResult>(paramsPtr + 244);
    }

    private static BmSDK.Function __fn_DisallowBeating;
    /// <summary>
    /// Function: DisallowBeating
    /// </summary>
    public unsafe virtual void DisallowBeating()
    {
        if (__fn_DisallowBeating?.IsValid != true) __fn_DisallowBeating = this.FindFunction("DisallowBeating", true);
        var funcManaged = __fn_DisallowBeating;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AllowBeating;
    /// <summary>
    /// Function: AllowBeating
    /// </summary>
    public unsafe virtual void AllowBeating()
    {
        if (__fn_AllowBeating?.IsValid != true) __fn_AllowBeating = this.FindFunction("AllowBeating", true);
        var funcManaged = __fn_AllowBeating;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BossCanTakeGooHit;
    /// <summary>
    /// Function: BossCanTakeGooHit
    /// </summary>
    public unsafe override bool BossCanTakeGooHit()
    {
        if (__name_BossCanTakeGooHit.Index == 0) __name_BossCanTakeGooHit = new("BossCanTakeGooHit");
        var funcManaged = this.FindFunction(__name_BossCanTakeGooHit, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanBeGlideKicked;
    /// <summary>
    /// Function: CanBeGlideKicked
    /// </summary>
    public unsafe override bool CanBeGlideKicked()
    {
        if (__name_CanBeGlideKicked.Index == 0) __name_CanBeGlideKicked = new("CanBeGlideKicked");
        var funcManaged = this.FindFunction(__name_CanBeGlideKicked, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsBoss;
    /// <summary>
    /// Function: IsBoss
    /// </summary>
    public unsafe override bool IsBoss()
    {
        if (__name_IsBoss.Index == 0) __name_IsBoss = new("IsBoss");
        var funcManaged = this.FindFunction(__name_IsBoss, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DouseFlames;
    /// <summary>
    /// Function: DouseFlames
    /// </summary>
    public unsafe virtual void DouseFlames()
    {
        if (__fn_DouseFlames?.IsValid != true) __fn_DouseFlames = this.FindFunction("DouseFlames", true);
        var funcManaged = __fn_DouseFlames;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRibsDamageState;
    /// <summary>
    /// Function: SetRibsDamageState
    /// </summary>
    public unsafe virtual void SetRibsDamageState(int Index, bool doFX = default)
    {
        if (__fn_SetRibsDamageState?.IsValid != true) __fn_SetRibsDamageState = this.FindFunction("SetRibsDamageState", true);
        var funcManaged = __fn_SetRibsDamageState;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(doFX, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetDepthBiasOnEmissive;
    /// <summary>
    /// Function: SetDepthBiasOnEmissive
    /// </summary>
    public unsafe virtual void SetDepthBiasOnEmissive()
    {
        if (__fn_SetDepthBiasOnEmissive?.IsValid != true) __fn_SetDepthBiasOnEmissive = this.FindFunction("SetDepthBiasOnEmissive", true);
        var funcManaged = __fn_SetDepthBiasOnEmissive;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwapToBurntMats;
    /// <summary>
    /// Function: SwapToBurntMats
    /// </summary>
    public unsafe virtual void SwapToBurntMats()
    {
        if (__fn_SwapToBurntMats?.IsValid != true) __fn_SwapToBurntMats = this.FindFunction("SwapToBurntMats", true);
        var funcManaged = __fn_SwapToBurntMats;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchToUnBurnt;
    /// <summary>
    /// Function: SwitchToUnBurnt
    /// </summary>
    public unsafe virtual void SwitchToUnBurnt()
    {
        if (__fn_SwitchToUnBurnt?.IsValid != true) __fn_SwitchToUnBurnt = this.FindFunction("SwitchToUnBurnt", true);
        var funcManaged = __fn_SwitchToUnBurnt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchToBurnt;
    /// <summary>
    /// Function: SwitchToBurnt
    /// </summary>
    public unsafe virtual void SwitchToBurnt()
    {
        if (__fn_SwitchToBurnt?.IsValid != true) __fn_SwitchToBurnt = this.FindFunction("SwitchToBurnt", true);
        var funcManaged = __fn_SwitchToBurnt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Ignite2;
    /// <summary>
    /// Function: Ignite2
    /// </summary>
    public unsafe virtual void Ignite2()
    {
        if (__fn_Ignite2?.IsValid != true) __fn_Ignite2 = this.FindFunction("Ignite2", true);
        var funcManaged = __fn_Ignite2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Ignite;
    /// <summary>
    /// Function: Ignite
    /// </summary>
    public unsafe override void Ignite()
    {
        if (__name_Ignite.Index == 0) __name_Ignite = new("Ignite");
        var funcManaged = this.FindFunction(__name_Ignite, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InputRightStick;
    /// <summary>
    /// Function: InputRightStick
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 InputRightStick()
    {
        if (__fn_InputRightStick?.IsValid != true) __fn_InputRightStick = this.FindFunction("InputRightStick", true);
        var funcManaged = __fn_InputRightStick;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SpawnSpecialAttack;
    /// <summary>
    /// Function: SpawnSpecialAttack
    /// </summary>
    public unsafe override bool SpawnSpecialAttack(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn, BmSDK.Class dmgType)
    {
        if (__name_SpawnSpecialAttack.Index == 0) __name_SpawnSpecialAttack = new("SpawnSpecialAttack");
        var funcManaged = this.FindFunction(__name_SpawnSpecialAttack, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_CanRedirect;
    /// <summary>
    /// Function: CanRedirect
    /// </summary>
    public unsafe override bool CanRedirect()
    {
        if (__name_CanRedirect.Index == 0) __name_CanRedirect = new("CanRedirect");
        var funcManaged = this.FindFunction(__name_CanRedirect, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_EnableKeepInView;
    /// <summary>
    /// Function: EnableKeepInView
    /// </summary>
    public unsafe virtual void EnableKeepInView()
    {
        if (__fn_EnableKeepInView?.IsValid != true) __fn_EnableKeepInView = this.FindFunction("EnableKeepInView", true);
        var funcManaged = __fn_EnableKeepInView;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MudSplatter;
    /// <summary>
    /// Function: MudSplatter
    /// </summary>
    public unsafe virtual void MudSplatter()
    {
        if (__fn_MudSplatter?.IsValid != true) __fn_MudSplatter = this.FindFunction("MudSplatter", true);
        var funcManaged = __fn_MudSplatter;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveCounterIcon;
    /// <summary>
    /// Function: RemoveCounterIcon
    /// </summary>
    public unsafe override void RemoveCounterIcon()
    {
        if (__name_RemoveCounterIcon.Index == 0) __name_RemoveCounterIcon = new("RemoveCounterIcon");
        var funcManaged = this.FindFunction(__name_RemoveCounterIcon, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StopAttackingFX;
    /// <summary>
    /// Function: StopAttackingFX
    /// </summary>
    public unsafe override void StopAttackingFX(bool bSuccess = default)
    {
        if (__name_StopAttackingFX.Index == 0) __name_StopAttackingFX = new("StopAttackingFX");
        var funcManaged = this.FindFunction(__name_StopAttackingFX, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSuccess, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartAttackingFX;
    /// <summary>
    /// Function: StartAttackingFX
    /// </summary>
    public unsafe override void StartAttackingFX(int CTypeInt, BmSDK.BmGame.RPlayerController PC = default)
    {
        if (__name_StartAttackingFX.Index == 0) __name_StartAttackingFX = new("StartAttackingFX");
        var funcManaged = this.FindFunction(__name_StartAttackingFX, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CTypeInt, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayPunchedInHeadAnim;
    /// <summary>
    /// Function: PlayPunchedInHeadAnim
    /// </summary>
    public unsafe virtual void PlayPunchedInHeadAnim(bool bLeftPunch)
    {
        if (__fn_PlayPunchedInHeadAnim?.IsValid != true) __fn_PlayPunchedInHeadAnim = this.FindFunction("PlayPunchedInHeadAnim", true);
        var funcManaged = __fn_PlayPunchedInHeadAnim;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLeftPunch, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateCinematicCamExtraRot;
    /// <summary>
    /// Function: UpdateCinematicCamExtraRot
    /// </summary>
    public unsafe virtual void UpdateCinematicCamExtraRot(float DeltaTime)
    {
        if (__fn_UpdateCinematicCamExtraRot?.IsValid != true) __fn_UpdateCinematicCamExtraRot = this.FindFunction("UpdateCinematicCamExtraRot", true);
        var funcManaged = __fn_UpdateCinematicCamExtraRot;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoesCameraMaintainLos;
    /// <summary>
    /// Function: DoesCameraMaintainLos
    /// </summary>
    public unsafe virtual bool DoesCameraMaintainLos(BmSDK.BmGame.RInGameCinematicCam CinematicCamera)
    {
        if (__fn_DoesCameraMaintainLos?.IsValid != true) __fn_DoesCameraMaintainLos = this.FindFunction("DoesCameraMaintainLos", true);
        var funcManaged = __fn_DoesCameraMaintainLos;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CinematicCamera, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_StopCinematicCameraAnim;
    /// <summary>
    /// Function: StopCinematicCameraAnim
    /// </summary>
    public unsafe virtual void StopCinematicCameraAnim(float BlendTime = default)
    {
        if (__fn_StopCinematicCameraAnim?.IsValid != true) __fn_StopCinematicCameraAnim = this.FindFunction("StopCinematicCameraAnim", true);
        var funcManaged = __fn_StopCinematicCameraAnim;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BlendTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BlendFromCinematicToGrundyCam;
    /// <summary>
    /// Function: BlendFromCinematicToGrundyCam
    /// </summary>
    public unsafe virtual void BlendFromCinematicToGrundyCam()
    {
        if (__fn_BlendFromCinematicToGrundyCam?.IsValid != true) __fn_BlendFromCinematicToGrundyCam = this.FindFunction("BlendFromCinematicToGrundyCam", true);
        var funcManaged = __fn_BlendFromCinematicToGrundyCam;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayCinematicCameraAnim;
    /// <summary>
    /// Function: PlayCinematicCameraAnim
    /// </summary>
    public unsafe virtual bool PlayCinematicCameraAnim(BmSDK.FName AnimName, System.Numerics.Vector3 rootLoc, BmSDK.Rotator RootRot, float BlendTime = default, float StartTime = default, bool bCheckOcclusion = default, bool bBlendBackToGrundy = default)
    {
        if (__fn_PlayCinematicCameraAnim?.IsValid != true) __fn_PlayCinematicCameraAnim = this.FindFunction("PlayCinematicCameraAnim", true);
        var funcManaged = __fn_PlayCinematicCameraAnim;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(rootLoc, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RootRot, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BlendTime, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartTime, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckOcclusion, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBlendBackToGrundy, paramsPtr + 44);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 48);
    }

    private static BmSDK.FName __name_StopMeleeCamera;
    /// <summary>
    /// Function: StopMeleeCamera
    /// </summary>
    public unsafe override void StopMeleeCamera()
    {
        if (__name_StopMeleeCamera.Index == 0) __name_StopMeleeCamera = new("StopMeleeCamera");
        var funcManaged = this.FindFunction(__name_StopMeleeCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillAllMaggots;
    /// <summary>
    /// Function: KillAllMaggots
    /// </summary>
    public unsafe virtual void KillAllMaggots()
    {
        if (__fn_KillAllMaggots?.IsValid != true) __fn_KillAllMaggots = this.FindFunction("KillAllMaggots", true);
        var funcManaged = __fn_KillAllMaggots;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnSingleMaggot;
    /// <summary>
    /// Function: SpawnSingleMaggot
    /// </summary>
    public unsafe override void SpawnSingleMaggot(System.Numerics.Vector3 SpawnLoc, BmSDK.Rotator SpawnRot)
    {
        if (__name_SpawnSingleMaggot.Index == 0) __name_SpawnSingleMaggot = new("SpawnSingleMaggot");
        var funcManaged = this.FindFunction(__name_SpawnSingleMaggot, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpawnLoc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpawnRot, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckMaggots;
    /// <summary>
    /// Function: CheckMaggots
    /// </summary>
    public unsafe virtual void CheckMaggots()
    {
        if (__fn_CheckMaggots?.IsValid != true) __fn_CheckMaggots = this.FindFunction("CheckMaggots", true);
        var funcManaged = __fn_CheckMaggots;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsVulnerableToTakedown;
    /// <summary>
    /// Function: IsVulnerableToTakedown
    /// </summary>
    public unsafe override bool IsVulnerableToTakedown(BmSDK.FString takedown)
    {
        if (__name_IsVulnerableToTakedown.Index == 0) __name_IsVulnerableToTakedown = new("IsVulnerableToTakedown");
        var funcManaged = this.FindFunction(__name_IsVulnerableToTakedown, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(takedown, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_IsAwareOfPlayer;
    /// <summary>
    /// Function: IsAwareOfPlayer
    /// </summary>
    public unsafe override bool IsAwareOfPlayer(BmSDK.BmGame.RPawnPlayer PlayerPawn, BmSDK.Class dmgType = default)
    {
        if (__name_IsAwareOfPlayer.Index == 0) __name_IsAwareOfPlayer = new("IsAwareOfPlayer");
        var funcManaged = this.FindFunction(__name_IsAwareOfPlayer, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_HeartGone;
    /// <summary>
    /// Function: HeartGone
    /// </summary>
    public unsafe virtual void HeartGone()
    {
        if (__name_HeartGone.Index == 0) __name_HeartGone = new("HeartGone");
        var funcManaged = this.FindFunction(__name_HeartGone, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeartRemoved;
    /// <summary>
    /// Function: HeartRemoved
    /// </summary>
    public unsafe virtual void HeartRemoved()
    {
        if (__fn_HeartRemoved?.IsValid != true) __fn_HeartRemoved = this.FindFunction("HeartRemoved", true);
        var funcManaged = __fn_HeartRemoved;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeartPunch;
    /// <summary>
    /// Function: HeartPunch
    /// </summary>
    public unsafe virtual void HeartPunch()
    {
        if (__fn_HeartPunch?.IsValid != true) __fn_HeartPunch = this.FindFunction("HeartPunch", true);
        var funcManaged = __fn_HeartPunch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillAllGroundRings;
    /// <summary>
    /// Function: KillAllGroundRings
    /// </summary>
    public unsafe virtual void KillAllGroundRings()
    {
        if (__fn_KillAllGroundRings?.IsValid != true) __fn_KillAllGroundRings = this.FindFunction("KillAllGroundRings", true);
        var funcManaged = __fn_KillAllGroundRings;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateFloorRings;
    /// <summary>
    /// Function: UpdateFloorRings
    /// </summary>
    public unsafe virtual void UpdateFloorRings(float UpdateTime)
    {
        if (__fn_UpdateFloorRings?.IsValid != true) __fn_UpdateFloorRings = this.FindFunction("UpdateFloorRings", true);
        var funcManaged = __fn_UpdateFloorRings;
        byte* paramsPtr = stackalloc byte[172];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillAllFloorSparks;
    /// <summary>
    /// Function: KillAllFloorSparks
    /// </summary>
    public unsafe virtual void KillAllFloorSparks()
    {
        if (__fn_KillAllFloorSparks?.IsValid != true) __fn_KillAllFloorSparks = this.FindFunction("KillAllFloorSparks", true);
        var funcManaged = __fn_KillAllFloorSparks;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateFloorSparks;
    /// <summary>
    /// Function: UpdateFloorSparks
    /// </summary>
    public unsafe virtual void UpdateFloorSparks(float UpdateTime)
    {
        if (__fn_UpdateFloorSparks?.IsValid != true) __fn_UpdateFloorSparks = this.FindFunction("UpdateFloorSparks", true);
        var funcManaged = __fn_UpdateFloorSparks;
        byte* paramsPtr = stackalloc byte[148];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnFloorRing;
    /// <summary>
    /// Function: SpawnFloorRing
    /// </summary>
    public unsafe virtual void SpawnFloorRing()
    {
        if (__fn_SpawnFloorRing?.IsValid != true) __fn_SpawnFloorRing = this.FindFunction("SpawnFloorRing", true);
        var funcManaged = __fn_SpawnFloorRing;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnFloorRings;
    /// <summary>
    /// Function: SpawnFloorRings
    /// </summary>
    public unsafe virtual void SpawnFloorRings()
    {
        if (__fn_SpawnFloorRings?.IsValid != true) __fn_SpawnFloorRings = this.FindFunction("SpawnFloorRings", true);
        var funcManaged = __fn_SpawnFloorRings;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartFloorSparks;
    /// <summary>
    /// Function: StartFloorSparks
    /// </summary>
    public unsafe virtual void StartFloorSparks()
    {
        if (__fn_StartFloorSparks?.IsValid != true) __fn_StartFloorSparks = this.FindFunction("StartFloorSparks", true);
        var funcManaged = __fn_StartFloorSparks;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnElectricAttackExtras;
    /// <summary>
    /// Function: SpawnElectricAttackExtras
    /// </summary>
    public unsafe virtual void SpawnElectricAttackExtras()
    {
        if (__fn_SpawnElectricAttackExtras?.IsValid != true) __fn_SpawnElectricAttackExtras = this.FindFunction("SpawnElectricAttackExtras", true);
        var funcManaged = __fn_SpawnElectricAttackExtras;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReadSmashNotifies;
    /// <summary>
    /// Function: ReadSmashNotifies
    /// </summary>
    public unsafe virtual void ReadSmashNotifies()
    {
        if (__fn_ReadSmashNotifies?.IsValid != true) __fn_ReadSmashNotifies = this.FindFunction("ReadSmashNotifies", true);
        var funcManaged = __fn_ReadSmashNotifies;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateFirePatchs;
    /// <summary>
    /// Function: UpdateFirePatchs
    /// </summary>
    public unsafe virtual void UpdateFirePatchs(float UpdateTime)
    {
        if (__fn_UpdateFirePatchs?.IsValid != true) __fn_UpdateFirePatchs = this.FindFunction("UpdateFirePatchs", true);
        var funcManaged = __fn_UpdateFirePatchs;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SwingStartedCallback;
    /// <summary>
    /// Function: SwingStartedCallback
    /// </summary>
    public unsafe virtual void SwingStartedCallback(BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId NextAnim)
    {
        if (__name_SwingStartedCallback.Index == 0) __name_SwingStartedCallback = new("SwingStartedCallback");
        var funcManaged = this.FindFunction(__name_SwingStartedCallback, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NextAnim, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ElectrocuteBatman;
    /// <summary>
    /// Function: ElectrocuteBatman
    /// </summary>
    public unsafe virtual void ElectrocuteBatman(System.Numerics.Vector3 fromLocation, BmSDK.BmGame.RPawnCombat Damager, bool canDoDamage)
    {
        if (__fn_ElectrocuteBatman?.IsValid != true) __fn_ElectrocuteBatman = this.FindFunction("ElectrocuteBatman", true);
        var funcManaged = __fn_ElectrocuteBatman;
        byte* paramsPtr = stackalloc byte[280];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(fromLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Damager, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(canDoDamage, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishBMCombatMoveNotify;
    /// <summary>
    /// Function: FinishBMCombatMoveNotify
    /// </summary>
    public unsafe virtual void FinishBMCombatMoveNotify()
    {
        if (__fn_FinishBMCombatMoveNotify?.IsValid != true) __fn_FinishBMCombatMoveNotify = this.FindFunction("FinishBMCombatMoveNotify", true);
        var funcManaged = __fn_FinishBMCombatMoveNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishBMCombatMove;
    /// <summary>
    /// Function: FinishBMCombatMove
    /// </summary>
    public unsafe virtual void FinishBMCombatMove(bool FinishAnim = default)
    {
        if (__fn_FinishBMCombatMove?.IsValid != true) __fn_FinishBMCombatMove = this.FindFunction("FinishBMCombatMove", true);
        var funcManaged = __fn_FinishBMCombatMove;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinishAnim, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBMCombatMove;
    /// <summary>
    /// Function: StartBMCombatMove
    /// </summary>
    public unsafe virtual void StartBMCombatMove()
    {
        if (__fn_StartBMCombatMove?.IsValid != true) __fn_StartBMCombatMove = this.FindFunction("StartBMCombatMove", true);
        var funcManaged = __fn_StartBMCombatMove;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwapChainEnds;
    /// <summary>
    /// Function: SwapChainEnds
    /// </summary>
    public unsafe virtual void SwapChainEnds()
    {
        if (__fn_SwapChainEnds?.IsValid != true) __fn_SwapChainEnds = this.FindFunction("SwapChainEnds", true);
        var funcManaged = __fn_SwapChainEnds;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReleaseChains;
    /// <summary>
    /// Function: ReleaseChains
    /// </summary>
    public unsafe virtual void ReleaseChains()
    {
        if (__fn_ReleaseChains?.IsValid != true) __fn_ReleaseChains = this.FindFunction("ReleaseChains", true);
        var funcManaged = __fn_ReleaseChains;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HoldChains;
    /// <summary>
    /// Function: HoldChains
    /// </summary>
    public unsafe virtual void HoldChains()
    {
        if (__fn_HoldChains?.IsValid != true) __fn_HoldChains = this.FindFunction("HoldChains", true);
        var funcManaged = __fn_HoldChains;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBMCrushMove;
    /// <summary>
    /// Function: StartBMCrushMove
    /// </summary>
    public unsafe virtual void StartBMCrushMove()
    {
        if (__fn_StartBMCrushMove?.IsValid != true) __fn_StartBMCrushMove = this.FindFunction("StartBMCrushMove", true);
        var funcManaged = __fn_StartBMCrushMove;
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangeMeshMatsForXray;
    /// <summary>
    /// Function: ChangeMeshMatsForXray
    /// </summary>
    public unsafe virtual void ChangeMeshMatsForXray(int meshIndex, BmSDK.Engine.SkeletalMeshComponent ChangeMesh, BmSDK.Engine.SkeletalMeshComponent DefaultMesh, BmSDK.Engine.MaterialInterface OverrideMaterial, float translucencyPri)
    {
        if (__fn_ChangeMeshMatsForXray?.IsValid != true) __fn_ChangeMeshMatsForXray = this.FindFunction("ChangeMeshMatsForXray", true);
        var funcManaged = __fn_ChangeMeshMatsForXray;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(meshIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChangeMesh, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DefaultMesh, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OverrideMaterial, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(translucencyPri, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangeRopeMatsForXray;
    /// <summary>
    /// Function: ChangeRopeMatsForXray
    /// </summary>
    public unsafe virtual void ChangeRopeMatsForXray(BmSDK.BmGame.RGrundyRopeComponent ChangeMesh)
    {
        if (__fn_ChangeRopeMatsForXray?.IsValid != true) __fn_ChangeRopeMatsForXray = this.FindFunction("ChangeRopeMatsForXray", true);
        var funcManaged = __fn_ChangeRopeMatsForXray;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChangeMesh, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetPropsInXray;
    /// <summary>
    /// Function: SetPropsInXray
    /// </summary>
    public unsafe override void SetPropsInXray(bool bActivate)
    {
        if (__name_SetPropsInXray.Index == 0) __name_SetPropsInXray = new("SetPropsInXray");
        var funcManaged = this.FindFunction(__name_SetPropsInXray, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bActivate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetInXrayMode;
    /// <summary>
    /// Function: SetInXrayMode
    /// </summary>
    public unsafe override void SetInXrayMode(bool show, bool bForceOff)
    {
        if (__name_SetInXrayMode.Index == 0) __name_SetInXrayMode = new("SetInXrayMode");
        var funcManaged = this.FindFunction(__name_SetInXrayMode, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(show, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceOff, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RechargeHealth;
    /// <summary>
    /// Function: RechargeHealth
    /// </summary>
    public unsafe virtual void RechargeHealth(float UpdateTime)
    {
        if (__fn_RechargeHealth?.IsValid != true) __fn_RechargeHealth = this.FindFunction("RechargeHealth", true);
        var funcManaged = __fn_RechargeHealth;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DegenerateHealth;
    /// <summary>
    /// Function: DegenerateHealth
    /// </summary>
    public unsafe virtual void DegenerateHealth(float UpdateTime)
    {
        if (__fn_DegenerateHealth?.IsValid != true) __fn_DegenerateHealth = this.FindFunction("DegenerateHealth", true);
        var funcManaged = __fn_DegenerateHealth;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateRotatingConductors;
    /// <summary>
    /// Function: UpdateRotatingConductors
    /// </summary>
    public unsafe virtual void UpdateRotatingConductors(float UpdateTime)
    {
        if (__fn_UpdateRotatingConductors?.IsValid != true) __fn_UpdateRotatingConductors = this.FindFunction("UpdateRotatingConductors", true);
        var funcManaged = __fn_UpdateRotatingConductors;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DeactivateElectricityPillar;
    /// <summary>
    /// Function: DeactivateElectricityPillar
    /// </summary>
    public unsafe virtual void DeactivateElectricityPillar(int Index)
    {
        if (__fn_DeactivateElectricityPillar?.IsValid != true) __fn_DeactivateElectricityPillar = this.FindFunction("DeactivateElectricityPillar", true);
        var funcManaged = __fn_DeactivateElectricityPillar;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateElectricityPillar;
    /// <summary>
    /// Function: ActivateElectricityPillar
    /// </summary>
    public unsafe virtual void ActivateElectricityPillar(int I)
    {
        if (__fn_ActivateElectricityPillar?.IsValid != true) __fn_ActivateElectricityPillar = this.FindFunction("ActivateElectricityPillar", true);
        var funcManaged = __fn_ActivateElectricityPillar;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(I, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DeactivateAllElectricityPillars;
    /// <summary>
    /// Function: DeactivateAllElectricityPillars
    /// </summary>
    public unsafe virtual void DeactivateAllElectricityPillars()
    {
        if (__fn_DeactivateAllElectricityPillars?.IsValid != true) __fn_DeactivateAllElectricityPillars = this.FindFunction("DeactivateAllElectricityPillars", true);
        var funcManaged = __fn_DeactivateAllElectricityPillars;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateAllElectricityPillars;
    /// <summary>
    /// Function: ActivateAllElectricityPillars
    /// </summary>
    public unsafe virtual void ActivateAllElectricityPillars()
    {
        if (__fn_ActivateAllElectricityPillars?.IsValid != true) __fn_ActivateAllElectricityPillars = this.FindFunction("ActivateAllElectricityPillars", true);
        var funcManaged = __fn_ActivateAllElectricityPillars;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForPillarsHittingMaggots;
    /// <summary>
    /// Function: CheckForPillarsHittingMaggots
    /// </summary>
    public unsafe virtual void CheckForPillarsHittingMaggots()
    {
        if (__fn_CheckForPillarsHittingMaggots?.IsValid != true) __fn_CheckForPillarsHittingMaggots = this.FindFunction("CheckForPillarsHittingMaggots", true);
        var funcManaged = __fn_CheckForPillarsHittingMaggots;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateElectricityPillars;
    /// <summary>
    /// Function: UpdateElectricityPillars
    /// </summary>
    public unsafe virtual void UpdateElectricityPillars()
    {
        if (__fn_UpdateElectricityPillars?.IsValid != true) __fn_UpdateElectricityPillars = this.FindFunction("UpdateElectricityPillars", true);
        var funcManaged = __fn_UpdateElectricityPillars;
        byte* paramsPtr = stackalloc byte[120];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitElectricityPillars;
    /// <summary>
    /// Function: InitElectricityPillars
    /// </summary>
    public unsafe virtual void InitElectricityPillars()
    {
        if (__fn_InitElectricityPillars?.IsValid != true) __fn_InitElectricityPillars = this.FindFunction("InitElectricityPillars", true);
        var funcManaged = __fn_InitElectricityPillars;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UndoPillarDisabling;
    /// <summary>
    /// Function: UndoPillarDisabling
    /// </summary>
    public unsafe virtual void UndoPillarDisabling()
    {
        if (__fn_UndoPillarDisabling?.IsValid != true) __fn_UndoPillarDisabling = this.FindFunction("UndoPillarDisabling", true);
        var funcManaged = __fn_UndoPillarDisabling;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisablePillar;
    /// <summary>
    /// Function: DisablePillar
    /// </summary>
    public unsafe virtual void DisablePillar(int Index)
    {
        if (__fn_DisablePillar?.IsValid != true) __fn_DisablePillar = this.FindFunction("DisablePillar", true);
        var funcManaged = __fn_DisablePillar;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePillarDisabling;
    /// <summary>
    /// Function: UpdatePillarDisabling
    /// </summary>
    public unsafe virtual void UpdatePillarDisabling(float UpdateTime)
    {
        if (__fn_UpdatePillarDisabling?.IsValid != true) __fn_UpdatePillarDisabling = this.FindFunction("UpdatePillarDisabling", true);
        var funcManaged = __fn_UpdatePillarDisabling;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RechargeInCallback;
    /// <summary>
    /// Function: RechargeInCallback
    /// </summary>
    public unsafe virtual void RechargeInCallback(BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId NextAnim)
    {
        if (__name_RechargeInCallback.Index == 0) __name_RechargeInCallback = new("RechargeInCallback");
        var funcManaged = this.FindFunction(__name_RechargeInCallback, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NextAnim, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PauseCape;
    /// <summary>
    /// Function: PauseCape
    /// </summary>
    public unsafe virtual void PauseCape()
    {
        if (__fn_PauseCape?.IsValid != true) __fn_PauseCape = this.FindFunction("PauseCape", true);
        var funcManaged = __fn_PauseCape;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSinglePadState;
    /// <summary>
    /// Function: SetSinglePadState
    /// </summary>
    public unsafe virtual void SetSinglePadState(int padIndex, BmSDK.BmScript.RGrundyDrumPad.eDrumPadLightStates padState)
    {
        if (__fn_SetSinglePadState?.IsValid != true) __fn_SetSinglePadState = this.FindFunction("SetSinglePadState", true);
        var funcManaged = __fn_SetSinglePadState;
        byte* paramsPtr = stackalloc byte[5];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(padIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(padState, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPadState;
    /// <summary>
    /// Function: SetPadState
    /// </summary>
    public unsafe virtual void SetPadState(BmSDK.BmScript.RGrundyDrumPad.eDrumPadLightStates padState)
    {
        if (__fn_SetPadState?.IsValid != true) __fn_SetPadState = this.FindFunction("SetPadState", true);
        var funcManaged = __fn_SetPadState;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(padState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetGrundymaticMode;
    /// <summary>
    /// Function: SetGrundymaticMode
    /// </summary>
    public unsafe virtual void SetGrundymaticMode(bool bEnable)
    {
        if (__fn_SetGrundymaticMode?.IsValid != true) __fn_SetGrundymaticMode = this.FindFunction("SetGrundymaticMode", true);
        var funcManaged = __fn_SetGrundymaticMode;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnable, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CrushKickNotify;
    /// <summary>
    /// Function: CrushKickNotify
    /// </summary>
    public unsafe virtual void CrushKickNotify()
    {
        if (__fn_CrushKickNotify?.IsValid != true) __fn_CrushKickNotify = this.FindFunction("CrushKickNotify", true);
        var funcManaged = __fn_CrushKickNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SurpriseNotify;
    /// <summary>
    /// Function: SurpriseNotify
    /// </summary>
    public unsafe virtual void SurpriseNotify()
    {
        if (__fn_SurpriseNotify?.IsValid != true) __fn_SurpriseNotify = this.FindFunction("SurpriseNotify", true);
        var funcManaged = __fn_SurpriseNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableRoomCogs;
    /// <summary>
    /// Function: EnableRoomCogs
    /// </summary>
    public unsafe virtual void EnableRoomCogs(bool bEnabled, bool bInstant = default)
    {
        if (__fn_EnableRoomCogs?.IsValid != true) __fn_EnableRoomCogs = this.FindFunction("EnableRoomCogs", true);
        var funcManaged = __fn_EnableRoomCogs;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnabled, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInstant, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnablePadCogs;
    /// <summary>
    /// Function: EnablePadCogs
    /// </summary>
    public unsafe virtual void EnablePadCogs(int padIndex, bool bEnabled, bool bInstant = default)
    {
        if (__fn_EnablePadCogs?.IsValid != true) __fn_EnablePadCogs = this.FindFunction("EnablePadCogs", true);
        var funcManaged = __fn_EnablePadCogs;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(padIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnabled, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInstant, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateSingleCogMatineeSpeed;
    /// <summary>
    /// Function: UpdateSingleCogMatineeSpeed
    /// </summary>
    public unsafe virtual void UpdateSingleCogMatineeSpeed(float UpdateTime, BmSDK.Engine.SeqAct_Interp Matinee, bool bEnabled)
    {
        if (__fn_UpdateSingleCogMatineeSpeed?.IsValid != true) __fn_UpdateSingleCogMatineeSpeed = this.FindFunction("UpdateSingleCogMatineeSpeed", true);
        var funcManaged = __fn_UpdateSingleCogMatineeSpeed;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Matinee, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnabled, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateCogSpeeds;
    /// <summary>
    /// Function: UpdateCogSpeeds
    /// </summary>
    public unsafe virtual void UpdateCogSpeeds(float UpdateTime)
    {
        if (__fn_UpdateCogSpeeds?.IsValid != true) __fn_UpdateCogSpeeds = this.FindFunction("UpdateCogSpeeds", true);
        var funcManaged = __fn_UpdateCogSpeeds;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetClosestActivePadLocation;
    /// <summary>
    /// Function: GetClosestActivePadLocation
    /// </summary>
    public unsafe virtual bool GetClosestActivePadLocation(System.Numerics.Vector3 TestLoc, out System.Numerics.Vector3 ResultLoc, bool bIgnoreIdlePads = default)
    {
        if (__fn_GetClosestActivePadLocation?.IsValid != true) __fn_GetClosestActivePadLocation = this.FindFunction("GetClosestActivePadLocation", true);
        var funcManaged = __fn_GetClosestActivePadLocation;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestLoc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIgnoreIdlePads, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ResultLoc = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_GetSafeDirectionForKnockBack;
    /// <summary>
    /// Function: GetSafeDirectionForKnockBack
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetSafeDirectionForKnockBack(System.Numerics.Vector3 DesiredDir)
    {
        if (__fn_GetSafeDirectionForKnockBack?.IsValid != true) __fn_GetSafeDirectionForKnockBack = this.FindFunction("GetSafeDirectionForKnockBack", true);
        var funcManaged = __fn_GetSafeDirectionForKnockBack;
        byte* paramsPtr = stackalloc byte[112];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DesiredDir, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_AreMaggotsActive;
    /// <summary>
    /// Function: AreMaggotsActive
    /// </summary>
    public unsafe virtual bool AreMaggotsActive()
    {
        if (__fn_AreMaggotsActive?.IsValid != true) __fn_AreMaggotsActive = this.FindFunction("AreMaggotsActive", true);
        var funcManaged = __fn_AreMaggotsActive;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DoOverchargeExplosion;
    /// <summary>
    /// Function: DoOverchargeExplosion
    /// </summary>
    public unsafe virtual void DoOverchargeExplosion(int Index)
    {
        if (__fn_DoOverchargeExplosion?.IsValid != true) __fn_DoOverchargeExplosion = this.FindFunction("DoOverchargeExplosion", true);
        var funcManaged = __fn_DoOverchargeExplosion;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion10;
    /// <summary>
    /// Function: OverchargeExplosion10
    /// </summary>
    public unsafe virtual void OverchargeExplosion10()
    {
        if (__fn_OverchargeExplosion10?.IsValid != true) __fn_OverchargeExplosion10 = this.FindFunction("OverchargeExplosion10", true);
        var funcManaged = __fn_OverchargeExplosion10;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion9;
    /// <summary>
    /// Function: OverchargeExplosion9
    /// </summary>
    public unsafe virtual void OverchargeExplosion9()
    {
        if (__fn_OverchargeExplosion9?.IsValid != true) __fn_OverchargeExplosion9 = this.FindFunction("OverchargeExplosion9", true);
        var funcManaged = __fn_OverchargeExplosion9;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion8;
    /// <summary>
    /// Function: OverchargeExplosion8
    /// </summary>
    public unsafe virtual void OverchargeExplosion8()
    {
        if (__fn_OverchargeExplosion8?.IsValid != true) __fn_OverchargeExplosion8 = this.FindFunction("OverchargeExplosion8", true);
        var funcManaged = __fn_OverchargeExplosion8;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion7;
    /// <summary>
    /// Function: OverchargeExplosion7
    /// </summary>
    public unsafe virtual void OverchargeExplosion7()
    {
        if (__fn_OverchargeExplosion7?.IsValid != true) __fn_OverchargeExplosion7 = this.FindFunction("OverchargeExplosion7", true);
        var funcManaged = __fn_OverchargeExplosion7;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion6;
    /// <summary>
    /// Function: OverchargeExplosion6
    /// </summary>
    public unsafe virtual void OverchargeExplosion6()
    {
        if (__fn_OverchargeExplosion6?.IsValid != true) __fn_OverchargeExplosion6 = this.FindFunction("OverchargeExplosion6", true);
        var funcManaged = __fn_OverchargeExplosion6;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion5;
    /// <summary>
    /// Function: OverchargeExplosion5
    /// </summary>
    public unsafe virtual void OverchargeExplosion5()
    {
        if (__fn_OverchargeExplosion5?.IsValid != true) __fn_OverchargeExplosion5 = this.FindFunction("OverchargeExplosion5", true);
        var funcManaged = __fn_OverchargeExplosion5;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion4;
    /// <summary>
    /// Function: OverchargeExplosion4
    /// </summary>
    public unsafe virtual void OverchargeExplosion4()
    {
        if (__fn_OverchargeExplosion4?.IsValid != true) __fn_OverchargeExplosion4 = this.FindFunction("OverchargeExplosion4", true);
        var funcManaged = __fn_OverchargeExplosion4;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion3;
    /// <summary>
    /// Function: OverchargeExplosion3
    /// </summary>
    public unsafe virtual void OverchargeExplosion3()
    {
        if (__fn_OverchargeExplosion3?.IsValid != true) __fn_OverchargeExplosion3 = this.FindFunction("OverchargeExplosion3", true);
        var funcManaged = __fn_OverchargeExplosion3;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion2;
    /// <summary>
    /// Function: OverchargeExplosion2
    /// </summary>
    public unsafe virtual void OverchargeExplosion2()
    {
        if (__fn_OverchargeExplosion2?.IsValid != true) __fn_OverchargeExplosion2 = this.FindFunction("OverchargeExplosion2", true);
        var funcManaged = __fn_OverchargeExplosion2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion1;
    /// <summary>
    /// Function: OverchargeExplosion1
    /// </summary>
    public unsafe virtual void OverchargeExplosion1()
    {
        if (__fn_OverchargeExplosion1?.IsValid != true) __fn_OverchargeExplosion1 = this.FindFunction("OverchargeExplosion1", true);
        var funcManaged = __fn_OverchargeExplosion1;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KickOffRibs;
    /// <summary>
    /// Function: KickOffRibs
    /// </summary>
    public unsafe virtual void KickOffRibs()
    {
        if (__fn_KickOffRibs?.IsValid != true) __fn_KickOffRibs = this.FindFunction("KickOffRibs", true);
        var funcManaged = __fn_KickOffRibs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopBeamAudioLoop;
    /// <summary>
    /// Function: StopBeamAudioLoop
    /// </summary>
    public unsafe virtual void StopBeamAudioLoop()
    {
        if (__fn_StopBeamAudioLoop?.IsValid != true) __fn_StopBeamAudioLoop = this.FindFunction("StopBeamAudioLoop", true);
        var funcManaged = __fn_StopBeamAudioLoop;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBeamAudioLoop;
    /// <summary>
    /// Function: StartBeamAudioLoop
    /// </summary>
    public unsafe virtual void StartBeamAudioLoop()
    {
        if (__fn_StartBeamAudioLoop?.IsValid != true) __fn_StartBeamAudioLoop = this.FindFunction("StartBeamAudioLoop", true);
        var funcManaged = __fn_StartBeamAudioLoop;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StoppedRecharging;
    /// <summary>
    /// Function: StoppedRecharging
    /// </summary>
    public unsafe virtual void StoppedRecharging()
    {
        if (__fn_StoppedRecharging?.IsValid != true) __fn_StoppedRecharging = this.FindFunction("StoppedRecharging", true);
        var funcManaged = __fn_StoppedRecharging;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartedRecharging;
    /// <summary>
    /// Function: StartedRecharging
    /// </summary>
    public unsafe virtual void StartedRecharging()
    {
        if (__fn_StartedRecharging?.IsValid != true) __fn_StartedRecharging = this.FindFunction("StartedRecharging", true);
        var funcManaged = __fn_StartedRecharging;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IntroCinematicFinished;
    /// <summary>
    /// Function: IntroCinematicFinished
    /// </summary>
    public unsafe override void IntroCinematicFinished()
    {
        if (__name_IntroCinematicFinished.Index == 0) __name_IntroCinematicFinished = new("IntroCinematicFinished");
        var funcManaged = this.FindFunction(__name_IntroCinematicFinished, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverloadBallCogs;
    /// <summary>
    /// Function: OverloadBallCogs
    /// </summary>
    public unsafe virtual void OverloadBallCogs()
    {
        if (__fn_OverloadBallCogs?.IsValid != true) __fn_OverloadBallCogs = this.FindFunction("OverloadBallCogs", true);
        var funcManaged = __fn_OverloadBallCogs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateBallCogs;
    /// <summary>
    /// Function: UpdateBallCogs
    /// </summary>
    public unsafe virtual void UpdateBallCogs()
    {
        if (__fn_UpdateBallCogs?.IsValid != true) __fn_UpdateBallCogs = this.FindFunction("UpdateBallCogs", true);
        var funcManaged = __fn_UpdateBallCogs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayCapeAnim;
    /// <summary>
    /// Function: PlayCapeAnim
    /// </summary>
    public unsafe virtual void PlayCapeAnim(BmSDK.FName AnimName)
    {
        if (__fn_PlayCapeAnim?.IsValid != true) __fn_PlayCapeAnim = this.FindFunction("PlayCapeAnim", true);
        var funcManaged = __fn_PlayCapeAnim;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnFootstepParticles;
    /// <summary>
    /// Function: SpawnFootstepParticles
    /// </summary>
    public unsafe override void SpawnFootstepParticles(BmSDK.BmGame.RAnimNotify_Footstep.EFoot Foot, BmSDK.BmGame.RAnimNotify_Footstep.EContactType Contact, System.Numerics.Vector3 FootLocation, BmSDK.BmGame.RPhysicalMaterialProperty Property)
    {
        if (__name_SpawnFootstepParticles.Index == 0) __name_SpawnFootstepParticles = new("SpawnFootstepParticles");
        var funcManaged = this.FindFunction(__name_SpawnFootstepParticles, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Foot, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Contact, paramsPtr + 1);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FootLocation, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Property, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateVeinSecondaryPulse;
    /// <summary>
    /// Function: UpdateVeinSecondaryPulse
    /// </summary>
    public unsafe virtual void UpdateVeinSecondaryPulse(float UpdateTime)
    {
        if (__fn_UpdateVeinSecondaryPulse?.IsValid != true) __fn_UpdateVeinSecondaryPulse = this.FindFunction("UpdateVeinSecondaryPulse", true);
        var funcManaged = __fn_UpdateVeinSecondaryPulse;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateVeinColour;
    /// <summary>
    /// Function: UpdateVeinColour
    /// </summary>
    public unsafe virtual void UpdateVeinColour(float UpdateTime)
    {
        if (__fn_UpdateVeinColour?.IsValid != true) __fn_UpdateVeinColour = this.FindFunction("UpdateVeinColour", true);
        var funcManaged = __fn_UpdateVeinColour;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetUppercutAnimSet;
    /// <summary>
    /// Function: GetUppercutAnimSet
    /// </summary>
    public unsafe override BmSDK.Engine.AnimSet GetUppercutAnimSet()
    {
        if (__name_GetUppercutAnimSet.Index == 0) __name_GetUppercutAnimSet = new("GetUppercutAnimSet");
        var funcManaged = this.FindFunction(__name_GetUppercutAnimSet, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetUppercutAnimName;
    /// <summary>
    /// Function: GetUppercutAnimName
    /// </summary>
    public unsafe override BmSDK.FName GetUppercutAnimName()
    {
        if (__name_GetUppercutAnimName.Index == 0) __name_GetUppercutAnimName = new("GetUppercutAnimName");
        var funcManaged = this.FindFunction(__name_GetUppercutAnimName, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SmashHitNotify;
    /// <summary>
    /// Function: SmashHitNotify
    /// </summary>
    public unsafe virtual void SmashHitNotify()
    {
        if (__fn_SmashHitNotify?.IsValid != true) __fn_SmashHitNotify = this.FindFunction("SmashHitNotify", true);
        var funcManaged = __fn_SmashHitNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetOnKnees;
    /// <summary>
    /// Function: SetOnKnees
    /// </summary>
    public unsafe virtual void SetOnKnees()
    {
        if (__fn_SetOnKnees?.IsValid != true) __fn_SetOnKnees = this.FindFunction("SetOnKnees", true);
        var funcManaged = __fn_SetOnKnees;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableVeins;
    /// <summary>
    /// Function: EnableVeins
    /// </summary>
    public unsafe virtual void EnableVeins(bool enableOnBody, bool enableOnHeart)
    {
        if (__fn_EnableVeins?.IsValid != true) __fn_EnableVeins = this.FindFunction("EnableVeins", true);
        var funcManaged = __fn_EnableVeins;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(enableOnBody, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(enableOnHeart, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateBeamSoundPositions;
    /// <summary>
    /// Function: UpdateBeamSoundPositions
    /// </summary>
    public unsafe virtual void UpdateBeamSoundPositions()
    {
        if (__fn_UpdateBeamSoundPositions?.IsValid != true) __fn_UpdateBeamSoundPositions = this.FindFunction("UpdateBeamSoundPositions", true);
        var funcManaged = __fn_UpdateBeamSoundPositions;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartGrowingBlockingCylinder;
    /// <summary>
    /// Function: StartGrowingBlockingCylinder
    /// </summary>
    public unsafe virtual void StartGrowingBlockingCylinder()
    {
        if (__name_StartGrowingBlockingCylinder.Index == 0) __name_StartGrowingBlockingCylinder = new("StartGrowingBlockingCylinder");
        var funcManaged = this.FindFunction(__name_StartGrowingBlockingCylinder, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoBiggestRumble;
    /// <summary>
    /// Function: DoBiggestRumble
    /// </summary>
    public unsafe virtual void DoBiggestRumble()
    {
        if (__fn_DoBiggestRumble?.IsValid != true) __fn_DoBiggestRumble = this.FindFunction("DoBiggestRumble", true);
        var funcManaged = __fn_DoBiggestRumble;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Tick;
    /// <summary>
    /// Function: Tick
    /// </summary>
    public unsafe override void Tick(float UpdateTime)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UpdateTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetHealth;
    /// <summary>
    /// Function: SetHealth
    /// </summary>
    public unsafe override void SetHealth()
    {
        if (__name_SetHealth.Index == 0) __name_SetHealth = new("SetHealth");
        var funcManaged = this.FindFunction(__name_SetHealth, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: eSwingRumbleState
    /// </summary>
    public enum eSwingRumbleState : byte
    {
        ESRR_OutOfRange = 0,
        ESRR_Weak = 1,
        ESRR_Strong = 2,
        ESRR_MAX = 3,
    }

    /// <summary>
    /// Enum: eGrundyVeinColourScheme
    /// </summary>
    public enum eGrundyVeinColourScheme : byte
    {
        eGVCS_0 = 0,
        eGVCS_1 = 1,
        eGVCS_Health = 2,
        eGVCS_Charging = 3,
        eGVCS_MAX = 4,
    }

    /// <summary>
    /// Enum: eGrundyHelpTextState
    /// </summary>
    public enum eGrundyHelpTextState : byte
    {
        eGHTS_None = 0,
        eGHTS_Gel = 1,
        eGHTS_Detonate = 2,
        eGHTS_Batarang = 3,
        eGHTS_DetectiveMode = 4,
        eGHTS_SpellItOut = 5,
        eGHTS_MAX = 6,
    }

    /// <summary>
    /// Struct: FmeshSavedXrayMats
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FmeshSavedXrayMats
    {
        /// <summary>
        /// ArrayProperty: SavedMats
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInterface> SavedMats
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInterface>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// ByteProperty: dpg
        /// </summary>
        public unsafe BmSDK.Engine.Scene.ESceneDepthPriorityGroup dpg
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Scene.ESceneDepthPriorityGroup>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }
    }

    /// <summary>
    /// Enum: eGrundyBeatMatch
    /// </summary>
    public enum eGrundyBeatMatch : byte
    {
        eGBM_BEFORE = 0,
        eGBM_AFTER = 1,
        eGBM_AFTER_PRECLOSEANIM = 2,
        eGBM_EITHER = 3,
        eGBM_MAX = 4,
    }

    /// <summary>
    /// Struct: FRotatingConductor
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public partial record struct FRotatingConductor
    {
        /// <summary>
        /// ArrayProperty: conductorPieces
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.Engine.InterpActor> conductorPieces
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.InterpActor>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }
    }

    /// <summary>
    /// Struct: FElectricPillarPFX
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FElectricPillarPFX
    {
        /// <summary>
        /// StructProperty: baseLoc
        /// </summary>
        public unsafe System.Numerics.Vector3 baseLoc
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// BoolProperty: bOn
        /// </summary>
        public unsafe bool bOn
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 12); }; }
        }

        /// <summary>
        /// BoolProperty: bForceOff
        /// </summary>
        public unsafe bool bForceOff
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 12); }; }
        }

        /// <summary>
        /// FloatProperty: unForceOffTime
        /// </summary>
        public unsafe float unForceOffTime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        /// <summary>
        /// ComponentProperty: VerticalPillar
        /// </summary>
        public unsafe BmSDK.Engine.ParticleSystemComponent VerticalPillar
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        /// <summary>
        /// ComponentProperty: VerticalPillarExtra
        /// </summary>
        public unsafe BmSDK.Engine.ParticleSystemComponent VerticalPillarExtra
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        /// <summary>
        /// ComponentProperty: UpsideDownPillar
        /// </summary>
        public unsafe BmSDK.Engine.ParticleSystemComponent UpsideDownPillar
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        /// <summary>
        /// ComponentProperty: CeilingToGrundy
        /// </summary>
        public unsafe BmSDK.Engine.ParticleSystemComponent CeilingToGrundy
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 32); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 32); }; }
        }

        /// <summary>
        /// ComponentProperty: CeilingToGrundyExtra
        /// </summary>
        public unsafe BmSDK.Engine.ParticleSystemComponent CeilingToGrundyExtra
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        /// <summary>
        /// ComponentProperty: KickStart
        /// </summary>
        public unsafe BmSDK.Engine.ParticleSystemComponent KickStart
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }

        /// <summary>
        /// ComponentProperty: Warmup
        /// </summary>
        public unsafe BmSDK.Engine.ParticleSystemComponent Warmup
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }

        /// <summary>
        /// ComponentProperty: BeamEnd
        /// </summary>
        public unsafe BmSDK.Engine.ParticleSystemComponent BeamEnd
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }
    }

    /// <summary>
    /// Struct: FFloorRing
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 28)]
    public partial record struct FFloorRing
    {
        /// <summary>
        /// StructProperty: centre
        /// </summary>
        public unsafe System.Numerics.Vector3 centre
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// FloatProperty: Radius
        /// </summary>
        public unsafe float Radius
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        /// <summary>
        /// FloatProperty: Thickness
        /// </summary>
        public unsafe float Thickness
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        /// <summary>
        /// FloatProperty: Speed
        /// </summary>
        public unsafe float Speed
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        /// <summary>
        /// IntProperty: PFXIndex
        /// </summary>
        public unsafe int PFXIndex
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }
    }

    /// <summary>
    /// Struct: FElectrifiedAttackData
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FElectrifiedAttackData
    {
        /// <summary>
        /// BoolProperty: bSpawnSparks
        /// </summary>
        public unsafe bool bSpawnSparks
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// BoolProperty: bSpawnRings
        /// </summary>
        public unsafe bool bSpawnRings
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }
    }

    /// <summary>
    /// Enum: E_SwingChainState
    /// </summary>
    public enum E_SwingChainState : byte
    {
        E_SwingChainState_Anim = 0,
        E_SwingChainState_ToBM = 1,
        E_SwingChainState_ToAnim = 2,
        E_SwingChainState_MAX = 3,
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: GrundyMesh
    /// </summary>
    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> GrundyMesh => new(2, Ptr + 7124, 4, this);

    /// <summary>
    /// ComponentProperty: GrundyMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent GrundyMesh_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7124); }
    }
    /// <summary>
    /// ComponentProperty: GrundyMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent GrundyMesh_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7128); }
    }

    /// <summary>
    /// ComponentProperty: LeftArmChainMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent LeftArmChainMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7132); }
    }

    /// <summary>
    /// ComponentProperty: RightArmChainMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent RightArmChainMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7136); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: ChestMesh
    /// </summary>
    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> ChestMesh => new(2, Ptr + 7140, 4, this);

    /// <summary>
    /// ComponentProperty: ChestMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent ChestMesh_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7140); }
    }
    /// <summary>
    /// ComponentProperty: ChestMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent ChestMesh_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7144); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: HeartMesh
    /// </summary>
    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> HeartMesh => new(2, Ptr + 7148, 4, this);

    /// <summary>
    /// ComponentProperty: HeartMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent HeartMesh_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7148); }
    }
    /// <summary>
    /// ComponentProperty: HeartMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent HeartMesh_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7152); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: HeartDettachedMesh
    /// </summary>
    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> HeartDettachedMesh => new(2, Ptr + 7156, 4, this);

    /// <summary>
    /// ComponentProperty: HeartDettachedMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent HeartDettachedMesh_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7156); }
    }
    /// <summary>
    /// ComponentProperty: HeartDettachedMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent HeartDettachedMesh_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7160); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: RibsMeshes
    /// </summary>
    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> RibsMeshes => new(4, Ptr + 7164, 4, this);

    /// <summary>
    /// ComponentProperty: RibsMeshes
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent RibsMeshes_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7164); }
    }
    /// <summary>
    /// ComponentProperty: RibsMeshes
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent RibsMeshes_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7168); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7168); }
    }
    /// <summary>
    /// ComponentProperty: RibsMeshes
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent RibsMeshes_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7172); }
    }
    /// <summary>
    /// ComponentProperty: RibsMeshes
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent RibsMeshes_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7176); }
    }

    /// <summary>
    /// ComponentProperty: CoatMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent CoatMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7180); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7180); }
    }

    /// <summary>
    /// ComponentProperty: BeltMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent BeltMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7184); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7184); }
    }

    /// <summary>
    /// ComponentProperty: RightRope
    /// </summary>
    public unsafe BmSDK.BmGame.RGrundyRopeComponent RightRope
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGrundyRopeComponent>(Ptr + 7188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7188); }
    }

    /// <summary>
    /// ComponentProperty: LeftRope
    /// </summary>
    public unsafe BmSDK.BmGame.RGrundyRopeComponent LeftRope
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGrundyRopeComponent>(Ptr + 7192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7192); }
    }

    /// <summary>
    /// FloatProperty: grundyAttackStartTime
    /// </summary>
    public unsafe float grundyAttackStartTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7196); }
    }

    /// <summary>
    /// StructProperty: currentTransitionID
    /// </summary>
    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId currentTransitionID
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 7200);

    /// <summary>
    /// StructProperty: BMTransitionID
    /// </summary>
    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId BMTransitionID
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 7204);

    /// <summary>
    /// StructProperty: leapStartPos_BM
    /// </summary>
    public unsafe ref System.Numerics.Vector3 leapStartPos_BM
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 7208);

    /// <summary>
    /// StructProperty: leapStartDir_BMToGrundy
    /// </summary>
    public unsafe ref BmSDK.Rotator leapStartDir_BMToGrundy
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 7220);

    /// <summary>
    /// ByteProperty: swingChainState
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnBossGrundy.E_SwingChainState swingChainState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.E_SwingChainState>(Ptr + 7232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7232); }
    }

    /// <summary>
    /// ByteProperty: nextChosenAttack
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnBossGrundyBase.EGrundyAttacks nextChosenAttack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossGrundyBase.EGrundyAttacks>(Ptr + 7233); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7233); }
    }

    /// <summary>
    /// ByteProperty: currHelpTextState
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnBossGrundy.eGrundyHelpTextState currHelpTextState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.eGrundyHelpTextState>(Ptr + 7234); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7234); }
    }

    /// <summary>
    /// ByteProperty: prevHelpTextState
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnBossGrundy.eGrundyHelpTextState prevHelpTextState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.eGrundyHelpTextState>(Ptr + 7235); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7235); }
    }

    /// <summary>
    /// ByteProperty: veinColourScheme
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnBossGrundy.eGrundyVeinColourScheme veinColourScheme
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.eGrundyVeinColourScheme>(Ptr + 7236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7236); }
    }

    /// <summary>
    /// ByteProperty: swingRumbleState
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnBossGrundy.eSwingRumbleState swingRumbleState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.eSwingRumbleState>(Ptr + 7237); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7237); }
    }

    /// <summary>
    /// InlineArray{FloatProperty}: chainExtraLength
    /// </summary>
    public InlineArray<float> chainExtraLength => new(2, Ptr + 7240, 4, this);

    /// <summary>
    /// FloatProperty: chainExtraLength
    /// </summary>
    public unsafe float chainExtraLength_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7240); }
    }
    /// <summary>
    /// FloatProperty: chainExtraLength
    /// </summary>
    public unsafe float chainExtraLength_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7244); }
    }

    /// <summary>
    /// ObjectProperty: bmCombatMove
    /// </summary>
    public unsafe BmSDK.BmScript.RCombatMove_BatmanGrabbedByGrundy bmCombatMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RCombatMove_BatmanGrabbedByGrundy>(Ptr + 7248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7248); }
    }

    /// <summary>
    /// ArrayProperty: ThrowTargets
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RDummyTarget> ThrowTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RDummyTarget>>(Ptr + 7252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7252); }
    }

    /// <summary>
    /// IntProperty: chosenThrowTarget
    /// </summary>
    public unsafe int chosenThrowTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7264); }
    }

    /// <summary>
    /// BoolProperty: bFinishedLeapPt1
    /// </summary>
    public unsafe bool bFinishedLeapPt1
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bAdjustingTransitionTarget
    /// </summary>
    public unsafe bool bAdjustingTransitionTarget
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bInControllableCinematicCam
    /// </summary>
    public unsafe bool bInControllableCinematicCam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bPlayingCinematicCamAnim
    /// </summary>
    public unsafe bool bPlayingCinematicCamAnim
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: heartRemovalTriggered
    /// </summary>
    public unsafe bool heartRemovalTriggered
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bCrushFinished
    /// </summary>
    public unsafe bool bCrushFinished
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bPlayingCrushIdle
    /// </summary>
    public unsafe bool bPlayingCrushIdle
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bHelpTextSupressed
    /// </summary>
    public unsafe bool bHelpTextSupressed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bPadHasEverBeenBlownUp
    /// </summary>
    public unsafe bool bPadHasEverBeenBlownUp
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bCanHeadtrackBM
    /// </summary>
    public unsafe bool bCanHeadtrackBM
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bInLateCounterWindow
    /// </summary>
    public unsafe bool bInLateCounterWindow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bSuccessfulCounter_Early
    /// </summary>
    public unsafe bool bSuccessfulCounter_Early
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: playingMeleeCam
    /// </summary>
    public unsafe bool playingMeleeCam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bDeferredDaze
    /// </summary>
    public unsafe bool bDeferredDaze
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bFinishedTransIn
    /// </summary>
    public unsafe bool bFinishedTransIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bElectricsStarted
    /// </summary>
    public unsafe bool bElectricsStarted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: nextAttackShouldBeMaggots
    /// </summary>
    public unsafe bool nextAttackShouldBeMaggots
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bDrawPadDebug
    /// </summary>
    public unsafe bool bDrawPadDebug
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bRecharging
    /// </summary>
    public unsafe bool bRecharging
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bRechargeFinished
    /// </summary>
    public unsafe bool bRechargeFinished
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bNeedToRestartCape
    /// </summary>
    public unsafe bool bNeedToRestartCape
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bNeedDeferredPauseCape
    /// </summary>
    public unsafe bool bNeedDeferredPauseCape
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bStartedCrushMove
    /// </summary>
    public unsafe bool bStartedCrushMove
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bDoneFirstPillarDisable
    /// </summary>
    public unsafe bool bDoneFirstPillarDisable
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bHadRECRecharge
    /// </summary>
    public unsafe bool bHadRECRecharge
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bRoomCogsOn
    /// </summary>
    public unsafe bool bRoomCogsOn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bHeartBeatAnimEnabled
    /// </summary>
    public unsafe bool bHeartBeatAnimEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bDonePhysInit
    /// </summary>
    public unsafe bool bDonePhysInit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bPluggedIn
    /// </summary>
    public unsafe bool bPluggedIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bFailBeams
    /// </summary>
    public unsafe bool bFailBeams
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bExtraBeams
    /// </summary>
    public unsafe bool bExtraBeams
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bHasSetRoomDamageState
    /// </summary>
    public unsafe bool bHasSetRoomDamageState
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    /// <summary>
    /// BoolProperty: bSkippedToFirePostSequence
    /// </summary>
    public unsafe bool bSkippedToFirePostSequence
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bSkippedToElectroPostSequence
    /// </summary>
    public unsafe bool bSkippedToElectroPostSequence
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bFinishedIgniteCloseup
    /// </summary>
    public unsafe bool bFinishedIgniteCloseup
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bDoneWindowLengthLog
    /// </summary>
    public unsafe bool bDoneWindowLengthLog
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bInIgniteCameraCut
    /// </summary>
    public unsafe bool bInIgniteCameraCut
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bSmashHasHit
    /// </summary>
    public unsafe bool bSmashHasHit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bSwingGotWithinRange
    /// </summary>
    public unsafe bool bSwingGotWithinRange
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bAddedExtraHighSwing
    /// </summary>
    public unsafe bool bAddedExtraHighSwing
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: switchToAnim
    /// </summary>
    public unsafe bool switchToAnim
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: switchToPhys
    /// </summary>
    public unsafe bool switchToPhys
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: dbgPadDetonated
    /// </summary>
    public unsafe bool dbgPadDetonated
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bWaitingForQueuedIn
    /// </summary>
    public unsafe bool bWaitingForQueuedIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: beamLoopPlaying
    /// </summary>
    public unsafe bool beamLoopPlaying
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bFakeDeathVolumesEnabled
    /// </summary>
    public unsafe bool bFakeDeathVolumesEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bBorrowedBMHealth
    /// </summary>
    public unsafe bool bBorrowedBMHealth
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bHeartRemoved
    /// </summary>
    public unsafe bool bHeartRemoved
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bDoneFirstRecharge
    /// </summary>
    public unsafe bool bDoneFirstRecharge
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bNoIgniteRumble
    /// </summary>
    public unsafe bool bNoIgniteRumble
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// BoolProperty: bGrowingBlockingCylinder
    /// </summary>
    public unsafe bool bGrowingBlockingCylinder
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    /// <summary>
    /// ArrayProperty: grundyMaterialConstants
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant> grundyMaterialConstants
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant>>(Ptr + 7276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7276); }
    }

    /// <summary>
    /// ArrayProperty: grundyHeartMICs
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant> grundyHeartMICs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant>>(Ptr + 7288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7288); }
    }

    /// <summary>
    /// InlineArray{ObjectProperty}: TetherPoints
    /// </summary>
    public InlineArray<BmSDK.Engine.Actor> TetherPoints => new(2, Ptr + 7300, 4, this);

    /// <summary>
    /// ObjectProperty: TetherPoints
    /// </summary>
    public unsafe BmSDK.Engine.Actor TetherPoints_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7300); }
    }
    /// <summary>
    /// ObjectProperty: TetherPoints
    /// </summary>
    public unsafe BmSDK.Engine.Actor TetherPoints_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7304); }
    }

    /// <summary>
    /// ObjectProperty: OverloadBMTeleport
    /// </summary>
    public unsafe BmSDK.Engine.Actor OverloadBMTeleport
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7308); }
    }

    /// <summary>
    /// ObjectProperty: IgniteBMTeleport1
    /// </summary>
    public unsafe BmSDK.Engine.Actor IgniteBMTeleport1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7312); }
    }

    /// <summary>
    /// ObjectProperty: IgniteBMTeleport2
    /// </summary>
    public unsafe BmSDK.Engine.Actor IgniteBMTeleport2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7316); }
    }

    /// <summary>
    /// ObjectProperty: IgnitePengLoc
    /// </summary>
    public unsafe BmSDK.Engine.Actor IgnitePengLoc
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7320); }
    }

    /// <summary>
    /// ArrayProperty: DrumPads
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RGrundyDrumPad> DrumPads
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RGrundyDrumPad>>(Ptr + 7324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7324); }
    }

    /// <summary>
    /// ObjectProperty: ballCogs
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshActor ballCogs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshActor>(Ptr + 7336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7336); }
    }

    /// <summary>
    /// ObjectProperty: ballCogsAnimNode
    /// </summary>
    public unsafe BmSDK.Engine.AnimNodeSequence ballCogsAnimNode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimNodeSequence>(Ptr + 7340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7340); }
    }

    /// <summary>
    /// ComponentProperty: BodyIgnitePFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent BodyIgnitePFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7344); }
    }

    /// <summary>
    /// ComponentProperty: ChestIgnitePFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent ChestIgnitePFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7348); }
    }

    /// <summary>
    /// ComponentProperty: BallSkimPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent BallSkimPFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7352); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: FireOnBallsPFX
    /// </summary>
    public InlineArray<BmSDK.Engine.ParticleSystemComponent> FireOnBallsPFX => new(2, Ptr + 7356, 4, this);

    /// <summary>
    /// ComponentProperty: FireOnBallsPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FireOnBallsPFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7356); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7356); }
    }
    /// <summary>
    /// ComponentProperty: FireOnBallsPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FireOnBallsPFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7360); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: ElectricityOnBallsPFX
    /// </summary>
    public InlineArray<BmSDK.Engine.ParticleSystemComponent> ElectricityOnBallsPFX => new(2, Ptr + 7364, 4, this);

    /// <summary>
    /// ComponentProperty: ElectricityOnBallsPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent ElectricityOnBallsPFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7364); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7364); }
    }
    /// <summary>
    /// ComponentProperty: ElectricityOnBallsPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent ElectricityOnBallsPFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7368); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7368); }
    }

    /// <summary>
    /// StructProperty: ImpactScreenShake
    /// </summary>
    public unsafe ref BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct ImpactScreenShake
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct>(Ptr + 7372);

    /// <summary>
    /// StructProperty: lookRot
    /// </summary>
    public unsafe ref BmSDK.Rotator lookRot
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 7516);

    /// <summary>
    /// FloatProperty: timeSinceLook
    /// </summary>
    public unsafe float timeSinceLook
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7528); }
    }

    /// <summary>
    /// InlineArray{NameProperty}: ChainWrapBoneNames
    /// </summary>
    public InlineArray<BmSDK.FName> ChainWrapBoneNames => new(2, Ptr + 7532, 8, this);

    /// <summary>
    /// NameProperty: ChainWrapBoneNames
    /// </summary>
    public unsafe BmSDK.FName ChainWrapBoneNames_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 7532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7532); }
    }
    /// <summary>
    /// NameProperty: ChainWrapBoneNames
    /// </summary>
    public unsafe BmSDK.FName ChainWrapBoneNames_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 7540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7540); }
    }

    /// <summary>
    /// IntProperty: numPadsDetonatedThisStage
    /// </summary>
    public unsafe int numPadsDetonatedThisStage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7548); }
    }

    /// <summary>
    /// InlineArray{NameProperty}: GeneratorHitReacts
    /// </summary>
    public InlineArray<BmSDK.FName> GeneratorHitReacts => new(2, Ptr + 7552, 8, this);

    /// <summary>
    /// NameProperty: GeneratorHitReacts
    /// </summary>
    public unsafe BmSDK.FName GeneratorHitReacts_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 7552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7552); }
    }
    /// <summary>
    /// NameProperty: GeneratorHitReacts
    /// </summary>
    public unsafe BmSDK.FName GeneratorHitReacts_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 7560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7560); }
    }

    /// <summary>
    /// ObjectProperty: twoArmTetheredPos
    /// </summary>
    public unsafe BmSDK.Engine.Actor twoArmTetheredPos
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7568); }
    }

    /// <summary>
    /// IntProperty: numMaggotsToSpawn
    /// </summary>
    public unsafe int numMaggotsToSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7572); }
    }

    /// <summary>
    /// IntProperty: heartBoneIndex
    /// </summary>
    public unsafe int heartBoneIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7576); }
    }

    /// <summary>
    /// StructProperty: nextElectrifiedAttackData
    /// </summary>
    public unsafe ref BmSDK.BmScript.RPawnBossGrundy.FElectrifiedAttackData nextElectrifiedAttackData
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RPawnBossGrundy.FElectrifiedAttackData>(Ptr + 7580);

    /// <summary>
    /// FloatProperty: minElectricSmashDeviance
    /// </summary>
    public unsafe float minElectricSmashDeviance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7584); }
    }

    /// <summary>
    /// FloatProperty: maxElectricSmashDeviance
    /// </summary>
    public unsafe float maxElectricSmashDeviance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7588); }
    }

    /// <summary>
    /// InlineArray{FloatProperty}: floorRingSpeed
    /// </summary>
    public InlineArray<float> floorRingSpeed => new(3, Ptr + 7592, 4, this);

    /// <summary>
    /// FloatProperty: floorRingSpeed
    /// </summary>
    public unsafe float floorRingSpeed_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7592); }
    }
    /// <summary>
    /// FloatProperty: floorRingSpeed
    /// </summary>
    public unsafe float floorRingSpeed_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7596); }
    }
    /// <summary>
    /// FloatProperty: floorRingSpeed
    /// </summary>
    public unsafe float floorRingSpeed_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7600); }
    }

    /// <summary>
    /// FloatProperty: floorRingMaxRadius
    /// </summary>
    public unsafe float floorRingMaxRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7604); }
    }

    /// <summary>
    /// FloatProperty: floorRingThickness
    /// </summary>
    public unsafe float floorRingThickness
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7608); }
    }

    /// <summary>
    /// IntProperty: minFloorRingsToSpawn
    /// </summary>
    public unsafe int minFloorRingsToSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7612); }
    }

    /// <summary>
    /// IntProperty: maxFloorRingsToSpawn
    /// </summary>
    public unsafe int maxFloorRingsToSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7616); }
    }

    /// <summary>
    /// FloatProperty: gapBetweenFloorRings
    /// </summary>
    public unsafe float gapBetweenFloorRings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7620); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7620); }
    }

    /// <summary>
    /// FloatProperty: ringFXBaseSize
    /// </summary>
    public unsafe float ringFXBaseSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7624); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7624); }
    }

    /// <summary>
    /// FloatProperty: crushShakeAmpX
    /// </summary>
    public unsafe float crushShakeAmpX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7628); }
    }

    /// <summary>
    /// FloatProperty: crushShakeAmpY
    /// </summary>
    public unsafe float crushShakeAmpY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7632); }
    }

    /// <summary>
    /// FloatProperty: crushShakeAmpZ
    /// </summary>
    public unsafe float crushShakeAmpZ
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7636); }
    }

    /// <summary>
    /// FloatProperty: crushShakeLocFreq
    /// </summary>
    public unsafe float crushShakeLocFreq
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7640); }
    }

    /// <summary>
    /// FloatProperty: crushShakeRotAmpX
    /// </summary>
    public unsafe float crushShakeRotAmpX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7644); }
    }

    /// <summary>
    /// FloatProperty: crushShakeRotAmpY
    /// </summary>
    public unsafe float crushShakeRotAmpY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7648); }
    }

    /// <summary>
    /// FloatProperty: crushShakeRotAmpZ
    /// </summary>
    public unsafe float crushShakeRotAmpZ
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7652); }
    }

    /// <summary>
    /// FloatProperty: crushShakeRotFreq
    /// </summary>
    public unsafe float crushShakeRotFreq
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7656); }
    }

    /// <summary>
    /// FloatProperty: crushFreqDropPower
    /// </summary>
    public unsafe float crushFreqDropPower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7660); }
    }

    /// <summary>
    /// FloatProperty: crushFreqDropFactor
    /// </summary>
    public unsafe float crushFreqDropFactor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7664); }
    }

    /// <summary>
    /// FloatProperty: crushShakeDuration
    /// </summary>
    public unsafe float crushShakeDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7668); }
    }

    /// <summary>
    /// FloatProperty: nextCrushShakeTime
    /// </summary>
    public unsafe float nextCrushShakeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7672); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: FloorRingPFX
    /// </summary>
    public InlineArray<BmSDK.Engine.ParticleSystemComponent> FloorRingPFX => new(8, Ptr + 7676, 4, this);

    /// <summary>
    /// ComponentProperty: FloorRingPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7676); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7676); }
    }
    /// <summary>
    /// ComponentProperty: FloorRingPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7680); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7680); }
    }
    /// <summary>
    /// ComponentProperty: FloorRingPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7684); }
    }
    /// <summary>
    /// ComponentProperty: FloorRingPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7688); }
    }
    /// <summary>
    /// ComponentProperty: FloorRingPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7692); }
    }
    /// <summary>
    /// ComponentProperty: FloorRingPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7696); }
    }
    /// <summary>
    /// ComponentProperty: FloorRingPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7700); }
    }
    /// <summary>
    /// ComponentProperty: FloorRingPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7704); }
    }

    /// <summary>
    /// IntProperty: nextFloorRing
    /// </summary>
    public unsafe int nextFloorRing
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7708); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7708); }
    }

    /// <summary>
    /// ArrayProperty: floorRings
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FFloorRing> floorRings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FFloorRing>>(Ptr + 7712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7712); }
    }

    /// <summary>
    /// IntProperty: numFloorRingsToSpawn
    /// </summary>
    public unsafe int numFloorRingsToSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7724); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7724); }
    }

    /// <summary>
    /// FloatProperty: nextFloorRingSpawnTime
    /// </summary>
    public unsafe float nextFloorRingSpawnTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7728); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7728); }
    }

    /// <summary>
    /// FloatProperty: floorRingSpawnInterval
    /// </summary>
    public unsafe float floorRingSpawnInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7732); }
    }

    /// <summary>
    /// StructProperty: SavedFloorRingSpawnPoint
    /// </summary>
    public unsafe ref System.Numerics.Vector3 SavedFloorRingSpawnPoint
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 7736);

    /// <summary>
    /// IntProperty: numConsecutiveElectricSmashes
    /// </summary>
    public unsafe int numConsecutiveElectricSmashes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7748); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7748); }
    }

    /// <summary>
    /// IntProperty: numConsecutiveElectricMaggots
    /// </summary>
    public unsafe int numConsecutiveElectricMaggots
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7752); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7752); }
    }

    /// <summary>
    /// IntProperty: numConsecutiveElectricStomps
    /// </summary>
    public unsafe int numConsecutiveElectricStomps
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7756); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7756); }
    }

    /// <summary>
    /// InlineArray{FloatProperty}: crushDPS
    /// </summary>
    public InlineArray<float> crushDPS => new(3, Ptr + 7760, 4, this);

    /// <summary>
    /// FloatProperty: crushDPS
    /// </summary>
    public unsafe float crushDPS_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7760); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7760); }
    }
    /// <summary>
    /// FloatProperty: crushDPS
    /// </summary>
    public unsafe float crushDPS_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7764); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7764); }
    }
    /// <summary>
    /// FloatProperty: crushDPS
    /// </summary>
    public unsafe float crushDPS_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7768); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7768); }
    }

    /// <summary>
    /// ObjectProperty: openGrundysHandMoveInstance
    /// </summary>
    public unsafe BmSDK.BmScript.RSpecialMoveInstance_OpenGrundysHand openGrundysHandMoveInstance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RSpecialMoveInstance_OpenGrundysHand>(Ptr + 7772); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7772); }
    }

    /// <summary>
    /// FloatProperty: crushScoreSpamInterval
    /// </summary>
    public unsafe float crushScoreSpamInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7776); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7776); }
    }

    /// <summary>
    /// FloatProperty: lastCrushScoreSpamTime
    /// </summary>
    public unsafe float lastCrushScoreSpamTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7780); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7780); }
    }

    /// <summary>
    /// FloatProperty: nextCrushOverlayTriggerTime
    /// </summary>
    public unsafe float nextCrushOverlayTriggerTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7784); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7784); }
    }

    /// <summary>
    /// FloatProperty: accumulatedCrushDamage
    /// </summary>
    public unsafe float accumulatedCrushDamage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7788); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7788); }
    }

    /// <summary>
    /// FloatProperty: StruggleSpeedDecay
    /// </summary>
    public unsafe float StruggleSpeedDecay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7792); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7792); }
    }

    /// <summary>
    /// FloatProperty: MinStruggleSpeed
    /// </summary>
    public unsafe float MinStruggleSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7796); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7796); }
    }

    /// <summary>
    /// FloatProperty: MaxStruggleSpeed
    /// </summary>
    public unsafe float MaxStruggleSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7800); }
    }

    /// <summary>
    /// FloatProperty: StruggleButtonBonus
    /// </summary>
    public unsafe float StruggleButtonBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7804); }
    }

    /// <summary>
    /// FloatProperty: StruggleScore
    /// </summary>
    public unsafe float StruggleScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7808); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7808); }
    }

    /// <summary>
    /// FloatProperty: StruggleSpeed
    /// </summary>
    public unsafe float StruggleSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7812); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7812); }
    }

    /// <summary>
    /// FloatProperty: electricSmashMaxDevAngle
    /// </summary>
    public unsafe float electricSmashMaxDevAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7816); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7816); }
    }

    /// <summary>
    /// FloatProperty: quickGelHelpTextDelay
    /// </summary>
    public unsafe float quickGelHelpTextDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7820); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7820); }
    }

    /// <summary>
    /// FloatProperty: detectiveHelpTextDelay
    /// </summary>
    public unsafe float detectiveHelpTextDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7824); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7824); }
    }

    /// <summary>
    /// FloatProperty: spellItOutHelpTextDelay
    /// </summary>
    public unsafe float spellItOutHelpTextDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7828); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7828); }
    }

    /// <summary>
    /// FloatProperty: timeTillGelHelpText
    /// </summary>
    public unsafe float timeTillGelHelpText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7832); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7832); }
    }

    /// <summary>
    /// FloatProperty: timeTillDetectiveModeHelpText
    /// </summary>
    public unsafe float timeTillDetectiveModeHelpText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7836); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7836); }
    }

    /// <summary>
    /// FloatProperty: timeTillSpellItOutHelpText
    /// </summary>
    public unsafe float timeTillSpellItOutHelpText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7840); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7840); }
    }

    /// <summary>
    /// FloatProperty: heartFXScaleModifier
    /// </summary>
    public unsafe float heartFXScaleModifier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7844); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7844); }
    }

    /// <summary>
    /// IntProperty: smashAngleMax_AcrossBody
    /// </summary>
    public unsafe int smashAngleMax_AcrossBody
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7848); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7848); }
    }

    /// <summary>
    /// IntProperty: smashAngleMax_OutFromBody
    /// </summary>
    public unsafe int smashAngleMax_OutFromBody
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7852); }
    }

    /// <summary>
    /// StructProperty: smashWeightReturnOffset
    /// </summary>
    public unsafe ref System.Numerics.Vector3 smashWeightReturnOffset
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 7856);

    /// <summary>
    /// IntProperty: smashStartYaw
    /// </summary>
    public unsafe int smashStartYaw
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7868); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7868); }
    }

    /// <summary>
    /// FloatProperty: smashAnimStartTime
    /// </summary>
    public unsafe float smashAnimStartTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7872); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7872); }
    }

    /// <summary>
    /// FloatProperty: smashBeginExtendTime
    /// </summary>
    public unsafe float smashBeginExtendTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7876); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7876); }
    }

    /// <summary>
    /// FloatProperty: smashEndExtendTime
    /// </summary>
    public unsafe float smashEndExtendTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7880); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7880); }
    }

    /// <summary>
    /// FloatProperty: smashExtendDuration
    /// </summary>
    public unsafe float smashExtendDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7884); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7884); }
    }

    /// <summary>
    /// FloatProperty: smashBeginRetractTime
    /// </summary>
    public unsafe float smashBeginRetractTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7888); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7888); }
    }

    /// <summary>
    /// FloatProperty: smashEndRetractTime
    /// </summary>
    public unsafe float smashEndRetractTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7892); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7892); }
    }

    /// <summary>
    /// FloatProperty: smashRetractDuration
    /// </summary>
    public unsafe float smashRetractDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7896); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7896); }
    }

    /// <summary>
    /// ObjectProperty: BlockingVolume
    /// </summary>
    public unsafe BmSDK.BmGame.RDynamicBlockingVolume BlockingVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDynamicBlockingVolume>(Ptr + 7900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7900); }
    }

    /// <summary>
    /// ArrayProperty: fakeDeathBlockingVolumes
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RDynamicBlockingVolume> fakeDeathBlockingVolumes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RDynamicBlockingVolume>>(Ptr + 7904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7904); }
    }

    /// <summary>
    /// FloatProperty: lastMusicMarkerTime
    /// </summary>
    public unsafe float lastMusicMarkerTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7916); }
    }

    /// <summary>
    /// FloatProperty: fCheckCameraCollisionFromProportion
    /// </summary>
    public unsafe float fCheckCameraCollisionFromProportion
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7920); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7920); }
    }

    /// <summary>
    /// FloatProperty: fCheckCameraCollisionToProportion
    /// </summary>
    public unsafe float fCheckCameraCollisionToProportion
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7924); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7924); }
    }

    /// <summary>
    /// FloatProperty: swingAnimOriginalDuration
    /// </summary>
    public unsafe float swingAnimOriginalDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7928); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7928); }
    }

    /// <summary>
    /// FloatProperty: swingDistSpeedModifier
    /// </summary>
    public unsafe float swingDistSpeedModifier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7932); }
    }

    /// <summary>
    /// InlineArray{FloatProperty}: swingSpeedPadModifier
    /// </summary>
    public InlineArray<float> swingSpeedPadModifier => new(3, Ptr + 7936, 4, this);

    /// <summary>
    /// FloatProperty: swingSpeedPadModifier
    /// </summary>
    public unsafe float swingSpeedPadModifier_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7936); }
    }
    /// <summary>
    /// FloatProperty: swingSpeedPadModifier
    /// </summary>
    public unsafe float swingSpeedPadModifier_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7940); }
    }
    /// <summary>
    /// FloatProperty: swingSpeedPadModifier
    /// </summary>
    public unsafe float swingSpeedPadModifier_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7944); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7944); }
    }

    /// <summary>
    /// FloatProperty: swingSpeedModifierMax
    /// </summary>
    public unsafe float swingSpeedModifierMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7948); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7948); }
    }

    /// <summary>
    /// FloatProperty: swingSpeedMaxDist
    /// </summary>
    public unsafe float swingSpeedMaxDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7952); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7952); }
    }

    /// <summary>
    /// FloatProperty: swingSpeedMinDist
    /// </summary>
    public unsafe float swingSpeedMinDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7956); }
    }

    /// <summary>
    /// FloatProperty: healthDegenRate
    /// </summary>
    public unsafe float healthDegenRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7960); }
    }

    /// <summary>
    /// FloatProperty: healthDegenRateNoPads
    /// </summary>
    public unsafe float healthDegenRateNoPads
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7964); }
    }

    /// <summary>
    /// FloatProperty: healthRechargeRate
    /// </summary>
    public unsafe float healthRechargeRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7968); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7968); }
    }

    /// <summary>
    /// FloatProperty: rechargeThreshold
    /// </summary>
    public unsafe float rechargeThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7972); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7972); }
    }

    /// <summary>
    /// InlineArray{StructProperty}: electricPillars
    /// </summary>
    public InlineArray<BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX> electricPillars => new(3, Ptr + 7976, 52, this);

    /// <summary>
    /// StructProperty: electricPillars
    /// </summary>
    public unsafe ref BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX electricPillars_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX>(Ptr + 7976);
    /// <summary>
    /// StructProperty: electricPillars
    /// </summary>
    public unsafe ref BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX electricPillars_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX>(Ptr + 8028);
    /// <summary>
    /// StructProperty: electricPillars
    /// </summary>
    public unsafe ref BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX electricPillars_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX>(Ptr + 8080);

    /// <summary>
    /// FloatProperty: electricPillarHeight
    /// </summary>
    public unsafe float electricPillarHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8132); }
    }

    /// <summary>
    /// FloatProperty: verticalPillarFXBaseSize
    /// </summary>
    public unsafe float verticalPillarFXBaseSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8136); }
    }

    /// <summary>
    /// FloatProperty: horizontalPillarFXBaseSize
    /// </summary>
    public unsafe float horizontalPillarFXBaseSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8140); }
    }

    /// <summary>
    /// FloatProperty: beamEndFXScale
    /// </summary>
    public unsafe float beamEndFXScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8144); }
    }

    /// <summary>
    /// FloatProperty: beamEndFXOffsetToCam
    /// </summary>
    public unsafe float beamEndFXOffsetToCam
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8148); }
    }

    /// <summary>
    /// FloatProperty: highSwingStandardHeight
    /// </summary>
    public unsafe float highSwingStandardHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8152); }
    }

    /// <summary>
    /// FloatProperty: highSwingExtraHeight
    /// </summary>
    public unsafe float highSwingExtraHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8156); }
    }

    /// <summary>
    /// ComponentProperty: StunnedFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent StunnedFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8160); }
    }

    /// <summary>
    /// ComponentProperty: HitFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent HitFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8164); }
    }

    /// <summary>
    /// FloatProperty: minDistForMelee
    /// </summary>
    public unsafe float minDistForMelee
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8168); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8168); }
    }

    /// <summary>
    /// IntProperty: currentRibsDamageState
    /// </summary>
    public unsafe int currentRibsDamageState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8172); }
    }

    /// <summary>
    /// ArrayProperty: RotatingConductors
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FRotatingConductor> RotatingConductors
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FRotatingConductor>>(Ptr + 8176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8176); }
    }

    /// <summary>
    /// FloatProperty: conductorMaxRotationRate
    /// </summary>
    public unsafe float conductorMaxRotationRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8188); }
    }

    /// <summary>
    /// FloatProperty: conductorTimeToReachMaxRotationRate
    /// </summary>
    public unsafe float conductorTimeToReachMaxRotationRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8192); }
    }

    /// <summary>
    /// InlineArray{FloatProperty}: conductorCurrentRotationRate
    /// </summary>
    public InlineArray<float> conductorCurrentRotationRate => new(3, Ptr + 8196, 4, this);

    /// <summary>
    /// FloatProperty: conductorCurrentRotationRate
    /// </summary>
    public unsafe float conductorCurrentRotationRate_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8196); }
    }
    /// <summary>
    /// FloatProperty: conductorCurrentRotationRate
    /// </summary>
    public unsafe float conductorCurrentRotationRate_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8200); }
    }
    /// <summary>
    /// FloatProperty: conductorCurrentRotationRate
    /// </summary>
    public unsafe float conductorCurrentRotationRate_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8204); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8204); }
    }

    /// <summary>
    /// ComponentProperty: brokenRibDustPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent brokenRibDustPFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8208); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8208); }
    }

    /// <summary>
    /// FloatProperty: fireMaggotLifeTime
    /// </summary>
    public unsafe float fireMaggotLifeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8212); }
    }

    /// <summary>
    /// FloatProperty: fireMaggotMaxSpeed
    /// </summary>
    public unsafe float fireMaggotMaxSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8216); }
    }

    /// <summary>
    /// FloatProperty: electricMaggotLifeTime
    /// </summary>
    public unsafe float electricMaggotLifeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8220); }
    }

    /// <summary>
    /// FloatProperty: electricMaggotMaxSpeed
    /// </summary>
    public unsafe float electricMaggotMaxSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8224); }
    }

    /// <summary>
    /// FloatProperty: veinGlowMultiplier
    /// </summary>
    public unsafe float veinGlowMultiplier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8228); }
    }

    /// <summary>
    /// FloatProperty: stage3PillarOnTime
    /// </summary>
    public unsafe float stage3PillarOnTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8232); }
    }

    /// <summary>
    /// InlineArray{FloatProperty}: stage3PillarOffTime
    /// </summary>
    public InlineArray<float> stage3PillarOffTime => new(3, Ptr + 8236, 4, this);

    /// <summary>
    /// FloatProperty: stage3PillarOffTime
    /// </summary>
    public unsafe float stage3PillarOffTime_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8236); }
    }
    /// <summary>
    /// FloatProperty: stage3PillarOffTime
    /// </summary>
    public unsafe float stage3PillarOffTime_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8240); }
    }
    /// <summary>
    /// FloatProperty: stage3PillarOffTime
    /// </summary>
    public unsafe float stage3PillarOffTime_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8244); }
    }

    /// <summary>
    /// FloatProperty: timeTillBeamDisable
    /// </summary>
    public unsafe float timeTillBeamDisable
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8248); }
    }

    /// <summary>
    /// ObjectProperty: levelBlockingVolume
    /// </summary>
    public unsafe BmSDK.BmGame.RBlockingVolume levelBlockingVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBlockingVolume>(Ptr + 8252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8252); }
    }

    /// <summary>
    /// ArrayProperty: extraMeshesSavedXrayMats
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FmeshSavedXrayMats> extraMeshesSavedXrayMats
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FmeshSavedXrayMats>>(Ptr + 8256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8256); }
    }

    /// <summary>
    /// FloatProperty: BeforeBeatErrorMargin
    /// </summary>
    public unsafe float BeforeBeatErrorMargin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8268); }
    }

    /// <summary>
    /// FloatProperty: AfterBeatErrorMargin
    /// </summary>
    public unsafe float AfterBeatErrorMargin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8272); }
    }

    /// <summary>
    /// IntProperty: timesRecharged
    /// </summary>
    public unsafe int timesRecharged
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8276); }
    }

    /// <summary>
    /// InlineArray{IntProperty}: bPadCogsOn
    /// </summary>
    public InlineArray<int> bPadCogsOn => new(3, Ptr + 8280, 4, this);

    /// <summary>
    /// IntProperty: bPadCogsOn
    /// </summary>
    public unsafe int bPadCogsOn_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8280); }
    }
    /// <summary>
    /// IntProperty: bPadCogsOn
    /// </summary>
    public unsafe int bPadCogsOn_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8284); }
    }
    /// <summary>
    /// IntProperty: bPadCogsOn
    /// </summary>
    public unsafe int bPadCogsOn_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8288); }
    }

    /// <summary>
    /// FloatProperty: cogAcceleration
    /// </summary>
    public unsafe float cogAcceleration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8292); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8292); }
    }

    /// <summary>
    /// ObjectProperty: chainXrayMIC
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant chainXrayMIC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 8296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8296); }
    }

    /// <summary>
    /// ObjectProperty: RocketRevealRefPoint
    /// </summary>
    public unsafe BmSDK.Engine.Actor RocketRevealRefPoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 8300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8300); }
    }

    /// <summary>
    /// ComponentProperty: BallDragFX_Elec
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent BallDragFX_Elec
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8304); }
    }

    /// <summary>
    /// ComponentProperty: DamagedGeneratorPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent DamagedGeneratorPFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8308); }
    }

    /// <summary>
    /// FloatProperty: veinColourTarget
    /// </summary>
    public unsafe float veinColourTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8312); }
    }

    /// <summary>
    /// FloatProperty: veinColourCurrentVal
    /// </summary>
    public unsafe float veinColourCurrentVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8316); }
    }

    /// <summary>
    /// FloatProperty: veinColourTransitionPeriod
    /// </summary>
    public unsafe float veinColourTransitionPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8320); }
    }

    /// <summary>
    /// FloatProperty: veinSecondaryPulseTimer
    /// </summary>
    public unsafe float veinSecondaryPulseTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8324); }
    }

    /// <summary>
    /// FloatProperty: veinSecondaryPulseCurrentVal
    /// </summary>
    public unsafe float veinSecondaryPulseCurrentVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8328); }
    }

    /// <summary>
    /// FloatProperty: veinSecondaryPulsePeriod
    /// </summary>
    public unsafe float veinSecondaryPulsePeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8332); }
    }

    /// <summary>
    /// FloatProperty: veinSecondaryPulseMax
    /// </summary>
    public unsafe float veinSecondaryPulseMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8336); }
    }

    /// <summary>
    /// InlineArray{ObjectProperty}: OverloadExplodeFX
    /// </summary>
    public InlineArray<BmSDK.Engine.Emitter> OverloadExplodeFX => new(3, Ptr + 8340, 4, this);

    /// <summary>
    /// ObjectProperty: OverloadExplodeFX
    /// </summary>
    public unsafe BmSDK.Engine.Emitter OverloadExplodeFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Emitter>(Ptr + 8340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8340); }
    }
    /// <summary>
    /// ObjectProperty: OverloadExplodeFX
    /// </summary>
    public unsafe BmSDK.Engine.Emitter OverloadExplodeFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Emitter>(Ptr + 8344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8344); }
    }
    /// <summary>
    /// ObjectProperty: OverloadExplodeFX
    /// </summary>
    public unsafe BmSDK.Engine.Emitter OverloadExplodeFX_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Emitter>(Ptr + 8348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8348); }
    }

    /// <summary>
    /// ArrayProperty: GeneratorSmokeEmitters
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Emitter> GeneratorSmokeEmitters
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Emitter>>(Ptr + 8352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8352); }
    }

    /// <summary>
    /// ArrayProperty: GeneratorKickStartEmitters
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Emitter> GeneratorKickStartEmitters
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Emitter>>(Ptr + 8364); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8364); }
    }

    /// <summary>
    /// FloatProperty: roomShutdownDuration
    /// </summary>
    public unsafe float roomShutdownDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8376); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8376); }
    }

    /// <summary>
    /// FloatProperty: roomHitReactDuration
    /// </summary>
    public unsafe float roomHitReactDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8380); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8380); }
    }

    /// <summary>
    /// FloatProperty: roomHitReactFlashPeriod
    /// </summary>
    public unsafe float roomHitReactFlashPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8384); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8384); }
    }

    /// <summary>
    /// FloatProperty: beamHitReactEndTime
    /// </summary>
    public unsafe float beamHitReactEndTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8388); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8388); }
    }

    /// <summary>
    /// ObjectProperty: PData
    /// </summary>
    public unsafe BmSDK.BmGame.RPersistentData PData
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData>(Ptr + 8392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8392); }
    }

    /// <summary>
    /// FloatProperty: colourThreshLower
    /// </summary>
    public unsafe float colourThreshLower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8396); }
    }

    /// <summary>
    /// FloatProperty: colourThreshUpper
    /// </summary>
    public unsafe float colourThreshUpper
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8400); }
    }

    /// <summary>
    /// FloatProperty: colourValAtLowerThresh
    /// </summary>
    public unsafe float colourValAtLowerThresh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8404); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8404); }
    }

    /// <summary>
    /// FloatProperty: colourValAtUpperThresh
    /// </summary>
    public unsafe float colourValAtUpperThresh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8408); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8408); }
    }

    /// <summary>
    /// FloatProperty: grundyComboDuration
    /// </summary>
    public unsafe float grundyComboDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8412); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8412); }
    }

    /// <summary>
    /// ComponentProperty: HeartTrailPFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent HeartTrailPFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8416); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8416); }
    }

    /// <summary>
    /// FloatProperty: CrucifiedHeartGlowVal
    /// </summary>
    public unsafe float CrucifiedHeartGlowVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8420); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8420); }
    }

    /// <summary>
    /// ArrayProperty: OverchargeExplosions
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Emitter> OverchargeExplosions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Emitter>>(Ptr + 8424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8424); }
    }

    /// <summary>
    /// FloatProperty: smashHitZOffset
    /// </summary>
    public unsafe float smashHitZOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8436); }
    }

    /// <summary>
    /// FloatProperty: pillarDamageRadius
    /// </summary>
    public unsafe float pillarDamageRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8440); }
    }

    /// <summary>
    /// FloatProperty: grundySwingSlideRate
    /// </summary>
    public unsafe float grundySwingSlideRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8444); }
    }

    /// <summary>
    /// IntProperty: dbgNumSwing
    /// </summary>
    public unsafe int dbgNumSwing
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8448); }
    }

    /// <summary>
    /// IntProperty: dbgNumSmash
    /// </summary>
    public unsafe int dbgNumSmash
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8452); }
    }

    /// <summary>
    /// IntProperty: dbgnumMelee
    /// </summary>
    public unsafe int dbgnumMelee
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8456); }
    }

    /// <summary>
    /// IntProperty: dbgnumPickNextAttack
    /// </summary>
    public unsafe int dbgnumPickNextAttack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8460); }
    }

    /// <summary>
    /// IntProperty: dbgNumTooCloseForMelee
    /// </summary>
    public unsafe int dbgNumTooCloseForMelee
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8464); }
    }

    /// <summary>
    /// ObjectProperty: bmPrevCombatMove
    /// </summary>
    public unsafe BmSDK.BmGame.RCombatMove bmPrevCombatMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCombatMove>(Ptr + 8468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8468); }
    }

    /// <summary>
    /// ComponentProperty: floorRingAkComp
    /// </summary>
    public unsafe BmSDK.Engine.AkComponent floorRingAkComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkComponent>(Ptr + 8472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8472); }
    }

    /// <summary>
    /// ComponentProperty: beamAkComp
    /// </summary>
    public unsafe BmSDK.Engine.AkComponent beamAkComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkComponent>(Ptr + 8476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8476); }
    }

    /// <summary>
    /// ComponentProperty: ballsAkComp
    /// </summary>
    public unsafe BmSDK.Engine.AkComponent ballsAkComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkComponent>(Ptr + 8480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8480); }
    }

    /// <summary>
    /// ObjectProperty: beamChargeSound
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent beamChargeSound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 8484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8484); }
    }

    /// <summary>
    /// ObjectProperty: beamFiringSound
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent beamFiringSound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 8488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8488); }
    }

    /// <summary>
    /// FloatProperty: crushRumbleIntervalMin
    /// </summary>
    public unsafe float crushRumbleIntervalMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8492); }
    }

    /// <summary>
    /// FloatProperty: crushRumbleIntervalMax
    /// </summary>
    public unsafe float crushRumbleIntervalMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8496); }
    }

    /// <summary>
    /// FloatProperty: nextCrushRumbleTime
    /// </summary>
    public unsafe float nextCrushRumbleTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8500); }
    }

    /// <summary>
    /// ObjectProperty: boss_hud
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionBossHud boss_hud
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionBossHud>(Ptr + 8504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8504); }
    }

    /// <summary>
    /// FloatProperty: grundySafeDistFromPad
    /// </summary>
    public unsafe float grundySafeDistFromPad
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8508); }
    }

    /// <summary>
    /// InlineArray{StructProperty}: deathVolOffsets
    /// </summary>
    public InlineArray<System.Numerics.Vector3> deathVolOffsets => new(4, Ptr + 8512, 12, this);

    /// <summary>
    /// StructProperty: deathVolOffsets
    /// </summary>
    public unsafe ref System.Numerics.Vector3 deathVolOffsets_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8512);
    /// <summary>
    /// StructProperty: deathVolOffsets
    /// </summary>
    public unsafe ref System.Numerics.Vector3 deathVolOffsets_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8524);
    /// <summary>
    /// StructProperty: deathVolOffsets
    /// </summary>
    public unsafe ref System.Numerics.Vector3 deathVolOffsets_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8536);
    /// <summary>
    /// StructProperty: deathVolOffsets
    /// </summary>
    public unsafe ref System.Numerics.Vector3 deathVolOffsets_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8548);

    /// <summary>
    /// InlineArray{StructProperty}: deathVolOffsetRots
    /// </summary>
    public InlineArray<BmSDK.Rotator> deathVolOffsetRots => new(4, Ptr + 8560, 12, this);

    /// <summary>
    /// StructProperty: deathVolOffsetRots
    /// </summary>
    public unsafe ref BmSDK.Rotator deathVolOffsetRots_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 8560);
    /// <summary>
    /// StructProperty: deathVolOffsetRots
    /// </summary>
    public unsafe ref BmSDK.Rotator deathVolOffsetRots_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 8572);
    /// <summary>
    /// StructProperty: deathVolOffsetRots
    /// </summary>
    public unsafe ref BmSDK.Rotator deathVolOffsetRots_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 8584);
    /// <summary>
    /// StructProperty: deathVolOffsetRots
    /// </summary>
    public unsafe ref BmSDK.Rotator deathVolOffsetRots_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 8596);

    /// <summary>
    /// FloatProperty: PadScaleAmount
    /// </summary>
    public unsafe float PadScaleAmount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8608); }
    }

    /// <summary>
    /// FloatProperty: BMKnockBackDist
    /// </summary>
    public unsafe float BMKnockBackDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8612); }
    }

    /// <summary>
    /// ComponentProperty: LeftArmFirePFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent LeftArmFirePFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8616); }
    }

    /// <summary>
    /// ComponentProperty: RightArmFirePFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent RightArmFirePFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8620); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8620); }
    }

    /// <summary>
    /// ObjectProperty: ExtraBeamsRumble
    /// </summary>
    public unsafe BmSDK.Engine.ForceFeedbackWaveform ExtraBeamsRumble
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8624); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8624); }
    }

    /// <summary>
    /// ObjectProperty: MachineDisableRumble
    /// </summary>
    public unsafe BmSDK.Engine.ForceFeedbackWaveform MachineDisableRumble
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8628); }
    }

    /// <summary>
    /// FloatProperty: swingWeakRumbleRange
    /// </summary>
    public unsafe float swingWeakRumbleRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8632); }
    }

    /// <summary>
    /// FloatProperty: swingStrongRumbleRange
    /// </summary>
    public unsafe float swingStrongRumbleRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8636); }
    }

    /// <summary>
    /// ObjectProperty: GrundySwingRumbleWeak
    /// </summary>
    public unsafe BmSDK.Engine.ForceFeedbackWaveform GrundySwingRumbleWeak
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8640); }
    }

    /// <summary>
    /// ObjectProperty: GrundySwingRumbleStrong
    /// </summary>
    public unsafe BmSDK.Engine.ForceFeedbackWaveform GrundySwingRumbleStrong
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8644); }
    }

    /// <summary>
    /// ObjectProperty: GrundySwingRumbleEnd
    /// </summary>
    public unsafe BmSDK.Engine.ForceFeedbackWaveform GrundySwingRumbleEnd
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8648); }
    }

    /// <summary>
    /// ObjectProperty: riblessSkel
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMesh riblessSkel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMesh>(Ptr + 8652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8652); }
    }

    /// <summary>
    /// ObjectProperty: withRibsSkel
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMesh withRibsSkel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMesh>(Ptr + 8656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8656); }
    }

    /// <summary>
    /// ObjectProperty: GrundyOnFireSound
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent GrundyOnFireSound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 8660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8660); }
    }

    /// <summary>
    /// StructProperty: GrundyOnFireSoundHandle
    /// </summary>
    public unsafe ref BmSDK.Engine.AkWwise.FAkSoundHandle GrundyOnFireSoundHandle
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.AkWwise.FAkSoundHandle>(Ptr + 8664);

    /// <summary>
    /// StructProperty: swingDirFlat
    /// </summary>
    public unsafe ref System.Numerics.Vector3 swingDirFlat
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8676);

    /// <summary>
    /// FloatProperty: swingImpactRagdollImpulse
    /// </summary>
    public unsafe float swingImpactRagdollImpulse
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8688); }
    }

    /// <summary>
    /// FloatProperty: ChainGrowRateModifier
    /// </summary>
    public unsafe float ChainGrowRateModifier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8692); }
    }

    /// <summary>
    /// FloatProperty: midDistMin
    /// </summary>
    public unsafe float midDistMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8696); }
    }

    /// <summary>
    /// FloatProperty: midDistMax
    /// </summary>
    public unsafe float midDistMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8700); }
    }

    /// <summary>
    /// FloatProperty: fakeDeathBlockingCylinderGrowRate
    /// </summary>
    public unsafe float fakeDeathBlockingCylinderGrowRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8704); }
    }

    /// <summary>
    /// InlineArray{StructProperty}: hardCodedSmashReturnOffsets
    /// </summary>
    public InlineArray<System.Numerics.Vector3> hardCodedSmashReturnOffsets => new(2, Ptr + 8708, 12, this);

    /// <summary>
    /// StructProperty: hardCodedSmashReturnOffsets
    /// </summary>
    public unsafe ref System.Numerics.Vector3 hardCodedSmashReturnOffsets_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8708);
    /// <summary>
    /// StructProperty: hardCodedSmashReturnOffsets
    /// </summary>
    public unsafe ref System.Numerics.Vector3 hardCodedSmashReturnOffsets_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8720);

    /// <summary>
    /// FloatProperty: firePatchBaseLength
    /// </summary>
    public unsafe float firePatchBaseLength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8732); }
    }

    /// <summary>
    /// Enum: eGrundyMeshGlowiness
    /// </summary>
    public enum eGrundyMeshGlowiness : byte
    {
        eGMG_Opaque = 0,
        eGMG_EmissiveOnly = 1,
        eGMG_MAX = 2,
    }
}
