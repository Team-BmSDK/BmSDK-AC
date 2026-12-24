namespace BmSDK.Engine;

public partial class ParticleModuleCollision : BmSDK.Engine.ParticleModuleCollisionBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.ParticleModuleCollision", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as ParticleModuleCollision.
    /// </summary>
    public static ParticleModuleCollision DefaultObject => (ParticleModuleCollision)StaticClass().DefaultObject;

    internal ParticleModuleCollision() { }

    /// <summary>
    /// Constructs a new ParticleModuleCollision
    /// </summary>
    public ParticleModuleCollision(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, ParticleModuleCollision Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected ParticleModuleCollision(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleCollision>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleCollision>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleCollision>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleCollision>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleCollision>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleCollision>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleCollision>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleCollision>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    /// <summary>
    /// How much to `slow' the velocity of the particle after a collision.
    /// Value is obtained using the EmitterTime at particle spawn.
    /// </summary>
    public unsafe ref BmSDK.DistributionVector.FRawDistributionVector DampingFactor
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionVector.FRawDistributionVector>(Ptr + 56);

    /// <summary>
    /// How much to `slow' the rotation of the particle after a collision.
    /// Value is obtained using the EmitterTime at particle spawn.
    /// </summary>
    public unsafe ref BmSDK.DistributionVector.FRawDistributionVector DampingFactorRotation
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionVector.FRawDistributionVector>(Ptr + 84);

    /// <summary>
    /// The maximum number of collisions a particle can have.
    /// Value is obtained using the EmitterTime at particle spawn.
    /// </summary>
    public unsafe ref BmSDK.DistributionFloat.FRawDistributionFloat MaxCollisions
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionFloat.FRawDistributionFloat>(Ptr + 112);

    /// <summary>
    /// What to do once a particles MaxCollisions is reached.
    /// One of the following:
    /// EPCC_Kill
    /// Kill the particle when MaxCollisions is reached
    /// EPCC_Freeze
    /// Freeze in place, NO MORE UPDATES
    /// EPCC_HaltCollisions,
    /// Stop collision checks, keep updating everything
    /// EPCC_FreezeTranslation,
    /// Stop translations, keep updating everything else
    /// EPCC_FreezeRotation,
    /// Stop rotations, keep updating everything else
    /// EPCC_FreezeMovement
    /// Stop all movement, keep updating
    /// </summary>
    public unsafe BmSDK.Engine.ParticleModuleCollisionBase.EParticleCollisionComplete CollisionCompletionOption
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleModuleCollisionBase.EParticleCollisionComplete>(Ptr + 140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 140); }
    }

    /// <summary>
    /// If TRUE, physic will be applied between a particle and the
    /// object it collides with.
    /// This is one-way - particle --&gt; object. The particle does
    /// not have physics applied to it - it just generates an
    /// impulse applied to the object it collides with.
    /// </summary>
    public unsafe bool bApplyPhysics
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 144); }
    }

    public unsafe bool bForceCollideZeroExtent
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 144); }
    }

    /// <summary>
    /// If TRUE, then collisions with Pawns will still react, but
    /// the UsedMaxCollisions count will not be decremented.
    /// (ie., They don't 'count' as collisions)
    /// </summary>
    public unsafe bool bPawnsDoNotDecrementCount
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 144); }
    }

    /// <summary>
    /// If TRUE, then collisions that do not have a vertical hit
    /// normal will still react, but UsedMaxCollisions count will
    /// not be decremented. (ie., They don't 'count' as collisions)
    /// Useful for having particles come to rest on floors.
    /// </summary>
    public unsafe bool bOnlyVerticalNormalsDecrementCount
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 144); }
    }

    /// <summary>
    /// If TRUE, when the WorldInfo.bDropDetail flag is set, the module will be ignored.
    /// </summary>
    public unsafe bool bDropDetail
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 144); }
    }

    public unsafe BmSDK.Engine.SoundCue SoundOnCollision
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SoundCue>(Ptr + 148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 148); }
    }

    /// <summary>
    /// The mass of the particle - for use when bApplyPhysics is TRUE.
    /// Value is obtained using the EmitterTime at particle spawn.
    /// </summary>
    public unsafe ref BmSDK.DistributionFloat.FRawDistributionFloat ParticleMass
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionFloat.FRawDistributionFloat>(Ptr + 152);

    /// <summary>
    /// The directional scalar value - used to scale the bounds to
    /// 'assist' in avoiding inter-penetration or large gaps.
    /// </summary>
    public unsafe float DirScalar
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 180); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 180); }
    }

    /// <summary>
    /// The fudge factor to use to determine vertical.
    /// True vertical will have a Hit.Normal.Z == 1.0
    /// This will allow for Z components in the range of
    /// [1.0-VerticalFudgeFactor..1.0]
    /// to count as vertical collisions.
    /// </summary>
    public unsafe float VerticalFudgeFactor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 184); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 184); }
    }

    /// <summary>
    /// How long to delay before checking a particle for collisions.
    /// Value is retrieved using the EmitterTime.
    /// During update, the particle flag IgnoreCollisions will be
    /// set until the particle RelativeTime has surpassed the
    /// DelayAmount.
    /// </summary>
    public unsafe ref BmSDK.DistributionFloat.FRawDistributionFloat DelayAmount
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionFloat.FRawDistributionFloat>(Ptr + 188);
}
