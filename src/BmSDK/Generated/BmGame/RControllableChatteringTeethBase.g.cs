#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RControllableChatteringTeethBase<br/>
/// (size = 1148)
/// (flags = 142607030)
/// </summary>
public partial class RControllableChatteringTeethBase : BmSDK.Engine.Pawn, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RControllableChatteringTeethBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RControllableChatteringTeethBase.
    /// </summary>
    public static RControllableChatteringTeethBase DefaultObject => (RControllableChatteringTeethBase)StaticClass().DefaultObject;

    internal RControllableChatteringTeethBase() { }

    /// <summary>
    /// Constructs a new RControllableChatteringTeethBase
    /// </summary>
    public RControllableChatteringTeethBase(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RControllableChatteringTeethBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RControllableChatteringTeethBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RControllableChatteringTeethBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RControllableChatteringTeethBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RControllableChatteringTeethBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RControllableChatteringTeethBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RControllableChatteringTeethBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RControllableChatteringTeethBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RControllableChatteringTeethBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_AlertPeopleToExplosion;
    /// <summary>
    /// Function: AlertPeopleToExplosion
    /// </summary>
    public unsafe virtual void AlertPeopleToExplosion()
    {
        var funcManaged = this.FindFunction(ref __name_AlertPeopleToExplosion, "AlertPeopleToExplosion", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamageNearbyFractureWalls;
    /// <summary>
    /// Function: DamageNearbyFractureWalls
    /// </summary>
    public unsafe virtual void DamageNearbyFractureWalls()
    {
        var funcManaged = this.FindFunction(ref __name_DamageNearbyFractureWalls, "DamageNearbyFractureWalls", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamageNearbyPeople;
    /// <summary>
    /// Function: DamageNearbyPeople
    /// </summary>
    public unsafe virtual void DamageNearbyPeople()
    {
        var funcManaged = this.FindFunction(ref __name_DamageNearbyPeople, "DamageNearbyPeople", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerExplodeEffects;
    /// <summary>
    /// Function: TriggerExplodeEffects
    /// </summary>
    public unsafe virtual void TriggerExplodeEffects()
    {
        var funcManaged = this.FindFunction(ref __name_TriggerExplodeEffects, "TriggerExplodeEffects", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerDropSound;
    /// <summary>
    /// Function: TriggerDropSound
    /// </summary>
    public unsafe virtual void TriggerDropSound()
    {
        var funcManaged = this.FindFunction(ref __name_TriggerDropSound, "TriggerDropSound", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerExplosionRumble;
    /// <summary>
    /// Function: TriggerExplosionRumble
    /// </summary>
    public unsafe virtual void TriggerExplosionRumble()
    {
        var funcManaged = this.FindFunction(ref __name_TriggerExplosionRumble, "TriggerExplosionRumble", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ApplyExplosionCameraShake;
    /// <summary>
    /// Function: ApplyExplosionCameraShake
    /// </summary>
    public unsafe virtual void ApplyExplosionCameraShake()
    {
        var funcManaged = this.FindFunction(ref __name_ApplyExplosionCameraShake, "ApplyExplosionCameraShake", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveTeethPhysics;
    /// <summary>
    /// Function: RemoveTeethPhysics
    /// </summary>
    public unsafe virtual void RemoveTeethPhysics()
    {
        var funcManaged = this.FindFunction(ref __name_RemoveTeethPhysics, "RemoveTeethPhysics", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FinishStandSpecialMove;
    /// <summary>
    /// Function: FinishStandSpecialMove
    /// </summary>
    public unsafe virtual void FinishStandSpecialMove()
    {
        var funcManaged = this.FindFunction(ref __name_FinishStandSpecialMove, "FinishStandSpecialMove", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DestroyTeethCamera;
    /// <summary>
    /// Function: DestroyTeethCamera
    /// </summary>
    public unsafe virtual void DestroyTeethCamera()
    {
        var funcManaged = this.FindFunction(ref __name_DestroyTeethCamera, "DestroyTeethCamera", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DestroyTeeth;
    /// <summary>
    /// Function: DestroyTeeth
    /// </summary>
    public unsafe virtual void DestroyTeeth()
    {
        var funcManaged = this.FindFunction(ref __name_DestroyTeeth, "DestroyTeeth", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayPreExplodeAnim;
    /// <summary>
    /// Function: PlayPreExplodeAnim
    /// </summary>
    public unsafe virtual void PlayPreExplodeAnim()
    {
        var funcManaged = this.FindFunction(ref __name_PlayPreExplodeAnim, "PlayPreExplodeAnim", false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetJumpBlenderAnimNode;
    /// <summary>
    /// Function: GetJumpBlenderAnimNode
    /// </summary>
    public unsafe virtual BmSDK.Engine.AnimNodeCrossfader GetJumpBlenderAnimNode()
    {
        var funcManaged = this.FindFunction(ref __name_GetJumpBlenderAnimNode, "GetJumpBlenderAnimNode", false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimNodeCrossfader>(paramsPtr + 0);
    }

    /// <summary>
    /// ByteProperty: TeethState
    /// </summary>
    public unsafe BmSDK.BmGame.RControllableChatteringTeethBase.EChatteringTeethState TeethState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RControllableChatteringTeethBase.EChatteringTeethState>(Ptr + 1092); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1092); }
    }

    /// <summary>
    /// ByteProperty: ExplosionOutcome
    /// </summary>
    public unsafe BmSDK.BmGame.RControllableChatteringTeethBase.EExplosionOutcome ExplosionOutcome
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RControllableChatteringTeethBase.EExplosionOutcome>(Ptr + 1093); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1093); }
    }

    /// <summary>
    /// ObjectProperty: Input
    /// </summary>
    public unsafe BmSDK.BmGame.RPlayerInput Input
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerInput>(Ptr + 1096); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1096); }
    }

    /// <summary>
    /// BoolProperty: bExploded
    /// </summary>
    public unsafe bool bExploded
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1100) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1100); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1100); }
    }

    /// <summary>
    /// BoolProperty: bExplosionTriggered
    /// </summary>
    public unsafe bool bExplosionTriggered
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1100) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1100); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1100); }
    }

    /// <summary>
    /// FloatProperty: MinJumpingFloorAngle
    /// </summary>
    public unsafe float MinJumpingFloorAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1104); }
    }

    /// <summary>
    /// FloatProperty: JumpBlendTime
    /// </summary>
    public unsafe float JumpBlendTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1108); }
    }

    /// <summary>
    /// FloatProperty: MinVillainDistanceBeforeAutoExplode
    /// </summary>
    public unsafe float MinVillainDistanceBeforeAutoExplode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1112); }
    }

    /// <summary>
    /// FloatProperty: MaxTurnSpeed
    /// </summary>
    public unsafe float MaxTurnSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1116); }
    }

    /// <summary>
    /// FloatProperty: AutoExplodeTimer
    /// </summary>
    public unsafe float AutoExplodeTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1120); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1120); }
    }

    /// <summary>
    /// FloatProperty: AutoExplodeDelay
    /// </summary>
    public unsafe float AutoExplodeDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1124); }
    }

    /// <summary>
    /// FloatProperty: ActualExplodeDelay
    /// </summary>
    public unsafe float ActualExplodeDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1128); }
    }

    /// <summary>
    /// ObjectProperty: SpawnGadget
    /// </summary>
    public unsafe BmSDK.Engine.Actor SpawnGadget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 1132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1132); }
    }

    /// <summary>
    /// ObjectProperty: TeethCamera
    /// </summary>
    public unsafe BmSDK.BmGame.RControllableChatteringTeethCamera TeethCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RControllableChatteringTeethCamera>(Ptr + 1136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1136); }
    }

    /// <summary>
    /// ObjectProperty: WalkLoopEvent
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent WalkLoopEvent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 1140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1140); }
    }

    /// <summary>
    /// FloatProperty: PostExplodeDelay
    /// </summary>
    public unsafe float PostExplodeDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1144); }
    }

    /// <summary>
    /// Enum: EExplosionOutcome
    /// </summary>
    public enum EExplosionOutcome : byte
    {
        EXPLOSIONOUTCOME_NotExploded = 0,
        EXPLOSIONOUTCOME_None = 1,
        EXPLOSIONOUTCOME_HitSelf = 2,
        EXPLOSIONOUTCOME_Celebration = 3,
        EXPLOSIONOUTCOME_MAX = 4,
    }

    /// <summary>
    /// Enum: EChatteringTeethState
    /// </summary>
    public enum EChatteringTeethState : byte
    {
        CHATTERINGTEETHSTATE_Walking = 0,
        CHATTERINGTEETHSTATE_TriggerExplode = 1,
        CHATTERINGTEETHSTATE_ExplodeDelay = 2,
        CHATTERINGTEETHSTATE_Explode = 3,
        CHATTERINGTEETHSTATE_PostExplodeDelay = 4,
        CHATTERINGTEETHSTATE_Destroy = 5,
        CHATTERINGTEETHSTATE_MAX = 6,
    }
}
