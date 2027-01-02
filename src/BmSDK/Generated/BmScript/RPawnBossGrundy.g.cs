namespace BmSDK.BmScript;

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
    public unsafe override void dbgBlowPadsUp()
    {
        if (__name_dbgBlowPadsUp.Index == 0) __name_dbgBlowPadsUp = new("dbgBlowPadsUp");
        var funcManaged = this.FindFunction(__name_dbgBlowPadsUp, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetAllPadsDamageStates;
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
    public unsafe virtual void SetSmashReturnPoint()
    {
        if (__name_SetSmashReturnPoint.Index == 0) __name_SetSmashReturnPoint = new("SetSmashReturnPoint");
        var funcManaged = this.FindFunction(__name_SetSmashReturnPoint, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ReturnWeightToThisLocation;
    public unsafe virtual void ReturnWeightToThisLocation()
    {
        if (__name_ReturnWeightToThisLocation.Index == 0) __name_ReturnWeightToThisLocation = new("ReturnWeightToThisLocation");
        var funcManaged = this.FindFunction(__name_ReturnWeightToThisLocation, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EndChainRetraction;
    public unsafe virtual void EndChainRetraction()
    {
        if (__name_EndChainRetraction.Index == 0) __name_EndChainRetraction = new("EndChainRetraction");
        var funcManaged = this.FindFunction(__name_EndChainRetraction, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsInBeamHitReact;
    public unsafe virtual bool IsInBeamHitReact()
    {
        if (__fn_IsInBeamHitReact?.IsValid != true) __fn_IsInBeamHitReact = this.FindFunction("IsInBeamHitReact", true);
        var funcManaged = __fn_IsInBeamHitReact;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FlashBeamsOn;
    public unsafe virtual void FlashBeamsOn()
    {
        if (__fn_FlashBeamsOn?.IsValid != true) __fn_FlashBeamsOn = this.FindFunction("FlashBeamsOn", true);
        var funcManaged = __fn_FlashBeamsOn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FlashBeamsOff;
    public unsafe virtual void FlashBeamsOff()
    {
        if (__fn_FlashBeamsOff?.IsValid != true) __fn_FlashBeamsOff = this.FindFunction("FlashBeamsOff", true);
        var funcManaged = __fn_FlashBeamsOff;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishBeamHitReact;
    public unsafe virtual void FinishBeamHitReact()
    {
        if (__fn_FinishBeamHitReact?.IsValid != true) __fn_FinishBeamHitReact = this.FindFunction("FinishBeamHitReact", true);
        var funcManaged = __fn_FinishBeamHitReact;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerBeamHitReact;
    public unsafe virtual void TriggerBeamHitReact()
    {
        if (__fn_TriggerBeamHitReact?.IsValid != true) __fn_TriggerBeamHitReact = this.FindFunction("TriggerBeamHitReact", true);
        var funcManaged = __fn_TriggerBeamHitReact;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerRoomShutdownScreenShake;
    public unsafe virtual void TriggerRoomShutdownScreenShake()
    {
        if (__fn_TriggerRoomShutdownScreenShake?.IsValid != true) __fn_TriggerRoomShutdownScreenShake = this.FindFunction("TriggerRoomShutdownScreenShake", true);
        var funcManaged = __fn_TriggerRoomShutdownScreenShake;
        byte* paramsPtr = stackalloc byte[148];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverloadExplosion3;
    public unsafe virtual void OverloadExplosion3()
    {
        if (__fn_OverloadExplosion3?.IsValid != true) __fn_OverloadExplosion3 = this.FindFunction("OverloadExplosion3", true);
        var funcManaged = __fn_OverloadExplosion3;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverloadExplosion2;
    public unsafe virtual void OverloadExplosion2()
    {
        if (__fn_OverloadExplosion2?.IsValid != true) __fn_OverloadExplosion2 = this.FindFunction("OverloadExplosion2", true);
        var funcManaged = __fn_OverloadExplosion2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverloadExplosion1;
    public unsafe virtual void OverloadExplosion1()
    {
        if (__fn_OverloadExplosion1?.IsValid != true) __fn_OverloadExplosion1 = this.FindFunction("OverloadExplosion1", true);
        var funcManaged = __fn_OverloadExplosion1;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GrundyRumbleNotify;
    public unsafe virtual void GrundyRumbleNotify()
    {
        if (__fn_GrundyRumbleNotify?.IsValid != true) __fn_GrundyRumbleNotify = this.FindFunction("GrundyRumbleNotify", true);
        var funcManaged = __fn_GrundyRumbleNotify;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisablePadSmoke;
    public unsafe virtual void DisablePadSmoke()
    {
        if (__fn_DisablePadSmoke?.IsValid != true) __fn_DisablePadSmoke = this.FindFunction("DisablePadSmoke", true);
        var funcManaged = __fn_DisablePadSmoke;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnablePadSmoke;
    public unsafe virtual void EnablePadSmoke()
    {
        if (__fn_EnablePadSmoke?.IsValid != true) __fn_EnablePadSmoke = this.FindFunction("EnablePadSmoke", true);
        var funcManaged = __fn_EnablePadSmoke;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopExtraBeams;
    public unsafe virtual void StopExtraBeams()
    {
        if (__fn_StopExtraBeams?.IsValid != true) __fn_StopExtraBeams = this.FindFunction("StopExtraBeams", true);
        var funcManaged = __fn_StopExtraBeams;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartExtraBeams;
    public unsafe virtual void StartExtraBeams()
    {
        if (__fn_StartExtraBeams?.IsValid != true) __fn_StartExtraBeams = this.FindFunction("StartExtraBeams", true);
        var funcManaged = __fn_StartExtraBeams;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartRoomBits;
    public unsafe virtual void StartRoomBits()
    {
        if (__fn_StartRoomBits?.IsValid != true) __fn_StartRoomBits = this.FindFunction("StartRoomBits", true);
        var funcManaged = __fn_StartRoomBits;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopFailBeams;
    public unsafe virtual void StopFailBeams()
    {
        if (__fn_StopFailBeams?.IsValid != true) __fn_StopFailBeams = this.FindFunction("StopFailBeams", true);
        var funcManaged = __fn_StopFailBeams;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartFailBeams;
    public unsafe virtual void StartFailBeams()
    {
        if (__fn_StartFailBeams?.IsValid != true) __fn_StartFailBeams = this.FindFunction("StartFailBeams", true);
        var funcManaged = __fn_StartFailBeams;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFailBeams3;
    public unsafe virtual void TriggerFailBeams3()
    {
        if (__fn_TriggerFailBeams3?.IsValid != true) __fn_TriggerFailBeams3 = this.FindFunction("TriggerFailBeams3", true);
        var funcManaged = __fn_TriggerFailBeams3;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFailBeams2;
    public unsafe virtual void TriggerFailBeams2()
    {
        if (__fn_TriggerFailBeams2?.IsValid != true) __fn_TriggerFailBeams2 = this.FindFunction("TriggerFailBeams2", true);
        var funcManaged = __fn_TriggerFailBeams2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFailBeams1;
    public unsafe virtual void TriggerFailBeams1()
    {
        if (__fn_TriggerFailBeams1?.IsValid != true) __fn_TriggerFailBeams1 = this.FindFunction("TriggerFailBeams1", true);
        var funcManaged = __fn_TriggerFailBeams1;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RewindIgniteAnimsToUncutPoint;
    public unsafe virtual void RewindIgniteAnimsToUncutPoint()
    {
        if (__fn_RewindIgniteAnimsToUncutPoint?.IsValid != true) __fn_RewindIgniteAnimsToUncutPoint = this.FindFunction("RewindIgniteAnimsToUncutPoint", true);
        var funcManaged = __fn_RewindIgniteAnimsToUncutPoint;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IgniteCameraReturnFromCut;
    public unsafe virtual void IgniteCameraReturnFromCut()
    {
        if (__fn_IgniteCameraReturnFromCut?.IsValid != true) __fn_IgniteCameraReturnFromCut = this.FindFunction("IgniteCameraReturnFromCut", true);
        var funcManaged = __fn_IgniteCameraReturnFromCut;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IgniteCameraCut;
    public unsafe virtual void IgniteCameraCut()
    {
        if (__fn_IgniteCameraCut?.IsValid != true) __fn_IgniteCameraCut = this.FindFunction("IgniteCameraCut", true);
        var funcManaged = __fn_IgniteCameraCut;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PenguinButtonPressed;
    public unsafe virtual void PenguinButtonPressed()
    {
        if (__fn_PenguinButtonPressed?.IsValid != true) __fn_PenguinButtonPressed = this.FindFunction("PenguinButtonPressed", true);
        var funcManaged = __fn_PenguinButtonPressed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableFakeDeathBlockingVolumes;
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
    public unsafe virtual void RegisterCrushButtonPress()
    {
        if (__fn_RegisterCrushButtonPress?.IsValid != true) __fn_RegisterCrushButtonPress = this.FindFunction("RegisterCrushButtonPress", true);
        var funcManaged = __fn_RegisterCrushButtonPress;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActionPerformed;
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
    public unsafe virtual void SetHelpTextState()
    {
        if (__fn_SetHelpTextState?.IsValid != true) __fn_SetHelpTextState = this.FindFunction("SetHelpTextState", true);
        var funcManaged = __fn_SetHelpTextState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHelpText;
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
    public unsafe virtual bool GelPlaced()
    {
        if (__fn_GelPlaced?.IsValid != true) __fn_GelPlaced = this.FindFunction("GelPlaced", true);
        var funcManaged = __fn_GelPlaced;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RemovePlacedGel;
    public unsafe virtual void RemovePlacedGel()
    {
        if (__fn_RemovePlacedGel?.IsValid != true) __fn_RemovePlacedGel = this.FindFunction("RemovePlacedGel", true);
        var funcManaged = __fn_RemovePlacedGel;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateGrundyGlow;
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
    public unsafe virtual void PlayHeartBeatAnim()
    {
        if (__fn_PlayHeartBeatAnim?.IsValid != true) __fn_PlayHeartBeatAnim = this.FindFunction("PlayHeartBeatAnim", true);
        var funcManaged = __fn_PlayHeartBeatAnim;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeartBeat;
    public unsafe virtual void HeartBeat()
    {
        if (__fn_HeartBeat?.IsValid != true) __fn_HeartBeat = this.FindFunction("HeartBeat", true);
        var funcManaged = __fn_HeartBeat;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHeartBeat;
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
    public unsafe virtual void EnableHeartAnim()
    {
        if (__fn_EnableHeartAnim?.IsValid != true) __fn_EnableHeartAnim = this.FindFunction("EnableHeartAnim", true);
        var funcManaged = __fn_EnableHeartAnim;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisableHeartAnim;
    public unsafe virtual void DisableHeartAnim()
    {
        if (__fn_DisableHeartAnim?.IsValid != true) __fn_DisableHeartAnim = this.FindFunction("DisableHeartAnim", true);
        var funcManaged = __fn_DisableHeartAnim;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearDrumPads;
    public unsafe virtual void ClearDrumPads()
    {
        if (__fn_ClearDrumPads?.IsValid != true) __fn_ClearDrumPads = this.FindFunction("ClearDrumPads", true);
        var funcManaged = __fn_ClearDrumPads;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartDrumPads;
    public unsafe virtual void StartDrumPads()
    {
        if (__fn_StartDrumPads?.IsValid != true) __fn_StartDrumPads = this.FindFunction("StartDrumPads", true);
        var funcManaged = __fn_StartDrumPads;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeartBeatMarker;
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
    public unsafe virtual void TriggerPadDetonateEvent()
    {
        if (__fn_TriggerPadDetonateEvent?.IsValid != true) __fn_TriggerPadDetonateEvent = this.FindFunction("TriggerPadDetonateEvent", true);
        var funcManaged = __fn_TriggerPadDetonateEvent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawPadDebug;
    public unsafe virtual void DrawPadDebug()
    {
        if (__fn_DrawPadDebug?.IsValid != true) __fn_DrawPadDebug = this.FindFunction("DrawPadDebug", true);
        var funcManaged = __fn_DrawPadDebug;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BlowUpPadGroup;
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
    public unsafe virtual void DoMachineDisableRumble()
    {
        if (__fn_DoMachineDisableRumble?.IsValid != true) __fn_DoMachineDisableRumble = this.FindFunction("DoMachineDisableRumble", true);
        var funcManaged = __fn_DoMachineDisableRumble;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ElectricPillarsShouldBeOn;
    public unsafe virtual bool ElectricPillarsShouldBeOn()
    {
        if (__fn_ElectricPillarsShouldBeOn?.IsValid != true) __fn_ElectricPillarsShouldBeOn = this.FindFunction("ElectricPillarsShouldBeOn", true);
        var funcManaged = __fn_ElectricPillarsShouldBeOn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ArePadsVulnerable;
    public unsafe virtual bool ArePadsVulnerable()
    {
        if (__name_ArePadsVulnerable.Index == 0) __name_ArePadsVulnerable = new("ArePadsVulnerable");
        var funcManaged = this.FindFunction(__name_ArePadsVulnerable, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsOnBeat;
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
    public unsafe virtual void StartHUD()
    {
        if (__fn_StartHUD?.IsValid != true) __fn_StartHUD = this.FindFunction("StartHUD", true);
        var funcManaged = __fn_StartHUD;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateHud;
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
    public unsafe virtual void StopElectrics()
    {
        if (__fn_StopElectrics?.IsValid != true) __fn_StopElectrics = this.FindFunction("StopElectrics", true);
        var funcManaged = __fn_StopElectrics;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GeneratorPunch;
    public unsafe virtual void GeneratorPunch()
    {
        if (__fn_GeneratorPunch?.IsValid != true) __fn_GeneratorPunch = this.FindFunction("GeneratorPunch", true);
        var funcManaged = __fn_GeneratorPunch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartElectrics;
    public unsafe virtual void StartElectrics()
    {
        if (__fn_StartElectrics?.IsValid != true) __fn_StartElectrics = this.FindFunction("StartElectrics", true);
        var funcManaged = __fn_StartElectrics;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PreStartElectrics;
    public unsafe virtual void PreStartElectrics()
    {
        if (__fn_PreStartElectrics?.IsValid != true) __fn_PreStartElectrics = this.FindFunction("PreStartElectrics", true);
        var funcManaged = __fn_PreStartElectrics;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayGrundyImpactSound;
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
    public unsafe override void Destroyed()
    {
        if (__name_Destroyed.Index == 0) __name_Destroyed = new("Destroyed");
        var funcManaged = this.FindFunction(__name_Destroyed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BatmanInRangeForStomp;
    public unsafe virtual bool BatmanInRangeForStomp()
    {
        if (__fn_BatmanInRangeForStomp?.IsValid != true) __fn_BatmanInRangeForStomp = this.FindFunction("BatmanInRangeForStomp", true);
        var funcManaged = __fn_BatmanInRangeForStomp;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_AllowCamera;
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
    public unsafe virtual void PrepareMaterials()
    {
        if (__fn_PrepareMaterials?.IsValid != true) __fn_PrepareMaterials = this.FindFunction("PrepareMaterials", true);
        var funcManaged = __fn_PrepareMaterials;
        byte* paramsPtr = stackalloc byte[8];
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

    private static BmSDK.Function __fn_SpawnMaggots;
    public unsafe virtual void SpawnMaggots()
    {
        if (__fn_SpawnMaggots?.IsValid != true) __fn_SpawnMaggots = this.FindFunction("SpawnMaggots", true);
        var funcManaged = __fn_SpawnMaggots;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetMaggotDamage;
    public unsafe virtual float GetMaggotDamage()
    {
        if (__fn_GetMaggotDamage?.IsValid != true) __fn_GetMaggotDamage = this.FindFunction("GetMaggotDamage", true);
        var funcManaged = __fn_GetMaggotDamage;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetMaggotSpawnSocket;
    public unsafe virtual BmSDK.FName GetMaggotSpawnSocket()
    {
        if (__fn_GetMaggotSpawnSocket?.IsValid != true) __fn_GetMaggotSpawnSocket = this.FindFunction("GetMaggotSpawnSocket", true);
        var funcManaged = __fn_GetMaggotSpawnSocket;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_KeepInView;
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
    public unsafe virtual void UpdateKeepInViewTarget()
    {
        if (__fn_UpdateKeepInViewTarget?.IsValid != true) __fn_UpdateKeepInViewTarget = this.FindFunction("UpdateKeepInViewTarget", true);
        var funcManaged = __fn_UpdateKeepInViewTarget;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateVFXPositions;
    public unsafe virtual void UpdateVFXPositions()
    {
        if (__fn_UpdateVFXPositions?.IsValid != true) __fn_UpdateVFXPositions = this.FindFunction("UpdateVFXPositions", true);
        var funcManaged = __fn_UpdateVFXPositions;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamagedBy;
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
    public unsafe virtual void DisallowBeating()
    {
        if (__fn_DisallowBeating?.IsValid != true) __fn_DisallowBeating = this.FindFunction("DisallowBeating", true);
        var funcManaged = __fn_DisallowBeating;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AllowBeating;
    public unsafe virtual void AllowBeating()
    {
        if (__fn_AllowBeating?.IsValid != true) __fn_AllowBeating = this.FindFunction("AllowBeating", true);
        var funcManaged = __fn_AllowBeating;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BossCanTakeGooHit;
    public unsafe override bool BossCanTakeGooHit()
    {
        if (__name_BossCanTakeGooHit.Index == 0) __name_BossCanTakeGooHit = new("BossCanTakeGooHit");
        var funcManaged = this.FindFunction(__name_BossCanTakeGooHit, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanBeGlideKicked;
    public unsafe override bool CanBeGlideKicked()
    {
        if (__name_CanBeGlideKicked.Index == 0) __name_CanBeGlideKicked = new("CanBeGlideKicked");
        var funcManaged = this.FindFunction(__name_CanBeGlideKicked, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsBoss;
    public unsafe override bool IsBoss()
    {
        if (__name_IsBoss.Index == 0) __name_IsBoss = new("IsBoss");
        var funcManaged = this.FindFunction(__name_IsBoss, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DouseFlames;
    public unsafe virtual void DouseFlames()
    {
        if (__fn_DouseFlames?.IsValid != true) __fn_DouseFlames = this.FindFunction("DouseFlames", true);
        var funcManaged = __fn_DouseFlames;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRibsDamageState;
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
    public unsafe virtual void SetDepthBiasOnEmissive()
    {
        if (__fn_SetDepthBiasOnEmissive?.IsValid != true) __fn_SetDepthBiasOnEmissive = this.FindFunction("SetDepthBiasOnEmissive", true);
        var funcManaged = __fn_SetDepthBiasOnEmissive;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwapToBurntMats;
    public unsafe virtual void SwapToBurntMats()
    {
        if (__fn_SwapToBurntMats?.IsValid != true) __fn_SwapToBurntMats = this.FindFunction("SwapToBurntMats", true);
        var funcManaged = __fn_SwapToBurntMats;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchToUnBurnt;
    public unsafe virtual void SwitchToUnBurnt()
    {
        if (__fn_SwitchToUnBurnt?.IsValid != true) __fn_SwitchToUnBurnt = this.FindFunction("SwitchToUnBurnt", true);
        var funcManaged = __fn_SwitchToUnBurnt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchToBurnt;
    public unsafe virtual void SwitchToBurnt()
    {
        if (__fn_SwitchToBurnt?.IsValid != true) __fn_SwitchToBurnt = this.FindFunction("SwitchToBurnt", true);
        var funcManaged = __fn_SwitchToBurnt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Ignite2;
    public unsafe virtual void Ignite2()
    {
        if (__fn_Ignite2?.IsValid != true) __fn_Ignite2 = this.FindFunction("Ignite2", true);
        var funcManaged = __fn_Ignite2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Ignite;
    public unsafe override void Ignite()
    {
        if (__name_Ignite.Index == 0) __name_Ignite = new("Ignite");
        var funcManaged = this.FindFunction(__name_Ignite, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InputRightStick;
    public unsafe virtual System.Numerics.Vector3 InputRightStick()
    {
        if (__fn_InputRightStick?.IsValid != true) __fn_InputRightStick = this.FindFunction("InputRightStick", true);
        var funcManaged = __fn_InputRightStick;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SpawnSpecialAttack;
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
    public unsafe override bool CanRedirect()
    {
        if (__name_CanRedirect.Index == 0) __name_CanRedirect = new("CanRedirect");
        var funcManaged = this.FindFunction(__name_CanRedirect, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_EnableKeepInView;
    public unsafe virtual void EnableKeepInView()
    {
        if (__fn_EnableKeepInView?.IsValid != true) __fn_EnableKeepInView = this.FindFunction("EnableKeepInView", true);
        var funcManaged = __fn_EnableKeepInView;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MudSplatter;
    public unsafe virtual void MudSplatter()
    {
        if (__fn_MudSplatter?.IsValid != true) __fn_MudSplatter = this.FindFunction("MudSplatter", true);
        var funcManaged = __fn_MudSplatter;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveCounterIcon;
    public unsafe override void RemoveCounterIcon()
    {
        if (__name_RemoveCounterIcon.Index == 0) __name_RemoveCounterIcon = new("RemoveCounterIcon");
        var funcManaged = this.FindFunction(__name_RemoveCounterIcon, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StopAttackingFX;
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
    public unsafe virtual void BlendFromCinematicToGrundyCam()
    {
        if (__fn_BlendFromCinematicToGrundyCam?.IsValid != true) __fn_BlendFromCinematicToGrundyCam = this.FindFunction("BlendFromCinematicToGrundyCam", true);
        var funcManaged = __fn_BlendFromCinematicToGrundyCam;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayCinematicCameraAnim;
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
    public unsafe override void StopMeleeCamera()
    {
        if (__name_StopMeleeCamera.Index == 0) __name_StopMeleeCamera = new("StopMeleeCamera");
        var funcManaged = this.FindFunction(__name_StopMeleeCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillAllMaggots;
    public unsafe virtual void KillAllMaggots()
    {
        if (__fn_KillAllMaggots?.IsValid != true) __fn_KillAllMaggots = this.FindFunction("KillAllMaggots", true);
        var funcManaged = __fn_KillAllMaggots;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnSingleMaggot;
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
    public unsafe virtual void CheckMaggots()
    {
        if (__fn_CheckMaggots?.IsValid != true) __fn_CheckMaggots = this.FindFunction("CheckMaggots", true);
        var funcManaged = __fn_CheckMaggots;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsVulnerableToTakedown;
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
    public unsafe virtual void HeartGone()
    {
        if (__name_HeartGone.Index == 0) __name_HeartGone = new("HeartGone");
        var funcManaged = this.FindFunction(__name_HeartGone, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeartRemoved;
    public unsafe virtual void HeartRemoved()
    {
        if (__fn_HeartRemoved?.IsValid != true) __fn_HeartRemoved = this.FindFunction("HeartRemoved", true);
        var funcManaged = __fn_HeartRemoved;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeartPunch;
    public unsafe virtual void HeartPunch()
    {
        if (__fn_HeartPunch?.IsValid != true) __fn_HeartPunch = this.FindFunction("HeartPunch", true);
        var funcManaged = __fn_HeartPunch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillAllGroundRings;
    public unsafe virtual void KillAllGroundRings()
    {
        if (__fn_KillAllGroundRings?.IsValid != true) __fn_KillAllGroundRings = this.FindFunction("KillAllGroundRings", true);
        var funcManaged = __fn_KillAllGroundRings;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateFloorRings;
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
    public unsafe virtual void KillAllFloorSparks()
    {
        if (__fn_KillAllFloorSparks?.IsValid != true) __fn_KillAllFloorSparks = this.FindFunction("KillAllFloorSparks", true);
        var funcManaged = __fn_KillAllFloorSparks;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateFloorSparks;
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
    public unsafe virtual void SpawnFloorRing()
    {
        if (__fn_SpawnFloorRing?.IsValid != true) __fn_SpawnFloorRing = this.FindFunction("SpawnFloorRing", true);
        var funcManaged = __fn_SpawnFloorRing;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnFloorRings;
    public unsafe virtual void SpawnFloorRings()
    {
        if (__fn_SpawnFloorRings?.IsValid != true) __fn_SpawnFloorRings = this.FindFunction("SpawnFloorRings", true);
        var funcManaged = __fn_SpawnFloorRings;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartFloorSparks;
    public unsafe virtual void StartFloorSparks()
    {
        if (__fn_StartFloorSparks?.IsValid != true) __fn_StartFloorSparks = this.FindFunction("StartFloorSparks", true);
        var funcManaged = __fn_StartFloorSparks;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnElectricAttackExtras;
    public unsafe virtual void SpawnElectricAttackExtras()
    {
        if (__fn_SpawnElectricAttackExtras?.IsValid != true) __fn_SpawnElectricAttackExtras = this.FindFunction("SpawnElectricAttackExtras", true);
        var funcManaged = __fn_SpawnElectricAttackExtras;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReadSmashNotifies;
    public unsafe virtual void ReadSmashNotifies()
    {
        if (__fn_ReadSmashNotifies?.IsValid != true) __fn_ReadSmashNotifies = this.FindFunction("ReadSmashNotifies", true);
        var funcManaged = __fn_ReadSmashNotifies;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateFirePatchs;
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
    public unsafe virtual void FinishBMCombatMoveNotify()
    {
        if (__fn_FinishBMCombatMoveNotify?.IsValid != true) __fn_FinishBMCombatMoveNotify = this.FindFunction("FinishBMCombatMoveNotify", true);
        var funcManaged = __fn_FinishBMCombatMoveNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishBMCombatMove;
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
    public unsafe virtual void StartBMCombatMove()
    {
        if (__fn_StartBMCombatMove?.IsValid != true) __fn_StartBMCombatMove = this.FindFunction("StartBMCombatMove", true);
        var funcManaged = __fn_StartBMCombatMove;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwapChainEnds;
    public unsafe virtual void SwapChainEnds()
    {
        if (__fn_SwapChainEnds?.IsValid != true) __fn_SwapChainEnds = this.FindFunction("SwapChainEnds", true);
        var funcManaged = __fn_SwapChainEnds;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReleaseChains;
    public unsafe virtual void ReleaseChains()
    {
        if (__fn_ReleaseChains?.IsValid != true) __fn_ReleaseChains = this.FindFunction("ReleaseChains", true);
        var funcManaged = __fn_ReleaseChains;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HoldChains;
    public unsafe virtual void HoldChains()
    {
        if (__fn_HoldChains?.IsValid != true) __fn_HoldChains = this.FindFunction("HoldChains", true);
        var funcManaged = __fn_HoldChains;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBMCrushMove;
    public unsafe virtual void StartBMCrushMove()
    {
        if (__fn_StartBMCrushMove?.IsValid != true) __fn_StartBMCrushMove = this.FindFunction("StartBMCrushMove", true);
        var funcManaged = __fn_StartBMCrushMove;
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangeMeshMatsForXray;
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
    public unsafe virtual void DeactivateAllElectricityPillars()
    {
        if (__fn_DeactivateAllElectricityPillars?.IsValid != true) __fn_DeactivateAllElectricityPillars = this.FindFunction("DeactivateAllElectricityPillars", true);
        var funcManaged = __fn_DeactivateAllElectricityPillars;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateAllElectricityPillars;
    public unsafe virtual void ActivateAllElectricityPillars()
    {
        if (__fn_ActivateAllElectricityPillars?.IsValid != true) __fn_ActivateAllElectricityPillars = this.FindFunction("ActivateAllElectricityPillars", true);
        var funcManaged = __fn_ActivateAllElectricityPillars;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForPillarsHittingMaggots;
    public unsafe virtual void CheckForPillarsHittingMaggots()
    {
        if (__fn_CheckForPillarsHittingMaggots?.IsValid != true) __fn_CheckForPillarsHittingMaggots = this.FindFunction("CheckForPillarsHittingMaggots", true);
        var funcManaged = __fn_CheckForPillarsHittingMaggots;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateElectricityPillars;
    public unsafe virtual void UpdateElectricityPillars()
    {
        if (__fn_UpdateElectricityPillars?.IsValid != true) __fn_UpdateElectricityPillars = this.FindFunction("UpdateElectricityPillars", true);
        var funcManaged = __fn_UpdateElectricityPillars;
        byte* paramsPtr = stackalloc byte[120];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitElectricityPillars;
    public unsafe virtual void InitElectricityPillars()
    {
        if (__fn_InitElectricityPillars?.IsValid != true) __fn_InitElectricityPillars = this.FindFunction("InitElectricityPillars", true);
        var funcManaged = __fn_InitElectricityPillars;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UndoPillarDisabling;
    public unsafe virtual void UndoPillarDisabling()
    {
        if (__fn_UndoPillarDisabling?.IsValid != true) __fn_UndoPillarDisabling = this.FindFunction("UndoPillarDisabling", true);
        var funcManaged = __fn_UndoPillarDisabling;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DisablePillar;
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
    public unsafe virtual void PauseCape()
    {
        if (__fn_PauseCape?.IsValid != true) __fn_PauseCape = this.FindFunction("PauseCape", true);
        var funcManaged = __fn_PauseCape;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSinglePadState;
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
    public unsafe virtual void CrushKickNotify()
    {
        if (__fn_CrushKickNotify?.IsValid != true) __fn_CrushKickNotify = this.FindFunction("CrushKickNotify", true);
        var funcManaged = __fn_CrushKickNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SurpriseNotify;
    public unsafe virtual void SurpriseNotify()
    {
        if (__fn_SurpriseNotify?.IsValid != true) __fn_SurpriseNotify = this.FindFunction("SurpriseNotify", true);
        var funcManaged = __fn_SurpriseNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableRoomCogs;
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
    public unsafe virtual bool GetClosestActivePadLocation(System.Numerics.Vector3 TestLoc, out System.Numerics.Vector3 ResultLoc, bool bIgnoreIdlePads = default)
    {
        if (__fn_GetClosestActivePadLocation?.IsValid != true) __fn_GetClosestActivePadLocation = this.FindFunction("GetClosestActivePadLocation", true);
        var funcManaged = __fn_GetClosestActivePadLocation;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestLoc, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ResultLoc);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ResultLoc, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIgnoreIdlePads, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ResultLoc = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_GetSafeDirectionForKnockBack;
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
    public unsafe virtual bool AreMaggotsActive()
    {
        if (__fn_AreMaggotsActive?.IsValid != true) __fn_AreMaggotsActive = this.FindFunction("AreMaggotsActive", true);
        var funcManaged = __fn_AreMaggotsActive;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DoOverchargeExplosion;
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
    public unsafe virtual void OverchargeExplosion10()
    {
        if (__fn_OverchargeExplosion10?.IsValid != true) __fn_OverchargeExplosion10 = this.FindFunction("OverchargeExplosion10", true);
        var funcManaged = __fn_OverchargeExplosion10;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion9;
    public unsafe virtual void OverchargeExplosion9()
    {
        if (__fn_OverchargeExplosion9?.IsValid != true) __fn_OverchargeExplosion9 = this.FindFunction("OverchargeExplosion9", true);
        var funcManaged = __fn_OverchargeExplosion9;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion8;
    public unsafe virtual void OverchargeExplosion8()
    {
        if (__fn_OverchargeExplosion8?.IsValid != true) __fn_OverchargeExplosion8 = this.FindFunction("OverchargeExplosion8", true);
        var funcManaged = __fn_OverchargeExplosion8;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion7;
    public unsafe virtual void OverchargeExplosion7()
    {
        if (__fn_OverchargeExplosion7?.IsValid != true) __fn_OverchargeExplosion7 = this.FindFunction("OverchargeExplosion7", true);
        var funcManaged = __fn_OverchargeExplosion7;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion6;
    public unsafe virtual void OverchargeExplosion6()
    {
        if (__fn_OverchargeExplosion6?.IsValid != true) __fn_OverchargeExplosion6 = this.FindFunction("OverchargeExplosion6", true);
        var funcManaged = __fn_OverchargeExplosion6;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion5;
    public unsafe virtual void OverchargeExplosion5()
    {
        if (__fn_OverchargeExplosion5?.IsValid != true) __fn_OverchargeExplosion5 = this.FindFunction("OverchargeExplosion5", true);
        var funcManaged = __fn_OverchargeExplosion5;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion4;
    public unsafe virtual void OverchargeExplosion4()
    {
        if (__fn_OverchargeExplosion4?.IsValid != true) __fn_OverchargeExplosion4 = this.FindFunction("OverchargeExplosion4", true);
        var funcManaged = __fn_OverchargeExplosion4;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion3;
    public unsafe virtual void OverchargeExplosion3()
    {
        if (__fn_OverchargeExplosion3?.IsValid != true) __fn_OverchargeExplosion3 = this.FindFunction("OverchargeExplosion3", true);
        var funcManaged = __fn_OverchargeExplosion3;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion2;
    public unsafe virtual void OverchargeExplosion2()
    {
        if (__fn_OverchargeExplosion2?.IsValid != true) __fn_OverchargeExplosion2 = this.FindFunction("OverchargeExplosion2", true);
        var funcManaged = __fn_OverchargeExplosion2;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverchargeExplosion1;
    public unsafe virtual void OverchargeExplosion1()
    {
        if (__fn_OverchargeExplosion1?.IsValid != true) __fn_OverchargeExplosion1 = this.FindFunction("OverchargeExplosion1", true);
        var funcManaged = __fn_OverchargeExplosion1;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KickOffRibs;
    public unsafe virtual void KickOffRibs()
    {
        if (__fn_KickOffRibs?.IsValid != true) __fn_KickOffRibs = this.FindFunction("KickOffRibs", true);
        var funcManaged = __fn_KickOffRibs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopBeamAudioLoop;
    public unsafe virtual void StopBeamAudioLoop()
    {
        if (__fn_StopBeamAudioLoop?.IsValid != true) __fn_StopBeamAudioLoop = this.FindFunction("StopBeamAudioLoop", true);
        var funcManaged = __fn_StopBeamAudioLoop;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBeamAudioLoop;
    public unsafe virtual void StartBeamAudioLoop()
    {
        if (__fn_StartBeamAudioLoop?.IsValid != true) __fn_StartBeamAudioLoop = this.FindFunction("StartBeamAudioLoop", true);
        var funcManaged = __fn_StartBeamAudioLoop;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StoppedRecharging;
    public unsafe virtual void StoppedRecharging()
    {
        if (__fn_StoppedRecharging?.IsValid != true) __fn_StoppedRecharging = this.FindFunction("StoppedRecharging", true);
        var funcManaged = __fn_StoppedRecharging;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartedRecharging;
    public unsafe virtual void StartedRecharging()
    {
        if (__fn_StartedRecharging?.IsValid != true) __fn_StartedRecharging = this.FindFunction("StartedRecharging", true);
        var funcManaged = __fn_StartedRecharging;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IntroCinematicFinished;
    public unsafe override void IntroCinematicFinished()
    {
        if (__name_IntroCinematicFinished.Index == 0) __name_IntroCinematicFinished = new("IntroCinematicFinished");
        var funcManaged = this.FindFunction(__name_IntroCinematicFinished, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OverloadBallCogs;
    public unsafe virtual void OverloadBallCogs()
    {
        if (__fn_OverloadBallCogs?.IsValid != true) __fn_OverloadBallCogs = this.FindFunction("OverloadBallCogs", true);
        var funcManaged = __fn_OverloadBallCogs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateBallCogs;
    public unsafe virtual void UpdateBallCogs()
    {
        if (__fn_UpdateBallCogs?.IsValid != true) __fn_UpdateBallCogs = this.FindFunction("UpdateBallCogs", true);
        var funcManaged = __fn_UpdateBallCogs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayCapeAnim;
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
    public unsafe override BmSDK.Engine.AnimSet GetUppercutAnimSet()
    {
        if (__name_GetUppercutAnimSet.Index == 0) __name_GetUppercutAnimSet = new("GetUppercutAnimSet");
        var funcManaged = this.FindFunction(__name_GetUppercutAnimSet, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetUppercutAnimName;
    public unsafe override BmSDK.FName GetUppercutAnimName()
    {
        if (__name_GetUppercutAnimName.Index == 0) __name_GetUppercutAnimName = new("GetUppercutAnimName");
        var funcManaged = this.FindFunction(__name_GetUppercutAnimName, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SmashHitNotify;
    public unsafe virtual void SmashHitNotify()
    {
        if (__fn_SmashHitNotify?.IsValid != true) __fn_SmashHitNotify = this.FindFunction("SmashHitNotify", true);
        var funcManaged = __fn_SmashHitNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetOnKnees;
    public unsafe virtual void SetOnKnees()
    {
        if (__fn_SetOnKnees?.IsValid != true) __fn_SetOnKnees = this.FindFunction("SetOnKnees", true);
        var funcManaged = __fn_SetOnKnees;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableVeins;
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
    public unsafe virtual void UpdateBeamSoundPositions()
    {
        if (__fn_UpdateBeamSoundPositions?.IsValid != true) __fn_UpdateBeamSoundPositions = this.FindFunction("UpdateBeamSoundPositions", true);
        var funcManaged = __fn_UpdateBeamSoundPositions;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartGrowingBlockingCylinder;
    public unsafe virtual void StartGrowingBlockingCylinder()
    {
        if (__name_StartGrowingBlockingCylinder.Index == 0) __name_StartGrowingBlockingCylinder = new("StartGrowingBlockingCylinder");
        var funcManaged = this.FindFunction(__name_StartGrowingBlockingCylinder, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoBiggestRumble;
    public unsafe virtual void DoBiggestRumble()
    {
        if (__fn_DoBiggestRumble?.IsValid != true) __fn_DoBiggestRumble = this.FindFunction("DoBiggestRumble", true);
        var funcManaged = __fn_DoBiggestRumble;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Tick;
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
    public unsafe override void SetHealth()
    {
        if (__name_SetHealth.Index == 0) __name_SetHealth = new("SetHealth");
        var funcManaged = this.FindFunction(__name_SetHealth, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    public enum eSwingRumbleState : byte
    {
        ESRR_OutOfRange = 0,
        ESRR_Weak = 1,
        ESRR_Strong = 2,
        ESRR_MAX = 3,
    }

    public enum eGrundyVeinColourScheme : byte
    {
        eGVCS_0 = 0,
        eGVCS_1 = 1,
        eGVCS_Health = 2,
        eGVCS_Charging = 3,
        eGVCS_MAX = 4,
    }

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

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FmeshSavedXrayMats
    {
        public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInterface> SavedMats
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInterface>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.Engine.Scene.ESceneDepthPriorityGroup dpg
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Scene.ESceneDepthPriorityGroup>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FmeshSavedXrayMats other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public enum eGrundyBeatMatch : byte
    {
        eGBM_BEFORE = 0,
        eGBM_AFTER = 1,
        eGBM_AFTER_PRECLOSEANIM = 2,
        eGBM_EITHER = 3,
        eGBM_MAX = 4,
    }

    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public partial record struct FRotatingConductor
    {
        public unsafe BmSDK.TArray<BmSDK.Engine.InterpActor> conductorPieces
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.InterpActor>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public readonly bool Equals(FRotatingConductor other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FElectricPillarPFX
    {
        public unsafe System.Numerics.Vector3 baseLoc
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe bool bOn
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 12); }; }
        }

        public unsafe bool bForceOff
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 12); }; }
        }

        public unsafe float unForceOffTime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        public unsafe BmSDK.Engine.ParticleSystemComponent VerticalPillar
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public unsafe BmSDK.Engine.ParticleSystemComponent VerticalPillarExtra
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public unsafe BmSDK.Engine.ParticleSystemComponent UpsideDownPillar
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        public unsafe BmSDK.Engine.ParticleSystemComponent CeilingToGrundy
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 32); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 32); }; }
        }

        public unsafe BmSDK.Engine.ParticleSystemComponent CeilingToGrundyExtra
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 36); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 36); }; }
        }

        public unsafe BmSDK.Engine.ParticleSystemComponent KickStart
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }

        public unsafe BmSDK.Engine.ParticleSystemComponent Warmup
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 44); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }; }
        }

        public unsafe BmSDK.Engine.ParticleSystemComponent BeamEnd
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 48); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }; }
        }

        public readonly bool Equals(FElectricPillarPFX other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 28)]
    public partial record struct FFloorRing
    {
        public unsafe System.Numerics.Vector3 centre
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe float Radius
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe float Thickness
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        public unsafe float Speed
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        public unsafe int PFXIndex
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public readonly bool Equals(FFloorRing other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FElectrifiedAttackData
    {
        public unsafe bool bSpawnSparks
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        public unsafe bool bSpawnRings
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        public readonly bool Equals(FElectrifiedAttackData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public enum E_SwingChainState : byte
    {
        E_SwingChainState_Anim = 0,
        E_SwingChainState_ToBM = 1,
        E_SwingChainState_ToAnim = 2,
        E_SwingChainState_MAX = 3,
    }

    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> GrundyMesh => new(2, Ptr + 7124, 4, this);

    public unsafe BmSDK.Engine.SkeletalMeshComponent GrundyMesh_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7124); }
    }
    public unsafe BmSDK.Engine.SkeletalMeshComponent GrundyMesh_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7128); }
    }

    public unsafe BmSDK.Engine.SkeletalMeshComponent LeftArmChainMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7132); }
    }

    public unsafe BmSDK.Engine.SkeletalMeshComponent RightArmChainMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7136); }
    }

    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> ChestMesh => new(2, Ptr + 7140, 4, this);

    public unsafe BmSDK.Engine.SkeletalMeshComponent ChestMesh_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7140); }
    }
    public unsafe BmSDK.Engine.SkeletalMeshComponent ChestMesh_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7144); }
    }

    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> HeartMesh => new(2, Ptr + 7148, 4, this);

    public unsafe BmSDK.Engine.SkeletalMeshComponent HeartMesh_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7148); }
    }
    public unsafe BmSDK.Engine.SkeletalMeshComponent HeartMesh_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7152); }
    }

    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> HeartDettachedMesh => new(2, Ptr + 7156, 4, this);

    public unsafe BmSDK.Engine.SkeletalMeshComponent HeartDettachedMesh_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7156); }
    }
    public unsafe BmSDK.Engine.SkeletalMeshComponent HeartDettachedMesh_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7160); }
    }

    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> RibsMeshes => new(4, Ptr + 7164, 4, this);

    public unsafe BmSDK.Engine.SkeletalMeshComponent RibsMeshes_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7164); }
    }
    public unsafe BmSDK.Engine.SkeletalMeshComponent RibsMeshes_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7168); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7168); }
    }
    public unsafe BmSDK.Engine.SkeletalMeshComponent RibsMeshes_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7172); }
    }
    public unsafe BmSDK.Engine.SkeletalMeshComponent RibsMeshes_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7176); }
    }

    public unsafe BmSDK.Engine.SkeletalMeshComponent CoatMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7180); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7180); }
    }

    public unsafe BmSDK.Engine.SkeletalMeshComponent BeltMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 7184); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7184); }
    }

    public unsafe BmSDK.BmGame.RGrundyRopeComponent RightRope
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGrundyRopeComponent>(Ptr + 7188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7188); }
    }

    public unsafe BmSDK.BmGame.RGrundyRopeComponent LeftRope
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGrundyRopeComponent>(Ptr + 7192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7192); }
    }

    public unsafe float grundyAttackStartTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7196); }
    }

    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId currentTransitionID
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 7200);

    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId BMTransitionID
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 7204);

    public unsafe ref System.Numerics.Vector3 leapStartPos_BM
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 7208);

    public unsafe ref BmSDK.Rotator leapStartDir_BMToGrundy
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 7220);

    public unsafe BmSDK.BmScript.RPawnBossGrundy.E_SwingChainState swingChainState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.E_SwingChainState>(Ptr + 7232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7232); }
    }

    public unsafe BmSDK.BmGame.RPawnBossGrundyBase.EGrundyAttacks nextChosenAttack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossGrundyBase.EGrundyAttacks>(Ptr + 7233); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7233); }
    }

    public unsafe BmSDK.BmScript.RPawnBossGrundy.eGrundyHelpTextState currHelpTextState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.eGrundyHelpTextState>(Ptr + 7234); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7234); }
    }

    public unsafe BmSDK.BmScript.RPawnBossGrundy.eGrundyHelpTextState prevHelpTextState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.eGrundyHelpTextState>(Ptr + 7235); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7235); }
    }

    public unsafe BmSDK.BmScript.RPawnBossGrundy.eGrundyVeinColourScheme veinColourScheme
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.eGrundyVeinColourScheme>(Ptr + 7236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7236); }
    }

    public unsafe BmSDK.BmScript.RPawnBossGrundy.eSwingRumbleState swingRumbleState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy.eSwingRumbleState>(Ptr + 7237); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7237); }
    }

    public InlineArray<float> chainExtraLength => new(2, Ptr + 7240, 4, this);

    public unsafe float chainExtraLength_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7240); }
    }
    public unsafe float chainExtraLength_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7244); }
    }

    public unsafe BmSDK.BmScript.RCombatMove_BatmanGrabbedByGrundy bmCombatMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RCombatMove_BatmanGrabbedByGrundy>(Ptr + 7248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7248); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RDummyTarget> ThrowTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RDummyTarget>>(Ptr + 7252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7252); }
    }

    public unsafe int chosenThrowTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7264); }
    }

    public unsafe bool bFinishedLeapPt1
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bAdjustingTransitionTarget
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bInControllableCinematicCam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bPlayingCinematicCamAnim
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool heartRemovalTriggered
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bCrushFinished
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bPlayingCrushIdle
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bHelpTextSupressed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bPadHasEverBeenBlownUp
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bCanHeadtrackBM
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bInLateCounterWindow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bSuccessfulCounter_Early
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool playingMeleeCam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bDeferredDaze
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bFinishedTransIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bElectricsStarted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool nextAttackShouldBeMaggots
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bDrawPadDebug
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bRecharging
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bRechargeFinished
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bNeedToRestartCape
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bNeedDeferredPauseCape
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bStartedCrushMove
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bDoneFirstPillarDisable
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bHadRECRecharge
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bRoomCogsOn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bHeartBeatAnimEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bDonePhysInit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bPluggedIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bFailBeams
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bExtraBeams
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bHasSetRoomDamageState
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7268); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7268); }
    }

    public unsafe bool bSkippedToFirePostSequence
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bSkippedToElectroPostSequence
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bFinishedIgniteCloseup
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bDoneWindowLengthLog
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bInIgniteCameraCut
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bSmashHasHit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bSwingGotWithinRange
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bAddedExtraHighSwing
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool switchToAnim
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool switchToPhys
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool dbgPadDetonated
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bWaitingForQueuedIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool beamLoopPlaying
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bFakeDeathVolumesEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bBorrowedBMHealth
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bHeartRemoved
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bDoneFirstRecharge
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bNoIgniteRumble
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe bool bGrowingBlockingCylinder
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7272); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 7272); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant> grundyMaterialConstants
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant>>(Ptr + 7276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7276); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant> grundyHeartMICs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant>>(Ptr + 7288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7288); }
    }

    public InlineArray<BmSDK.Engine.Actor> TetherPoints => new(2, Ptr + 7300, 4, this);

    public unsafe BmSDK.Engine.Actor TetherPoints_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7300); }
    }
    public unsafe BmSDK.Engine.Actor TetherPoints_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7304); }
    }

    public unsafe BmSDK.Engine.Actor OverloadBMTeleport
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7308); }
    }

    public unsafe BmSDK.Engine.Actor IgniteBMTeleport1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7312); }
    }

    public unsafe BmSDK.Engine.Actor IgniteBMTeleport2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7316); }
    }

    public unsafe BmSDK.Engine.Actor IgnitePengLoc
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7320); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmScript.RGrundyDrumPad> DrumPads
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RGrundyDrumPad>>(Ptr + 7324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7324); }
    }

    public unsafe BmSDK.Engine.SkeletalMeshActor ballCogs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshActor>(Ptr + 7336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7336); }
    }

    public unsafe BmSDK.Engine.AnimNodeSequence ballCogsAnimNode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimNodeSequence>(Ptr + 7340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7340); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent BodyIgnitePFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7344); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent ChestIgnitePFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7348); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent BallSkimPFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7352); }
    }

    public InlineArray<BmSDK.Engine.ParticleSystemComponent> FireOnBallsPFX => new(2, Ptr + 7356, 4, this);

    public unsafe BmSDK.Engine.ParticleSystemComponent FireOnBallsPFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7356); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7356); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent FireOnBallsPFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7360); }
    }

    public InlineArray<BmSDK.Engine.ParticleSystemComponent> ElectricityOnBallsPFX => new(2, Ptr + 7364, 4, this);

    public unsafe BmSDK.Engine.ParticleSystemComponent ElectricityOnBallsPFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7364); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7364); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent ElectricityOnBallsPFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7368); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7368); }
    }

    public unsafe ref BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct ImpactScreenShake
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct>(Ptr + 7372);

    public unsafe ref BmSDK.Rotator lookRot
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 7516);

    public unsafe float timeSinceLook
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7528); }
    }

    public InlineArray<BmSDK.FName> ChainWrapBoneNames => new(2, Ptr + 7532, 8, this);

    public unsafe BmSDK.FName ChainWrapBoneNames_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 7532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7532); }
    }
    public unsafe BmSDK.FName ChainWrapBoneNames_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 7540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7540); }
    }

    public unsafe int numPadsDetonatedThisStage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7548); }
    }

    public InlineArray<BmSDK.FName> GeneratorHitReacts => new(2, Ptr + 7552, 8, this);

    public unsafe BmSDK.FName GeneratorHitReacts_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 7552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7552); }
    }
    public unsafe BmSDK.FName GeneratorHitReacts_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 7560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7560); }
    }

    public unsafe BmSDK.Engine.Actor twoArmTetheredPos
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 7568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7568); }
    }

    public unsafe int numMaggotsToSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7572); }
    }

    public unsafe int heartBoneIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7576); }
    }

    public unsafe ref BmSDK.BmScript.RPawnBossGrundy.FElectrifiedAttackData nextElectrifiedAttackData
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RPawnBossGrundy.FElectrifiedAttackData>(Ptr + 7580);

    public unsafe float minElectricSmashDeviance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7584); }
    }

    public unsafe float maxElectricSmashDeviance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7588); }
    }

    public InlineArray<float> floorRingSpeed => new(3, Ptr + 7592, 4, this);

    public unsafe float floorRingSpeed_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7592); }
    }
    public unsafe float floorRingSpeed_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7596); }
    }
    public unsafe float floorRingSpeed_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7600); }
    }

    public unsafe float floorRingMaxRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7604); }
    }

    public unsafe float floorRingThickness
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7608); }
    }

    public unsafe int minFloorRingsToSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7612); }
    }

    public unsafe int maxFloorRingsToSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7616); }
    }

    public unsafe float gapBetweenFloorRings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7620); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7620); }
    }

    public unsafe float ringFXBaseSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7624); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7624); }
    }

    public unsafe float crushShakeAmpX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7628); }
    }

    public unsafe float crushShakeAmpY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7632); }
    }

    public unsafe float crushShakeAmpZ
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7636); }
    }

    public unsafe float crushShakeLocFreq
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7640); }
    }

    public unsafe float crushShakeRotAmpX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7644); }
    }

    public unsafe float crushShakeRotAmpY
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7648); }
    }

    public unsafe float crushShakeRotAmpZ
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7652); }
    }

    public unsafe float crushShakeRotFreq
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7656); }
    }

    public unsafe float crushFreqDropPower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7660); }
    }

    public unsafe float crushFreqDropFactor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7664); }
    }

    public unsafe float crushShakeDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7668); }
    }

    public unsafe float nextCrushShakeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7672); }
    }

    public InlineArray<BmSDK.Engine.ParticleSystemComponent> FloorRingPFX => new(8, Ptr + 7676, 4, this);

    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7676); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7676); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7680); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7680); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7684); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7688); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7692); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7696); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7700); }
    }
    public unsafe BmSDK.Engine.ParticleSystemComponent FloorRingPFX_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 7704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7704); }
    }

    public unsafe int nextFloorRing
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7708); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7708); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FFloorRing> floorRings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FFloorRing>>(Ptr + 7712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7712); }
    }

    public unsafe int numFloorRingsToSpawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7724); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7724); }
    }

    public unsafe float nextFloorRingSpawnTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7728); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7728); }
    }

    public unsafe float floorRingSpawnInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7732); }
    }

    public unsafe ref System.Numerics.Vector3 SavedFloorRingSpawnPoint
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 7736);

    public unsafe int numConsecutiveElectricSmashes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7748); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7748); }
    }

    public unsafe int numConsecutiveElectricMaggots
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7752); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7752); }
    }

    public unsafe int numConsecutiveElectricStomps
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7756); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7756); }
    }

    public InlineArray<float> crushDPS => new(3, Ptr + 7760, 4, this);

    public unsafe float crushDPS_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7760); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7760); }
    }
    public unsafe float crushDPS_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7764); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7764); }
    }
    public unsafe float crushDPS_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7768); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7768); }
    }

    public unsafe BmSDK.BmScript.RSpecialMoveInstance_OpenGrundysHand openGrundysHandMoveInstance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RSpecialMoveInstance_OpenGrundysHand>(Ptr + 7772); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7772); }
    }

    public unsafe float crushScoreSpamInterval
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7776); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7776); }
    }

    public unsafe float lastCrushScoreSpamTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7780); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7780); }
    }

    public unsafe float nextCrushOverlayTriggerTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7784); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7784); }
    }

    public unsafe float accumulatedCrushDamage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7788); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7788); }
    }

    public unsafe float StruggleSpeedDecay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7792); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7792); }
    }

    public unsafe float MinStruggleSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7796); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7796); }
    }

    public unsafe float MaxStruggleSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7800); }
    }

    public unsafe float StruggleButtonBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7804); }
    }

    public unsafe float StruggleScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7808); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7808); }
    }

    public unsafe float StruggleSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7812); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7812); }
    }

    public unsafe float electricSmashMaxDevAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7816); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7816); }
    }

    public unsafe float quickGelHelpTextDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7820); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7820); }
    }

    public unsafe float detectiveHelpTextDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7824); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7824); }
    }

    public unsafe float spellItOutHelpTextDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7828); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7828); }
    }

    public unsafe float timeTillGelHelpText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7832); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7832); }
    }

    public unsafe float timeTillDetectiveModeHelpText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7836); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7836); }
    }

    public unsafe float timeTillSpellItOutHelpText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7840); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7840); }
    }

    public unsafe float heartFXScaleModifier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7844); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7844); }
    }

    public unsafe int smashAngleMax_AcrossBody
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7848); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7848); }
    }

    public unsafe int smashAngleMax_OutFromBody
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7852); }
    }

    public unsafe ref System.Numerics.Vector3 smashWeightReturnOffset
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 7856);

    public unsafe int smashStartYaw
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 7868); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7868); }
    }

    public unsafe float smashAnimStartTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7872); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7872); }
    }

    public unsafe float smashBeginExtendTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7876); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7876); }
    }

    public unsafe float smashEndExtendTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7880); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7880); }
    }

    public unsafe float smashExtendDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7884); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7884); }
    }

    public unsafe float smashBeginRetractTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7888); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7888); }
    }

    public unsafe float smashEndRetractTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7892); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7892); }
    }

    public unsafe float smashRetractDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7896); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7896); }
    }

    public unsafe BmSDK.BmGame.RDynamicBlockingVolume BlockingVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDynamicBlockingVolume>(Ptr + 7900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7900); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RDynamicBlockingVolume> fakeDeathBlockingVolumes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RDynamicBlockingVolume>>(Ptr + 7904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7904); }
    }

    public unsafe float lastMusicMarkerTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7916); }
    }

    public unsafe float fCheckCameraCollisionFromProportion
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7920); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7920); }
    }

    public unsafe float fCheckCameraCollisionToProportion
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7924); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7924); }
    }

    public unsafe float swingAnimOriginalDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7928); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7928); }
    }

    public unsafe float swingDistSpeedModifier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7932); }
    }

    public InlineArray<float> swingSpeedPadModifier => new(3, Ptr + 7936, 4, this);

    public unsafe float swingSpeedPadModifier_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7936); }
    }
    public unsafe float swingSpeedPadModifier_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7940); }
    }
    public unsafe float swingSpeedPadModifier_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7944); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7944); }
    }

    public unsafe float swingSpeedModifierMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7948); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7948); }
    }

    public unsafe float swingSpeedMaxDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7952); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7952); }
    }

    public unsafe float swingSpeedMinDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7956); }
    }

    public unsafe float healthDegenRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7960); }
    }

    public unsafe float healthDegenRateNoPads
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7964); }
    }

    public unsafe float healthRechargeRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7968); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7968); }
    }

    public unsafe float rechargeThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 7972); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 7972); }
    }

    public InlineArray<BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX> electricPillars => new(3, Ptr + 7976, 52, this);

    public unsafe ref BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX electricPillars_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX>(Ptr + 7976);
    public unsafe ref BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX electricPillars_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX>(Ptr + 8028);
    public unsafe ref BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX electricPillars_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RPawnBossGrundy.FElectricPillarPFX>(Ptr + 8080);

    public unsafe float electricPillarHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8132); }
    }

    public unsafe float verticalPillarFXBaseSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8136); }
    }

    public unsafe float horizontalPillarFXBaseSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8140); }
    }

    public unsafe float beamEndFXScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8144); }
    }

    public unsafe float beamEndFXOffsetToCam
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8148); }
    }

    public unsafe float highSwingStandardHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8152); }
    }

    public unsafe float highSwingExtraHeight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8156); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent StunnedFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8160); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent HitFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8164); }
    }

    public unsafe float minDistForMelee
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8168); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8168); }
    }

    public unsafe int currentRibsDamageState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8172); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FRotatingConductor> RotatingConductors
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FRotatingConductor>>(Ptr + 8176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8176); }
    }

    public unsafe float conductorMaxRotationRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8188); }
    }

    public unsafe float conductorTimeToReachMaxRotationRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8192); }
    }

    public InlineArray<float> conductorCurrentRotationRate => new(3, Ptr + 8196, 4, this);

    public unsafe float conductorCurrentRotationRate_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8196); }
    }
    public unsafe float conductorCurrentRotationRate_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8200); }
    }
    public unsafe float conductorCurrentRotationRate_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8204); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8204); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent brokenRibDustPFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8208); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8208); }
    }

    public unsafe float fireMaggotLifeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8212); }
    }

    public unsafe float fireMaggotMaxSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8216); }
    }

    public unsafe float electricMaggotLifeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8220); }
    }

    public unsafe float electricMaggotMaxSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8224); }
    }

    public unsafe float veinGlowMultiplier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8228); }
    }

    public unsafe float stage3PillarOnTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8232); }
    }

    public InlineArray<float> stage3PillarOffTime => new(3, Ptr + 8236, 4, this);

    public unsafe float stage3PillarOffTime_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8236); }
    }
    public unsafe float stage3PillarOffTime_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8240); }
    }
    public unsafe float stage3PillarOffTime_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8244); }
    }

    public unsafe float timeTillBeamDisable
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8248); }
    }

    public unsafe BmSDK.BmGame.RBlockingVolume levelBlockingVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBlockingVolume>(Ptr + 8252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8252); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FmeshSavedXrayMats> extraMeshesSavedXrayMats
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RPawnBossGrundy.FmeshSavedXrayMats>>(Ptr + 8256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8256); }
    }

    public unsafe float BeforeBeatErrorMargin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8268); }
    }

    public unsafe float AfterBeatErrorMargin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8272); }
    }

    public unsafe int timesRecharged
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8276); }
    }

    public InlineArray<int> bPadCogsOn => new(3, Ptr + 8280, 4, this);

    public unsafe int bPadCogsOn_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8280); }
    }
    public unsafe int bPadCogsOn_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8284); }
    }
    public unsafe int bPadCogsOn_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8288); }
    }

    public unsafe float cogAcceleration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8292); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8292); }
    }

    public unsafe BmSDK.Engine.MaterialInstanceConstant chainXrayMIC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 8296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8296); }
    }

    public unsafe BmSDK.Engine.Actor RocketRevealRefPoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 8300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8300); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent BallDragFX_Elec
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8304); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8304); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent DamagedGeneratorPFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8308); }
    }

    public unsafe float veinColourTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8312); }
    }

    public unsafe float veinColourCurrentVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8316); }
    }

    public unsafe float veinColourTransitionPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8320); }
    }

    public unsafe float veinSecondaryPulseTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8324); }
    }

    public unsafe float veinSecondaryPulseCurrentVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8328); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8328); }
    }

    public unsafe float veinSecondaryPulsePeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8332); }
    }

    public unsafe float veinSecondaryPulseMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8336); }
    }

    public InlineArray<BmSDK.Engine.Emitter> OverloadExplodeFX => new(3, Ptr + 8340, 4, this);

    public unsafe BmSDK.Engine.Emitter OverloadExplodeFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Emitter>(Ptr + 8340); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8340); }
    }
    public unsafe BmSDK.Engine.Emitter OverloadExplodeFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Emitter>(Ptr + 8344); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8344); }
    }
    public unsafe BmSDK.Engine.Emitter OverloadExplodeFX_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Emitter>(Ptr + 8348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8348); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.Emitter> GeneratorSmokeEmitters
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Emitter>>(Ptr + 8352); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8352); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.Emitter> GeneratorKickStartEmitters
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Emitter>>(Ptr + 8364); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8364); }
    }

    public unsafe float roomShutdownDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8376); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8376); }
    }

    public unsafe float roomHitReactDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8380); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8380); }
    }

    public unsafe float roomHitReactFlashPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8384); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8384); }
    }

    public unsafe float beamHitReactEndTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8388); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8388); }
    }

    public unsafe BmSDK.BmGame.RPersistentData PData
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPersistentData>(Ptr + 8392); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8392); }
    }

    public unsafe float colourThreshLower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8396); }
    }

    public unsafe float colourThreshUpper
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8400); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8400); }
    }

    public unsafe float colourValAtLowerThresh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8404); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8404); }
    }

    public unsafe float colourValAtUpperThresh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8408); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8408); }
    }

    public unsafe float grundyComboDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8412); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8412); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent HeartTrailPFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8416); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8416); }
    }

    public unsafe float CrucifiedHeartGlowVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8420); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8420); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.Emitter> OverchargeExplosions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Emitter>>(Ptr + 8424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8424); }
    }

    public unsafe float smashHitZOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8436); }
    }

    public unsafe float pillarDamageRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8440); }
    }

    public unsafe float grundySwingSlideRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8444); }
    }

    public unsafe int dbgNumSwing
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8448); }
    }

    public unsafe int dbgNumSmash
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8452); }
    }

    public unsafe int dbgnumMelee
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8456); }
    }

    public unsafe int dbgnumPickNextAttack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8460); }
    }

    public unsafe int dbgNumTooCloseForMelee
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 8464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8464); }
    }

    public unsafe BmSDK.BmGame.RCombatMove bmPrevCombatMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCombatMove>(Ptr + 8468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8468); }
    }

    public unsafe BmSDK.Engine.AkComponent floorRingAkComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkComponent>(Ptr + 8472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8472); }
    }

    public unsafe BmSDK.Engine.AkComponent beamAkComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkComponent>(Ptr + 8476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8476); }
    }

    public unsafe BmSDK.Engine.AkComponent ballsAkComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkComponent>(Ptr + 8480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8480); }
    }

    public unsafe BmSDK.Engine.AkEvent beamChargeSound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 8484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8484); }
    }

    public unsafe BmSDK.Engine.AkEvent beamFiringSound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 8488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8488); }
    }

    public unsafe float crushRumbleIntervalMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8492); }
    }

    public unsafe float crushRumbleIntervalMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8496); }
    }

    public unsafe float nextCrushRumbleTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8500); }
    }

    public unsafe BmSDK.BmGame.RHudExtensionBossHud boss_hud
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionBossHud>(Ptr + 8504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8504); }
    }

    public unsafe float grundySafeDistFromPad
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8508); }
    }

    public InlineArray<System.Numerics.Vector3> deathVolOffsets => new(4, Ptr + 8512, 12, this);

    public unsafe ref System.Numerics.Vector3 deathVolOffsets_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8512);
    public unsafe ref System.Numerics.Vector3 deathVolOffsets_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8524);
    public unsafe ref System.Numerics.Vector3 deathVolOffsets_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8536);
    public unsafe ref System.Numerics.Vector3 deathVolOffsets_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8548);

    public InlineArray<BmSDK.Rotator> deathVolOffsetRots => new(4, Ptr + 8560, 12, this);

    public unsafe ref BmSDK.Rotator deathVolOffsetRots_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 8560);
    public unsafe ref BmSDK.Rotator deathVolOffsetRots_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 8572);
    public unsafe ref BmSDK.Rotator deathVolOffsetRots_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 8584);
    public unsafe ref BmSDK.Rotator deathVolOffsetRots_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Rotator>(Ptr + 8596);

    public unsafe float PadScaleAmount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8608); }
    }

    public unsafe float BMKnockBackDist
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8612); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent LeftArmFirePFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8616); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent RightArmFirePFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 8620); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8620); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform ExtraBeamsRumble
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8624); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8624); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform MachineDisableRumble
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8628); }
    }

    public unsafe float swingWeakRumbleRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8632); }
    }

    public unsafe float swingStrongRumbleRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8636); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform GrundySwingRumbleWeak
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8640); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform GrundySwingRumbleStrong
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8644); }
    }

    public unsafe BmSDK.Engine.ForceFeedbackWaveform GrundySwingRumbleEnd
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ForceFeedbackWaveform>(Ptr + 8648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8648); }
    }

    public unsafe BmSDK.Engine.SkeletalMesh riblessSkel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMesh>(Ptr + 8652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8652); }
    }

    public unsafe BmSDK.Engine.SkeletalMesh withRibsSkel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMesh>(Ptr + 8656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8656); }
    }

    public unsafe BmSDK.Engine.AkEvent GrundyOnFireSound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 8660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8660); }
    }

    public unsafe ref BmSDK.Engine.AkWwise.FAkSoundHandle GrundyOnFireSoundHandle
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.AkWwise.FAkSoundHandle>(Ptr + 8664);

    public unsafe ref System.Numerics.Vector3 swingDirFlat
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8676);

    public unsafe float swingImpactRagdollImpulse
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8688); }
    }

    public unsafe float ChainGrowRateModifier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8692); }
    }

    public unsafe float midDistMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8696); }
    }

    public unsafe float midDistMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8700); }
    }

    public unsafe float fakeDeathBlockingCylinderGrowRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8704); }
    }

    public InlineArray<System.Numerics.Vector3> hardCodedSmashReturnOffsets => new(2, Ptr + 8708, 12, this);

    public unsafe ref System.Numerics.Vector3 hardCodedSmashReturnOffsets_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8708);
    public unsafe ref System.Numerics.Vector3 hardCodedSmashReturnOffsets_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 8720);

    public unsafe float firePatchBaseLength
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8732); }
    }

    public enum eGrundyMeshGlowiness : byte
    {
        eGMG_Opaque = 0,
        eGMG_EmissiveOnly = 1,
        eGMG_MAX = 2,
    }
}
