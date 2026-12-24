namespace BmSDK.BmGame;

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
    public unsafe virtual void AlertPeopleToExplosion()
    {
        if (__name_AlertPeopleToExplosion.Index == 0) __name_AlertPeopleToExplosion = new("AlertPeopleToExplosion");
        var funcManaged = this.FindFunction(__name_AlertPeopleToExplosion, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamageNearbyFractureWalls;
    public unsafe virtual void DamageNearbyFractureWalls()
    {
        if (__name_DamageNearbyFractureWalls.Index == 0) __name_DamageNearbyFractureWalls = new("DamageNearbyFractureWalls");
        var funcManaged = this.FindFunction(__name_DamageNearbyFractureWalls, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamageNearbyPeople;
    public unsafe virtual void DamageNearbyPeople()
    {
        if (__name_DamageNearbyPeople.Index == 0) __name_DamageNearbyPeople = new("DamageNearbyPeople");
        var funcManaged = this.FindFunction(__name_DamageNearbyPeople, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerExplodeEffects;
    public unsafe virtual void TriggerExplodeEffects()
    {
        if (__name_TriggerExplodeEffects.Index == 0) __name_TriggerExplodeEffects = new("TriggerExplodeEffects");
        var funcManaged = this.FindFunction(__name_TriggerExplodeEffects, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerDropSound;
    public unsafe virtual void TriggerDropSound()
    {
        if (__name_TriggerDropSound.Index == 0) __name_TriggerDropSound = new("TriggerDropSound");
        var funcManaged = this.FindFunction(__name_TriggerDropSound, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TriggerExplosionRumble;
    public unsafe virtual void TriggerExplosionRumble()
    {
        if (__name_TriggerExplosionRumble.Index == 0) __name_TriggerExplosionRumble = new("TriggerExplosionRumble");
        var funcManaged = this.FindFunction(__name_TriggerExplosionRumble, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ApplyExplosionCameraShake;
    public unsafe virtual void ApplyExplosionCameraShake()
    {
        if (__name_ApplyExplosionCameraShake.Index == 0) __name_ApplyExplosionCameraShake = new("ApplyExplosionCameraShake");
        var funcManaged = this.FindFunction(__name_ApplyExplosionCameraShake, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RemoveTeethPhysics;
    public unsafe virtual void RemoveTeethPhysics()
    {
        if (__name_RemoveTeethPhysics.Index == 0) __name_RemoveTeethPhysics = new("RemoveTeethPhysics");
        var funcManaged = this.FindFunction(__name_RemoveTeethPhysics, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FinishStandSpecialMove;
    public unsafe virtual void FinishStandSpecialMove()
    {
        if (__name_FinishStandSpecialMove.Index == 0) __name_FinishStandSpecialMove = new("FinishStandSpecialMove");
        var funcManaged = this.FindFunction(__name_FinishStandSpecialMove, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DestroyTeethCamera;
    public unsafe virtual void DestroyTeethCamera()
    {
        if (__name_DestroyTeethCamera.Index == 0) __name_DestroyTeethCamera = new("DestroyTeethCamera");
        var funcManaged = this.FindFunction(__name_DestroyTeethCamera, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DestroyTeeth;
    public unsafe virtual void DestroyTeeth()
    {
        if (__name_DestroyTeeth.Index == 0) __name_DestroyTeeth = new("DestroyTeeth");
        var funcManaged = this.FindFunction(__name_DestroyTeeth, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayPreExplodeAnim;
    public unsafe virtual void PlayPreExplodeAnim()
    {
        if (__name_PlayPreExplodeAnim.Index == 0) __name_PlayPreExplodeAnim = new("PlayPreExplodeAnim");
        var funcManaged = this.FindFunction(__name_PlayPreExplodeAnim, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetJumpBlenderAnimNode;
    public unsafe virtual BmSDK.Engine.AnimNodeCrossfader GetJumpBlenderAnimNode()
    {
        if (__name_GetJumpBlenderAnimNode.Index == 0) __name_GetJumpBlenderAnimNode = new("GetJumpBlenderAnimNode");
        var funcManaged = this.FindFunction(__name_GetJumpBlenderAnimNode, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimNodeCrossfader>(paramsPtr + 0);
    }

    public unsafe BmSDK.BmGame.RControllableChatteringTeethBase.EChatteringTeethState TeethState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RControllableChatteringTeethBase.EChatteringTeethState>(Ptr + 1092); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1092); }
    }

    public unsafe BmSDK.BmGame.RControllableChatteringTeethBase.EExplosionOutcome ExplosionOutcome
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RControllableChatteringTeethBase.EExplosionOutcome>(Ptr + 1093); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1093); }
    }

    public unsafe BmSDK.BmGame.RPlayerInput Input
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPlayerInput>(Ptr + 1096); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1096); }
    }

    public unsafe bool bExploded
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1100) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1100); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1100); }
    }

    public unsafe bool bExplosionTriggered
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1100) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1100); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 1100); }
    }

    public unsafe float MinJumpingFloorAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1104); }
    }

    public unsafe float JumpBlendTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1108); }
    }

    public unsafe float MinVillainDistanceBeforeAutoExplode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1112); }
    }

    public unsafe float MaxTurnSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1116); }
    }

    public unsafe float AutoExplodeTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1120); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1120); }
    }

    public unsafe float AutoExplodeDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1124); }
    }

    public unsafe float ActualExplodeDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1128); }
    }

    public unsafe BmSDK.Engine.Actor SpawnGadget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 1132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1132); }
    }

    public unsafe BmSDK.BmGame.RControllableChatteringTeethCamera TeethCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RControllableChatteringTeethCamera>(Ptr + 1136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1136); }
    }

    public unsafe BmSDK.Engine.AkEvent WalkLoopEvent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 1140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1140); }
    }

    public unsafe float PostExplodeDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1144); }
    }

    public enum EExplosionOutcome : byte
    {
        EXPLOSIONOUTCOME_NotExploded = 0,
        EXPLOSIONOUTCOME_None = 1,
        EXPLOSIONOUTCOME_HitSelf = 2,
        EXPLOSIONOUTCOME_Celebration = 3,
        EXPLOSIONOUTCOME_MAX = 4,
    }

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
