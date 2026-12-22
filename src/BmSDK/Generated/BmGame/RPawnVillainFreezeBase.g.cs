#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RPawnVillainFreezeBase<br/>
/// (size = 3600)
/// (flags = 144703670)
/// </summary>
public partial class RPawnVillainFreezeBase : BmSDK.BmGame.RPawnVillain, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RPawnVillainFreezeBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnVillainFreezeBase.
    /// </summary>
    public static RPawnVillainFreezeBase DefaultObject => (RPawnVillainFreezeBase)StaticClass().DefaultObject;

    internal RPawnVillainFreezeBase() { }

    /// <summary>
    /// Constructs a new RPawnVillainFreezeBase
    /// </summary>
    public RPawnVillainFreezeBase(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnVillainFreezeBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreezeBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreezeBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreezeBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreezeBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreezeBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreezeBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreezeBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnVillainFreezeBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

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
    public unsafe virtual bool ShouldAutoClimbAfterGrapple(System.Numerics.Vector3 ClimbLocation)
    {
        if (__name_ShouldAutoClimbAfterGrapple.Index == 0) __name_ShouldAutoClimbAfterGrapple = new("ShouldAutoClimbAfterGrapple");
        var funcManaged = this.FindFunction(__name_ShouldAutoClimbAfterGrapple, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClimbLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_CanOpenBackScreen;
    /// <summary>
    /// Function: CanOpenBackScreen
    /// </summary>
    public unsafe virtual bool CanOpenBackScreen()
    {
        if (__name_CanOpenBackScreen.Index == 0) __name_CanOpenBackScreen = new("CanOpenBackScreen");
        var funcManaged = this.FindFunction(__name_CanOpenBackScreen, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_HitByFreezeCluster;
    /// <summary>
    /// Function: HitByFreezeCluster
    /// </summary>
    public unsafe virtual void HitByFreezeCluster(System.Numerics.Vector3 ClusterLocation)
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
    public unsafe virtual void HitByFreezeBlast()
    {
        if (__name_HitByFreezeBlast.Index == 0) __name_HitByFreezeBlast = new("HitByFreezeBlast");
        var funcManaged = this.FindFunction(__name_HitByFreezeBlast, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HitByJammerGadgetCharge;
    /// <summary>
    /// Function: HitByJammerGadgetCharge
    /// </summary>
    public unsafe virtual void HitByJammerGadgetCharge()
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
    public unsafe virtual bool IsVulnerableToJammerGadget()
    {
        if (__name_IsVulnerableToJammerGadget.Index == 0) __name_IsVulnerableToJammerGadget = new("IsVulnerableToJammerGadget");
        var funcManaged = this.FindFunction(__name_IsVulnerableToJammerGadget, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsVulnerableToBossStrike;
    /// <summary>
    /// Function: IsVulnerableToBossStrike
    /// </summary>
    public unsafe virtual bool IsVulnerableToBossStrike()
    {
        if (__name_IsVulnerableToBossStrike.Index == 0) __name_IsVulnerableToBossStrike = new("IsVulnerableToBossStrike");
        var funcManaged = this.FindFunction(__name_IsVulnerableToBossStrike, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetMagneticBlastDuration;
    /// <summary>
    /// Function: GetMagneticBlastDuration
    /// </summary>
    public unsafe virtual float GetMagneticBlastDuration()
    {
        if (__name_GetMagneticBlastDuration.Index == 0) __name_GetMagneticBlastDuration = new("GetMagneticBlastDuration");
        var funcManaged = this.FindFunction(__name_GetMagneticBlastDuration, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_TickMagneticBlast;
    /// <summary>
    /// Function: TickMagneticBlast
    /// </summary>
    public unsafe virtual void TickMagneticBlast(float DeltaTime)
    {
        if (__name_TickMagneticBlast.Index == 0) __name_TickMagneticBlast = new("TickMagneticBlast");
        var funcManaged = this.FindFunction(__name_TickMagneticBlast, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoMagneticBlastAttract;
    /// <summary>
    /// Function: DoMagneticBlastAttract
    /// </summary>
    public unsafe virtual void DoMagneticBlastAttract(System.Numerics.Vector3 magnet_source, BmSDK.Rotator wall_normal)
    {
        if (__name_DoMagneticBlastAttract.Index == 0) __name_DoMagneticBlastAttract = new("DoMagneticBlastAttract");
        var funcManaged = this.FindFunction(__name_DoMagneticBlastAttract, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(magnet_source, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(wall_normal, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RespondToLineLauncher;
    /// <summary>
    /// Function: RespondToLineLauncher
    /// </summary>
    public unsafe virtual void RespondToLineLauncher(System.Numerics.Vector3 batmans_position, bool be_knocked_down)
    {
        if (__name_RespondToLineLauncher.Index == 0) __name_RespondToLineLauncher = new("RespondToLineLauncher");
        var funcManaged = this.FindFunction(__name_RespondToLineLauncher, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(batmans_position, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(be_knocked_down, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AdjustGlideKickZ;
    /// <summary>
    /// Function: AdjustGlideKickZ
    /// </summary>
    public unsafe override float AdjustGlideKickZ()
    {
        if (__name_AdjustGlideKickZ.Index == 0) __name_AdjustGlideKickZ = new("AdjustGlideKickZ");
        var funcManaged = this.FindFunction(__name_AdjustGlideKickZ, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_KickedByBatman;
    /// <summary>
    /// Function: KickedByBatman
    /// </summary>
    public unsafe virtual void KickedByBatman(System.Numerics.Vector3 batman_origin)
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
    public unsafe virtual void HitWithGooMineEnhanced(System.Numerics.Vector3 goo_origin, bool is_glass)
    {
        if (__name_HitWithGooMineEnhanced.Index == 0) __name_HitWithGooMineEnhanced = new("HitWithGooMineEnhanced");
        var funcManaged = this.FindFunction(__name_HitWithGooMineEnhanced, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(goo_origin, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_glass, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StunPush;
    /// <summary>
    /// Function: StunPush
    /// </summary>
    public unsafe virtual bool StunPush(System.Numerics.Vector3 goo_origin, float OrientationProportion = default)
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
    public unsafe virtual bool StunPull(System.Numerics.Vector3 harpoon_origin)
    {
        if (__name_StunPull.Index == 0) __name_StunPull = new("StunPull");
        var funcManaged = this.FindFunction(__name_StunPull, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(harpoon_origin, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_SuspendBehaviour;
    /// <summary>
    /// Function: SuspendBehaviour
    /// </summary>
    public unsafe virtual void SuspendBehaviour(bool OnlyIfNoVisualContact = default)
    {
        if (__name_SuspendBehaviour.Index == 0) __name_SuspendBehaviour = new("SuspendBehaviour");
        var funcManaged = this.FindFunction(__name_SuspendBehaviour, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OnlyIfNoVisualContact, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_LineLauncherSuspendBehaviour;
    /// <summary>
    /// Function: LineLauncherSuspendBehaviour
    /// </summary>
    public unsafe virtual void LineLauncherSuspendBehaviour(bool OnlyIfNoVisualContact = default)
    {
        if (__name_LineLauncherSuspendBehaviour.Index == 0) __name_LineLauncherSuspendBehaviour = new("LineLauncherSuspendBehaviour");
        var funcManaged = this.FindFunction(__name_LineLauncherSuspendBehaviour, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OnlyIfNoVisualContact, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Electrify;
    /// <summary>
    /// Function: Electrify
    /// </summary>
    public unsafe virtual void Electrify()
    {
        if (__name_Electrify.Index == 0) __name_Electrify = new("Electrify");
        var funcManaged = this.FindFunction(__name_Electrify, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanBeKnockedDown;
    /// <summary>
    /// Function: CanBeKnockedDown
    /// </summary>
    public unsafe virtual bool CanBeKnockedDown(BmSDK.FString takedown = default)
    {
        if (__name_CanBeKnockedDown.Index == 0) __name_CanBeKnockedDown = new("CanBeKnockedDown");
        var funcManaged = this.FindFunction(__name_CanBeKnockedDown, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(takedown, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_ShouldStopControllableBatarang;
    /// <summary>
    /// Function: ShouldStopControllableBatarang
    /// </summary>
    public unsafe override bool ShouldStopControllableBatarang()
    {
        if (__name_ShouldStopControllableBatarang.Index == 0) __name_ShouldStopControllableBatarang = new("ShouldStopControllableBatarang");
        var funcManaged = this.FindFunction(__name_ShouldStopControllableBatarang, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_BatmanEntersVent;
    /// <summary>
    /// Function: BatmanEntersVent
    /// </summary>
    public unsafe virtual void BatmanEntersVent()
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
    public unsafe virtual void AlertToBrokenGlassSound(System.Numerics.Vector3 BreakageLocation)
    {
        if (__name_AlertToBrokenGlassSound.Index == 0) __name_AlertToBrokenGlassSound = new("AlertToBrokenGlassSound");
        var funcManaged = this.FindFunction(__name_AlertToBrokenGlassSound, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BreakageLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerDropFromIcyLedge;
    /// <summary>
    /// Function: TriggerDropFromIcyLedge
    /// </summary>
    public unsafe virtual void TriggerDropFromIcyLedge()
    {
        if (__name_TriggerDropFromIcyLedge.Index == 0) __name_TriggerDropFromIcyLedge = new("TriggerDropFromIcyLedge");
        var funcManaged = this.FindFunction(__name_TriggerDropFromIcyLedge, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerFailedGlideMove;
    /// <summary>
    /// Function: TriggerFailedGlideMove
    /// </summary>
    public unsafe virtual void TriggerFailedGlideMove(BmSDK.BmGame.RPlayerController RPC, BmSDK.BmGame.RPawnPlayer.FEnvironmentSpecialMoveLocator Loc)
    {
        if (__name_TriggerFailedGlideMove.Index == 0) __name_TriggerFailedGlideMove = new("TriggerFailedGlideMove");
        var funcManaged = this.FindFunction(__name_TriggerFailedGlideMove, false);
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RPC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Initialise;
    /// <summary>
    /// Function: Initialise
    /// </summary>
    public unsafe virtual void Initialise()
    {
        if (__name_Initialise.Index == 0) __name_Initialise = new("Initialise");
        var funcManaged = this.FindFunction(__name_Initialise, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// IntProperty: iHitsLanded
    /// </summary>
    public unsafe int iHitsLanded
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3560); }
    }

    /// <summary>
    /// BoolProperty: bRepelAttackActive
    /// </summary>
    public unsafe bool bRepelAttackActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3564) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3564); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3564); }
    }

    /// <summary>
    /// BoolProperty: bRearRepelActive
    /// </summary>
    public unsafe bool bRearRepelActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3564) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3564); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3564); }
    }

    /// <summary>
    /// StrProperty: sMostRecentTakedownQuery
    /// </summary>
    public unsafe BmSDK.FString sMostRecentTakedownQuery
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 3568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3568); }
    }

    /// <summary>
    /// IntProperty: iInitialHealth
    /// </summary>
    public unsafe int iInitialHealth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3580); }
    }

    /// <summary>
    /// IntProperty: StrikesBeforeFinal
    /// </summary>
    public unsafe int StrikesBeforeFinal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3584); }
    }

    /// <summary>
    /// ObjectProperty: FreezeGlideKickMove
    /// </summary>
    public unsafe BmSDK.BmGame.RSpecialMoveConfig FreezeGlideKickMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveConfig>(Ptr + 3588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3588); }
    }

    /// <summary>
    /// ObjectProperty: FreezeFailedGlideMove
    /// </summary>
    public unsafe BmSDK.BmGame.RSpecialMoveConfig FreezeFailedGlideMove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSpecialMoveConfig>(Ptr + 3592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3592); }
    }

    /// <summary>
    /// FloatProperty: MagneticSurfaceRecoveryTime
    /// </summary>
    public unsafe float MagneticSurfaceRecoveryTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3596); }
    }
}
