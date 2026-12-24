namespace BmSDK.Engine;

/// <summary>
/// Keyframe reduction algorithm that simply removes keys which are linear interpolations of surrounding keys.
/// </summary>
public partial class AnimationCompressionAlgorithm_RemoveLinearKeys : BmSDK.Engine.AnimationCompressionAlgorithm, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.AnimationCompressionAlgorithm_RemoveLinearKeys", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as AnimationCompressionAlgorithm_RemoveLinearKeys.
    /// </summary>
    public static AnimationCompressionAlgorithm_RemoveLinearKeys DefaultObject => (AnimationCompressionAlgorithm_RemoveLinearKeys)StaticClass().DefaultObject;

    internal AnimationCompressionAlgorithm_RemoveLinearKeys() { }

    /// <summary>
    /// Constructs a new AnimationCompressionAlgorithm_RemoveLinearKeys
    /// </summary>
    public AnimationCompressionAlgorithm_RemoveLinearKeys(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, AnimationCompressionAlgorithm_RemoveLinearKeys Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected AnimationCompressionAlgorithm_RemoveLinearKeys(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AnimationCompressionAlgorithm_RemoveLinearKeys>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AnimationCompressionAlgorithm_RemoveLinearKeys>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AnimationCompressionAlgorithm_RemoveLinearKeys>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AnimationCompressionAlgorithm_RemoveLinearKeys>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AnimationCompressionAlgorithm_RemoveLinearKeys>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AnimationCompressionAlgorithm_RemoveLinearKeys>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AnimationCompressionAlgorithm_RemoveLinearKeys>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AnimationCompressionAlgorithm_RemoveLinearKeys>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    /// <summary>
    /// Maximum position difference to use when testing if an animation key may be removed. Lower values retain more keys, but yield less compression.
    /// </summary>
    public unsafe float MaxPosDiff
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 64); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 64); }
    }

    /// <summary>
    /// Maximum angle difference to use when testing if an animation key may be removed. Lower values retain more keys, but yield less compression.
    /// </summary>
    public unsafe float MaxAngleDiff
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 68); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 68); }
    }

    /// <summary>
    /// As keys are tested for removal, we monitor the effects all the way down to the end effectors.
    /// If their position changes by more than this amount as a result of removing a key, the key will be retained.
    /// This value is used for all bones except the end-effectors parent.
    /// </summary>
    public unsafe float MaxEffectorDiff
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    /// <summary>
    /// As keys are tested for removal, we monitor the effects all the way down to the end effectors.
    /// If their position changes by more than this amount as a result of removing a key, the key will be retained.
    /// This value is used for the end-effectors parent, allowing tighter restrictions near the end of a skeletal chain.
    /// </summary>
    public unsafe float MinEffectorDiff
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 76); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 76); }
    }

    /// <summary>
    /// Error threshold for End Effectors with Sockets attached to them.
    /// Typically more important bone, where we want to be less aggressive with compression.
    /// </summary>
    public unsafe float EffectorDiffSocket
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 80); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 80); }
    }

    /// <summary>
    /// A scale value which increases the likelihood that a bone will retain a key if it's parent also had a key at the same time position.
    /// Higher values can remove shaking artifacts from the animation, at the cost of compression.
    /// </summary>
    public unsafe float ParentKeyScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    /// <summary>
    /// <list type="bullet">
    /// <item>TRUE = As the animation is compressed, adjust animated nodes to compensate for compression error.</item>
    /// <item>FALSE= Do not adjust animated nodes.</item>
    /// </list>
    /// </summary>
    public unsafe bool bRetarget
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 88) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 88); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 88); }
    }

    /// <summary>
    /// Controls whether the final filtering step will occur, or only the retargetting after bitwise compression.
    /// If both this and bRetarget are false, then the linear compressor will do no better than the underlying bitwise compressor, extremely slowly.
    /// </summary>
    public unsafe bool bActuallyFilterLinearKeys
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 88) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 88); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 88); }
    }
}
