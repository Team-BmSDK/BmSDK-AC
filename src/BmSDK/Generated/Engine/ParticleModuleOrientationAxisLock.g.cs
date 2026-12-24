namespace BmSDK.Engine;

public partial class ParticleModuleOrientationAxisLock : BmSDK.Engine.ParticleModuleOrientationBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.ParticleModuleOrientationAxisLock", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as ParticleModuleOrientationAxisLock.
    /// </summary>
    public static ParticleModuleOrientationAxisLock DefaultObject => (ParticleModuleOrientationAxisLock)StaticClass().DefaultObject;

    internal ParticleModuleOrientationAxisLock() { }

    /// <summary>
    /// Constructs a new ParticleModuleOrientationAxisLock
    /// </summary>
    public ParticleModuleOrientationAxisLock(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, ParticleModuleOrientationAxisLock Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected ParticleModuleOrientationAxisLock(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrientationAxisLock>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrientationAxisLock>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrientationAxisLock>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrientationAxisLock>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrientationAxisLock>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrientationAxisLock>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrientationAxisLock>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleOrientationAxisLock>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    /// <summary>
    /// The lock axis flag setting.
    /// <br/>Can be one of the following:
    /// <list type="bullet">
    /// <item>EPAL_NONE No locking to an axis.</item>
    /// <item>EPAL_X Lock the sprite facing towards +X.</item>
    /// <item>EPAL_Y Lock the sprite facing towards +Y.</item>
    /// <item>EPAL_Z Lock the sprite facing towards +Z.</item>
    /// <item>EPAL_NEGATIVE_X Lock the sprite facing towards -X.</item>
    /// <item>EPAL_NEGATIVE_Y Lock the sprite facing towards -Y.</item>
    /// <item>EPAL_NEGATIVE_Z Lock the sprite facing towards -Z.</item>
    /// <item>EPAL_ROTATE_X Lock the sprite rotation on the X-axis.</item>
    /// <item>EPAL_ROTATE_Y Lock the sprite rotation on the Y-axis.</item>
    /// <item>EPAL_ROTATE_Z Lock the sprite rotation on the Z-axis.</item>
    /// </list>
    /// </summary>
    public unsafe BmSDK.Engine.ParticleModuleOrientationAxisLock.EParticleAxisLock LockAxisFlags
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleModuleOrientationAxisLock.EParticleAxisLock>(Ptr + 56); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }
    }

    /// <summary>
    /// Flags indicating lock
    /// </summary>
    public enum EParticleAxisLock : byte
    {
        /// <summary>
        /// No locking to an axis...
        /// </summary>
        EPAL_NONE = 0,
        /// <summary>
        /// Lock the sprite facing towards the positive X-axis
        /// </summary>
        EPAL_X = 1,
        /// <summary>
        /// Lock the sprite facing towards the positive Y-axis
        /// </summary>
        EPAL_Y = 2,
        /// <summary>
        /// Lock the sprite facing towards the positive Z-axis
        /// </summary>
        EPAL_Z = 3,
        /// <summary>
        /// Lock the sprite facing towards the negative X-axis
        /// </summary>
        EPAL_NEGATIVE_X = 4,
        /// <summary>
        /// Lock the sprite facing towards the negative Y-axis
        /// </summary>
        EPAL_NEGATIVE_Y = 5,
        /// <summary>
        /// Lock the sprite facing towards the negative Z-axis
        /// </summary>
        EPAL_NEGATIVE_Z = 6,
        /// <summary>
        /// Lock the sprite rotation on the X-axis
        /// </summary>
        EPAL_ROTATE_X = 7,
        /// <summary>
        /// Lock the sprite rotation on the Y-axis
        /// </summary>
        EPAL_ROTATE_Y = 8,
        /// <summary>
        /// Lock the sprite rotation on the Z-axis
        /// </summary>
        EPAL_ROTATE_Z = 9,
        EPAL_MAX = 10,
    }
}
