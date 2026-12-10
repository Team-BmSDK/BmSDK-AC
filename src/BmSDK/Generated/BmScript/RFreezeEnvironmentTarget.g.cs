#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RFreezeEnvironmentTarget<br/>
/// (size = 588)
/// (flags = 8389138)
/// </summary>
public partial class RFreezeEnvironmentTarget : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RFreezeEnvironmentTarget", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RFreezeEnvironmentTarget.
    /// </summary>
    public static RFreezeEnvironmentTarget DefaultObject => (RFreezeEnvironmentTarget)StaticClass().DefaultObject;

    internal RFreezeEnvironmentTarget() { }

    /// <summary>
    /// Constructs a new RFreezeEnvironmentTarget
    /// </summary>
    public RFreezeEnvironmentTarget(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RFreezeEnvironmentTarget(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RFreezeEnvironmentTarget>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeEnvironmentTarget>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RFreezeEnvironmentTarget>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeEnvironmentTarget>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeEnvironmentTarget>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeEnvironmentTarget>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RFreezeEnvironmentTarget>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeEnvironmentTarget>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    /// <summary>
    /// Function: FireElectricFloorEvent
    /// </summary>
    public unsafe virtual void FireElectricFloorEvent()
    {
        var funcManaged = this.FindFunction("FireElectricFloorEvent", false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: InitIce
    /// </summary>
    public unsafe virtual void InitIce(BmSDK.BmGame.RPlayerController _RPC)
    {
        var funcManaged = this.FindFunction("InitIce", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RPC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: HasBeenNeutralised
    /// </summary>
    public unsafe virtual bool HasBeenNeutralised()
    {
        var funcManaged = this.FindFunction("HasBeenNeutralised", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// Function: EjectBatmanFromFloorGrates
    /// </summary>
    public unsafe virtual void EjectBatmanFromFloorGrates()
    {
        var funcManaged = this.FindFunction("EjectBatmanFromFloorGrates", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CheckHighBoxKnockBack
    /// </summary>
    public unsafe virtual void CheckHighBoxKnockBack()
    {
        var funcManaged = this.FindFunction("CheckHighBoxKnockBack", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: DisableFloorGrates
    /// </summary>
    public unsafe virtual void DisableFloorGrates()
    {
        var funcManaged = this.FindFunction("DisableFloorGrates", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TurnOffMagneticSurfaces
    /// </summary>
    public unsafe virtual void TurnOffMagneticSurfaces()
    {
        var funcManaged = this.FindFunction("TurnOffMagneticSurfaces", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TurnOffInteractableItems
    /// </summary>
    public unsafe virtual void TurnOffInteractableItems()
    {
        var funcManaged = this.FindFunction("TurnOffInteractableItems", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TurnAffectablesBackOff
    /// </summary>
    public unsafe virtual void TurnAffectablesBackOff()
    {
        var funcManaged = this.FindFunction("TurnAffectablesBackOff", false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: DisableRailChaser
    /// </summary>
    public unsafe virtual void DisableRailChaser(int RailChaserIndex)
    {
        var funcManaged = this.FindFunction("DisableRailChaser", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RailChaserIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: FireRailsTargetEvent
    /// </summary>
    public unsafe virtual void FireRailsTargetEvent()
    {
        var funcManaged = this.FindFunction("FireRailsTargetEvent", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: TickRailFreeze
    /// </summary>
    public unsafe virtual bool TickRailFreeze(float DeltaTime)
    {
        var funcManaged = this.FindFunction("TickRailFreeze", false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: GetWorldPositionForChainDistanceAndNode
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetWorldPositionForChainDistanceAndNode(int node_index, float chain_distance)
    {
        var funcManaged = this.FindFunction("GetWorldPositionForChainDistanceAndNode", false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(node_index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(chain_distance, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 8);
    }

    /// <summary>
    /// Function: GetNodeIndexForChainDistance
    /// </summary>
    public unsafe virtual int GetNodeIndexForChainDistance(float chain_distance)
    {
        var funcManaged = this.FindFunction("GetNodeIndexForChainDistance", false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(chain_distance, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    /// <summary>
    /// Function: SpawnSparkly
    /// </summary>
    public unsafe virtual void SpawnSparkly(int sparkly_index, BmSDK.Engine.ParticleSystem Template, System.Numerics.Vector3 SpawnLocation)
    {
        var funcManaged = this.FindFunction("SpawnSparkly", false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(sparkly_index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Template, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpawnLocation, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: InitialiseRailChasers
    /// </summary>
    public unsafe virtual void InitialiseRailChasers()
    {
        var funcManaged = this.FindFunction("InitialiseRailChasers", false);
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: AddActorsMaterialToArray
    /// </summary>
    public unsafe virtual void AddActorsMaterialToArray(BmSDK.BmScript.RFreezeDynamicSMIceFormation new_actor)
    {
        var funcManaged = this.FindFunction("AddActorsMaterialToArray", false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_actor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: FreezeRails
    /// </summary>
    public unsafe virtual void FreezeRails()
    {
        var funcManaged = this.FindFunction("FreezeRails", false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: SetTimersOnAffectables
    /// </summary>
    public unsafe virtual void SetTimersOnAffectables(float base_delay, System.Numerics.Vector3 ImpactPoint, float delay_range)
    {
        var funcManaged = this.FindFunction("SetTimersOnAffectables", false);
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(base_delay, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ImpactPoint, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(delay_range, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: CleanUpFractureWall
    /// </summary>
    public unsafe virtual void CleanUpFractureWall()
    {
        var funcManaged = this.FindFunction("CleanUpFractureWall", false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Function: Neutralise
    /// </summary>
    public unsafe virtual void Neutralise(System.Numerics.Vector3 ImpactPoint, System.Numerics.Vector3 ImpactVector)
    {
        var funcManaged = this.FindFunction("Neutralise", false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ImpactPoint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ImpactVector, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: FreezeEnvTargetType
    /// </summary>
    public enum FreezeEnvTargetType : byte
    {
        FET_NONE = 0,
        FET_RailLedge = 1,
        FET_ElectricFloor = 2,
        FET_MagBlast = 3,
        FET_WeakWall = 4,
        FET_Window = 5,
        FET_Skylight = 6,
        FET_FloorGrates = 7,
        FET_HighBox = 8,
        FET_MAX = 9,
    }

    /// <summary>
    /// BoolProperty: bHasBeenNeutralised
    /// </summary>
    public unsafe bool bHasBeenNeutralised
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// ByteProperty: TargetType
    /// </summary>
    public unsafe BmSDK.BmScript.RFreezeEnvironmentTarget.FreezeEnvTargetType TargetType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RFreezeEnvironmentTarget.FreezeEnvTargetType>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    /// <summary>
    /// ObjectProperty: SlipperyIceVolume
    /// </summary>
    public unsafe BmSDK.Engine.Volume SlipperyIceVolume
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Volume>(Ptr + 436); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 436); }
    }

    /// <summary>
    /// ObjectProperty: FractureWallBase
    /// </summary>
    public unsafe BmSDK.BmGame.RFractureWallBase FractureWallBase
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RFractureWallBase>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }

    /// <summary>
    /// IntProperty: InitialNumWallFragments
    /// </summary>
    public unsafe int InitialNumWallFragments
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    /// <summary>
    /// ArrayProperty: ActorsToAimAt
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> ActorsToAimAt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 448); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 448); }
    }

    /// <summary>
    /// ArrayProperty: ActorsToAffect
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RFreezeDynamicSMIceFormation> ActorsToAffect
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RFreezeDynamicSMIceFormation>>(Ptr + 460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 460); }
    }

    /// <summary>
    /// IntProperty: show_int
    /// </summary>
    public unsafe int show_int
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 472); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 472); }
    }

    /// <summary>
    /// FloatProperty: AffectableBaseDelay
    /// </summary>
    public unsafe float AffectableBaseDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 476); }
    }

    /// <summary>
    /// FloatProperty: AffectableDelayRange
    /// </summary>
    public unsafe float AffectableDelayRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }

    /// <summary>
    /// FloatProperty: WallDestructionDelay
    /// </summary>
    public unsafe float WallDestructionDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 484); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 484); }
    }

    /// <summary>
    /// FloatProperty: GrateEjectionDelay
    /// </summary>
    public unsafe float GrateEjectionDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }

    /// <summary>
    /// StructProperty: CachedImpactPoint
    /// </summary>
    public unsafe ref System.Numerics.Vector3 CachedImpactPoint
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 492);

    /// <summary>
    /// StructProperty: CachedImpactVector
    /// </summary>
    public unsafe ref System.Numerics.Vector3 CachedImpactVector
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 504);

    /// <summary>
    /// FloatProperty: RailFreezeSpeed
    /// </summary>
    public unsafe float RailFreezeSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    /// <summary>
    /// FloatProperty: RailFreezeDistanceCovered
    /// </summary>
    public unsafe float RailFreezeDistanceCovered
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// FloatProperty: RailFreezeMaxDistance
    /// </summary>
    public unsafe float RailFreezeMaxDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }

    /// <summary>
    /// ArrayProperty: RailFreezeMaterialInstances
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant> RailFreezeMaterialInstances
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant>>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    /// <summary>
    /// ArrayProperty: RailFreezeMaterialInterfaceRecord
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInterface> RailFreezeMaterialInterfaceRecord
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInterface>>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// ArrayProperty: RailchaserNodesInLogicalOrder
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RFreezeRailChaserNode> RailchaserNodesInLogicalOrder
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RFreezeRailChaserNode>>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    /// <summary>
    /// FloatProperty: RailChaserInitialChainDistance
    /// </summary>
    public unsafe float RailChaserInitialChainDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }

    /// <summary>
    /// ArrayProperty: RailChaserSparklies
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.REmitter> RailChaserSparklies
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.REmitter>>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }

    /// <summary>
    /// ObjectProperty: RailChaserFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem RailChaserFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    /// <summary>
    /// ObjectProperty: RPC
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerController RPC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerController>(Ptr + 584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 584); }
    }
}
