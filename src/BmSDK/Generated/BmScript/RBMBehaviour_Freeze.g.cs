#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RBMBehaviour_Freeze<br/>
/// (size = 1072)
/// (flags = 8210)
/// </summary>
public partial class RBMBehaviour_Freeze : BmSDK.BmGame.RBMBehaviour, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RBMBehaviour_Freeze", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RBMBehaviour_Freeze.
    /// </summary>
    public static RBMBehaviour_Freeze DefaultObject => (RBMBehaviour_Freeze)StaticClass().DefaultObject;

    internal RBMBehaviour_Freeze() { }

    /// <summary>
    /// Constructs a new RBMBehaviour_Freeze
    /// </summary>
    public RBMBehaviour_Freeze(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RBMBehaviour_Freeze Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RBMBehaviour_Freeze(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_Freeze>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_Freeze>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_Freeze>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_Freeze>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_Freeze>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_Freeze>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_Freeze>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_Freeze>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    /// <summary>
    /// Function: GetObjClassVersion
    /// </summary>
    public unsafe static int GetObjClassVersion()
    {
        var funcManaged = StaticClass().DefaultObject.FindFunction("GetObjClassVersion", true);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: RandomSoakDestination
    /// </summary>
    public unsafe virtual void RandomSoakDestination()
    {
        var funcManaged = this.FindFunction("RandomSoakDestination", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ChangeToMovementPose
    /// </summary>
    public unsafe virtual void ChangeToMovementPose()
    {
        var funcManaged = this.FindFunction("ChangeToMovementPose", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IsInRangeForBlast
    /// </summary>
    public unsafe virtual bool IsInRangeForBlast()
    {
        var funcManaged = this.FindFunction("IsInRangeForBlast", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: TickAttackPointSearch
    /// </summary>
    public unsafe virtual void TickAttackPointSearch()
    {
        var funcManaged = this.FindFunction("TickAttackPointSearch", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StartAttackPointSearch
    /// </summary>
    public unsafe virtual void StartAttackPointSearch(System.Numerics.Vector3 StartingLocation, float SearchRadius)
    {
        var funcManaged = this.FindFunction("StartAttackPointSearch", false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartingLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SearchRadius, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: InitialiseAttackPointSearch
    /// </summary>
    public unsafe virtual void InitialiseAttackPointSearch(System.Numerics.Vector3 StartingLocation, float StartingRadius, float RadiusRange, bool AlternatePlusMinus, int NumIncrements)
    {
        var funcManaged = this.FindFunction("InitialiseAttackPointSearch", false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartingLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartingRadius, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RadiusRange, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AlternatePlusMinus, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumIncrements, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CancelAttackPointSearch
    /// </summary>
    public unsafe virtual void CancelAttackPointSearch()
    {
        var funcManaged = this.FindFunction("CancelAttackPointSearch", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TriggerRepel
    /// </summary>
    public unsafe virtual void TriggerRepel()
    {
        var funcManaged = this.FindFunction("TriggerRepel", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StartRepelCountDown
    /// </summary>
    public unsafe virtual void StartRepelCountDown()
    {
        var funcManaged = this.FindFunction("StartRepelCountDown", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetRepelAlertActive
    /// </summary>
    public unsafe virtual void SetRepelAlertActive(bool is_active)
    {
        var funcManaged = this.FindFunction("SetRepelAlertActive", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_active, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: DoRepelAttack
    /// </summary>
    public unsafe virtual void DoRepelAttack(bool large_scale)
    {
        var funcManaged = this.FindFunction("DoRepelAttack", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(large_scale, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: AttemptWeaponFire
    /// </summary>
    public unsafe virtual void AttemptWeaponFire(BmSDK.BmScript.RBMBehaviour_Freeze.FreezeWeapon ChosenWeapon)
    {
        var funcManaged = this.FindFunction("AttemptWeaponFire", false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChosenWeapon, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IsAppropriateToFireGrenadeSpread
    /// </summary>
    public unsafe virtual bool IsAppropriateToFireGrenadeSpread()
    {
        var funcManaged = this.FindFunction("IsAppropriateToFireGrenadeSpread", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: IsWeaponUsable
    /// </summary>
    public unsafe virtual bool IsWeaponUsable(BmSDK.BmScript.RBMBehaviour_Freeze.FreezeWeapon ChosenWeapon)
    {
        var funcManaged = this.FindFunction("IsWeaponUsable", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChosenWeapon, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: CouldBatmanHaveMovedThisFarThisQuickly
    /// </summary>
    public unsafe virtual bool CouldBatmanHaveMovedThisFarThisQuickly(System.Numerics.Vector3 QuestionLocation)
    {
        var funcManaged = this.FindFunction("CouldBatmanHaveMovedThisFarThisQuickly", false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(QuestionLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: AlertToBrokenGlassSound
    /// </summary>
    public unsafe virtual void AlertToBrokenGlassSound(System.Numerics.Vector3 BreakageLocation)
    {
        var funcManaged = this.FindFunction("AlertToBrokenGlassSound", false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BreakageLocation, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: UpdateEstimatedWeaponTimestamp
    /// </summary>
    public unsafe virtual void UpdateEstimatedWeaponTimestamp(float new_estimate)
    {
        var funcManaged = this.FindFunction("UpdateEstimatedWeaponTimestamp", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_estimate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: NotifyNoraStatueDestroyed
    /// </summary>
    public unsafe virtual void NotifyNoraStatueDestroyed(bool bDestroyedByFreeze, System.Numerics.Vector3 StatueLocation)
    {
        var funcManaged = this.FindFunction("NotifyNoraStatueDestroyed", false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDestroyedByFreeze, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StatueLocation, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: NotifyDroneFoundBatman
    /// </summary>
    public unsafe virtual void NotifyDroneFoundBatman(bool bWasDestroyed)
    {
        var funcManaged = this.FindFunction("NotifyDroneFoundBatman", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasDestroyed, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: NotifyBatmanEntersOrLeavesHighBoxVolume
    /// </summary>
    public unsafe virtual void NotifyBatmanEntersOrLeavesHighBoxVolume(bool is_entering)
    {
        var funcManaged = this.FindFunction("NotifyBatmanEntersOrLeavesHighBoxVolume", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_entering, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IsDirectionWithinMovementCone
    /// </summary>
    public unsafe virtual bool IsDirectionWithinMovementCone(System.Numerics.Vector3 the_direction)
    {
        var funcManaged = this.FindFunction("IsDirectionWithinMovementCone", false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_direction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: FreezeFollowPath
    /// </summary>
    public unsafe virtual void FreezeFollowPath()
    {
        var funcManaged = this.FindFunction("FreezeFollowPath", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TickNavigationStrategy
    /// </summary>
    public unsafe virtual void TickNavigationStrategy(float DeltaTime)
    {
        var funcManaged = this.FindFunction("TickNavigationStrategy", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ShouldRerouteToFootPrint
    /// </summary>
    public unsafe virtual bool ShouldRerouteToFootPrint(out int youngest_footprint)
    {
        var funcManaged = this.FindFunction("ShouldRerouteToFootPrint", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        youngest_footprint = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: ReachedEndOfPath
    /// </summary>
    public unsafe virtual bool ReachedEndOfPath()
    {
        var funcManaged = this.FindFunction("ReachedEndOfPath", false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: IsFacingTarget
    /// </summary>
    public unsafe virtual bool IsFacingTarget(System.Numerics.Vector3 the_target_position)
    {
        var funcManaged = this.FindFunction("IsFacingTarget", false);
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_target_position, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: IsOutside
    /// </summary>
    public unsafe virtual bool IsOutside()
    {
        var funcManaged = this.FindFunction("IsOutside", false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: SetNavigationStrategyPaused
    /// </summary>
    public unsafe virtual void SetNavigationStrategyPaused(bool Paused)
    {
        var funcManaged = this.FindFunction("SetNavigationStrategyPaused", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Paused, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ArrestMovement
    /// </summary>
    public unsafe virtual void ArrestMovement()
    {
        var funcManaged = this.FindFunction("ArrestMovement", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetNavigationStrategy
    /// </summary>
    public unsafe virtual void SetNavigationStrategy(BmSDK.BmScript.RBMBehaviour_Freeze.NavigationStrategy NewStrategy)
    {
        var funcManaged = this.FindFunction("SetNavigationStrategy", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewStrategy, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RefreshLampState
    /// </summary>
    public unsafe virtual void RefreshLampState()
    {
        var funcManaged = this.FindFunction("RefreshLampState", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: DoEnvNeutMove
    /// </summary>
    public unsafe virtual void DoEnvNeutMove()
    {
        var funcManaged = this.FindFunction("DoEnvNeutMove", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CheckOutstandingTaunts
    /// </summary>
    public unsafe virtual void CheckOutstandingTaunts()
    {
        var funcManaged = this.FindFunction("CheckOutstandingTaunts", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CheckForNearbyNeutralisableEnvironment
    /// </summary>
    public unsafe virtual bool CheckForNearbyNeutralisableEnvironment()
    {
        var funcManaged = this.FindFunction("CheckForNearbyNeutralisableEnvironment", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: PlayOneTimeTauntForStrategy
    /// </summary>
    public unsafe virtual bool PlayOneTimeTauntForStrategy(BmSDK.BmScript.RBMBehaviour_Freeze.EnvNeutStrategy taunt_strategy)
    {
        var funcManaged = this.FindFunction("PlayOneTimeTauntForStrategy", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(taunt_strategy, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: AcquireClosestEnvTarget
    /// </summary>
    public unsafe virtual bool AcquireClosestEnvTarget()
    {
        var funcManaged = this.FindFunction("AcquireClosestEnvTarget", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: AcquireEnvNeutTargetOfClass
    /// </summary>
    public unsafe virtual bool AcquireEnvNeutTargetOfClass(BmSDK.BmScript.RBMBehaviour_Freeze.EnvNeutStrategy test_strategy, BmSDK.Class EnvTargetClass)
    {
        var funcManaged = this.FindFunction("AcquireEnvNeutTargetOfClass", false);
        byte* paramsPtr = stackalloc byte[21];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(test_strategy, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EnvTargetClass, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    /// <summary>
    /// Function: IsEnvNeutTargetInViewAndRange
    /// </summary>
    public unsafe virtual bool IsEnvNeutTargetInViewAndRange(BmSDK.BmScript.RFreezeEnvironmentTarget the_target)
    {
        var funcManaged = this.FindFunction("IsEnvNeutTargetInViewAndRange", false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_target, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: WouldHaveClearShotToPosition
    /// </summary>
    public unsafe virtual bool WouldHaveClearShotToPosition(System.Numerics.Vector3 target_position)
    {
        var funcManaged = this.FindFunction("WouldHaveClearShotToPosition", false);
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(target_position, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: UpdateEnvNeutListForLastTakedown
    /// </summary>
    public unsafe virtual void UpdateEnvNeutListForLastTakedown()
    {
        var funcManaged = this.FindFunction("UpdateEnvNeutListForLastTakedown", false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: AcquireEnvironmentTargets
    /// </summary>
    public unsafe virtual void AcquireEnvironmentTargets()
    {
        var funcManaged = this.FindFunction("AcquireEnvironmentTargets", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StartFreezeBeamSound
    /// </summary>
    public unsafe virtual void StartFreezeBeamSound()
    {
        var funcManaged = this.FindFunction("StartFreezeBeamSound", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StopFreezeBeamSound
    /// </summary>
    public unsafe virtual void StopFreezeBeamSound()
    {
        var funcManaged = this.FindFunction("StopFreezeBeamSound", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetAimingEnabled
    /// </summary>
    public unsafe virtual void SetAimingEnabled(bool Enabled)
    {
        var funcManaged = this.FindFunction("SetAimingEnabled", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Enabled, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: AimAtOtherTarget
    /// </summary>
    public unsafe virtual void AimAtOtherTarget(System.Numerics.Vector3 target_location)
    {
        var funcManaged = this.FindFunction("AimAtOtherTarget", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(target_location, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: UpdateAiming
    /// </summary>
    public unsafe virtual void UpdateAiming()
    {
        var funcManaged = this.FindFunction("UpdateAiming", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RefreshVisualContactWhileKnockedDown
    /// </summary>
    public unsafe virtual void RefreshVisualContactWhileKnockedDown(float DeltaTime)
    {
        var funcManaged = this.FindFunction("RefreshVisualContactWhileKnockedDown", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetHudDisplayString
    /// </summary>
    public unsafe virtual void SetHudDisplayString(BmSDK.FString ColourMode, BmSDK.FString new_message)
    {
        var funcManaged = this.FindFunction("SetHudDisplayString", false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ColourMode, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_message, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RefreshHudDisplayAuto
    /// </summary>
    public unsafe virtual void RefreshHudDisplayAuto()
    {
        var funcManaged = this.FindFunction("RefreshHudDisplayAuto", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: BackscreenDownloadFinished
    /// </summary>
    public unsafe virtual void BackscreenDownloadFinished()
    {
        var funcManaged = this.FindFunction("BackscreenDownloadFinished", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ShowBackscreenDownload
    /// </summary>
    public unsafe virtual void ShowBackscreenDownload()
    {
        var funcManaged = this.FindFunction("ShowBackscreenDownload", false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SuggestBackScreen
    /// </summary>
    public unsafe virtual void SuggestBackScreen(bool bSuggest)
    {
        var funcManaged = this.FindFunction("SuggestBackScreen", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSuggest, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ResetSuggestBackScreenTimeStamp
    /// </summary>
    public unsafe virtual void ResetSuggestBackScreenTimeStamp()
    {
        var funcManaged = this.FindFunction("ResetSuggestBackScreenTimeStamp", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RefreshVisualContact
    /// </summary>
    public unsafe virtual void RefreshVisualContact(float DeltaTime)
    {
        var funcManaged = this.FindFunction("RefreshVisualContact", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: UpdateBatmanVelocityVector
    /// </summary>
    public unsafe virtual void UpdateBatmanVelocityVector(float DeltaTime)
    {
        var funcManaged = this.FindFunction("UpdateBatmanVelocityVector", false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveTowardsVector
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 MoveTowardsVector(System.Numerics.Vector3 current_vector, System.Numerics.Vector3 new_vector, float travel_distance)
    {
        var funcManaged = this.FindFunction("MoveTowardsVector", false);
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(current_vector, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_vector, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(travel_distance, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 28);
    }

    /// <summary>
    /// Function: GainedVisualContact
    /// </summary>
    public unsafe virtual void GainedVisualContact()
    {
        var funcManaged = this.FindFunction("GainedVisualContact", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ResetFiringBlindLimitAuto
    /// </summary>
    public unsafe virtual void ResetFiringBlindLimitAuto()
    {
        var funcManaged = this.FindFunction("ResetFiringBlindLimitAuto", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: AlertToBatmansPosition
    /// </summary>
    public unsafe virtual void AlertToBatmansPosition()
    {
        var funcManaged = this.FindFunction("AlertToBatmansPosition", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: AlertToGadgetNoise
    /// </summary>
    public unsafe virtual void AlertToGadgetNoise()
    {
        var funcManaged = this.FindFunction("AlertToGadgetNoise", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: GadgetNoise
    /// </summary>
    public unsafe override void GadgetNoise(System.Numerics.Vector3 HitLoc)
    {
        var funcManaged = this.FindFunction("GadgetNoise", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLoc, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: EstimateBatmanPositionAssumingVelocityOf
    /// </summary>
    public unsafe virtual bool EstimateBatmanPositionAssumingVelocityOf(System.Numerics.Vector3 BatmanVelocity)
    {
        var funcManaged = this.FindFunction("EstimateBatmanPositionAssumingVelocityOf", false);
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BatmanVelocity, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: EstimateBatmanPositionWhenLosingSight
    /// </summary>
    public unsafe virtual void EstimateBatmanPositionWhenLosingSight()
    {
        var funcManaged = this.FindFunction("EstimateBatmanPositionWhenLosingSight", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: LostVisualContact
    /// </summary>
    public unsafe virtual void LostVisualContact()
    {
        var funcManaged = this.FindFunction("LostVisualContact", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IsBatmanEnteringTunnel
    /// </summary>
    public unsafe virtual bool IsBatmanEnteringTunnel()
    {
        var funcManaged = this.FindFunction("IsBatmanEnteringTunnel", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: BatmanEntersVent
    /// </summary>
    public unsafe virtual void BatmanEntersVent()
    {
        var funcManaged = this.FindFunction("BatmanEntersVent", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: RefreshLastKnownPosition
    /// </summary>
    public unsafe virtual void RefreshLastKnownPosition()
    {
        var funcManaged = this.FindFunction("RefreshLastKnownPosition", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: HasBatmanStrayedTooFar
    /// </summary>
    public unsafe virtual bool HasBatmanStrayedTooFar()
    {
        var funcManaged = this.FindFunction("HasBatmanStrayedTooFar", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: IsWithinRange
    /// </summary>
    public unsafe virtual bool IsWithinRange(float TargetRange)
    {
        var funcManaged = this.FindFunction("IsWithinRange", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetRange, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: SearchFailed
    /// </summary>
    public unsafe virtual void SearchFailed()
    {
        var funcManaged = this.FindFunction("SearchFailed", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TargetSearchCompleted
    /// </summary>
    public unsafe virtual void TargetSearchCompleted()
    {
        var funcManaged = this.FindFunction("TargetSearchCompleted", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveToAttackLocation
    /// </summary>
    public unsafe virtual void MoveToAttackLocation()
    {
        var funcManaged = this.FindFunction("MoveToAttackLocation", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveToAttackPointNearTargetLocation
    /// </summary>
    public unsafe virtual void MoveToAttackPointNearTargetLocation()
    {
        var funcManaged = this.FindFunction("MoveToAttackPointNearTargetLocation", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SearchForNearLocation
    /// </summary>
    public unsafe virtual void SearchForNearLocation(int ZeroToThree)
    {
        var funcManaged = this.FindFunction("SearchForNearLocation", false);
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ZeroToThree, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveNearToTargetLocation
    /// </summary>
    public unsafe virtual void MoveNearToTargetLocation()
    {
        var funcManaged = this.FindFunction("MoveNearToTargetLocation", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveToCommon
    /// </summary>
    public unsafe virtual void MoveToCommon(System.Numerics.Vector3 Destination)
    {
        var funcManaged = this.FindFunction("MoveToCommon", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Destination, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveToTargetLocation
    /// </summary>
    public unsafe virtual void MoveToTargetLocation()
    {
        var funcManaged = this.FindFunction("MoveToTargetLocation", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveOutside
    /// </summary>
    public unsafe virtual void MoveOutside()
    {
        var funcManaged = this.FindFunction("MoveOutside", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: GetCentreOfRoom
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetCentreOfRoom()
    {
        var funcManaged = this.FindFunction("GetCentreOfRoom", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: MoveToAttackBatman
    /// </summary>
    public unsafe virtual void MoveToAttackBatman()
    {
        var funcManaged = this.FindFunction("MoveToAttackBatman", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveToLastKnownPosition
    /// </summary>
    public unsafe virtual void MoveToLastKnownPosition()
    {
        var funcManaged = this.FindFunction("MoveToLastKnownPosition", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: MoveToFootprint
    /// </summary>
    public unsafe virtual void MoveToFootprint(int footprint_index)
    {
        var funcManaged = this.FindFunction("MoveToFootprint", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StartMagneticBlastAttract
    /// </summary>
    public unsafe virtual bool StartMagneticBlastAttract()
    {
        var funcManaged = this.FindFunction("StartMagneticBlastAttract", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: Stun
    /// </summary>
    public unsafe virtual bool Stun()
    {
        var funcManaged = this.FindFunction("Stun", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: KnockDown
    /// </summary>
    public unsafe virtual bool KnockDown(bool AutoUpdateTelemetry = default)
    {
        var funcManaged = this.FindFunction("KnockDown", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AutoUpdateTelemetry, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: CanBeStunned
    /// </summary>
    public unsafe virtual bool CanBeStunned()
    {
        var funcManaged = this.FindFunction("CanBeStunned", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: CanBeKnockedDownByPowerTakedown
    /// </summary>
    public unsafe virtual bool CanBeKnockedDownByPowerTakedown()
    {
        var funcManaged = this.FindFunction("CanBeKnockedDownByPowerTakedown", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: CanBeKnockedDown
    /// </summary>
    public unsafe virtual bool CanBeKnockedDown(BmSDK.FString takedown = default)
    {
        var funcManaged = this.FindFunction("CanBeKnockedDown", false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(takedown, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: ShouldSeekersSelfDestruct
    /// </summary>
    public unsafe virtual bool ShouldSeekersSelfDestruct()
    {
        var funcManaged = this.FindFunction("ShouldSeekersSelfDestruct", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: CanTalkNow
    /// </summary>
    public unsafe virtual bool CanTalkNow()
    {
        var funcManaged = this.FindFunction("CanTalkNow", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: AttemptFreezeSpeechOnceOnly
    /// </summary>
    public unsafe virtual bool AttemptFreezeSpeechOnceOnly(BmSDK.BmScript.RPawnVillainFreeze.FreezeDialogueLines LineToPlay)
    {
        var funcManaged = this.FindFunction("AttemptFreezeSpeechOnceOnly", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LineToPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: AttemptFreezeSpeechProbabilistically
    /// </summary>
    public unsafe virtual bool AttemptFreezeSpeechProbabilistically(BmSDK.BmScript.RPawnVillainFreeze.FreezeDialogueLines LineToPlay, float probability)
    {
        var funcManaged = this.FindFunction("AttemptFreezeSpeechProbabilistically", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LineToPlay, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(probability, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    /// <summary>
    /// Function: AttemptFreezeSpeech
    /// </summary>
    public unsafe virtual bool AttemptFreezeSpeech(BmSDK.BmScript.RPawnVillainFreeze.FreezeDialogueLines LineToPlay)
    {
        var funcManaged = this.FindFunction("AttemptFreezeSpeech", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LineToPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: IsVulnerableToTakedown
    /// </summary>
    public unsafe virtual bool IsVulnerableToTakedown(BmSDK.FString takedown)
    {
        var funcManaged = this.FindFunction("IsVulnerableToTakedown", false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(takedown, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: TickSuspendedBehaviour
    /// </summary>
    public unsafe virtual void TickSuspendedBehaviour(float DeltaTime)
    {
        var funcManaged = this.FindFunction("TickSuspendedBehaviour", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SuspendBehaviour
    /// </summary>
    public unsafe virtual void SuspendBehaviour(bool OnlyIfNoVisualContact)
    {
        var funcManaged = this.FindFunction("SuspendBehaviour", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OnlyIfNoVisualContact, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: StartSeekersAiming
    /// </summary>
    public unsafe virtual void StartSeekersAiming()
    {
        var funcManaged = this.FindFunction("StartSeekersAiming", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: ChangeToVulnerableState
    /// </summary>
    public unsafe virtual void ChangeToVulnerableState()
    {
        var funcManaged = this.FindFunction("ChangeToVulnerableState", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IsValidForStrike
    /// </summary>
    public unsafe virtual bool IsValidForStrike(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn, BmSDK.BmGame.RPawnCombat TestPawn, BmSDK.Class DamageType)
    {
        var funcManaged = this.FindFunction("IsValidForStrike", false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: JammerGadgetUsed
    /// </summary>
    public unsafe virtual void JammerGadgetUsed()
    {
        var funcManaged = this.FindFunction("JammerGadgetUsed", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IsVulnerableToBossStrike
    /// </summary>
    public unsafe virtual bool IsVulnerableToBossStrike()
    {
        var funcManaged = this.FindFunction("IsVulnerableToBossStrike", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: SpawnVisibleFootprint
    /// </summary>
    public unsafe virtual BmSDK.BmScript.RFreezePlaceableFootprint SpawnVisibleFootprint(System.Numerics.Vector3 PrintLocation, BmSDK.Rotator PrintRotation, int creation_index)
    {
        var funcManaged = this.FindFunction("SpawnVisibleFootprint", false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PrintLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PrintRotation, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(creation_index, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RFreezePlaceableFootprint>(paramsPtr + 28);
    }

    /// <summary>
    /// Function: GetCurrentRailDirection
    /// </summary>
    public unsafe virtual BmSDK.Rotator GetCurrentRailDirection(System.Numerics.Vector3 movement_direction)
    {
        var funcManaged = this.FindFunction("GetCurrentRailDirection", false);
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(movement_direction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: PlaceFootprint
    /// </summary>
    public unsafe virtual void PlaceFootprint()
    {
        var funcManaged = this.FindFunction("PlaceFootprint", false);
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: GetAngleIncrease
    /// </summary>
    public unsafe virtual float GetAngleIncrease(float current_angle, float next_angle)
    {
        var funcManaged = this.FindFunction("GetAngleIncrease", false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(current_angle, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(next_angle, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
    }

    /// <summary>
    /// Function: GetAngleToFootprint
    /// </summary>
    public unsafe virtual float GetAngleToFootprint(System.Numerics.Vector3 centre, System.Numerics.Vector3 footprint_loc)
    {
        var funcManaged = this.FindFunction("GetAngleToFootprint", false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(centre, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_loc, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 24);
    }

    /// <summary>
    /// Function: GetFootprintCircleAngleTraversed
    /// </summary>
    public unsafe virtual float GetFootprintCircleAngleTraversed(int starting_print, int ending_print, out System.Numerics.Vector3 CircleCentre, out System.Numerics.Vector3 CircleBounds)
    {
        var funcManaged = this.FindFunction("GetFootprintCircleAngleTraversed", false);
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(starting_print, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ending_print, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        CircleCentre = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 8);
        CircleBounds = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 20);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 32);
    }

    /// <summary>
    /// Function: FindClosestFootprintLocationInRange
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 FindClosestFootprintLocationInRange(System.Numerics.Vector3 target_position, int starting_print, int ending_print)
    {
        var funcManaged = this.FindFunction("FindClosestFootprintLocationInRange", false);
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(target_position, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(starting_print, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ending_print, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 20);
    }

    /// <summary>
    /// Function: IsSameCircleAsPrevious
    /// </summary>
    public unsafe virtual bool IsSameCircleAsPrevious(int current_footprint, System.Numerics.Vector3 CircleCentre, System.Numerics.Vector3 CircleBounds)
    {
        var funcManaged = this.FindFunction("IsSameCircleAsPrevious", false);
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(current_footprint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CircleCentre, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CircleBounds, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    /// <summary>
    /// Function: AreFootprintsLeadingFreezeInCircles
    /// </summary>
    public unsafe virtual bool AreFootprintsLeadingFreezeInCircles(int current_footprint)
    {
        var funcManaged = this.FindFunction("AreFootprintsLeadingFreezeInCircles", false);
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(current_footprint, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: GetYoungestFootprintInRange
    /// </summary>
    public unsafe virtual int GetYoungestFootprintInRange()
    {
        var funcManaged = this.FindFunction("GetYoungestFootprintInRange", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: IsFootprintAboveGroundOrIsFreezeAwareOfUnderground
    /// </summary>
    public unsafe virtual bool IsFootprintAboveGroundOrIsFreezeAwareOfUnderground(int footprint_index)
    {
        var funcManaged = this.FindFunction("IsFootprintAboveGroundOrIsFreezeAwareOfUnderground", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: CanUseFootprintDetectionCheat
    /// </summary>
    public unsafe virtual bool CanUseFootprintDetectionCheat()
    {
        var funcManaged = this.FindFunction("CanUseFootprintDetectionCheat", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: IsFootprintNearLaser
    /// </summary>
    public unsafe virtual bool IsFootprintNearLaser(int footprint_index)
    {
        var funcManaged = this.FindFunction("IsFootprintNearLaser", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: HasLineOfSightToFootprint
    /// </summary>
    public unsafe virtual bool HasLineOfSightToFootprint(int footprint_index)
    {
        var funcManaged = this.FindFunction("HasLineOfSightToFootprint", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: IsFootprintInRange
    /// </summary>
    public unsafe virtual bool IsFootprintInRange(int footprint_index)
    {
        var funcManaged = this.FindFunction("IsFootprintInRange", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: IsLocationInVerticalRange
    /// </summary>
    public unsafe virtual bool IsLocationInVerticalRange(System.Numerics.Vector3 the_location, float limit_above, float limit_below)
    {
        var funcManaged = this.FindFunction("IsLocationInVerticalRange", false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_location, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(limit_above, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(limit_below, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    /// <summary>
    /// Function: IsLocationInHorizontalWedge
    /// </summary>
    public unsafe virtual bool IsLocationInHorizontalWedge(System.Numerics.Vector3 the_location, float angle_either_side)
    {
        var funcManaged = this.FindFunction("IsLocationInHorizontalWedge", false);
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_location, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(angle_either_side, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    /// <summary>
    /// Function: IsLocationInVerticalWedge
    /// </summary>
    public unsafe virtual bool IsLocationInVerticalWedge(System.Numerics.Vector3 the_location, float angle_either_side)
    {
        var funcManaged = this.FindFunction("IsLocationInVerticalWedge", false);
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_location, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(angle_either_side, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    /// <summary>
    /// Function: GetFootprintCreationIndex
    /// </summary>
    public unsafe virtual int GetFootprintCreationIndex(int footprint_index)
    {
        var funcManaged = this.FindFunction("GetFootprintCreationIndex", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: GetFootprintAge
    /// </summary>
    public unsafe virtual float GetFootprintAge(int footprint_index)
    {
        var funcManaged = this.FindFunction("GetFootprintAge", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: GetFootprintTimestamp
    /// </summary>
    public unsafe virtual float GetFootprintTimestamp(int footprint_index)
    {
        var funcManaged = this.FindFunction("GetFootprintTimestamp", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: GetFootprintLocation
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetFootprintLocation(int footprint_index)
    {
        var funcManaged = this.FindFunction("GetFootprintLocation", false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: GetFootprintColour
    /// </summary>
    public unsafe virtual int GetFootprintColour(int footprint_index)
    {
        var funcManaged = this.FindFunction("GetFootprintColour", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: CanSeeBatmanStandingOnCrystals
    /// </summary>
    public unsafe virtual bool CanSeeBatmanStandingOnCrystals()
    {
        var funcManaged = this.FindFunction("CanSeeBatmanStandingOnCrystals", false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: SetDetectiveModeLockingOn
    /// </summary>
    public unsafe virtual void SetDetectiveModeLockingOn(bool bLockingOn)
    {
        var funcManaged = this.FindFunction("SetDetectiveModeLockingOn", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLockingOn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TickDetectiveModeJamming
    /// </summary>
    public unsafe virtual void TickDetectiveModeJamming(float DeltaTime)
    {
        var funcManaged = this.FindFunction("TickDetectiveModeJamming", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TickInternal
    /// </summary>
    public unsafe virtual void TickInternal(float DeltaTime)
    {
        var funcManaged = this.FindFunction("TickInternal", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: IsNeutralisationUnlocked
    /// </summary>
    public unsafe virtual bool IsNeutralisationUnlocked(BmSDK.BmScript.RBMBehaviour_Freeze.EnvNeutStrategy test_strategy)
    {
        var funcManaged = this.FindFunction("IsNeutralisationUnlocked", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(test_strategy, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: DetectBatmanWalkingOnTightrope
    /// </summary>
    public unsafe virtual void DetectBatmanWalkingOnTightrope(bool is_detected)
    {
        var funcManaged = this.FindFunction("DetectBatmanWalkingOnTightrope", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_detected, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CanSeeBatman
    /// </summary>
    public unsafe virtual bool CanSeeBatman(float minimum_proportion, bool ignore_view_wedge = default, bool ignore_slow_spot_timer = default)
    {
        var funcManaged = this.FindFunction("CanSeeBatman", false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(minimum_proportion, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ignore_view_wedge, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ignore_slow_spot_timer, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    /// <summary>
    /// Function: GetGrateTarget
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetGrateTarget()
    {
        var funcManaged = this.FindFunction("GetGrateTarget", false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: NotifyFootprintDestroyed
    /// </summary>
    public unsafe virtual void NotifyFootprintDestroyed(int footprint_creation_index)
    {
        var funcManaged = this.FindFunction("NotifyFootprintDestroyed", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(footprint_creation_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CheckFluorescingFootprints
    /// </summary>
    public unsafe virtual void CheckFluorescingFootprints()
    {
        var funcManaged = this.FindFunction("CheckFluorescingFootprints", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: DrawViewCone
    /// </summary>
    public unsafe virtual void DrawViewCone(System.Numerics.Vector3 ConeOrigin, System.Numerics.Vector3 ConeDirection)
    {
        var funcManaged = this.FindFunction("DrawViewCone", false);
        byte* paramsPtr = stackalloc byte[96];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ConeOrigin, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ConeDirection, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: DrawDebugGraphics
    /// </summary>
    public unsafe virtual void DrawDebugGraphics()
    {
        var funcManaged = this.FindFunction("DrawDebugGraphics", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: Tick
    /// </summary>
    public unsafe override void Tick(float DeltaTime)
    {
        var funcManaged = this.FindFunction("Tick", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: OnEndInterrupt
    /// </summary>
    public unsafe override void OnEndInterrupt()
    {
        var funcManaged = this.FindFunction("OnEndInterrupt", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: OnActivate
    /// </summary>
    public unsafe override void OnActivate()
    {
        var funcManaged = this.FindFunction("OnActivate", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Struct: FFootprint
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FFootprint
    {
        /// <summary>
        /// StructProperty: Location
        /// </summary>
        public unsafe System.Numerics.Vector3 Location
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// FloatProperty: TimeStamp
        /// </summary>
        public unsafe float TimeStamp
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        /// <summary>
        /// IntProperty: FootprintCreationIndex
        /// </summary>
        public unsafe int FootprintCreationIndex
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        /// <summary>
        /// ObjectProperty: PlacedStep
        /// </summary>
        public unsafe BmSDK.BmScript.RFreezePlaceableFootprint PlacedStep
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RFreezePlaceableFootprint>(Ptr + 20); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 20); }; }
        }

        /// <summary>
        /// BoolProperty: CanBeDisplayed
        /// </summary>
        public unsafe bool CanBeDisplayed
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 24); }; }
        }

        /// <summary>
        /// BoolProperty: IsUnderGrate
        /// </summary>
        public unsafe bool IsUnderGrate
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 24); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 24); }; }
        }

        /// <summary>
        /// StructProperty: PrintSpawnLocation
        /// </summary>
        public unsafe System.Numerics.Vector3 PrintSpawnLocation
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        /// <summary>
        /// StructProperty: PrintSpawnRotation
        /// </summary>
        public unsafe BmSDK.Rotator PrintSpawnRotation
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }
    }

    /// <summary>
    /// Enum: RoomAttackStrategies
    /// </summary>
    public enum RoomAttackStrategies : byte
    {
        RAS_FreezeTheAir = 0,
        RAS_MAX = 1,
    }

    /// <summary>
    /// Enum: RoomAttackStates
    /// </summary>
    public enum RoomAttackStates : byte
    {
        RA_PrepareAttack = 0,
        RA_SuitEffect = 1,
        RA_LocalEffect = 2,
        RA_RoomEffect = 3,
        RA_Complete = 4,
        RA_ReturnToPursuit = 5,
        RA_MAX = 6,
    }

    /// <summary>
    /// Enum: WeaponSequenceStates
    /// </summary>
    public enum WeaponSequenceStates : byte
    {
        WS_TakeAim = 0,
        WS_PauseForDrama = 1,
        WS_Firing = 2,
        WS_Complete = 3,
        WS_ReturnToPursuit = 4,
        WS_MAX = 5,
    }

    /// <summary>
    /// Enum: AttackPointSearchStates
    /// </summary>
    public enum AttackPointSearchStates : byte
    {
        AP_Idle = 0,
        AP_FindPoints = 1,
        AP_FindPaths = 2,
        AP_Finished = 3,
        AP_MAX = 4,
    }

    /// <summary>
    /// Enum: EnvNeutStrategy
    /// </summary>
    public enum EnvNeutStrategy : byte
    {
        ENS_SilentTakedown = 0,
        ENS_RailsLedges = 1,
        ENS_Skylights = 2,
        ENS_GlideKick = 3,
        ENS_LineLauncher = 4,
        ENS_MagBlast = 5,
        ENS_WeakWall = 6,
        ENS_ElectricFloor = 7,
        ENS_ThroughWindow = 8,
        ENS_FloorGrate = 9,
        ENS_HighBox = 10,
        ENS_MAX = 11,
    }

    /// <summary>
    /// Enum: FreezeWeapon
    /// </summary>
    public enum FreezeWeapon : byte
    {
        FW_Repel = 0,
        FW_FreezeGun = 1,
        FW_Neutraliser = 2,
        FW_Grenades = 3,
        FW_Missiles = 4,
        FW_MAX = 5,
    }

    /// <summary>
    /// Enum: NavigationApproach
    /// </summary>
    public enum NavigationApproach : byte
    {
        NA_MoveToPosition = 0,
        NA_MoveNearToPosition = 1,
        NA_MoveToAttackPoint = 2,
        NA_MAX = 3,
    }

    /// <summary>
    /// Enum: NavigationStrategy
    /// </summary>
    public enum NavigationStrategy : byte
    {
        NS_None = 0,
        NS_MoveToBatmansPosition = 1,
        NS_MoveToLastKnownPosition = 2,
        NS_TrackBatPrints = 3,
        NS_LookAround = 4,
        NS_MoveOutside = 5,
        NS_FollowMissiles = 6,
        NS_MAX = 7,
    }

    /// <summary>
    /// Enum: DiffLevel
    /// </summary>
    public enum DiffLevel : byte
    {
        DL_EASY = 0,
        DL_NORMAL = 1,
        DL_HARD = 2,
        DL_NEWGAMEPLUS = 3,
        DL_MAX = 4,
    }

    /// <summary>
    /// ObjectProperty: NavHandle
    /// </summary>
    public unsafe BmSDK.BmGame.RNavigationHandle NavHandle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RNavigationHandle>(Ptr + 396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 396); }
    }

    /// <summary>
    /// StructProperty: CurrentWaypointDirection
    /// </summary>
    public unsafe ref System.Numerics.Vector3 CurrentWaypointDirection
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 400);

    /// <summary>
    /// ObjectProperty: DestinationActor
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnPlayer DestinationActor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayer>(Ptr + 412); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 412); }
    }

    /// <summary>
    /// ObjectProperty: MyFreezePawn
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnVillainFreeze MyFreezePawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnVillainFreeze>(Ptr + 416); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 416); }
    }

    /// <summary>
    /// ObjectProperty: RPC
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerController RPC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 420); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 420); }
    }

    /// <summary>
    /// FloatProperty: TimeInIntroState
    /// </summary>
    public unsafe float TimeInIntroState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 424); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 424); }
    }

    /// <summary>
    /// BoolProperty: bBehaviourSuspended
    /// </summary>
    public unsafe bool bBehaviourSuspended
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bBatmanBecameVisibleWhileBehaviourSuspended
    /// </summary>
    public unsafe bool bBatmanBecameVisibleWhileBehaviourSuspended
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: SuspendBehaviourBatmanHasBase
    /// </summary>
    public unsafe bool SuspendBehaviourBatmanHasBase
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bSearchActive
    /// </summary>
    public unsafe bool bSearchActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bNavStratPaused
    /// </summary>
    public unsafe bool bNavStratPaused
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bHasVisualContact
    /// </summary>
    public unsafe bool bHasVisualContact
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bLookAroundPending
    /// </summary>
    public unsafe bool bLookAroundPending
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bHudDisplayActivated
    /// </summary>
    public unsafe bool bHudDisplayActivated
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bIsFollowingSeekerInfo
    /// </summary>
    public unsafe bool bIsFollowingSeekerInfo
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bBackscreenSuggestionUnlocked
    /// </summary>
    public unsafe bool bBackscreenSuggestionUnlocked
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bBackscreenSuggested
    /// </summary>
    public unsafe bool bBackscreenSuggested
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bShouldFireBlindWhileInLookAroundMode
    /// </summary>
    public unsafe bool bShouldFireBlindWhileInLookAroundMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bFireFreezeGunFromHip
    /// </summary>
    public unsafe bool bFireFreezeGunFromHip
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bLastWeaponUseWasForcedGrenade
    /// </summary>
    public unsafe bool bLastWeaponUseWasForcedGrenade
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bFiringFreezeBeam
    /// </summary>
    public unsafe bool bFiringFreezeBeam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bRageGrenadesActivated
    /// </summary>
    public unsafe bool bRageGrenadesActivated
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bBatmansLastBaseWasWire
    /// </summary>
    public unsafe bool bBatmansLastBaseWasWire
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bBatmansLastBaseWasWireWhenTakedownBegun
    /// </summary>
    public unsafe bool bBatmansLastBaseWasWireWhenTakedownBegun
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bHasFrozenAir
    /// </summary>
    public unsafe bool bHasFrozenAir
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bHasJammedDetectiveMode
    /// </summary>
    public unsafe bool bHasJammedDetectiveMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bCanHearBatmanLineLaunching
    /// </summary>
    public unsafe bool bCanHearBatmanLineLaunching
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bBatmanIsInHighBoxVolume
    /// </summary>
    public unsafe bool bBatmanIsInHighBoxVolume
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bBatmansLastBaseWasHighBox
    /// </summary>
    public unsafe bool bBatmansLastBaseWasHighBox
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bBatmansLastBaseWasHighBoxWhenTakedownBegun
    /// </summary>
    public unsafe bool bBatmansLastBaseWasHighBoxWhenTakedownBegun
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: WeaponIsJammed
    /// </summary>
    public unsafe bool WeaponIsJammed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bHasDetectedBatmanOnLineLauncher
    /// </summary>
    public unsafe bool bHasDetectedBatmanOnLineLauncher
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bDetectsThatBatmanIsUsingDetectiveMode
    /// </summary>
    public unsafe bool bDetectsThatBatmanIsUsingDetectiveMode
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 67108864) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 67108864) : (currentMask & ~67108864); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bDetectiveModeMeterFull
    /// </summary>
    public unsafe bool bDetectiveModeMeterFull
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 134217728) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 134217728) : (currentMask & ~134217728); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bHadVisualContactLastFrame
    /// </summary>
    public unsafe bool bHadVisualContactLastFrame
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 268435456) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 268435456) : (currentMask & ~268435456); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bExtendedSearchAlternatePlusMinus
    /// </summary>
    public unsafe bool bExtendedSearchAlternatePlusMinus
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 536870912) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 536870912) : (currentMask & ~536870912); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bRepelAlertActive
    /// </summary>
    public unsafe bool bRepelAlertActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 1073741824) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 1073741824) : (currentMask & ~1073741824); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bHasStartedRecoverAnimation
    /// </summary>
    public unsafe bool bHasStartedRecoverAnimation
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & -2147483648) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | -2147483648) : (currentMask & ~-2147483648); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// BoolProperty: bFootprintCheatUsed
    /// </summary>
    public unsafe bool bFootprintCheatUsed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 432); }
    }

    /// <summary>
    /// BoolProperty: NextFootprintCanBeConsideredContinuous
    /// </summary>
    public unsafe bool NextFootprintCanBeConsideredContinuous
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 432); }
    }

    /// <summary>
    /// BoolProperty: bFreezeThinksBatmanIsUnderground
    /// </summary>
    public unsafe bool bFreezeThinksBatmanIsUnderground
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 432); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 432); }
    }

    /// <summary>
    /// FloatProperty: SuspendBehaviourProximitySquared
    /// </summary>
    public unsafe float SuspendBehaviourProximitySquared
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }

    /// <summary>
    /// FloatProperty: StunMinimumTimer
    /// </summary>
    public unsafe float StunMinimumTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }

    /// <summary>
    /// IntProperty: DifficultyLevel
    /// </summary>
    public unsafe int DifficultyLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    /// <summary>
    /// ObjectProperty: CentreOfRoom
    /// </summary>
    public unsafe BmSDK.BmGame.RDummyTarget CentreOfRoom
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDummyTarget>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }

    /// <summary>
    /// ObjectProperty: SeekerCeiling
    /// </summary>
    public unsafe BmSDK.BmGame.RDummyTarget SeekerCeiling
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RDummyTarget>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    /// <summary>
    /// ArrayProperty: InitialHealth
    /// </summary>
    public unsafe BmSDK.TArray<int> InitialHealth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 456); }
    }

    /// <summary>
    /// ArrayProperty: DamageDifficultyMultiplier
    /// </summary>
    public unsafe BmSDK.TArray<float> DamageDifficultyMultiplier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 468); }
    }

    /// <summary>
    /// ArrayProperty: BatmanVelocityLockonPeriod
    /// </summary>
    public unsafe BmSDK.TArray<float> BatmanVelocityLockonPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }

    /// <summary>
    /// ByteProperty: CurrStrategy
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.NavigationStrategy CurrStrategy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.NavigationStrategy>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }

    /// <summary>
    /// ByteProperty: CurrentNavApproach
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.NavigationApproach CurrentNavApproach
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.NavigationApproach>(Ptr + 493); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 493); }
    }

    /// <summary>
    /// ByteProperty: CurrWeapon
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.FreezeWeapon CurrWeapon
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.FreezeWeapon>(Ptr + 494); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 494); }
    }

    /// <summary>
    /// ByteProperty: NumTimesJammerGadgetUsed
    /// </summary>
    public unsafe byte NumTimesJammerGadgetUsed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 495); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 495); }
    }

    /// <summary>
    /// ByteProperty: APS_State
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.AttackPointSearchStates APS_State
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.AttackPointSearchStates>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// ByteProperty: WeaponSequenceState
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.WeaponSequenceStates WeaponSequenceState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.WeaponSequenceStates>(Ptr + 497); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 497); }
    }

    /// <summary>
    /// ByteProperty: RoomAttackState
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.RoomAttackStates RoomAttackState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.RoomAttackStates>(Ptr + 498); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 498); }
    }

    /// <summary>
    /// ByteProperty: RoomAttackStrategy
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.RoomAttackStrategies RoomAttackStrategy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.RoomAttackStrategies>(Ptr + 499); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 499); }
    }

    /// <summary>
    /// ByteProperty: TestedEnvNeutStrategy
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.EnvNeutStrategy TestedEnvNeutStrategy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.EnvNeutStrategy>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }

    /// <summary>
    /// ByteProperty: MostRecentlyAcquiredEnvNeutStrategy
    /// </summary>
    public unsafe BmSDK.BmScript.RBMBehaviour_Freeze.EnvNeutStrategy MostRecentlyAcquiredEnvNeutStrategy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMBehaviour_Freeze.EnvNeutStrategy>(Ptr + 501); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 501); }
    }

    /// <summary>
    /// FloatProperty: fTimeInCurrentStrategy
    /// </summary>
    public unsafe float fTimeInCurrentStrategy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    /// <summary>
    /// FloatProperty: fTimeSinceOutside
    /// </summary>
    public unsafe float fTimeSinceOutside
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// StrProperty: HudDisplayString
    /// </summary>
    public unsafe BmSDK.FString HudDisplayString
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    /// <summary>
    /// StrProperty: HudDisplayColourMode
    /// </summary>
    public unsafe BmSDK.FString HudDisplayColourMode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }

    /// <summary>
    /// FloatProperty: fFollowingSeekerTimeStamp
    /// </summary>
    public unsafe float fFollowingSeekerTimeStamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }

    /// <summary>
    /// FloatProperty: SuggestBackScreenNextTimestamp
    /// </summary>
    public unsafe float SuggestBackScreenNextTimestamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// ObjectProperty: BackscreenDownloadMovieInstance
    /// </summary>
    public unsafe BmSDK.GFxUI.SwfMovie BackscreenDownloadMovieInstance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// StrProperty: BackscreenDownloadDbReference
    /// </summary>
    public unsafe BmSDK.FString BackscreenDownloadDbReference
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }

    /// <summary>
    /// StructProperty: vMoveNearInitialPosition
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vMoveNearInitialPosition
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 560);

    /// <summary>
    /// IntProperty: iFiringBlindMissileCounter
    /// </summary>
    public unsafe int iFiringBlindMissileCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 572); }
    }

    /// <summary>
    /// IntProperty: iFiringBlindMissileLimit
    /// </summary>
    public unsafe int iFiringBlindMissileLimit
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }

    /// <summary>
    /// IntProperty: iWeaponBurstCounter
    /// </summary>
    public unsafe int iWeaponBurstCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    /// <summary>
    /// IntProperty: iWeaponCurrentBurstLimit
    /// </summary>
    public unsafe int iWeaponCurrentBurstLimit
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 584); }
    }

    /// <summary>
    /// IntProperty: iNumShotsInBurst
    /// </summary>
    public unsafe int iNumShotsInBurst
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 588); }
    }

    /// <summary>
    /// IntProperty: iNumShotsInNeutraliserBurst
    /// </summary>
    public unsafe int iNumShotsInNeutraliserBurst
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    /// <summary>
    /// FloatProperty: fBurstFirePeriod
    /// </summary>
    public unsafe float fBurstFirePeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 596); }
    }

    /// <summary>
    /// FloatProperty: fWeaponStateTimer
    /// </summary>
    public unsafe float fWeaponStateTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 600); }
    }

    /// <summary>
    /// StructProperty: vForcedGrenadeBatmanLocation
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vForcedGrenadeBatmanLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 604);

    /// <summary>
    /// StructProperty: vForcedGrenadeFreezeLocation
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vForcedGrenadeFreezeLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 616);

    /// <summary>
    /// StructProperty: vWeaponNormalToTarget
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vWeaponNormalToTarget
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 628);

    /// <summary>
    /// StructProperty: vCurrentWeaponTarget
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vCurrentWeaponTarget
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 640);

    /// <summary>
    /// FloatProperty: fEstimatedWeaponHitTimestamp
    /// </summary>
    public unsafe float fEstimatedWeaponHitTimestamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 652); }
    }

    /// <summary>
    /// FloatProperty: fBatmanEntersVentTimestamp
    /// </summary>
    public unsafe float fBatmanEntersVentTimestamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 656); }
    }

    /// <summary>
    /// ArrayProperty: afWeaponRechargeTimer
    /// </summary>
    public unsafe BmSDK.TArray<float> afWeaponRechargeTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<float>>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }

    /// <summary>
    /// ArrayProperty: abEnvNeutStrategies
    /// </summary>
    public unsafe BmSDK.TArray<bool> abEnvNeutStrategies
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 672); }
    }

    /// <summary>
    /// ArrayProperty: abEnvNeutTauntsPlayed
    /// </summary>
    public unsafe BmSDK.TArray<bool> abEnvNeutTauntsPlayed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<bool>>(Ptr + 684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 684); }
    }

    /// <summary>
    /// FloatProperty: fBatmansMostRecentBaseElevation
    /// </summary>
    public unsafe float fBatmansMostRecentBaseElevation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 696); }
    }

    /// <summary>
    /// FloatProperty: fPostBeatdownNeutraliserBinge
    /// </summary>
    public unsafe float fPostBeatdownNeutraliserBinge
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 700); }
    }

    /// <summary>
    /// FloatProperty: fDetectiveModeLockonMeter
    /// </summary>
    public unsafe float fDetectiveModeLockonMeter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 704); }
    }

    /// <summary>
    /// FloatProperty: fDetectiveModeLockonAttackRate
    /// </summary>
    public unsafe float fDetectiveModeLockonAttackRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 708); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 708); }
    }

    /// <summary>
    /// FloatProperty: fDetectiveModeLockonAttackRateMultiplierWhenDamaged
    /// </summary>
    public unsafe float fDetectiveModeLockonAttackRateMultiplierWhenDamaged
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 712); }
    }

    /// <summary>
    /// FloatProperty: fDetectiveModeLockonDecayRate
    /// </summary>
    public unsafe float fDetectiveModeLockonDecayRate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 716); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 716); }
    }

    /// <summary>
    /// FloatProperty: fDetectiveModeJammingCountdown
    /// </summary>
    public unsafe float fDetectiveModeJammingCountdown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 720); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 720); }
    }

    /// <summary>
    /// StructProperty: vLastKnownPosition
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vLastKnownPosition
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 724);

    /// <summary>
    /// StructProperty: vCurrentTargetPosition
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vCurrentTargetPosition
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 736);

    /// <summary>
    /// StructProperty: vBatmanPositionPreviousFrame
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vBatmanPositionPreviousFrame
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 748);

    /// <summary>
    /// StructProperty: vBatmanMovementVelocity
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vBatmanMovementVelocity
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 760);

    /// <summary>
    /// FloatProperty: fLastKnownPositionTimeStamp
    /// </summary>
    public unsafe float fLastKnownPositionTimeStamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 772); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 772); }
    }

    /// <summary>
    /// FloatProperty: fCurrentTargetTimeStamp
    /// </summary>
    public unsafe float fCurrentTargetTimeStamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 776); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 776); }
    }

    /// <summary>
    /// ObjectProperty: APS
    /// </summary>
    public unsafe BmSDK.BmGame.RAttackPointSearch APS
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAttackPointSearch>(Ptr + 780); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 780); }
    }

    /// <summary>
    /// ObjectProperty: APS_Results
    /// </summary>
    public unsafe BmSDK.BmGame.RMultiNavHandleWrapper APS_Results
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RMultiNavHandleWrapper>(Ptr + 784); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 784); }
    }

    /// <summary>
    /// StructProperty: fExtendedSearchFocalPoint
    /// </summary>
    public unsafe ref System.Numerics.Vector3 fExtendedSearchFocalPoint
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 788);

    /// <summary>
    /// FloatProperty: fExtendedSearchStartingRadius
    /// </summary>
    public unsafe float fExtendedSearchStartingRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 800); }
    }

    /// <summary>
    /// FloatProperty: fExtendedSearchRadiusRange
    /// </summary>
    public unsafe float fExtendedSearchRadiusRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 804); }
    }

    /// <summary>
    /// IntProperty: iExtendedSearchNumIncrements
    /// </summary>
    public unsafe int iExtendedSearchNumIncrements
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 808); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 808); }
    }

    /// <summary>
    /// IntProperty: iExtendedSearchCurrentIncrement
    /// </summary>
    public unsafe int iExtendedSearchCurrentIncrement
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 812); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 812); }
    }

    /// <summary>
    /// FloatProperty: fCurrentSearchRadius
    /// </summary>
    public unsafe float fCurrentSearchRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 816); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 816); }
    }

    /// <summary>
    /// FloatProperty: fBlastMaxRange
    /// </summary>
    public unsafe float fBlastMaxRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 820); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 820); }
    }

    /// <summary>
    /// FloatProperty: fCloseEnoughRange
    /// </summary>
    public unsafe float fCloseEnoughRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 824); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 824); }
    }

    /// <summary>
    /// FloatProperty: fTooClosePosition
    /// </summary>
    public unsafe float fTooClosePosition
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 828); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 828); }
    }

    /// <summary>
    /// FloatProperty: fTooFarPosition
    /// </summary>
    public unsafe float fTooFarPosition
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 832); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 832); }
    }

    /// <summary>
    /// FloatProperty: fMinimumGrenadeSpreadRange
    /// </summary>
    public unsafe float fMinimumGrenadeSpreadRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 836); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 836); }
    }

    /// <summary>
    /// FloatProperty: fKnockDownTimer
    /// </summary>
    public unsafe float fKnockDownTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 840); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 840); }
    }

    /// <summary>
    /// FloatProperty: fKnockDownPeriod
    /// </summary>
    public unsafe float fKnockDownPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 844); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 844); }
    }

    /// <summary>
    /// FloatProperty: fRepelAlertTimer
    /// </summary>
    public unsafe float fRepelAlertTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 848); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 848); }
    }

    /// <summary>
    /// FloatProperty: fRepelAlertPeriod
    /// </summary>
    public unsafe float fRepelAlertPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 852); }
    }

    /// <summary>
    /// FloatProperty: fFaceDownPeriod
    /// </summary>
    public unsafe float fFaceDownPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 856); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 856); }
    }

    /// <summary>
    /// FloatProperty: fKnockDownBaseFrequency
    /// </summary>
    public unsafe float fKnockDownBaseFrequency
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 860); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 860); }
    }

    /// <summary>
    /// FloatProperty: fKnockDownMaxFrequency
    /// </summary>
    public unsafe float fKnockDownMaxFrequency
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 864); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 864); }
    }

    /// <summary>
    /// FloatProperty: fTimeSinceFootprintPlaced
    /// </summary>
    public unsafe float fTimeSinceFootprintPlaced
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 868); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 868); }
    }

    /// <summary>
    /// FloatProperty: fFootprintPlacementPeriod
    /// </summary>
    public unsafe float fFootprintPlacementPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 872); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 872); }
    }

    /// <summary>
    /// FloatProperty: fFootprintLifetime
    /// </summary>
    public unsafe float fFootprintLifetime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 876); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 876); }
    }

    /// <summary>
    /// FloatProperty: fFootprintDetectionRadius
    /// </summary>
    public unsafe float fFootprintDetectionRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 880); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 880); }
    }

    /// <summary>
    /// FloatProperty: fFootprintDetectionRadiusLongRange
    /// </summary>
    public unsafe float fFootprintDetectionRadiusLongRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 884); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 884); }
    }

    /// <summary>
    /// FloatProperty: fFootprintDetectionCheatVerticalRange
    /// </summary>
    public unsafe float fFootprintDetectionCheatVerticalRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 888); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 888); }
    }

    /// <summary>
    /// StructProperty: vFootprintCircleCentre
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vFootprintCircleCentre
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 892);

    /// <summary>
    /// FloatProperty: fFootprintCircleRadiusSquared
    /// </summary>
    public unsafe float fFootprintCircleRadiusSquared
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 904); }
    }

    /// <summary>
    /// FloatProperty: fFootprintCirclePreviousTimestamp
    /// </summary>
    public unsafe float fFootprintCirclePreviousTimestamp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 908); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 908); }
    }

    /// <summary>
    /// FloatProperty: fFootprintCirclePreviousFreezeAngle
    /// </summary>
    public unsafe float fFootprintCirclePreviousFreezeAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 912); }
    }

    /// <summary>
    /// FloatProperty: fFootprintCircleTotalFreezeAngles
    /// </summary>
    public unsafe float fFootprintCircleTotalFreezeAngles
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 916); }
    }

    /// <summary>
    /// FloatProperty: fCircularTrailDetectedCountdown
    /// </summary>
    public unsafe float fCircularTrailDetectedCountdown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 920); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 920); }
    }

    /// <summary>
    /// StructProperty: vCircularTrailPredictedPosition
    /// </summary>
    public unsafe ref System.Numerics.Vector3 vCircularTrailPredictedPosition
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 924);

    /// <summary>
    /// FloatProperty: fProximityCrystalRange
    /// </summary>
    public unsafe float fProximityCrystalRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 936); }
    }

    /// <summary>
    /// ArrayProperty: EnvironmentTargets
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RFreezeEnvironmentTarget> EnvironmentTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RFreezeEnvironmentTarget>>(Ptr + 940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 940); }
    }

    /// <summary>
    /// ObjectProperty: TestedEnvNeutTarget
    /// </summary>
    public unsafe BmSDK.BmScript.RFreezeEnvironmentTarget TestedEnvNeutTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RFreezeEnvironmentTarget>(Ptr + 952); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 952); }
    }

    /// <summary>
    /// ObjectProperty: TestedEnvNeutTargetActor
    /// </summary>
    public unsafe BmSDK.Engine.Actor TestedEnvNeutTargetActor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 956); }
    }

    /// <summary>
    /// FloatProperty: FootPrintUnderGratePlusZ
    /// </summary>
    public unsafe float FootPrintUnderGratePlusZ
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 960); }
    }

    /// <summary>
    /// ArrayProperty: aFootprints
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RBMBehaviour_Freeze.FFootprint> aFootprints
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RBMBehaviour_Freeze.FFootprint>>(Ptr + 964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 964); }
    }

    /// <summary>
    /// IntProperty: FootprintCreationIndexCounter
    /// </summary>
    public unsafe int FootprintCreationIndexCounter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 976); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 976); }
    }

    /// <summary>
    /// IntProperty: CurrentFootprintCreationIndex
    /// </summary>
    public unsafe int CurrentFootprintCreationIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 980); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 980); }
    }

    /// <summary>
    /// StructProperty: LastVisibleFootprintLocation
    /// </summary>
    public unsafe ref System.Numerics.Vector3 LastVisibleFootprintLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 984);

    /// <summary>
    /// FloatProperty: fWedgeAngleForFootprints
    /// </summary>
    public unsafe float fWedgeAngleForFootprints
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 996); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 996); }
    }

    /// <summary>
    /// FloatProperty: fWedgeAngleForFootprintsLongRange
    /// </summary>
    public unsafe float fWedgeAngleForFootprintsLongRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1000); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1000); }
    }

    /// <summary>
    /// FloatProperty: fWedgeAngleForSeeBatman
    /// </summary>
    public unsafe float fWedgeAngleForSeeBatman
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1004); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1004); }
    }

    /// <summary>
    /// FloatProperty: fWedgeAngleForNeutralise
    /// </summary>
    public unsafe float fWedgeAngleForNeutralise
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1008); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1008); }
    }

    /// <summary>
    /// FloatProperty: fVisionRange
    /// </summary>
    public unsafe float fVisionRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1012); }
    }

    /// <summary>
    /// FloatProperty: fVisionRangeForSlowSpot
    /// </summary>
    public unsafe float fVisionRangeForSlowSpot
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1016); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1016); }
    }

    /// <summary>
    /// FloatProperty: fSlowSpotTimer
    /// </summary>
    public unsafe float fSlowSpotTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1020); }
    }

    /// <summary>
    /// FloatProperty: fSlowSpotPeriod
    /// </summary>
    public unsafe float fSlowSpotPeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1024); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1024); }
    }

    /// <summary>
    /// FloatProperty: fHearingRangeForRunningSound
    /// </summary>
    public unsafe float fHearingRangeForRunningSound
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1028); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1028); }
    }

    /// <summary>
    /// FloatProperty: fHearingRangeForGadgetNoise
    /// </summary>
    public unsafe float fHearingRangeForGadgetNoise
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1032); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1032); }
    }

    /// <summary>
    /// FloatProperty: fMaximumAngleForFiringWhileWalking
    /// </summary>
    public unsafe float fMaximumAngleForFiringWhileWalking
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1036); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1036); }
    }

    /// <summary>
    /// FloatProperty: fVerticalWedgeAngleForSeeBatman
    /// </summary>
    public unsafe float fVerticalWedgeAngleForSeeBatman
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1040); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1040); }
    }

    /// <summary>
    /// FloatProperty: fViewRangeFromWhichToLimitAboveAndBelow
    /// </summary>
    public unsafe float fViewRangeFromWhichToLimitAboveAndBelow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1044); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1044); }
    }

    /// <summary>
    /// FloatProperty: fViewRangeLimitAbove
    /// </summary>
    public unsafe float fViewRangeLimitAbove
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1048); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1048); }
    }

    /// <summary>
    /// FloatProperty: fViewRangeLimitBelow
    /// </summary>
    public unsafe float fViewRangeLimitBelow
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1052); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1052); }
    }

    /// <summary>
    /// FloatProperty: fRandomTauntValue
    /// </summary>
    public unsafe float fRandomTauntValue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1056); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1056); }
    }

    /// <summary>
    /// ArrayProperty: SpecialReverseChokeLocations
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> SpecialReverseChokeLocations
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 1060); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1060); }
    }
}
