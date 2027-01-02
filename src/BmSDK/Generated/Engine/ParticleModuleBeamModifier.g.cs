namespace BmSDK.Engine;

/// <summary>
/// This module implements a single modifier for a beam emitter.
/// </summary>
public partial class ParticleModuleBeamModifier : BmSDK.Engine.ParticleModuleBeamBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.ParticleModuleBeamModifier", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as ParticleModuleBeamModifier.
    /// </summary>
    public static ParticleModuleBeamModifier DefaultObject => (ParticleModuleBeamModifier)StaticClass().DefaultObject;

    internal ParticleModuleBeamModifier() { }

    /// <summary>
    /// Constructs a new ParticleModuleBeamModifier
    /// </summary>
    public ParticleModuleBeamModifier(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, ParticleModuleBeamModifier Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected ParticleModuleBeamModifier(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleBeamModifier>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleBeamModifier>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleBeamModifier>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleBeamModifier>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleBeamModifier>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleBeamModifier>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleBeamModifier>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleBeamModifier>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    [StructLayout(LayoutKind.Explicit, Size = 4)]
    public partial record struct FBeamModifierOptions
    {
        /// <summary>
        /// If TRUE, modify the value associated with this grouping.
        /// </summary>
        public unsafe bool bModify
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// If TRUE, scale the associated value by the given value.
        /// </summary>
        public unsafe bool bScale
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 2) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        /// <summary>
        /// If TRUE, lock the modifier to the life of the particle.
        /// </summary>
        public unsafe bool bLock
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0) & 4) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 0); }; }
        }

        public readonly bool Equals(FBeamModifierOptions other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Whether this module modifies the Source or the Target.
    /// </summary>
    public unsafe BmSDK.Engine.ParticleModuleBeamModifier.BeamModifierType ModifierType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleModuleBeamModifier.BeamModifierType>(Ptr + 56); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }
    }

    /// <summary>
    /// The options associated with the position.
    /// </summary>
    public unsafe ref BmSDK.Engine.ParticleModuleBeamModifier.FBeamModifierOptions PositionOptions
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.ParticleModuleBeamModifier.FBeamModifierOptions>(Ptr + 60);

    /// <summary>
    /// The value to use when modifying the position.
    /// </summary>
    public unsafe ref BmSDK.DistributionVector.FRawDistributionVector Position
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionVector.FRawDistributionVector>(Ptr + 64);

    /// <summary>
    /// The options associated with the Tangent.
    /// </summary>
    public unsafe ref BmSDK.Engine.ParticleModuleBeamModifier.FBeamModifierOptions TangentOptions
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.ParticleModuleBeamModifier.FBeamModifierOptions>(Ptr + 92);

    /// <summary>
    /// The value to use when modifying the Tangent.
    /// </summary>
    public unsafe ref BmSDK.DistributionVector.FRawDistributionVector Tangent
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionVector.FRawDistributionVector>(Ptr + 96);

    /// <summary>
    /// If TRUE, don't transform the tangent modifier into the tangent basis.
    /// </summary>
    public unsafe bool bAbsoluteTangent
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 124) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 124); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 124); }
    }

    /// <summary>
    /// The options associated with the Strength.
    /// </summary>
    public unsafe ref BmSDK.Engine.ParticleModuleBeamModifier.FBeamModifierOptions StrengthOptions
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.ParticleModuleBeamModifier.FBeamModifierOptions>(Ptr + 128);

    /// <summary>
    /// The value to use when modifying the Strength.
    /// </summary>
    public unsafe ref BmSDK.DistributionFloat.FRawDistributionFloat Strength
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.DistributionFloat.FRawDistributionFloat>(Ptr + 132);

    /// <summary>
    /// What to modify.
    /// </summary>
    public enum BeamModifierType : byte
    {
        /// <summary>
        /// Modify the source of the beam.
        /// </summary>
        PEB2MT_Source = 0,
        /// <summary>
        /// Modify the target of the beam.
        /// </summary>
        PEB2MT_Target = 1,
        PEB2MT_MAX = 2,
    }
}
