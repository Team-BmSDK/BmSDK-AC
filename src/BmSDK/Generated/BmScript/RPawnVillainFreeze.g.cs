#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RPawnVillainFreeze<br/>
/// (size = 4188)
/// (flags = 10485814)
/// </summary>
public partial class RPawnVillainFreeze : BmSDK.BmGame.RPawnVillainFreezeBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnVillainFreeze", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnVillainFreeze.
    /// </summary>
    public static RPawnVillainFreeze DefaultObject => (RPawnVillainFreeze)StaticClass().DefaultObject;

    internal RPawnVillainFreeze() { }

    /// <summary>
    /// Constructs a new RPawnVillainFreeze
    /// </summary>
    public RPawnVillainFreeze(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnVillainFreeze(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreeze>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreeze>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreeze>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreeze>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreeze>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreeze>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreeze>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreeze>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_FireRailsTargetSequenceEvent;
    /// <summary>
    /// Function: FireRailsTargetSequenceEvent
    /// </summary>
    public unsafe virtual bool FireRailsTargetSequenceEvent(BmSDK.BmScript.RFreezeEnvironmentTarget RailsTarget)
    {
        if (__fn_FireRailsTargetSequenceEvent?.IsValid != true) __fn_FireRailsTargetSequenceEvent = this.FindFunction("FireRailsTargetSequenceEvent", true);
        var funcManaged = __fn_FireRailsTargetSequenceEvent;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RailsTarget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_FireIceMeshSequenceEvent;
    /// <summary>
    /// Function: FireIceMeshSequenceEvent
    /// </summary>
    public unsafe virtual bool FireIceMeshSequenceEvent(BmSDK.BmScript.RFreezeDynamicSMIceFormation IceMesh)
    {
        if (__fn_FireIceMeshSequenceEvent?.IsValid != true) __fn_FireIceMeshSequenceEvent = this.FindFunction("FireIceMeshSequenceEvent", true);
        var funcManaged = __fn_FireIceMeshSequenceEvent;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IceMesh, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_FireSequenceEvent;
    /// <summary>
    /// Function: FireSequenceEvent
    /// </summary>
    public unsafe virtual void FireSequenceEvent(BmSDK.Class InEventClass)
    {
        if (__fn_FireSequenceEvent?.IsValid != true) __fn_FireSequenceEvent = this.FindFunction("FireSequenceEvent", true);
        var funcManaged = __fn_FireSequenceEvent;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InEventClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishFinalBeatdownSequence;
    /// <summary>
    /// Function: FinishFinalBeatdownSequence
    /// </summary>
    public unsafe virtual void FinishFinalBeatdownSequence()
    {
        if (__fn_FinishFinalBeatdownSequence?.IsValid != true) __fn_FinishFinalBeatdownSequence = this.FindFunction("FinishFinalBeatdownSequence", true);
        var funcManaged = __fn_FinishFinalBeatdownSequence;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetParameterInterference;
    /// <summary>
    /// Function: GetParameterInterference
    /// </summary>
    public unsafe override BmSDK.Engine.AkParameterName GetParameterInterference()
    {
        if (__name_GetParameterInterference.Index == 0) __name_GetParameterInterference = new("GetParameterInterference");
        var funcManaged = this.FindFunction(__name_GetParameterInterference, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkParameterName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetParameterAngle;
    /// <summary>
    /// Function: GetParameterAngle
    /// </summary>
    public unsafe override BmSDK.Engine.AkParameterName GetParameterAngle()
    {
        if (__name_GetParameterAngle.Index == 0) __name_GetParameterAngle = new("GetParameterAngle");
        var funcManaged = this.FindFunction(__name_GetParameterAngle, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkParameterName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ShouldAutoClimbAfterGrapple;
    /// <summary>
    /// Function: ShouldAutoClimbAfterGrapple
    /// </summary>
    public unsafe override bool ShouldAutoClimbAfterGrapple(System.Numerics.Vector3 ClimbLocation)
    {
        if (__name_ShouldAutoClimbAfterGrapple.Index == 0) __name_ShouldAutoClimbAfterGrapple = new("ShouldAutoClimbAfterGrapple");
        var funcManaged = this.FindFunction(__name_ShouldAutoClimbAfterGrapple, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClimbLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_FinishBackscreenDownloadTimer;
    /// <summary>
    /// Function: FinishBackscreenDownloadTimer
    /// </summary>
    public unsafe virtual void FinishBackscreenDownloadTimer()
    {
        if (__fn_FinishBackscreenDownloadTimer?.IsValid != true) __fn_FinishBackscreenDownloadTimer = this.FindFunction("FinishBackscreenDownloadTimer", true);
        var funcManaged = __fn_FinishBackscreenDownloadTimer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBackscreenDownloadTimer;
    /// <summary>
    /// Function: StartBackscreenDownloadTimer
    /// </summary>
    public unsafe virtual void StartBackscreenDownloadTimer(float TimerDuration)
    {
        if (__fn_StartBackscreenDownloadTimer?.IsValid != true) __fn_StartBackscreenDownloadTimer = this.FindFunction("StartBackscreenDownloadTimer", true);
        var funcManaged = __fn_StartBackscreenDownloadTimer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TimerDuration, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanOpenBackScreen;
    /// <summary>
    /// Function: CanOpenBackScreen
    /// </summary>
    public unsafe override bool CanOpenBackScreen()
    {
        if (__name_CanOpenBackScreen.Index == 0) __name_CanOpenBackScreen = new("CanOpenBackScreen");
        var funcManaged = this.FindFunction(__name_CanOpenBackScreen, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ReachedRageBeatdownPosition;
    /// <summary>
    /// Function: ReachedRageBeatdownPosition
    /// </summary>
    public unsafe virtual void ReachedRageBeatdownPosition()
    {
        if (__fn_ReachedRageBeatdownPosition?.IsValid != true) __fn_ReachedRageBeatdownPosition = this.FindFunction("ReachedRageBeatdownPosition", true);
        var funcManaged = __fn_ReachedRageBeatdownPosition;
        byte* paramsPtr = stackalloc byte[112];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinalStrikeLoseHealth;
    /// <summary>
    /// Function: FinalStrikeLoseHealth
    /// </summary>
    public unsafe virtual void FinalStrikeLoseHealth()
    {
        if (__fn_FinalStrikeLoseHealth?.IsValid != true) __fn_FinalStrikeLoseHealth = this.FindFunction("FinalStrikeLoseHealth", true);
        var funcManaged = __fn_FinalStrikeLoseHealth;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinalStrikeShake;
    /// <summary>
    /// Function: FinalStrikeShake
    /// </summary>
    public unsafe virtual void FinalStrikeShake()
    {
        if (__fn_FinalStrikeShake?.IsValid != true) __fn_FinalStrikeShake = this.FindFunction("FinalStrikeShake", true);
        var funcManaged = __fn_FinalStrikeShake;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GeneralStrikeShake;
    /// <summary>
    /// Function: GeneralStrikeShake
    /// </summary>
    public unsafe virtual void GeneralStrikeShake()
    {
        if (__fn_GeneralStrikeShake?.IsValid != true) __fn_GeneralStrikeShake = this.FindFunction("GeneralStrikeShake", true);
        var funcManaged = __fn_GeneralStrikeShake;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BareFaceStrike;
    /// <summary>
    /// Function: BareFaceStrike
    /// </summary>
    public unsafe virtual void BareFaceStrike()
    {
        if (__fn_BareFaceStrike?.IsValid != true) __fn_BareFaceStrike = this.FindFunction("BareFaceStrike", true);
        var funcManaged = __fn_BareFaceStrike;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactBatmanBone;
    /// <summary>
    /// Function: ImpactBatmanBone
    /// </summary>
    public unsafe virtual void ImpactBatmanBone(BmSDK.FName BatmanBone)
    {
        if (__fn_ImpactBatmanBone?.IsValid != true) __fn_ImpactBatmanBone = this.FindFunction("ImpactBatmanBone", true);
        var funcManaged = __fn_ImpactBatmanBone;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BatmanBone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactKneeRight;
    /// <summary>
    /// Function: ImpactKneeRight
    /// </summary>
    public unsafe virtual void ImpactKneeRight()
    {
        if (__fn_ImpactKneeRight?.IsValid != true) __fn_ImpactKneeRight = this.FindFunction("ImpactKneeRight", true);
        var funcManaged = __fn_ImpactKneeRight;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactKneeLeft;
    /// <summary>
    /// Function: ImpactKneeLeft
    /// </summary>
    public unsafe virtual void ImpactKneeLeft()
    {
        if (__fn_ImpactKneeLeft?.IsValid != true) __fn_ImpactKneeLeft = this.FindFunction("ImpactKneeLeft", true);
        var funcManaged = __fn_ImpactKneeLeft;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactElbowRight;
    /// <summary>
    /// Function: ImpactElbowRight
    /// </summary>
    public unsafe virtual void ImpactElbowRight()
    {
        if (__fn_ImpactElbowRight?.IsValid != true) __fn_ImpactElbowRight = this.FindFunction("ImpactElbowRight", true);
        var funcManaged = __fn_ImpactElbowRight;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactElbowLeft;
    /// <summary>
    /// Function: ImpactElbowLeft
    /// </summary>
    public unsafe virtual void ImpactElbowLeft()
    {
        if (__fn_ImpactElbowLeft?.IsValid != true) __fn_ImpactElbowLeft = this.FindFunction("ImpactElbowLeft", true);
        var funcManaged = __fn_ImpactElbowLeft;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactFootRight;
    /// <summary>
    /// Function: ImpactFootRight
    /// </summary>
    public unsafe virtual void ImpactFootRight()
    {
        if (__fn_ImpactFootRight?.IsValid != true) __fn_ImpactFootRight = this.FindFunction("ImpactFootRight", true);
        var funcManaged = __fn_ImpactFootRight;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactFootLeft;
    /// <summary>
    /// Function: ImpactFootLeft
    /// </summary>
    public unsafe virtual void ImpactFootLeft()
    {
        if (__fn_ImpactFootLeft?.IsValid != true) __fn_ImpactFootLeft = this.FindFunction("ImpactFootLeft", true);
        var funcManaged = __fn_ImpactFootLeft;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactFistRight;
    /// <summary>
    /// Function: ImpactFistRight
    /// </summary>
    public unsafe virtual void ImpactFistRight()
    {
        if (__fn_ImpactFistRight?.IsValid != true) __fn_ImpactFistRight = this.FindFunction("ImpactFistRight", true);
        var funcManaged = __fn_ImpactFistRight;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactFistLeft;
    /// <summary>
    /// Function: ImpactFistLeft
    /// </summary>
    public unsafe virtual void ImpactFistLeft()
    {
        if (__fn_ImpactFistLeft?.IsValid != true) __fn_ImpactFistLeft = this.FindFunction("ImpactFistLeft", true);
        var funcManaged = __fn_ImpactFistLeft;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactFace;
    /// <summary>
    /// Function: ImpactFace
    /// </summary>
    public unsafe virtual void ImpactFace()
    {
        if (__fn_ImpactFace?.IsValid != true) __fn_ImpactFace = this.FindFunction("ImpactFace", true);
        var funcManaged = __fn_ImpactFace;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactFaceInternal;
    /// <summary>
    /// Function: ImpactFaceInternal
    /// </summary>
    public unsafe virtual void ImpactFaceInternal(bool IsFinisher)
    {
        if (__fn_ImpactFaceInternal?.IsValid != true) __fn_ImpactFaceInternal = this.FindFunction("ImpactFaceInternal", true);
        var funcManaged = __fn_ImpactFaceInternal;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IsFinisher, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShakeHealthBar;
    /// <summary>
    /// Function: ShakeHealthBar
    /// </summary>
    public unsafe virtual void ShakeHealthBar()
    {
        if (__fn_ShakeHealthBar?.IsValid != true) __fn_ShakeHealthBar = this.FindFunction("ShakeHealthBar", true);
        var funcManaged = __fn_ShakeHealthBar;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SmashVisor;
    /// <summary>
    /// Function: SmashVisor
    /// </summary>
    public unsafe virtual void SmashVisor()
    {
        if (__fn_SmashVisor?.IsValid != true) __fn_SmashVisor = this.FindFunction("SmashVisor", true);
        var funcManaged = __fn_SmashVisor;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetFootSparksActive;
    /// <summary>
    /// Function: SetFootSparksActive
    /// </summary>
    public unsafe virtual void SetFootSparksActive(bool make_active)
    {
        if (__fn_SetFootSparksActive?.IsValid != true) __fn_SetFootSparksActive = this.FindFunction("SetFootSparksActive", true);
        var funcManaged = __fn_SetFootSparksActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(make_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetIceCrystalsActive;
    /// <summary>
    /// Function: SetIceCrystalsActive
    /// </summary>
    public unsafe virtual void SetIceCrystalsActive(bool make_active)
    {
        if (__fn_SetIceCrystalsActive?.IsValid != true) __fn_SetIceCrystalsActive = this.FindFunction("SetIceCrystalsActive", true);
        var funcManaged = __fn_SetIceCrystalsActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(make_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInvulnerableShieldActive;
    /// <summary>
    /// Function: SetInvulnerableShieldActive
    /// </summary>
    public unsafe virtual void SetInvulnerableShieldActive(bool is_active)
    {
        if (__fn_SetInvulnerableShieldActive?.IsValid != true) __fn_SetInvulnerableShieldActive = this.FindFunction("SetInvulnerableShieldActive", true);
        var funcManaged = __fn_SetInvulnerableShieldActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetBossTakedown;
    /// <summary>
    /// Function: GetBossTakedown
    /// </summary>
    public unsafe override BmSDK.Class GetBossTakedown(BmSDK.BmGame.RPawnPlayer.EStealthTakeDownStages takedown_stage)
    {
        if (__name_GetBossTakedown.Index == 0) __name_GetBossTakedown = new("GetBossTakedown");
        var funcManaged = this.FindFunction(__name_GetBossTakedown, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(takedown_stage, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_DrawDebugGraphics;
    /// <summary>
    /// Function: DrawDebugGraphics
    /// </summary>
    public unsafe override void DrawDebugGraphics()
    {
        if (__name_DrawDebugGraphics.Index == 0) __name_DrawDebugGraphics = new("DrawDebugGraphics");
        var funcManaged = this.FindFunction(__name_DrawDebugGraphics, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateBatmansFreezeSpecificWeaponConfig;
    /// <summary>
    /// Function: CreateBatmansFreezeSpecificWeaponConfig
    /// </summary>
    public unsafe virtual void CreateBatmansFreezeSpecificWeaponConfig(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn)
    {
        if (__fn_CreateBatmansFreezeSpecificWeaponConfig?.IsValid != true) __fn_CreateBatmansFreezeSpecificWeaponConfig = this.FindFunction("CreateBatmansFreezeSpecificWeaponConfig", true);
        var funcManaged = __fn_CreateBatmansFreezeSpecificWeaponConfig;
        byte* paramsPtr = stackalloc byte[284];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateCombatWeaponConfigFreeze;
    /// <summary>
    /// Function: CreateCombatWeaponConfigFreeze
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RWeaponConfig CreateCombatWeaponConfigFreeze(BmSDK.GameObject NewOwner, BmSDK.Engine.AnimSet Anims1, BmSDK.Engine.AnimSet Anims2, BmSDK.Engine.AnimSet Anims3, BmSDK.Engine.AnimSet Anims4, BmSDK.Engine.AnimSet Anims5)
    {
        if (__fn_CreateCombatWeaponConfigFreeze?.IsValid != true) __fn_CreateCombatWeaponConfigFreeze = this.FindFunction("CreateCombatWeaponConfigFreeze", true);
        var funcManaged = __fn_CreateCombatWeaponConfigFreeze;
        byte* paramsPtr = stackalloc byte[5752];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewOwner, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Anims1, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Anims2, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Anims3, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Anims4, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Anims5, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RWeaponConfig>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_SetLegYawOnPose;
    /// <summary>
    /// Function: SetLegYawOnPose
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RPoseConfig.FPose SetLegYawOnPose(BmSDK.BmGame.RPoseConfig.FPose InPose)
    {
        if (__fn_SetLegYawOnPose?.IsValid != true) __fn_SetLegYawOnPose = this.FindFunction("SetLegYawOnPose", true);
        var funcManaged = __fn_SetLegYawOnPose;
        byte* paramsPtr = stackalloc byte[680];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InPose, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPoseConfig.FPose>(paramsPtr + 340);
    }

    private static BmSDK.Function __fn_ShouldFreezeBlastDoDamage;
    /// <summary>
    /// Function: ShouldFreezeBlastDoDamage
    /// </summary>
    public unsafe virtual bool ShouldFreezeBlastDoDamage()
    {
        if (__fn_ShouldFreezeBlastDoDamage?.IsValid != true) __fn_ShouldFreezeBlastDoDamage = this.FindFunction("ShouldFreezeBlastDoDamage", true);
        var funcManaged = __fn_ShouldFreezeBlastDoDamage;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_NotifyNoraStatueDestroyed;
    /// <summary>
    /// Function: NotifyNoraStatueDestroyed
    /// </summary>
    public unsafe virtual void NotifyNoraStatueDestroyed(bool bDestroyedByFreeze, System.Numerics.Vector3 StatueLocation)
    {
        if (__fn_NotifyNoraStatueDestroyed?.IsValid != true) __fn_NotifyNoraStatueDestroyed = this.FindFunction("NotifyNoraStatueDestroyed", true);
        var funcManaged = __fn_NotifyNoraStatueDestroyed;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDestroyedByFreeze, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StatueLocation, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DroneKeepAliveCountdown;
    /// <summary>
    /// Function: DroneKeepAliveCountdown
    /// </summary>
    public unsafe virtual void DroneKeepAliveCountdown()
    {
        if (__fn_DroneKeepAliveCountdown?.IsValid != true) __fn_DroneKeepAliveCountdown = this.FindFunction("DroneKeepAliveCountdown", true);
        var funcManaged = __fn_DroneKeepAliveCountdown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DroneKeepAliveTick;
    /// <summary>
    /// Function: DroneKeepAliveTick
    /// </summary>
    public unsafe virtual void DroneKeepAliveTick()
    {
        if (__fn_DroneKeepAliveTick?.IsValid != true) __fn_DroneKeepAliveTick = this.FindFunction("DroneKeepAliveTick", true);
        var funcManaged = __fn_DroneKeepAliveTick;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyDroneFoundBatman;
    /// <summary>
    /// Function: NotifyDroneFoundBatman
    /// </summary>
    public unsafe virtual void NotifyDroneFoundBatman(bool bWasDestroyed)
    {
        if (__fn_NotifyDroneFoundBatman?.IsValid != true) __fn_NotifyDroneFoundBatman = this.FindFunction("NotifyDroneFoundBatman", true);
        var funcManaged = __fn_NotifyDroneFoundBatman;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasDestroyed, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyBatmanEntersOrLeavesHighBoxVolume;
    /// <summary>
    /// Function: NotifyBatmanEntersOrLeavesHighBoxVolume
    /// </summary>
    public unsafe virtual void NotifyBatmanEntersOrLeavesHighBoxVolume(bool is_entering)
    {
        if (__fn_NotifyBatmanEntersOrLeavesHighBoxVolume?.IsValid != true) __fn_NotifyBatmanEntersOrLeavesHighBoxVolume = this.FindFunction("NotifyBatmanEntersOrLeavesHighBoxVolume", true);
        var funcManaged = __fn_NotifyBatmanEntersOrLeavesHighBoxVolume;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_entering, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FreezeNoticesTakedown;
    /// <summary>
    /// Function: FreezeNoticesTakedown
    /// </summary>
    public unsafe virtual void FreezeNoticesTakedown()
    {
        if (__fn_FreezeNoticesTakedown?.IsValid != true) __fn_FreezeNoticesTakedown = this.FindFunction("FreezeNoticesTakedown", true);
        var funcManaged = __fn_FreezeNoticesTakedown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BatmanBumped;
    /// <summary>
    /// Function: BatmanBumped
    /// </summary>
    public unsafe virtual void BatmanBumped()
    {
        if (__fn_BatmanBumped?.IsValid != true) __fn_BatmanBumped = this.FindFunction("BatmanBumped", true);
        var funcManaged = __fn_BatmanBumped;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CollisionWith;
    /// <summary>
    /// Function: CollisionWith
    /// </summary>
    public unsafe override void CollisionWith(BmSDK.BmGame.RPawnCombat OtherPawn)
    {
        if (__name_CollisionWith.Index == 0) __name_CollisionWith = new("CollisionWith");
        var funcManaged = this.FindFunction(__name_CollisionWith, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OtherPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Bump;
    /// <summary>
    /// Function: Bump
    /// </summary>
    public unsafe override void Bump(BmSDK.Engine.Actor Other, BmSDK.Engine.PrimitiveComponent OtherComp, System.Numerics.Vector3 HitNormal)
    {
        if (__name_Bump.Index == 0) __name_Bump = new("Bump");
        var funcManaged = this.FindFunction(__name_Bump, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OtherComp, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CreateWeaponConfigUnarmed;
    /// <summary>
    /// Function: CreateWeaponConfigUnarmed
    /// </summary>
    public unsafe override BmSDK.BmGame.RWeaponConfig CreateWeaponConfigUnarmed(BmSDK.GameObject NewOwner)
    {
        if (__name_CreateWeaponConfigUnarmed.Index == 0) __name_CreateWeaponConfigUnarmed = new("CreateWeaponConfigUnarmed");
        var funcManaged = this.FindFunction(__name_CreateWeaponConfigUnarmed, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewOwner, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RWeaponConfig>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsValidForStrike;
    /// <summary>
    /// Function: IsValidForStrike
    /// </summary>
    public unsafe virtual bool IsValidForStrike(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn, BmSDK.BmGame.RPawnCombat TestPawn, BmSDK.Class DamageType)
    {
        if (__fn_IsValidForStrike?.IsValid != true) __fn_IsValidForStrike = this.FindFunction("IsValidForStrike", true);
        var funcManaged = __fn_IsValidForStrike;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_SetFogProportion;
    /// <summary>
    /// Function: SetFogProportion
    /// </summary>
    public unsafe virtual void SetFogProportion(float proportion_to_set)
    {
        if (__fn_SetFogProportion?.IsValid != true) __fn_SetFogProportion = this.FindFunction("SetFogProportion", true);
        var funcManaged = __fn_SetFogProportion;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(proportion_to_set, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickFog;
    /// <summary>
    /// Function: TickFog
    /// </summary>
    public unsafe virtual void TickFog(float DeltaTime)
    {
        if (__fn_TickFog?.IsValid != true) __fn_TickFog = this.FindFunction("TickFog", true);
        var funcManaged = __fn_TickFog;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RollInFog;
    /// <summary>
    /// Function: RollInFog
    /// </summary>
    public unsafe virtual void RollInFog(float TargetLevel, float FogChangeDuration = default)
    {
        if (__fn_RollInFog?.IsValid != true) __fn_RollInFog = this.FindFunction("RollInFog", true);
        var funcManaged = __fn_RollInFog;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetLevel, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FogChangeDuration, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickRepelAttack;
    /// <summary>
    /// Function: TickRepelAttack
    /// </summary>
    public unsafe virtual void TickRepelAttack(float DeltaTime)
    {
        if (__fn_TickRepelAttack?.IsValid != true) __fn_TickRepelAttack = this.FindFunction("TickRepelAttack", true);
        var funcManaged = __fn_TickRepelAttack;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RepelBatman;
    /// <summary>
    /// Function: RepelBatman
    /// </summary>
    public unsafe virtual void RepelBatman(System.Numerics.Vector3 RepelOrigin)
    {
        if (__fn_RepelBatman?.IsValid != true) __fn_RepelBatman = this.FindFunction("RepelBatman", true);
        var funcManaged = __fn_RepelBatman;
        byte* paramsPtr = stackalloc byte[144];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RepelOrigin, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HasRepelLineOfSight;
    /// <summary>
    /// Function: HasRepelLineOfSight
    /// </summary>
    public unsafe virtual bool HasRepelLineOfSight()
    {
        if (__fn_HasRepelLineOfSight?.IsValid != true) __fn_HasRepelLineOfSight = this.FindFunction("HasRepelLineOfSight", true);
        var funcManaged = __fn_HasRepelLineOfSight;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SpawnEmpEffectAtLocation;
    /// <summary>
    /// Function: SpawnEmpEffectAtLocation
    /// </summary>
    public unsafe virtual void SpawnEmpEffectAtLocation(System.Numerics.Vector3 EffectLocation)
    {
        if (__fn_SpawnEmpEffectAtLocation?.IsValid != true) __fn_SpawnEmpEffectAtLocation = this.FindFunction("SpawnEmpEffectAtLocation", true);
        var funcManaged = __fn_SpawnEmpEffectAtLocation;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EffectLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldSpawnEffect;
    /// <summary>
    /// Function: ShouldSpawnEffect
    /// </summary>
    public unsafe virtual bool ShouldSpawnEffect(float previous_radius, float actor_distance)
    {
        if (__fn_ShouldSpawnEffect?.IsValid != true) __fn_ShouldSpawnEffect = this.FindFunction("ShouldSpawnEffect", true);
        var funcManaged = __fn_ShouldSpawnEffect;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(previous_radius, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(actor_distance, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_TickEmpEffect;
    /// <summary>
    /// Function: TickEmpEffect
    /// </summary>
    public unsafe virtual void TickEmpEffect(float DeltaTime)
    {
        if (__fn_TickEmpEffect?.IsValid != true) __fn_TickEmpEffect = this.FindFunction("TickEmpEffect", true);
        var funcManaged = __fn_TickEmpEffect;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SortElecticalActors;
    /// <summary>
    /// Function: SortElecticalActors
    /// </summary>
    public unsafe virtual void SortElecticalActors()
    {
        if (__fn_SortElecticalActors?.IsValid != true) __fn_SortElecticalActors = this.FindFunction("SortElecticalActors", true);
        var funcManaged = __fn_SortElecticalActors;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitialiseEmpEffect;
    /// <summary>
    /// Function: InitialiseEmpEffect
    /// </summary>
    public unsafe virtual void InitialiseEmpEffect()
    {
        if (__fn_InitialiseEmpEffect?.IsValid != true) __fn_InitialiseEmpEffect = this.FindFunction("InitialiseEmpEffect", true);
        var funcManaged = __fn_InitialiseEmpEffect;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitialiseRearFacingRepel;
    /// <summary>
    /// Function: InitialiseRearFacingRepel
    /// </summary>
    public unsafe virtual void InitialiseRearFacingRepel()
    {
        if (__fn_InitialiseRearFacingRepel?.IsValid != true) __fn_InitialiseRearFacingRepel = this.FindFunction("InitialiseRearFacingRepel", true);
        var funcManaged = __fn_InitialiseRearFacingRepel;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitialiseRepelAttack;
    /// <summary>
    /// Function: InitialiseRepelAttack
    /// </summary>
    public unsafe virtual void InitialiseRepelAttack(bool large_scale)
    {
        if (__fn_InitialiseRepelAttack?.IsValid != true) __fn_InitialiseRepelAttack = this.FindFunction("InitialiseRepelAttack", true);
        var funcManaged = __fn_InitialiseRepelAttack;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(large_scale, paramsPtr + 0);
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

    private static BmSDK.FName __name_IsVulnerableToPawn;
    /// <summary>
    /// Function: IsVulnerableToPawn
    /// </summary>
    public unsafe override bool IsVulnerableToPawn(BmSDK.BmGame.RPawnCombat Attacker)
    {
        if (__name_IsVulnerableToPawn.Index == 0) __name_IsVulnerableToPawn = new("IsVulnerableToPawn");
        var funcManaged = this.FindFunction(__name_IsVulnerableToPawn, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_HitByJammerGadgetCharge;
    /// <summary>
    /// Function: HitByJammerGadgetCharge
    /// </summary>
    public unsafe override void HitByJammerGadgetCharge()
    {
        if (__name_HitByJammerGadgetCharge.Index == 0) __name_HitByJammerGadgetCharge = new("HitByJammerGadgetCharge");
        var funcManaged = this.FindFunction(__name_HitByJammerGadgetCharge, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsVulnerableToJammerGadget;
    /// <summary>
    /// Function: IsVulnerableToJammerGadget
    /// </summary>
    public unsafe override bool IsVulnerableToJammerGadget()
    {
        if (__name_IsVulnerableToJammerGadget.Index == 0) __name_IsVulnerableToJammerGadget = new("IsVulnerableToJammerGadget");
        var funcManaged = this.FindFunction(__name_IsVulnerableToJammerGadget, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsOutside;
    /// <summary>
    /// Function: IsOutside
    /// </summary>
    public unsafe virtual bool IsOutside()
    {
        if (__fn_IsOutside?.IsValid != true) __fn_IsOutside = this.FindFunction("IsOutside", true);
        var funcManaged = __fn_IsOutside;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsVulnerableToBossStrike;
    /// <summary>
    /// Function: IsVulnerableToBossStrike
    /// </summary>
    public unsafe override bool IsVulnerableToBossStrike()
    {
        if (__name_IsVulnerableToBossStrike.Index == 0) __name_IsVulnerableToBossStrike = new("IsVulnerableToBossStrike");
        var funcManaged = this.FindFunction(__name_IsVulnerableToBossStrike, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsVulnerableToStunStrike;
    /// <summary>
    /// Function: IsVulnerableToStunStrike
    /// </summary>
    public unsafe override bool IsVulnerableToStunStrike()
    {
        if (__name_IsVulnerableToStunStrike.Index == 0) __name_IsVulnerableToStunStrike = new("IsVulnerableToStunStrike");
        var funcManaged = this.FindFunction(__name_IsVulnerableToStunStrike, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_InvulnerableWhileSliding;
    /// <summary>
    /// Function: InvulnerableWhileSliding
    /// </summary>
    public unsafe virtual void InvulnerableWhileSliding()
    {
        if (__fn_InvulnerableWhileSliding?.IsValid != true) __fn_InvulnerableWhileSliding = this.FindFunction("InvulnerableWhileSliding", true);
        var funcManaged = __fn_InvulnerableWhileSliding;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MakeInvulnerableWhileSliding;
    /// <summary>
    /// Function: MakeInvulnerableWhileSliding
    /// </summary>
    public unsafe virtual void MakeInvulnerableWhileSliding(float SlideDuration)
    {
        if (__fn_MakeInvulnerableWhileSliding?.IsValid != true) __fn_MakeInvulnerableWhileSliding = this.FindFunction("MakeInvulnerableWhileSliding", true);
        var funcManaged = __fn_MakeInvulnerableWhileSliding;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SlideDuration, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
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

    private static BmSDK.Function __fn_TakeRageStrike;
    /// <summary>
    /// Function: TakeRageStrike
    /// </summary>
    public unsafe virtual void TakeRageStrike(float RageAnimScale, float ClipFront, float MeetingPoint = default)
    {
        if (__fn_TakeRageStrike?.IsValid != true) __fn_TakeRageStrike = this.FindFunction("TakeRageStrike", true);
        var funcManaged = __fn_TakeRageStrike;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RageAnimScale, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClipFront, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MeetingPoint, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TakeBossStrikeWhileExhausted;
    /// <summary>
    /// Function: TakeBossStrikeWhileExhausted
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId TakeBossStrikeWhileExhausted(System.Numerics.Vector3 vBMtoFreeze, bool final_strike, out System.Numerics.Vector3 AttackLocation)
    {
        if (__fn_TakeBossStrikeWhileExhausted?.IsValid != true) __fn_TakeBossStrikeWhileExhausted = this.FindFunction("TakeBossStrikeWhileExhausted", true);
        var funcManaged = __fn_TakeBossStrikeWhileExhausted;
        byte* paramsPtr = stackalloc byte[96];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(vBMtoFreeze, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(final_strike, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        AttackLocation = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 16);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_GetRandomBeatDownReaction;
    /// <summary>
    /// Function: GetRandomBeatDownReaction
    /// </summary>
    public unsafe virtual BmSDK.FName GetRandomBeatDownReaction()
    {
        if (__fn_GetRandomBeatDownReaction?.IsValid != true) __fn_GetRandomBeatDownReaction = this.FindFunction("GetRandomBeatDownReaction", true);
        var funcManaged = __fn_GetRandomBeatDownReaction;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_TickMagneticBlast;
    /// <summary>
    /// Function: TickMagneticBlast
    /// </summary>
    public unsafe override void TickMagneticBlast(float DeltaTime)
    {
        if (__name_TickMagneticBlast.Index == 0) __name_TickMagneticBlast = new("TickMagneticBlast");
        var funcManaged = this.FindFunction(__name_TickMagneticBlast, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TranslateToPosition;
    /// <summary>
    /// Function: TranslateToPosition
    /// </summary>
    public unsafe virtual void TranslateToPosition(System.Numerics.Vector3 target_position)
    {
        if (__fn_TranslateToPosition?.IsValid != true) __fn_TranslateToPosition = this.FindFunction("TranslateToPosition", true);
        var funcManaged = __fn_TranslateToPosition;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(target_position, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartHitWall;
    /// <summary>
    /// Function: StartHitWall
    /// </summary>
    public unsafe virtual void StartHitWall(BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId QueuedAnimID)
    {
        if (__fn_StartHitWall?.IsValid != true) __fn_StartHitWall = this.FindFunction("StartHitWall", true);
        var funcManaged = __fn_StartHitWall;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(QueuedAnimID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartFlyBackwards;
    /// <summary>
    /// Function: StartFlyBackwards
    /// </summary>
    public unsafe virtual void StartFlyBackwards(BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId QueuedAnimID)
    {
        if (__fn_StartFlyBackwards?.IsValid != true) __fn_StartFlyBackwards = this.FindFunction("StartFlyBackwards", true);
        var funcManaged = __fn_StartFlyBackwards;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(QueuedAnimID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMagBlastPhase;
    /// <summary>
    /// Function: SetMagBlastPhase
    /// </summary>
    public unsafe virtual void SetMagBlastPhase(BmSDK.BmScript.RPawnVillainFreeze.MagneticBlastPhase new_phase)
    {
        if (__fn_SetMagBlastPhase?.IsValid != true) __fn_SetMagBlastPhase = this.FindFunction("SetMagBlastPhase", true);
        var funcManaged = __fn_SetMagBlastPhase;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_phase, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindMagBlastFlightTime;
    /// <summary>
    /// Function: FindMagBlastFlightTime
    /// </summary>
    public unsafe virtual void FindMagBlastFlightTime()
    {
        if (__fn_FindMagBlastFlightTime?.IsValid != true) __fn_FindMagBlastFlightTime = this.FindFunction("FindMagBlastFlightTime", true);
        var funcManaged = __fn_FindMagBlastFlightTime;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoMagneticBlastAttract;
    /// <summary>
    /// Function: DoMagneticBlastAttract
    /// </summary>
    public unsafe override void DoMagneticBlastAttract(System.Numerics.Vector3 magnet_source, BmSDK.Rotator wall_normal)
    {
        if (__name_DoMagneticBlastAttract.Index == 0) __name_DoMagneticBlastAttract = new("DoMagneticBlastAttract");
        var funcManaged = this.FindFunction(__name_DoMagneticBlastAttract, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(magnet_source, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(wall_normal, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetMagneticBlastDuration;
    /// <summary>
    /// Function: GetMagneticBlastDuration
    /// </summary>
    public unsafe override float GetMagneticBlastDuration()
    {
        if (__name_GetMagneticBlastDuration.Index == 0) __name_GetMagneticBlastDuration = new("GetMagneticBlastDuration");
        var funcManaged = this.FindFunction(__name_GetMagneticBlastDuration, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DoRecoilAnimationSeekers;
    /// <summary>
    /// Function: DoRecoilAnimationSeekers
    /// </summary>
    public unsafe virtual void DoRecoilAnimationSeekers()
    {
        if (__fn_DoRecoilAnimationSeekers?.IsValid != true) __fn_DoRecoilAnimationSeekers = this.FindFunction("DoRecoilAnimationSeekers", true);
        var funcManaged = __fn_DoRecoilAnimationSeekers;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoRecoilAnimationGrenade;
    /// <summary>
    /// Function: DoRecoilAnimationGrenade
    /// </summary>
    public unsafe virtual void DoRecoilAnimationGrenade()
    {
        if (__fn_DoRecoilAnimationGrenade?.IsValid != true) __fn_DoRecoilAnimationGrenade = this.FindFunction("DoRecoilAnimationGrenade", true);
        var funcManaged = __fn_DoRecoilAnimationGrenade;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoRecoilAnimationFreezeBeam;
    /// <summary>
    /// Function: DoRecoilAnimationFreezeBeam
    /// </summary>
    public unsafe virtual void DoRecoilAnimationFreezeBeam()
    {
        if (__fn_DoRecoilAnimationFreezeBeam?.IsValid != true) __fn_DoRecoilAnimationFreezeBeam = this.FindFunction("DoRecoilAnimationFreezeBeam", true);
        var funcManaged = __fn_DoRecoilAnimationFreezeBeam;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoLookAround;
    /// <summary>
    /// Function: DoLookAround
    /// </summary>
    public unsafe virtual void DoLookAround()
    {
        if (__fn_DoLookAround?.IsValid != true) __fn_DoLookAround = this.FindFunction("DoLookAround", true);
        var funcManaged = __fn_DoLookAround;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoKnockDownInternal;
    /// <summary>
    /// Function: DoKnockDownInternal
    /// </summary>
    public unsafe virtual void DoKnockDownInternal(System.Numerics.Vector3 offender_origin, bool power_takedown, bool FromAbove = default)
    {
        if (__fn_DoKnockDownInternal?.IsValid != true) __fn_DoKnockDownInternal = this.FindFunction("DoKnockDownInternal", true);
        var funcManaged = __fn_DoKnockDownInternal;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(offender_origin, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(power_takedown, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FromAbove, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RespondToLineLauncher;
    /// <summary>
    /// Function: RespondToLineLauncher
    /// </summary>
    public unsafe override void RespondToLineLauncher(System.Numerics.Vector3 batmans_position, bool be_knocked_down)
    {
        if (__name_RespondToLineLauncher.Index == 0) __name_RespondToLineLauncher = new("RespondToLineLauncher");
        var funcManaged = this.FindFunction(__name_RespondToLineLauncher, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(batmans_position, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(be_knocked_down, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_KickedByBatman;
    /// <summary>
    /// Function: KickedByBatman
    /// </summary>
    public unsafe override void KickedByBatman(System.Numerics.Vector3 batman_origin)
    {
        if (__name_KickedByBatman.Index == 0) __name_KickedByBatman = new("KickedByBatman");
        var funcManaged = this.FindFunction(__name_KickedByBatman, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(batman_origin, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HitWithGooMineEnhanced;
    /// <summary>
    /// Function: HitWithGooMineEnhanced
    /// </summary>
    public unsafe override void HitWithGooMineEnhanced(System.Numerics.Vector3 goo_origin, bool is_glass)
    {
        if (__name_HitWithGooMineEnhanced.Index == 0) __name_HitWithGooMineEnhanced = new("HitWithGooMineEnhanced");
        var funcManaged = this.FindFunction(__name_HitWithGooMineEnhanced, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(goo_origin, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_glass, paramsPtr + 12);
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

    private static BmSDK.Function __fn_LightStun;
    /// <summary>
    /// Function: LightStun
    /// </summary>
    public unsafe virtual void LightStun(System.Numerics.Vector3 offender_origin, bool alert_to_position)
    {
        if (__fn_LightStun?.IsValid != true) __fn_LightStun = this.FindFunction("LightStun", true);
        var funcManaged = __fn_LightStun;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(offender_origin, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(alert_to_position, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HitByFreezeCluster;
    /// <summary>
    /// Function: HitByFreezeCluster
    /// </summary>
    public unsafe override void HitByFreezeCluster(System.Numerics.Vector3 ClusterLocation)
    {
        if (__name_HitByFreezeCluster.Index == 0) __name_HitByFreezeCluster = new("HitByFreezeCluster");
        var funcManaged = this.FindFunction(__name_HitByFreezeCluster, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClusterLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HitByFreezeBlast;
    /// <summary>
    /// Function: HitByFreezeBlast
    /// </summary>
    public unsafe override void HitByFreezeBlast()
    {
        if (__name_HitByFreezeBlast.Index == 0) __name_HitByFreezeBlast = new("HitByFreezeBlast");
        var funcManaged = this.FindFunction(__name_HitByFreezeBlast, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OverrideHarpoonHit;
    /// <summary>
    /// Function: OverrideHarpoonHit
    /// </summary>
    public unsafe override bool OverrideHarpoonHit(BmSDK.BmGame.RPawnPlayer PlayerPawn)
    {
        if (__name_OverrideHarpoonHit.Index == 0) __name_OverrideHarpoonHit = new("OverrideHarpoonHit");
        var funcManaged = this.FindFunction(__name_OverrideHarpoonHit, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_StunPush;
    /// <summary>
    /// Function: StunPush
    /// </summary>
    public unsafe override bool StunPush(System.Numerics.Vector3 goo_origin, float OrientationProportion = default)
    {
        if (__name_StunPush.Index == 0) __name_StunPush = new("StunPush");
        var funcManaged = this.FindFunction(__name_StunPush, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(goo_origin, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OrientationProportion, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.FName __name_StunPull;
    /// <summary>
    /// Function: StunPull
    /// </summary>
    public unsafe override bool StunPull(System.Numerics.Vector3 harpoon_origin)
    {
        if (__name_StunPull.Index == 0) __name_StunPull = new("StunPull");
        var funcManaged = this.FindFunction(__name_StunPull, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(harpoon_origin, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_OrientAndAnimate;
    /// <summary>
    /// Function: OrientAndAnimate
    /// </summary>
    public unsafe virtual void OrientAndAnimate(System.Numerics.Vector3 object_position, BmSDK.FName animation_if_object_in_front, BmSDK.FName animation_if_object_behind, BmSDK.FName MovementStance, BmSDK.FName WeaponStance, float TransitionMeetingPoint, float OrientationProportion = default)
    {
        if (__fn_OrientAndAnimate?.IsValid != true) __fn_OrientAndAnimate = this.FindFunction("OrientAndAnimate", true);
        var funcManaged = __fn_OrientAndAnimate;
        byte* paramsPtr = stackalloc byte[84];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(object_position, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(animation_if_object_in_front, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(animation_if_object_behind, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovementStance, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponStance, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TransitionMeetingPoint, paramsPtr + 44);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OrientationProportion, paramsPtr + 48);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSourceDirection;
    /// <summary>
    /// Function: GetSourceDirection
    /// </summary>
    public unsafe virtual BmSDK.BmScript.RPawnVillainFreeze.SourceDirection GetSourceDirection(System.Numerics.Vector3 Source)
    {
        if (__fn_GetSourceDirection?.IsValid != true) __fn_GetSourceDirection = this.FindFunction("GetSourceDirection", true);
        var funcManaged = __fn_GetSourceDirection;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Source, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnVillainFreeze.SourceDirection>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_IsToLeft;
    /// <summary>
    /// Function: IsToLeft
    /// </summary>
    public unsafe virtual bool IsToLeft(System.Numerics.Vector3 Source)
    {
        if (__fn_IsToLeft?.IsValid != true) __fn_IsToLeft = this.FindFunction("IsToLeft", true);
        var funcManaged = __fn_IsToLeft;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Source, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_IsInFront;
    /// <summary>
    /// Function: IsInFront
    /// </summary>
    public unsafe virtual bool IsInFront(System.Numerics.Vector3 Source, float angle_radians = default)
    {
        if (__fn_IsInFront?.IsValid != true) __fn_IsInFront = this.FindFunction("IsInFront", true);
        var funcManaged = __fn_IsInFront;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Source, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(angle_radians, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_StunReciprocalPeriod;
    /// <summary>
    /// Function: StunReciprocalPeriod
    /// </summary>
    public unsafe virtual void StunReciprocalPeriod()
    {
        if (__fn_StunReciprocalPeriod?.IsValid != true) __fn_StunReciprocalPeriod = this.FindFunction("StunReciprocalPeriod", true);
        var funcManaged = __fn_StunReciprocalPeriod;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartStunReciprocalTimer;
    /// <summary>
    /// Function: StartStunReciprocalTimer
    /// </summary>
    public unsafe virtual void StartStunReciprocalTimer()
    {
        if (__fn_StartStunReciprocalTimer?.IsValid != true) __fn_StartStunReciprocalTimer = this.FindFunction("StartStunReciprocalTimer", true);
        var funcManaged = __fn_StartStunReciprocalTimer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsStunReciprocalActive;
    /// <summary>
    /// Function: IsStunReciprocalActive
    /// </summary>
    public unsafe virtual bool IsStunReciprocalActive()
    {
        if (__fn_IsStunReciprocalActive?.IsValid != true) __fn_IsStunReciprocalActive = this.FindFunction("IsStunReciprocalActive", true);
        var funcManaged = __fn_IsStunReciprocalActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanBeKnockedDown;
    /// <summary>
    /// Function: CanBeKnockedDown
    /// </summary>
    public unsafe override bool CanBeKnockedDown(BmSDK.FString takedown = default)
    {
        if (__name_CanBeKnockedDown.Index == 0) __name_CanBeKnockedDown = new("CanBeKnockedDown");
        var funcManaged = this.FindFunction(__name_CanBeKnockedDown, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(takedown, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_JammerGadgetMuzzleEffect;
    /// <summary>
    /// Function: JammerGadgetMuzzleEffect
    /// </summary>
    public unsafe virtual void JammerGadgetMuzzleEffect()
    {
        if (__fn_JammerGadgetMuzzleEffect?.IsValid != true) __fn_JammerGadgetMuzzleEffect = this.FindFunction("JammerGadgetMuzzleEffect", true);
        var funcManaged = __fn_JammerGadgetMuzzleEffect;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_JammerGadgetKnockDown;
    /// <summary>
    /// Function: JammerGadgetKnockDown
    /// </summary>
    public unsafe virtual void JammerGadgetKnockDown()
    {
        if (__fn_JammerGadgetKnockDown?.IsValid != true) __fn_JammerGadgetKnockDown = this.FindFunction("JammerGadgetKnockDown", true);
        var funcManaged = __fn_JammerGadgetKnockDown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Electrify;
    /// <summary>
    /// Function: Electrify
    /// </summary>
    public unsafe override void Electrify()
    {
        if (__name_Electrify.Index == 0) __name_Electrify = new("Electrify");
        var funcManaged = this.FindFunction(__name_Electrify, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ForceDisarm;
    /// <summary>
    /// Function: ForceDisarm
    /// </summary>
    public unsafe override void ForceDisarm()
    {
        if (__name_ForceDisarm.Index == 0) __name_ForceDisarm = new("ForceDisarm");
        var funcManaged = this.FindFunction(__name_ForceDisarm, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Disarm;
    /// <summary>
    /// Function: Disarm
    /// </summary>
    public unsafe override void Disarm()
    {
        if (__name_Disarm.Index == 0) __name_Disarm = new("Disarm");
        var funcManaged = this.FindFunction(__name_Disarm, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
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

    private static BmSDK.FName __name_CanBeHitInCombat;
    /// <summary>
    /// Function: CanBeHitInCombat
    /// </summary>
    public unsafe override bool CanBeHitInCombat(BmSDK.BmGame.RDamageType DamageType)
    {
        if (__name_CanBeHitInCombat.Index == 0) __name_CanBeHitInCombat = new("CanBeHitInCombat");
        var funcManaged = this.FindFunction(__name_CanBeHitInCombat, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetBehaviour;
    /// <summary>
    /// Function: GetBehaviour
    /// </summary>
    public unsafe virtual BmSDK.BmScript.RBMBehaviour_Freeze GetBehaviour()
    {
        if (__fn_GetBehaviour?.IsValid != true) __fn_GetBehaviour = this.FindFunction("GetBehaviour", true);
        var funcManaged = __fn_GetBehaviour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SonicBatarangKill;
    /// <summary>
    /// Function: SonicBatarangKill
    /// </summary>
    public unsafe override void SonicBatarangKill()
    {
        if (__name_SonicBatarangKill.Index == 0) __name_SonicBatarangKill = new("SonicBatarangKill");
        var funcManaged = this.FindFunction(__name_SonicBatarangKill, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanBatmanGrab;
    /// <summary>
    /// Function: CanBatmanGrab
    /// </summary>
    public unsafe override BmSDK.BmGame.RBMAIController.BatmanGrabType CanBatmanGrab()
    {
        if (__name_CanBatmanGrab.Index == 0) __name_CanBatmanGrab = new("CanBatmanGrab");
        var funcManaged = this.FindFunction(__name_CanBatmanGrab, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMAIController.BatmanGrabType>(paramsPtr + 0);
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

    private static BmSDK.Function __fn_StopFreezeSound;
    /// <summary>
    /// Function: StopFreezeSound
    /// </summary>
    public unsafe virtual void StopFreezeSound(BmSDK.BmScript.RPawnVillainFreeze.FreezeSounds the_sound)
    {
        if (__fn_StopFreezeSound?.IsValid != true) __fn_StopFreezeSound = this.FindFunction("StopFreezeSound", true);
        var funcManaged = __fn_StopFreezeSound;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_sound, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayFreezeSound;
    /// <summary>
    /// Function: PlayFreezeSound
    /// </summary>
    public unsafe virtual void PlayFreezeSound(BmSDK.BmScript.RPawnVillainFreeze.FreezeSounds the_sound)
    {
        if (__fn_PlayFreezeSound?.IsValid != true) __fn_PlayFreezeSound = this.FindFunction("PlayFreezeSound", true);
        var funcManaged = __fn_PlayFreezeSound;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_sound, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetTelemetryWarningActive;
    /// <summary>
    /// Function: SetTelemetryWarningActive
    /// </summary>
    public unsafe virtual void SetTelemetryWarningActive(bool is_active)
    {
        if (__fn_SetTelemetryWarningActive?.IsValid != true) __fn_SetTelemetryWarningActive = this.FindFunction("SetTelemetryWarningActive", true);
        var funcManaged = __fn_SetTelemetryWarningActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRoomFreezeExhaustActive;
    /// <summary>
    /// Function: SetRoomFreezeExhaustActive
    /// </summary>
    public unsafe virtual void SetRoomFreezeExhaustActive(bool is_active)
    {
        if (__fn_SetRoomFreezeExhaustActive?.IsValid != true) __fn_SetRoomFreezeExhaustActive = this.FindFunction("SetRoomFreezeExhaustActive", true);
        var funcManaged = __fn_SetRoomFreezeExhaustActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickMovingBits;
    /// <summary>
    /// Function: TickMovingBits
    /// </summary>
    public unsafe virtual void TickMovingBits(float DeltaTime)
    {
        if (__fn_TickMovingBits?.IsValid != true) __fn_TickMovingBits = this.FindFunction("TickMovingBits", true);
        var funcManaged = __fn_TickMovingBits;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickSuitPulse;
    /// <summary>
    /// Function: TickSuitPulse
    /// </summary>
    public unsafe virtual void TickSuitPulse(float DeltaTime)
    {
        if (__fn_TickSuitPulse?.IsValid != true) __fn_TickSuitPulse = this.FindFunction("TickSuitPulse", true);
        var funcManaged = __fn_TickSuitPulse;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSuitPulse;
    /// <summary>
    /// Function: SetSuitPulse
    /// </summary>
    public unsafe virtual void SetSuitPulse(float Frequency)
    {
        if (__fn_SetSuitPulse?.IsValid != true) __fn_SetSuitPulse = this.FindFunction("SetSuitPulse", true);
        var funcManaged = __fn_SetSuitPulse;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Frequency, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsPointNearLaser;
    /// <summary>
    /// Function: IsPointNearLaser
    /// </summary>
    public unsafe virtual bool IsPointNearLaser(System.Numerics.Vector3 the_point)
    {
        if (__fn_IsPointNearLaser?.IsValid != true) __fn_IsPointNearLaser = this.FindFunction("IsPointNearLaser", true);
        var funcManaged = __fn_IsPointNearLaser;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_point, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_TickLasers;
    /// <summary>
    /// Function: TickLasers
    /// </summary>
    public unsafe virtual void TickLasers(float DeltaTime)
    {
        if (__fn_TickLasers?.IsValid != true) __fn_TickLasers = this.FindFunction("TickLasers", true);
        var funcManaged = __fn_TickLasers;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetLasersActive;
    /// <summary>
    /// Function: SetLasersActive
    /// </summary>
    public unsafe virtual void SetLasersActive(bool lasers_active)
    {
        if (__fn_SetLasersActive?.IsValid != true) __fn_SetLasersActive = this.FindFunction("SetLasersActive", true);
        var funcManaged = __fn_SetLasersActive;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(lasers_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetLampState;
    /// <summary>
    /// Function: SetLampState
    /// </summary>
    public unsafe virtual void SetLampState(BmSDK.BmScript.RPawnVillainFreeze.FreezeLampState lamp_state)
    {
        if (__fn_SetLampState?.IsValid != true) __fn_SetLampState = this.FindFunction("SetLampState", true);
        var funcManaged = __fn_SetLampState;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(lamp_state, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnImpactEffect;
    /// <summary>
    /// Function: SpawnImpactEffect
    /// </summary>
    public unsafe virtual void SpawnImpactEffect(System.Numerics.Vector3 ImpactLocation, BmSDK.Rotator ImpactRotation, bool IsFinisher)
    {
        if (__fn_SpawnImpactEffect?.IsValid != true) __fn_SpawnImpactEffect = this.FindFunction("SpawnImpactEffect", true);
        var funcManaged = __fn_SpawnImpactEffect;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ImpactLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ImpactRotation, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IsFinisher, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetGlassBrokenStage;
    /// <summary>
    /// Function: SetGlassBrokenStage
    /// </summary>
    public unsafe virtual void SetGlassBrokenStage(float new_stage)
    {
        if (__fn_SetGlassBrokenStage?.IsValid != true) __fn_SetGlassBrokenStage = this.FindFunction("SetGlassBrokenStage", true);
        var funcManaged = __fn_SetGlassBrokenStage;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_stage, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetLampColour;
    /// <summary>
    /// Function: SetLampColour
    /// </summary>
    public unsafe virtual void SetLampColour(float colR, float colG, float colB)
    {
        if (__fn_SetLampColour?.IsValid != true) __fn_SetLampColour = this.FindFunction("SetLampColour", true);
        var funcManaged = __fn_SetLampColour;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(colR, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(colG, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(colB, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetTimeSinceLastVocal;
    /// <summary>
    /// Function: GetTimeSinceLastVocal
    /// </summary>
    public unsafe virtual float GetTimeSinceLastVocal()
    {
        if (__fn_GetTimeSinceLastVocal?.IsValid != true) __fn_GetTimeSinceLastVocal = this.FindFunction("GetTimeSinceLastVocal", true);
        var funcManaged = __fn_GetTimeSinceLastVocal;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SuspendBehaviour;
    /// <summary>
    /// Function: SuspendBehaviour
    /// </summary>
    public unsafe override void SuspendBehaviour(bool OnlyIfNoVisualContact = default)
    {
        if (__name_SuspendBehaviour.Index == 0) __name_SuspendBehaviour = new("SuspendBehaviour");
        var funcManaged = this.FindFunction(__name_SuspendBehaviour, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OnlyIfNoVisualContact, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetDialogueTimeStamp;
    /// <summary>
    /// Function: ResetDialogueTimeStamp
    /// </summary>
    public unsafe virtual void ResetDialogueTimeStamp()
    {
        if (__fn_ResetDialogueTimeStamp?.IsValid != true) __fn_ResetDialogueTimeStamp = this.FindFunction("ResetDialogueTimeStamp", true);
        var funcManaged = __fn_ResetDialogueTimeStamp;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindClearPointNearLocation;
    /// <summary>
    /// Function: FindClearPointNearLocation
    /// </summary>
    public unsafe virtual bool FindClearPointNearLocation(System.Numerics.Vector3 TheLocation, out System.Numerics.Vector3 ClearPoint)
    {
        if (__fn_FindClearPointNearLocation?.IsValid != true) __fn_FindClearPointNearLocation = this.FindFunction("FindClearPointNearLocation", true);
        var funcManaged = __fn_FindClearPointNearLocation;
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TheLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ClearPoint = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_IsLocationClear;
    /// <summary>
    /// Function: IsLocationClear
    /// </summary>
    public unsafe virtual bool IsLocationClear(System.Numerics.Vector3 TestLocation)
    {
        if (__fn_IsLocationClear?.IsValid != true) __fn_IsLocationClear = this.FindFunction("IsLocationClear", true);
        var funcManaged = __fn_IsLocationClear;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_IsDirectionClear;
    /// <summary>
    /// Function: IsDirectionClear
    /// </summary>
    public unsafe virtual bool IsDirectionClear(BmSDK.Rotator TestDirection, float DistanceToTest = default)
    {
        if (__fn_IsDirectionClear?.IsValid != true) __fn_IsDirectionClear = this.FindFunction("IsDirectionClear", true);
        var funcManaged = __fn_IsDirectionClear;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestDirection, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DistanceToTest, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_GetBestArrayDirection;
    /// <summary>
    /// Function: GetBestArrayDirection
    /// </summary>
    public unsafe virtual float GetBestArrayDirection(out BmSDK.TArray<int> DirectionClearArray)
    {
        if (__fn_GetBestArrayDirection?.IsValid != true) __fn_GetBestArrayDirection = this.FindFunction("GetBestArrayDirection", true);
        var funcManaged = __fn_GetBestArrayDirection;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        DirectionClearArray = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_SampleAreaAndFindSafeDirection;
    /// <summary>
    /// Function: SampleAreaAndFindSafeDirection
    /// </summary>
    public unsafe virtual void SampleAreaAndFindSafeDirection()
    {
        if (__fn_SampleAreaAndFindSafeDirection?.IsValid != true) __fn_SampleAreaAndFindSafeDirection = this.FindFunction("SampleAreaAndFindSafeDirection", true);
        var funcManaged = __fn_SampleAreaAndFindSafeDirection;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ArrayDirectionToYaw;
    /// <summary>
    /// Function: ArrayDirectionToYaw
    /// </summary>
    public unsafe virtual int ArrayDirectionToYaw(float ArrayDirection)
    {
        if (__fn_ArrayDirectionToYaw?.IsValid != true) __fn_ArrayDirectionToYaw = this.FindFunction("ArrayDirectionToYaw", true);
        var funcManaged = __fn_ArrayDirectionToYaw;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArrayDirection, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsArrayRangeClear;
    /// <summary>
    /// Function: IsArrayRangeClear
    /// </summary>
    public unsafe virtual bool IsArrayRangeClear(out BmSDK.TArray<int> DirectionClearArray, int TestDirIndex, BmSDK.Rotator CurrentViewDirection)
    {
        if (__fn_IsArrayRangeClear?.IsValid != true) __fn_IsArrayRangeClear = this.FindFunction("IsArrayRangeClear", true);
        var funcManaged = __fn_IsArrayRangeClear;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestDirIndex, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentViewDirection, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        DirectionClearArray = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_TestArrayDirection;
    /// <summary>
    /// Function: TestArrayDirection
    /// </summary>
    public unsafe virtual bool TestArrayDirection(out BmSDK.TArray<int> DirectionClearArray, int ArrayDirection, BmSDK.Rotator CurrentViewDirection)
    {
        if (__fn_TestArrayDirection?.IsValid != true) __fn_TestArrayDirection = this.FindFunction("TestArrayDirection", true);
        var funcManaged = __fn_TestArrayDirection;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArrayDirection, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentViewDirection, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        DirectionClearArray = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_ArrayDirectionToDegrees;
    /// <summary>
    /// Function: ArrayDirectionToDegrees
    /// </summary>
    public unsafe virtual int ArrayDirectionToDegrees(float ArrayDirection)
    {
        if (__fn_ArrayDirectionToDegrees?.IsValid != true) __fn_ArrayDirectionToDegrees = this.FindFunction("ArrayDirectionToDegrees", true);
        var funcManaged = __fn_ArrayDirectionToDegrees;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArrayDirection, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsArrayDirectionClear;
    /// <summary>
    /// Function: IsArrayDirectionClear
    /// </summary>
    public unsafe virtual bool IsArrayDirectionClear(int ArrayDirection, BmSDK.Rotator CurrentViewDirection)
    {
        if (__fn_IsArrayDirectionClear?.IsValid != true) __fn_IsArrayDirectionClear = this.FindFunction("IsArrayDirectionClear", true);
        var funcManaged = __fn_IsArrayDirectionClear;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArrayDirection, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentViewDirection, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_FallTowardsClearArea;
    /// <summary>
    /// Function: FallTowardsClearArea
    /// </summary>
    public unsafe virtual void FallTowardsClearArea()
    {
        if (__fn_FallTowardsClearArea?.IsValid != true) __fn_FallTowardsClearArea = this.FindFunction("FallTowardsClearArea", true);
        var funcManaged = __fn_FallTowardsClearArea;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForObstaclesAtEndOfSlide;
    /// <summary>
    /// Function: CheckForObstaclesAtEndOfSlide
    /// </summary>
    public unsafe virtual void CheckForObstaclesAtEndOfSlide()
    {
        if (__fn_CheckForObstaclesAtEndOfSlide?.IsValid != true) __fn_CheckForObstaclesAtEndOfSlide = this.FindFunction("CheckForObstaclesAtEndOfSlide", true);
        var funcManaged = __fn_CheckForObstaclesAtEndOfSlide;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FallToEndOfSlope;
    /// <summary>
    /// Function: FallToEndOfSlope
    /// </summary>
    public unsafe virtual void FallToEndOfSlope(BmSDK.BmScript.RFreezeSlipperySlopeVolume SlipperySlopeVolume)
    {
        if (__fn_FallToEndOfSlope?.IsValid != true) __fn_FallToEndOfSlope = this.FindFunction("FallToEndOfSlope", true);
        var funcManaged = __fn_FallToEndOfSlope;
        byte* paramsPtr = stackalloc byte[84];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SlipperySlopeVolume, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckLeftAndRightForObstacles;
    /// <summary>
    /// Function: CheckLeftAndRightForObstacles
    /// </summary>
    public unsafe virtual void CheckLeftAndRightForObstacles(bool CheckLeft, bool CheckRight, BmSDK.Rotator FinalFacingDirection)
    {
        if (__fn_CheckLeftAndRightForObstacles?.IsValid != true) __fn_CheckLeftAndRightForObstacles = this.FindFunction("CheckLeftAndRightForObstacles", true);
        var funcManaged = __fn_CheckLeftAndRightForObstacles;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CheckLeft, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CheckRight, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinalFacingDirection, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForObstaclesWithPlusMinusOffset;
    /// <summary>
    /// Function: CheckForObstaclesWithPlusMinusOffset
    /// </summary>
    public unsafe virtual bool CheckForObstaclesWithPlusMinusOffset(BmSDK.Rotator FinalFacingDirection, int YawOffset, int PlusMinus)
    {
        if (__fn_CheckForObstaclesWithPlusMinusOffset?.IsValid != true) __fn_CheckForObstaclesWithPlusMinusOffset = this.FindFunction("CheckForObstaclesWithPlusMinusOffset", true);
        var funcManaged = __fn_CheckForObstaclesWithPlusMinusOffset;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinalFacingDirection, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(YawOffset, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlusMinus, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_IsDirectionOffsetClear;
    /// <summary>
    /// Function: IsDirectionOffsetClear
    /// </summary>
    public unsafe virtual bool IsDirectionOffsetClear(BmSDK.Rotator TestDirection, int YawOffset)
    {
        if (__fn_IsDirectionOffsetClear?.IsValid != true) __fn_IsDirectionOffsetClear = this.FindFunction("IsDirectionOffsetClear", true);
        var funcManaged = __fn_IsDirectionOffsetClear;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestDirection, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(YawOffset, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_TurnToFaceClearArea;
    /// <summary>
    /// Function: TurnToFaceClearArea
    /// </summary>
    public unsafe virtual void TurnToFaceClearArea(int ClearFacingYaw, float TurnDuration = default)
    {
        if (__fn_TurnToFaceClearArea?.IsValid != true) __fn_TurnToFaceClearArea = this.FindFunction("TurnToFaceClearArea", true);
        var funcManaged = __fn_TurnToFaceClearArea;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClearFacingYaw, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TurnDuration, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetTurnToFaceMeetingPointEnd;
    /// <summary>
    /// Function: GetTurnToFaceMeetingPointEnd
    /// </summary>
    public unsafe virtual float GetTurnToFaceMeetingPointEnd(float current_proportion, float total_duration, float requested_turn_duration)
    {
        if (__fn_GetTurnToFaceMeetingPointEnd?.IsValid != true) __fn_GetTurnToFaceMeetingPointEnd = this.FindFunction("GetTurnToFaceMeetingPointEnd", true);
        var funcManaged = __fn_GetTurnToFaceMeetingPointEnd;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(current_proportion, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(total_duration, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(requested_turn_duration, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GetCurrentSlipperySlope;
    /// <summary>
    /// Function: GetCurrentSlipperySlope
    /// </summary>
    public unsafe virtual BmSDK.BmScript.RFreezeSlipperySlopeVolume GetCurrentSlipperySlope()
    {
        if (__fn_GetCurrentSlipperySlope?.IsValid != true) __fn_GetCurrentSlipperySlope = this.FindFunction("GetCurrentSlipperySlope", true);
        var funcManaged = __fn_GetCurrentSlipperySlope;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RFreezeSlipperySlopeVolume>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ShouldBatmanUseSomersaultWhenAttackingFrom;
    /// <summary>
    /// Function: ShouldBatmanUseSomersaultWhenAttackingFrom
    /// </summary>
    public unsafe virtual bool ShouldBatmanUseSomersaultWhenAttackingFrom(System.Numerics.Vector3 BatmanPosition)
    {
        if (__fn_ShouldBatmanUseSomersaultWhenAttackingFrom?.IsValid != true) __fn_ShouldBatmanUseSomersaultWhenAttackingFrom = this.FindFunction("ShouldBatmanUseSomersaultWhenAttackingFrom", true);
        var funcManaged = __fn_ShouldBatmanUseSomersaultWhenAttackingFrom;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BatmanPosition, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_SetFrozenCapeLevel;
    /// <summary>
    /// Function: SetFrozenCapeLevel
    /// </summary>
    public unsafe virtual void SetFrozenCapeLevel(float FrozenCapeLevel)
    {
        if (__fn_SetFrozenCapeLevel?.IsValid != true) __fn_SetFrozenCapeLevel = this.FindFunction("SetFrozenCapeLevel", true);
        var funcManaged = __fn_SetFrozenCapeLevel;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FrozenCapeLevel, paramsPtr + 0);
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

    private static BmSDK.Function __fn_PlayBatmanSpeechOnceOrInfrequently;
    /// <summary>
    /// Function: PlayBatmanSpeechOnceOrInfrequently
    /// </summary>
    public unsafe virtual bool PlayBatmanSpeechOnceOrInfrequently(BmSDK.BmScript.RPawnVillainFreeze.BatmanDialogueLines LineToPlay)
    {
        if (__fn_PlayBatmanSpeechOnceOrInfrequently?.IsValid != true) __fn_PlayBatmanSpeechOnceOrInfrequently = this.FindFunction("PlayBatmanSpeechOnceOrInfrequently", true);
        var funcManaged = __fn_PlayBatmanSpeechOnceOrInfrequently;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LineToPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PlayBatmanSpeech;
    /// <summary>
    /// Function: PlayBatmanSpeech
    /// </summary>
    public unsafe virtual bool PlayBatmanSpeech(BmSDK.BmScript.RPawnVillainFreeze.BatmanDialogueLines LineToPlay, bool ForceInterrupt = default)
    {
        if (__fn_PlayBatmanSpeech?.IsValid != true) __fn_PlayBatmanSpeech = this.FindFunction("PlayBatmanSpeech", true);
        var funcManaged = __fn_PlayBatmanSpeech;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LineToPlay, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceInterrupt, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_HasPlayedLine;
    /// <summary>
    /// Function: HasPlayedLine
    /// </summary>
    public unsafe virtual bool HasPlayedLine(BmSDK.BmScript.RPawnVillainFreeze.FreezeDialogueLines LineToPlay)
    {
        if (__fn_HasPlayedLine?.IsValid != true) __fn_HasPlayedLine = this.FindFunction("HasPlayedLine", true);
        var funcManaged = __fn_HasPlayedLine;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LineToPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PlayFreezeSpeech;
    /// <summary>
    /// Function: PlayFreezeSpeech
    /// </summary>
    public unsafe virtual bool PlayFreezeSpeech(BmSDK.BmScript.RPawnVillainFreeze.FreezeDialogueLines LineToPlay, bool ForceInterrupt = default)
    {
        if (__fn_PlayFreezeSpeech?.IsValid != true) __fn_PlayFreezeSpeech = this.FindFunction("PlayFreezeSpeech", true);
        var funcManaged = __fn_PlayFreezeSpeech;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LineToPlay, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceInterrupt, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_CommentObliviouslyOnLineLauncher;
    /// <summary>
    /// Function: CommentObliviouslyOnLineLauncher
    /// </summary>
    public unsafe virtual void CommentObliviouslyOnLineLauncher()
    {
        if (__fn_CommentObliviouslyOnLineLauncher?.IsValid != true) __fn_CommentObliviouslyOnLineLauncher = this.FindFunction("CommentObliviouslyOnLineLauncher", true);
        var funcManaged = __fn_CommentObliviouslyOnLineLauncher;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShortPauseThenCommentObliviouslyOnLineLauncher;
    /// <summary>
    /// Function: ShortPauseThenCommentObliviouslyOnLineLauncher
    /// </summary>
    public unsafe virtual void ShortPauseThenCommentObliviouslyOnLineLauncher()
    {
        if (__fn_ShortPauseThenCommentObliviouslyOnLineLauncher?.IsValid != true) __fn_ShortPauseThenCommentObliviouslyOnLineLauncher = this.FindFunction("ShortPauseThenCommentObliviouslyOnLineLauncher", true);
        var funcManaged = __fn_ShortPauseThenCommentObliviouslyOnLineLauncher;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AlertToGadgetNoise;
    /// <summary>
    /// Function: AlertToGadgetNoise
    /// </summary>
    public unsafe virtual void AlertToGadgetNoise()
    {
        if (__fn_AlertToGadgetNoise?.IsValid != true) __fn_AlertToGadgetNoise = this.FindFunction("AlertToGadgetNoise", true);
        var funcManaged = __fn_AlertToGadgetNoise;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShortPauseThenAlertToGadgetNoise;
    /// <summary>
    /// Function: ShortPauseThenAlertToGadgetNoise
    /// </summary>
    public unsafe virtual void ShortPauseThenAlertToGadgetNoise()
    {
        if (__fn_ShortPauseThenAlertToGadgetNoise?.IsValid != true) __fn_ShortPauseThenAlertToGadgetNoise = this.FindFunction("ShortPauseThenAlertToGadgetNoise", true);
        var funcManaged = __fn_ShortPauseThenAlertToGadgetNoise;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RefreshLinelauncherAwareness;
    /// <summary>
    /// Function: RefreshLinelauncherAwareness
    /// </summary>
    public unsafe virtual void RefreshLinelauncherAwareness()
    {
        if (__fn_RefreshLinelauncherAwareness?.IsValid != true) __fn_RefreshLinelauncherAwareness = this.FindFunction("RefreshLinelauncherAwareness", true);
        var funcManaged = __fn_RefreshLinelauncherAwareness;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AlertToLineLauncher;
    /// <summary>
    /// Function: AlertToLineLauncher
    /// </summary>
    public unsafe virtual void AlertToLineLauncher()
    {
        if (__fn_AlertToLineLauncher?.IsValid != true) __fn_AlertToLineLauncher = this.FindFunction("AlertToLineLauncher", true);
        var funcManaged = __fn_AlertToLineLauncher;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShortPauseThenAlertToLineLauncher;
    /// <summary>
    /// Function: ShortPauseThenAlertToLineLauncher
    /// </summary>
    public unsafe virtual void ShortPauseThenAlertToLineLauncher()
    {
        if (__fn_ShortPauseThenAlertToLineLauncher?.IsValid != true) __fn_ShortPauseThenAlertToLineLauncher = this.FindFunction("ShortPauseThenAlertToLineLauncher", true);
        var funcManaged = __fn_ShortPauseThenAlertToLineLauncher;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BatmanEntersVent;
    /// <summary>
    /// Function: BatmanEntersVent
    /// </summary>
    public unsafe override void BatmanEntersVent()
    {
        if (__name_BatmanEntersVent.Index == 0) __name_BatmanEntersVent = new("BatmanEntersVent");
        var funcManaged = this.FindFunction(__name_BatmanEntersVent, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AlertToBrokenGlassSound;
    /// <summary>
    /// Function: AlertToBrokenGlassSound
    /// </summary>
    public unsafe override void AlertToBrokenGlassSound(System.Numerics.Vector3 BreakageLocation)
    {
        if (__name_AlertToBrokenGlassSound.Index == 0) __name_AlertToBrokenGlassSound = new("AlertToBrokenGlassSound");
        var funcManaged = this.FindFunction(__name_AlertToBrokenGlassSound, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BreakageLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldSeekersSelfDestruct;
    /// <summary>
    /// Function: ShouldSeekersSelfDestruct
    /// </summary>
    public unsafe virtual bool ShouldSeekersSelfDestruct()
    {
        if (__fn_ShouldSeekersSelfDestruct?.IsValid != true) __fn_ShouldSeekersSelfDestruct = this.FindFunction("ShouldSeekersSelfDestruct", true);
        var funcManaged = __fn_ShouldSeekersSelfDestruct;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_BecomeVulnerableAgain;
    /// <summary>
    /// Function: BecomeVulnerableAgain
    /// </summary>
    public unsafe virtual void BecomeVulnerableAgain()
    {
        if (__fn_BecomeVulnerableAgain?.IsValid != true) __fn_BecomeVulnerableAgain = this.FindFunction("BecomeVulnerableAgain", true);
        var funcManaged = __fn_BecomeVulnerableAgain;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsInvulnerable;
    /// <summary>
    /// Function: IsInvulnerable
    /// </summary>
    public unsafe virtual bool IsInvulnerable()
    {
        if (__fn_IsInvulnerable?.IsValid != true) __fn_IsInvulnerable = this.FindFunction("IsInvulnerable", true);
        var funcManaged = __fn_IsInvulnerable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PostRecoveryInvulnerablePeriod;
    /// <summary>
    /// Function: PostRecoveryInvulnerablePeriod
    /// </summary>
    public unsafe virtual void PostRecoveryInvulnerablePeriod()
    {
        if (__fn_PostRecoveryInvulnerablePeriod?.IsValid != true) __fn_PostRecoveryInvulnerablePeriod = this.FindFunction("PostRecoveryInvulnerablePeriod", true);
        var funcManaged = __fn_PostRecoveryInvulnerablePeriod;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BatmanTalksAboutFlawedTactic;
    /// <summary>
    /// Function: BatmanTalksAboutFlawedTactic
    /// </summary>
    public unsafe virtual void BatmanTalksAboutFlawedTactic()
    {
        if (__fn_BatmanTalksAboutFlawedTactic?.IsValid != true) __fn_BatmanTalksAboutFlawedTactic = this.FindFunction("BatmanTalksAboutFlawedTactic", true);
        var funcManaged = __fn_BatmanTalksAboutFlawedTactic;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PauseThenCommentOnFlawedTactic;
    /// <summary>
    /// Function: PauseThenCommentOnFlawedTactic
    /// </summary>
    public unsafe virtual void PauseThenCommentOnFlawedTactic(BmSDK.BmScript.RPawnVillainFreeze.BatmanDialogueLines FlawDialogue)
    {
        if (__fn_PauseThenCommentOnFlawedTactic?.IsValid != true) __fn_PauseThenCommentOnFlawedTactic = this.FindFunction("PauseThenCommentOnFlawedTactic", true);
        var funcManaged = __fn_PauseThenCommentOnFlawedTactic;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlawDialogue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NoteAndMaybeCommentOnTacticalFlaw;
    /// <summary>
    /// Function: NoteAndMaybeCommentOnTacticalFlaw
    /// </summary>
    public unsafe virtual void NoteAndMaybeCommentOnTacticalFlaw(BmSDK.BmScript.RPawnVillainFreeze.BatmanDialogueLines FlawDialogue)
    {
        if (__fn_NoteAndMaybeCommentOnTacticalFlaw?.IsValid != true) __fn_NoteAndMaybeCommentOnTacticalFlaw = this.FindFunction("NoteAndMaybeCommentOnTacticalFlaw", true);
        var funcManaged = __fn_NoteAndMaybeCommentOnTacticalFlaw;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlawDialogue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BatmanTalksAboutIcyLedge;
    /// <summary>
    /// Function: BatmanTalksAboutIcyLedge
    /// </summary>
    public unsafe virtual void BatmanTalksAboutIcyLedge()
    {
        if (__fn_BatmanTalksAboutIcyLedge?.IsValid != true) __fn_BatmanTalksAboutIcyLedge = this.FindFunction("BatmanTalksAboutIcyLedge", true);
        var funcManaged = __fn_BatmanTalksAboutIcyLedge;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerDropFromIcyLedge;
    /// <summary>
    /// Function: TriggerDropFromIcyLedge
    /// </summary>
    public unsafe override void TriggerDropFromIcyLedge()
    {
        if (__name_TriggerDropFromIcyLedge.Index == 0) __name_TriggerDropFromIcyLedge = new("TriggerDropFromIcyLedge");
        var funcManaged = this.FindFunction(__name_TriggerDropFromIcyLedge, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BatmanTalksAboutFailedGlide;
    /// <summary>
    /// Function: BatmanTalksAboutFailedGlide
    /// </summary>
    public unsafe virtual void BatmanTalksAboutFailedGlide()
    {
        if (__fn_BatmanTalksAboutFailedGlide?.IsValid != true) __fn_BatmanTalksAboutFailedGlide = this.FindFunction("BatmanTalksAboutFailedGlide", true);
        var funcManaged = __fn_BatmanTalksAboutFailedGlide;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayGlideFailAnim;
    /// <summary>
    /// Function: PlayGlideFailAnim
    /// </summary>
    public unsafe virtual void PlayGlideFailAnim()
    {
        if (__fn_PlayGlideFailAnim?.IsValid != true) __fn_PlayGlideFailAnim = this.FindFunction("PlayGlideFailAnim", true);
        var funcManaged = __fn_PlayGlideFailAnim;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerFailedGlideMove;
    /// <summary>
    /// Function: TriggerFailedGlideMove
    /// </summary>
    public unsafe override void TriggerFailedGlideMove(BmSDK.BmGame.RPlayerController RPC, BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator Loc)
    {
        if (__name_TriggerFailedGlideMove.Index == 0) __name_TriggerFailedGlideMove = new("TriggerFailedGlideMove");
        var funcManaged = this.FindFunction(__name_TriggerFailedGlideMove, false);
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RPC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindNoraStatues;
    /// <summary>
    /// Function: FindNoraStatues
    /// </summary>
    public unsafe virtual void FindNoraStatues()
    {
        if (__fn_FindNoraStatues?.IsValid != true) __fn_FindNoraStatues = this.FindFunction("FindNoraStatues", true);
        var funcManaged = __fn_FindNoraStatues;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindElecticalDevices;
    /// <summary>
    /// Function: FindElecticalDevices
    /// </summary>
    public unsafe virtual void FindElecticalDevices()
    {
        if (__fn_FindElecticalDevices?.IsValid != true) __fn_FindElecticalDevices = this.FindFunction("FindElecticalDevices", true);
        var funcManaged = __fn_FindElecticalDevices;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindFogVolumes;
    /// <summary>
    /// Function: FindFogVolumes
    /// </summary>
    public unsafe virtual void FindFogVolumes()
    {
        if (__fn_FindFogVolumes?.IsValid != true) __fn_FindFogVolumes = this.FindFunction("FindFogVolumes", true);
        var funcManaged = __fn_FindFogVolumes;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableGrateCollision;
    /// <summary>
    /// Function: EnableGrateCollision
    /// </summary>
    public unsafe virtual void EnableGrateCollision()
    {
        if (__fn_EnableGrateCollision?.IsValid != true) __fn_EnableGrateCollision = this.FindFunction("EnableGrateCollision", true);
        var funcManaged = __fn_EnableGrateCollision;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KeepFreezeHeadInvisible;
    /// <summary>
    /// Function: KeepFreezeHeadInvisible
    /// </summary>
    public unsafe virtual void KeepFreezeHeadInvisible()
    {
        if (__fn_KeepFreezeHeadInvisible?.IsValid != true) __fn_KeepFreezeHeadInvisible = this.FindFunction("KeepFreezeHeadInvisible", true);
        var funcManaged = __fn_KeepFreezeHeadInvisible;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetJokerHeadActive;
    /// <summary>
    /// Function: SetJokerHeadActive
    /// </summary>
    public unsafe virtual void SetJokerHeadActive(bool is_active)
    {
        if (__fn_SetJokerHeadActive?.IsValid != true) __fn_SetJokerHeadActive = this.FindFunction("SetJokerHeadActive", true);
        var funcManaged = __fn_SetJokerHeadActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitJokerHead;
    /// <summary>
    /// Function: InitJokerHead
    /// </summary>
    public unsafe virtual void InitJokerHead()
    {
        if (__fn_InitJokerHead?.IsValid != true) __fn_InitJokerHead = this.FindFunction("InitJokerHead", true);
        var funcManaged = __fn_InitJokerHead;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetBatarangPriority;
    /// <summary>
    /// Function: GetBatarangPriority
    /// </summary>
    public unsafe override float GetBatarangPriority()
    {
        if (__name_GetBatarangPriority.Index == 0) __name_GetBatarangPriority = new("GetBatarangPriority");
        var funcManaged = this.FindFunction(__name_GetBatarangPriority, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetVocalsLoaded;
    /// <summary>
    /// Function: SetVocalsLoaded
    /// </summary>
    public unsafe virtual void SetVocalsLoaded(bool bLoad)
    {
        if (__fn_SetVocalsLoaded?.IsValid != true) __fn_SetVocalsLoaded = this.FindFunction("SetVocalsLoaded", true);
        var funcManaged = __fn_SetVocalsLoaded;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLoad, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetRedEyesParameter;
    /// <summary>
    /// Function: SetRedEyesParameter
    /// </summary>
    public unsafe virtual void SetRedEyesParameter(float RedEyesParameter)
    {
        if (__name_SetRedEyesParameter.Index == 0) __name_SetRedEyesParameter = new("SetRedEyesParameter");
        var funcManaged = this.FindFunction(__name_SetRedEyesParameter, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RedEyesParameter, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Initialise;
    /// <summary>
    /// Function: Initialise
    /// </summary>
    public unsafe override void Initialise()
    {
        if (__name_Initialise.Index == 0) __name_Initialise = new("Initialise");
        var funcManaged = this.FindFunction(__name_Initialise, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: BatmanDialogueLines
    /// </summary>
    public enum BatmanDialogueLines : byte
    {
        BDL_FailedGlide = 0,
        BDL_DropFromFrozen = 1,
        BDL_HeadOnWarning = 2,
        BDL_RepeatTacticWarning = 3,
        BDL_BatmanSpottedWarning = 4,
        BDL_MAX = 5,
    }

    /// <summary>
    /// Enum: FreezeDialogueLines
    /// </summary>
    public enum FreezeDialogueLines : byte
    {
        FDL_SpotBatman = 0,
        FDL_HearBatman = 1,
        FDL_HearLineLauncher = 2,
        FDL_RecogniseSound = 3,
        FDL_FireSeekers = 4,
        FDL_FireFreezeBeam = 5,
        FDL_FireGrenadeDirect = 6,
        FDL_FireGrenadeBlind = 7,
        FDL_ReachedEndOfTrail = 8,
        FDL_FindFootprintTrail = 9,
        FDL_BatmanSmashedSculpture = 10,
        FDL_FreezeSmashedSculpture = 11,
        FDL_NoticedWalkingInCircles = 12,
        FDL_TauntWhenVisualContact = 13,
        FDL_TauntWithoutVisualContact = 14,
        FDL_FailedSilentTakedown = 15,
        FDL_FailedWeaponJamming = 16,
        FDL_TakedownReaction = 17,
        FDL_WeaponJammingReaction = 18,
        FDL_DisableDetectiveMode = 19,
        FDL_DisableGlideKick = 20,
        FDL_DestroyGeneric = 21,
        FDL_NeutraliseGeneric = 22,
        FDL_NeutraliseWindow = 23,
        FDL_NeverAgainTauntSilentTakedown = 24,
        FDL_NeverAgainTauntMagblast = 25,
        FDL_NeverAgainTauntLineLauncher = 26,
        FDL_NeverAgainTauntGeneric = 27,
        FDL_SeekerDestroyed = 28,
        FDL_SeekerFindsBatman = 29,
        FDL_MAX = 30,
    }

    /// <summary>
    /// Enum: FreezeSounds
    /// </summary>
    public enum FreezeSounds : byte
    {
        FS_RepelWarning = 0,
        FS_RepelActivated = 1,
        FS_FreezeBeam = 2,
        FS_GrenadeLaunch = 3,
        FS_SeekerLaunch = 4,
        FS_HeatTracking = 5,
        FS_MAX = 6,
    }

    /// <summary>
    /// Enum: FreezeLampState
    /// </summary>
    public enum FreezeLampState : byte
    {
        FLS_INITIAL = 0,
        FLS_OFF = 1,
        FLS_LASERS_ACTIVE = 2,
        FLS_VISUAL_CONTACT = 3,
        FLS_MOVING_BLIND = 4,
        FlS_MAX = 5,
    }

    /// <summary>
    /// Enum: MagneticBlastPhase
    /// </summary>
    public enum MagneticBlastPhase : byte
    {
        MBP_STRUGGLE = 0,
        MBP_FLY_BACKWARDS = 1,
        MBP_HIT_WALL_AND_FALL_FORWARDS = 2,
        MBP_MAX = 3,
    }

    /// <summary>
    /// Enum: SourceDirection
    /// </summary>
    public enum SourceDirection : byte
    {
        SD_Front = 0,
        SD_Right = 1,
        SD_Back = 2,
        SD_Left = 3,
        SD_MAX = 4,
    }

    /// <summary>
    /// StructProperty: CachedBeatdownFacing
    /// </summary>
    public unsafe ref System.Numerics.Vector3 CachedBeatdownFacing
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3600);

    /// <summary>
    /// ObjectProperty: Batman
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerController Batman
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 3612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3612); }
    }

    /// <summary>
    /// StructProperty: magnetic_blast_origin
    /// </summary>
    public unsafe ref System.Numerics.Vector3 magnetic_blast_origin
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3616);

    /// <summary>
    /// StructProperty: magnetic_blast_target
    /// </summary>
    public unsafe ref System.Numerics.Vector3 magnetic_blast_target
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3628);

    /// <summary>
    /// ByteProperty: magnetic_blast_phase
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnVillainFreeze.MagneticBlastPhase magnetic_blast_phase
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnVillainFreeze.MagneticBlastPhase>(Ptr + 3640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3640); }
    }

    /// <summary>
    /// ByteProperty: CurrentLampState
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnVillainFreeze.FreezeLampState CurrentLampState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnVillainFreeze.FreezeLampState>(Ptr + 3641); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3641); }
    }

    /// <summary>
    /// ByteProperty: MostRecentDialoguePlayed
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnVillainFreeze.FreezeDialogueLines MostRecentDialoguePlayed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnVillainFreeze.FreezeDialogueLines>(Ptr + 3642); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3642); }
    }

    /// <summary>
    /// ByteProperty: FlawedTacticToCommentOn
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnVillainFreeze.BatmanDialogueLines FlawedTacticToCommentOn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnVillainFreeze.BatmanDialogueLines>(Ptr + 3643); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3643); }
    }

    /// <summary>
    /// BoolProperty: bStartedFacingMagSource
    /// </summary>
    public unsafe bool bStartedFacingMagSource
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: MagBlastFlightIsLong
    /// </summary>
    public unsafe bool MagBlastFlightIsLong
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bBatmanHitByRepel
    /// </summary>
    public unsafe bool bBatmanHitByRepel
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bRepelSoundPlayed
    /// </summary>
    public unsafe bool bRepelSoundPlayed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bRepelIceEffectApplied
    /// </summary>
    public unsafe bool bRepelIceEffectApplied
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bIsLargeScaleRepel
    /// </summary>
    public unsafe bool bIsLargeScaleRepel
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bRoomFreezeExhaustActive
    /// </summary>
    public unsafe bool bRoomFreezeExhaustActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bSuitDamageActive
    /// </summary>
    public unsafe bool bSuitDamageActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bFootSparksActive
    /// </summary>
    public unsafe bool bFootSparksActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bInvulnerableShieldActive
    /// </summary>
    public unsafe bool bInvulnerableShieldActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bIsClearOnLeft
    /// </summary>
    public unsafe bool bIsClearOnLeft
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bIsClearOnRight
    /// </summary>
    public unsafe bool bIsClearOnRight
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bSuitLasersActive
    /// </summary>
    public unsafe bool bSuitLasersActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: TelemetryWarningActive
    /// </summary>
    public unsafe bool TelemetryWarningActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bFogIsChanging
    /// </summary>
    public unsafe bool bFogIsChanging
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bEmpActive
    /// </summary>
    public unsafe bool bEmpActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// BoolProperty: bJokerHeadActive
    /// </summary>
    public unsafe bool bJokerHeadActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3644); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3644); }
    }

    /// <summary>
    /// StructProperty: MagBlastFacingVector
    /// </summary>
    public unsafe ref System.Numerics.Vector3 MagBlastFacingVector
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3648);

    /// <summary>
    /// FloatProperty: MagBlastFlightSpeed
    /// </summary>
    public unsafe float MagBlastFlightSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3660); }
    }

    /// <summary>
    /// FloatProperty: MagBlastMinimumFlightTime
    /// </summary>
    public unsafe float MagBlastMinimumFlightTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3664); }
    }

    /// <summary>
    /// FloatProperty: MagBlastFlightDuration
    /// </summary>
    public unsafe float MagBlastFlightDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3668); }
    }

    /// <summary>
    /// StructProperty: vRepelLocation
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vRepelLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3672);

    /// <summary>
    /// FloatProperty: fRepelTimer
    /// </summary>
    public unsafe float fRepelTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3684); }
    }

    /// <summary>
    /// FloatProperty: fRepelDuration
    /// </summary>
    public unsafe float fRepelDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3688); }
    }

    /// <summary>
    /// FloatProperty: fRepelTimeToMax
    /// </summary>
    public unsafe float fRepelTimeToMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3692); }
    }

    /// <summary>
    /// FloatProperty: fRepelTriggerRadius
    /// </summary>
    public unsafe float fRepelTriggerRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3696); }
    }

    /// <summary>
    /// FloatProperty: fRepelMaxRadius
    /// </summary>
    public unsafe float fRepelMaxRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3700); }
    }

    /// <summary>
    /// FloatProperty: fRoomAttackRepelRadius
    /// </summary>
    public unsafe float fRoomAttackRepelRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3704); }
    }

    /// <summary>
    /// IntProperty: iPreviousBeatDownReaction
    /// </summary>
    public unsafe int iPreviousBeatDownReaction
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3708); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3708); }
    }

    /// <summary>
    /// ObjectProperty: Repel01
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem Repel01
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3712); }
    }

    /// <summary>
    /// ObjectProperty: EmpAttack
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem EmpAttack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3716); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3716); }
    }

    /// <summary>
    /// ObjectProperty: EmpEffect
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem EmpEffect
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3720); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3720); }
    }

    /// <summary>
    /// ComponentProperty: RoomFreezeEffect
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent RoomFreezeEffect
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3724); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3724); }
    }

    /// <summary>
    /// ComponentProperty: SuitDamageFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent SuitDamageFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3728); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3728); }
    }

    /// <summary>
    /// ComponentProperty: IceCrystalGeneratorFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent IceCrystalGeneratorFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3732); }
    }

    /// <summary>
    /// ComponentProperty: FootSparksLeftFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FootSparksLeftFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3736); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3736); }
    }

    /// <summary>
    /// ComponentProperty: FootSparksRightFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent FootSparksRightFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3740); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3740); }
    }

    /// <summary>
    /// ComponentProperty: InvulnerableShieldFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent InvulnerableShieldFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3744); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3744); }
    }

    /// <summary>
    /// ObjectProperty: GlassImpactFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem GlassImpactFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3748); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3748); }
    }

    /// <summary>
    /// ObjectProperty: GeneralImpactFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem GeneralImpactFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3752); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3752); }
    }

    /// <summary>
    /// StructProperty: ImpactScreenShake
    /// </summary>
    public unsafe ref BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct ImpactScreenShake
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct>(Ptr + 3756);

    /// <summary>
    /// ArrayProperty: SuitLasers
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RFreezeLaserEffect> SuitLasers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RFreezeLaserEffect>>(Ptr + 3900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3900); }
    }

    /// <summary>
    /// ComponentProperty: FreezeGun
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent FreezeGun
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 3912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3912); }
    }

    /// <summary>
    /// ObjectProperty: XRayMetalMaterial
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInterface XRayMetalMaterial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInterface>(Ptr + 3916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3916); }
    }

    /// <summary>
    /// ObjectProperty: XRayMetalMaterialMIC
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant XRayMetalMaterialMIC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3920); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3920); }
    }

    /// <summary>
    /// ObjectProperty: NormalGunMaterial
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInterface NormalGunMaterial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInterface>(Ptr + 3924); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3924); }
    }

    /// <summary>
    /// ObjectProperty: FreezeDomeMIC
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant FreezeDomeMIC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3928); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3928); }
    }

    /// <summary>
    /// ObjectProperty: BatmanCapeMaterialConstant
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant BatmanCapeMaterialConstant
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3932); }
    }

    /// <summary>
    /// ObjectProperty: BatmanDefaultCapeMaterial
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInterface BatmanDefaultCapeMaterial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInterface>(Ptr + 3936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3936); }
    }

    /// <summary>
    /// ArrayProperty: FreezeTakeDowns
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> FreezeTakeDowns
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 3940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3940); }
    }

    /// <summary>
    /// ObjectProperty: LegsMaterial
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant LegsMaterial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3952); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3952); }
    }

    /// <summary>
    /// ObjectProperty: TorsoMaterial
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant TorsoMaterial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3956); }
    }

    /// <summary>
    /// ObjectProperty: GlassMaterial
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant GlassMaterial
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3960); }
    }

    /// <summary>
    /// FloatProperty: fBrokenGlassLevel
    /// </summary>
    public unsafe float fBrokenGlassLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3964); }
    }

    /// <summary>
    /// FloatProperty: fCurrentSuitPulseFrequency
    /// </summary>
    public unsafe float fCurrentSuitPulseFrequency
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3968); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3968); }
    }

    /// <summary>
    /// FloatProperty: fSuitPulseTimeCounter
    /// </summary>
    public unsafe float fSuitPulseTimeCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3972); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3972); }
    }

    /// <summary>
    /// IntProperty: DroneKeepAliveCounter
    /// </summary>
    public unsafe int DroneKeepAliveCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3976); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3976); }
    }

    /// <summary>
    /// ArrayProperty: FreezeSoundEvents
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.AkEvent> FreezeSoundEvents
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.AkEvent>>(Ptr + 3980); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3980); }
    }

    /// <summary>
    /// ArrayProperty: FreezeSoundHandles
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.AkWwise.FAkSoundHandle> FreezeSoundHandles
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.AkWwise.FAkSoundHandle>>(Ptr + 3992); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3992); }
    }

    /// <summary>
    /// ObjectProperty: FreezeTelemetryWarningStart
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent FreezeTelemetryWarningStart
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 4004); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4004); }
    }

    /// <summary>
    /// ObjectProperty: FreezeTelemetryWarningStop
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent FreezeTelemetryWarningStop
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 4008); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4008); }
    }

    /// <summary>
    /// ArrayProperty: FreezeVocals
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.RDialogueLine> FreezeVocals
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.RDialogueLine>>(Ptr + 4012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4012); }
    }

    /// <summary>
    /// ArrayProperty: PlayedFreezeVocalsRecord
    /// </summary>
    public unsafe BmSDK.TArray<bool> PlayedFreezeVocalsRecord
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 4024); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4024); }
    }

    /// <summary>
    /// FloatProperty: MostRecentDialogueTimeStamp
    /// </summary>
    public unsafe float MostRecentDialogueTimeStamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4036); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4036); }
    }

    /// <summary>
    /// ArrayProperty: BatmanVocals
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.RDialogueLine> BatmanVocals
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.RDialogueLine>>(Ptr + 4040); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4040); }
    }

    /// <summary>
    /// ArrayProperty: PlayedBatmanVocalsRecord
    /// </summary>
    public unsafe BmSDK.TArray<bool> PlayedBatmanVocalsRecord
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 4052); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4052); }
    }

    /// <summary>
    /// ArrayProperty: FlawedTacticCounts
    /// </summary>
    public unsafe BmSDK.TArray<int> FlawedTacticCounts
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 4064); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4064); }
    }

    /// <summary>
    /// IntProperty: LaserTraceIndex
    /// </summary>
    public unsafe int LaserTraceIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4076); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4076); }
    }

    /// <summary>
    /// FloatProperty: FailedGlideInitialZ
    /// </summary>
    public unsafe float FailedGlideInitialZ
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4080); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4080); }
    }

    /// <summary>
    /// ArrayProperty: VariableFogVolumes
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RVariableFogVolume> VariableFogVolumes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RVariableFogVolume>>(Ptr + 4084); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4084); }
    }

    /// <summary>
    /// FloatProperty: fFogTimer
    /// </summary>
    public unsafe float fFogTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4096); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4096); }
    }

    /// <summary>
    /// FloatProperty: fCurrentFogLevel
    /// </summary>
    public unsafe float fCurrentFogLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4100); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4100); }
    }

    /// <summary>
    /// FloatProperty: fTargetFogLevel
    /// </summary>
    public unsafe float fTargetFogLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4104); }
    }

    /// <summary>
    /// FloatProperty: fFogChangeDuration
    /// </summary>
    public unsafe float fFogChangeDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4108); }
    }

    /// <summary>
    /// FloatProperty: fFogChangeSpeed
    /// </summary>
    public unsafe float fFogChangeSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4112); }
    }

    /// <summary>
    /// ObjectProperty: JammerMovieInstance
    /// </summary>
    public unsafe BmSDK.GFxUI.SwfMovie JammerMovieInstance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(Ptr + 4116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4116); }
    }

    /// <summary>
    /// ArrayProperty: ElectricalDevices
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RFreezeEnvironmentElectricalDevice> ElectricalDevices
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RFreezeEnvironmentElectricalDevice>>(Ptr + 4120); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4120); }
    }

    /// <summary>
    /// FloatProperty: fEmpEffectRadiusSpeed
    /// </summary>
    public unsafe float fEmpEffectRadiusSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4132); }
    }

    /// <summary>
    /// FloatProperty: fEmpEffectCurrentRadius
    /// </summary>
    public unsafe float fEmpEffectCurrentRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4136); }
    }

    /// <summary>
    /// FloatProperty: fBatmanDistanceForEmp
    /// </summary>
    public unsafe float fBatmanDistanceForEmp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4140); }
    }

    /// <summary>
    /// ObjectProperty: FreezeRagingBeatdownMove
    /// </summary>
    public unsafe BmSDK.BmGame.RSpecialMoveConfigConfigurable FreezeRagingBeatdownMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveConfigConfigurable>(Ptr + 4144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4144); }
    }

    /// <summary>
    /// ComponentProperty: JokerHead
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent JokerHead
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 4148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4148); }
    }

    /// <summary>
    /// FloatProperty: fJokerHeadScale
    /// </summary>
    public unsafe float fJokerHeadScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4152); }
    }

    /// <summary>
    /// IntProperty: NumberOfDamagingBlastsThisSalvo
    /// </summary>
    public unsafe int NumberOfDamagingBlastsThisSalvo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4156); }
    }

    /// <summary>
    /// ObjectProperty: JammerGadgetMuzzleFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem JammerGadgetMuzzleFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 4160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4160); }
    }

    /// <summary>
    /// ObjectProperty: MovingBitsAnimation
    /// </summary>
    public unsafe BmSDK.Engine.AnimSequence MovingBitsAnimation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSequence>(Ptr + 4164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4164); }
    }

    /// <summary>
    /// FloatProperty: MovingBitsTimer
    /// </summary>
    public unsafe float MovingBitsTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4168); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4168); }
    }

    /// <summary>
    /// FloatProperty: MovingBitsPeriod
    /// </summary>
    public unsafe float MovingBitsPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4172); }
    }

    /// <summary>
    /// ArrayProperty: SpecialReverseChokeLocations
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> SpecialReverseChokeLocations
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 4176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4176); }
    }
}
