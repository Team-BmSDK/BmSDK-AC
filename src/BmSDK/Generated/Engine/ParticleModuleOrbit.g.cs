namespace BmSDK.Engine;

public partial class ParticleModuleOrbit : BmSDK.Engine.ParticleModuleOrbitBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.ParticleModuleOrbit", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as ParticleModuleOrbit.
    /// </summary>
    public static ParticleModuleOrbit DefaultObject => (ParticleModuleOrbit)StaticClass().DefaultObject;

    internal ParticleModuleOrbit() { }

    /// <summary>
    /// Constructs a new ParticleModuleOrbit
    /// </summary>
    public ParticleModuleOrbit(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, ParticleModuleOrbit Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected ParticleModuleOrbit(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrbit>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrbit>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrbit>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrbit>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrbit>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrbit>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrbit>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrbit>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    /// <summary>
    /// Container struct for holding options on the data updating for the module.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FOrbitOptions
    {
        /// <summary>
        /// Whether to process the data during spawning.
        /// </summary>
        public unsafe bool bProcessDuringSpawn
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// Whether to process the data during updating.
        /// </summary>
        public unsafe bool bProcessDuringUpdate
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// Whether to use emitter time during data retrieval.
        /// </summary>
        public unsafe bool bUseEmitterTime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 4) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        public readonly bool Equals(FOrbitOptions other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Orbit modules will chain together in the order they appear in the module stack. The combination of a module with the one prior to it is defined by using one of the following enumerations:
    /// <list type="bullet">
    /// <item>EOChainMode_Add Add the values to the previous results</item>
    /// <item>EOChainMode_Scale Multiply the values by the previous results</item>
    /// <item>EOChainMode_Link 'Break' the chain and apply the values from the previous results</item>
    /// </list>
    /// </summary>
    public unsafe BmSDK.Engine.ParticleModuleOrbit.EOrbitChainMode ChainMode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleModuleOrbit.EOrbitChainMode>(Ptr + 60); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }
    }

    /// <summary>
    /// The amount to offset the sprite from the particle position.
    /// </summary>
    public unsafe ref BmSDK.DistributionVector.FRawDistributionVector OffsetAmount
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionVector.FRawDistributionVector>(Ptr + 64);

    /// <summary>
    /// The options associated with the OffsetAmount look-up.
    /// </summary>
    public unsafe ref BmSDK.Engine.ParticleModuleOrbit.FOrbitOptions OffsetOptions
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.ParticleModuleOrbit.FOrbitOptions>(Ptr + 92);

    /// <summary>
    /// The amount (in 'turns') to rotate the offset about the particle position.
    /// <list type="bullet">
    /// <item>0.0 = no rotation</item>
    /// <item>0.5 = 180 degree rotation</item>
    /// <item>1.0 = 360 degree rotation</item>
    /// </list>
    /// </summary>
    public unsafe ref BmSDK.DistributionVector.FRawDistributionVector RotationAmount
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionVector.FRawDistributionVector>(Ptr + 96);

    /// <summary>
    /// The options associated with the RotationAmount look-up.
    /// </summary>
    public unsafe ref BmSDK.Engine.ParticleModuleOrbit.FOrbitOptions RotationOptions
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.ParticleModuleOrbit.FOrbitOptions>(Ptr + 124);

    /// <summary>
    /// The rate (in 'turns') at which to rotate the offset about the particle positon.
    /// <list type="bullet">
    /// <item>0.0 = no rotation</item>
    /// <item>0.5 = 180 degree rotation</item>
    /// <item>1.0 = 360 degree rotation</item>
    /// </list>
    /// </summary>
    public unsafe ref BmSDK.DistributionVector.FRawDistributionVector RotationRateAmount
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionVector.FRawDistributionVector>(Ptr + 128);

    /// <summary>
    /// The options associated with the RotationRateAmount look-up.
    /// </summary>
    public unsafe ref BmSDK.Engine.ParticleModuleOrbit.FOrbitOptions RotationRateOptions
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.ParticleModuleOrbit.FOrbitOptions>(Ptr + 156);

    public enum EOrbitChainMode : byte
    {
        /// <summary>
        /// Add the module values to the previous results
        /// </summary>
        EOChainMode_Add = 0,
        /// <summary>
        /// Multiply the module values by the previous results
        /// </summary>
        EOChainMode_Scale = 1,
        /// <summary>
        /// 'Break' the chain and apply the values from the previous results
        /// </summary>
        EOChainMode_Link = 2,
        EOChainMode_MAX = 3,
    }
}
