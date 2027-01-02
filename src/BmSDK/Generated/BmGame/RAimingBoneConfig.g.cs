namespace BmSDK.BmGame;

public partial class RAimingBoneConfig : BmSDK.BmGame.RConfig, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RAimingBoneConfig", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RAimingBoneConfig.
    /// </summary>
    public static RAimingBoneConfig DefaultObject => (RAimingBoneConfig)StaticClass().DefaultObject;

    internal RAimingBoneConfig() { }

    /// <summary>
    /// Constructs a new RAimingBoneConfig
    /// </summary>
    public RAimingBoneConfig(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RAimingBoneConfig Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RAimingBoneConfig(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAimingBoneConfig>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAimingBoneConfig>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAimingBoneConfig>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAimingBoneConfig>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAimingBoneConfig>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAimingBoneConfig>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAimingBoneConfig>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAimingBoneConfig>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues Spine
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 44);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues Spine1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 80);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues Spine2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 116);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues Spine3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 152);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues Neck
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 188);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues Head
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 224);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues LeftClavicle
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 260);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues LeftUpperArm
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 296);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues RightClavicle
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 332);

    public unsafe ref BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues RightUpperArm
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAimingBoneConfig.FAimingBoneValues>(Ptr + 368);

    [StructLayout(LayoutKind.Explicit, Size = 36)]
    public partial record struct FAimingBoneValues
    {
        public unsafe System.Numerics.Vector3 GroupProportion
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe System.Numerics.Vector3 PositiveLimit
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public unsafe System.Numerics.Vector3 NegativeLimit
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(Ptr + 24); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 24); }; }
        }

        public readonly bool Equals(FAimingBoneValues other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }
}
