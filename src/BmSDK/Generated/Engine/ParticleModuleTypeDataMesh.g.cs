namespace BmSDK.Engine;

public partial class ParticleModuleTypeDataMesh : BmSDK.Engine.ParticleModuleTypeDataBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.ParticleModuleTypeDataMesh", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as ParticleModuleTypeDataMesh.
    /// </summary>
    public static ParticleModuleTypeDataMesh DefaultObject => (ParticleModuleTypeDataMesh)StaticClass().DefaultObject;

    internal ParticleModuleTypeDataMesh() { }

    /// <summary>
    /// Constructs a new ParticleModuleTypeDataMesh
    /// </summary>
    public ParticleModuleTypeDataMesh(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, ParticleModuleTypeDataMesh Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected ParticleModuleTypeDataMesh(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleTypeDataMesh>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleTypeDataMesh>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleTypeDataMesh>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleTypeDataMesh>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleTypeDataMesh>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleTypeDataMesh>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<ParticleModuleTypeDataMesh>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<ParticleModuleTypeDataMesh>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    public enum EMeshCameraFacingOptions : byte
    {
        XAxisFacing_NoUp = 0,
        XAxisFacing_ZUp = 1,
        XAxisFacing_NegativeZUp = 2,
        XAxisFacing_YUp = 3,
        XAxisFacing_NegativeYUp = 4,
        LockedAxis_ZAxisFacing = 5,
        LockedAxis_NegativeZAxisFacing = 6,
        LockedAxis_YAxisFacing = 7,
        LockedAxis_NegativeYAxisFacing = 8,
        VelocityAligned_ZAxisFacing = 9,
        VelocityAligned_NegativeZAxisFacing = 10,
        VelocityAligned_YAxisFacing = 11,
        VelocityAligned_NegativeYAxisFacing = 12,
        EMeshCameraFacingOptions_MAX = 13,
    }

    public enum EMeshCameraFacingUpAxis : byte
    {
        CameraFacing_NoneUP = 0,
        CameraFacing_ZUp = 1,
        CameraFacing_NegativeZUp = 2,
        CameraFacing_YUp = 3,
        CameraFacing_NegativeYUp = 4,
        CameraFacing_MAX = 5,
    }

    public enum EMeshScreenAlignment : byte
    {
        PSMA_MeshFaceCameraWithRoll = 0,
        PSMA_MeshFaceCameraWithSpin = 1,
        PSMA_MeshFaceCameraWithLockedAxis = 2,
        PSMA_MAX = 3,
    }

    /// <summary>
    /// The static mesh to render at the particle positions
    /// </summary>
    public unsafe BmSDK.Engine.StaticMesh Mesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.StaticMesh>(Ptr + 56); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }
    }

    /// <summary>
    /// If TRUE, has the meshes cast shadows
    /// </summary>
    public unsafe bool CastShadows
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 60); }
    }

    /// <summary>
    /// UNUSED (the collision module dictates doing collisions)
    /// </summary>
    public unsafe bool DoCollisions
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 60); }
    }

    /// <summary>
    /// Allow this mesh emitter to render using motion blur. This adds a velocity rendering pass
    /// </summary>
    public unsafe bool bAllowMotionBlur
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 60); }
    }

    /// <summary>
    /// If TRUE, use the emitter material when rendering rather than the one applied to the static mesh model.
    /// </summary>
    public unsafe bool bOverrideMaterial
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 60); }
    }

    /// <summary>
    /// If TRUE, then point the X-axis of the mesh towards the camera.
    /// <br/>When set, AxisLockOption as well as all other locked axis/screen alignment settings are ignored.
    /// </summary>
    public unsafe bool bCameraFacing
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 60); }
    }

    /// <summary>
    /// If TRUE, apply 'sprite' particle rotation about the orientation axis (direction mesh is pointing).
    /// <br/>If FALSE, apply 'sprite' particle rotation about the camera facing axis.
    /// </summary>
    public unsafe bool bApplyParticleRotationAsSpin
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 60); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 60); }
    }

    /// <summary>
    /// The alignment to use on the meshes emitted.
    /// <br/>The RequiredModule-&gt;ScreenAlignment MUST be set to PSA_TypeSpecific to use. One of the following:
    /// <br/>PSMA_MeshFaceCameraWithRoll
    /// <br/>Face the camera allowing for rotation around the mesh-to-camera vector (amount provided by the standard particle sprite rotation).
    /// <br/>PSMA_MeshFaceCameraWithSpin
    /// <br/>Face the camera allowing for the mesh to rotate about the tangential axis.
    /// <br/>PSMA_MeshFaceCameraWithLockedAxis
    /// <br/>Face the camera while maintaining the up vector as the locked direction.
    /// </summary>
    public unsafe BmSDK.Engine.ParticleModuleTypeDataMesh.EMeshScreenAlignment MeshAlignment
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleModuleTypeDataMesh.EMeshScreenAlignment>(Ptr + 64); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 64); }
    }

    /// <summary>
    /// The axis to lock the mesh on. This overrides TypeSpecific mesh alignment as well as the LockAxis module.
    /// <list type="bullet">
    /// <item>EPAL_NONE - No locking to an axis.</item>
    /// <item>EPAL_X - Lock the mesh X-axis facing towards +X.</item>
    /// <item>EPAL_Y - Lock the mesh X-axis facing towards +Y.</item>
    /// <item>EPAL_Z - Lock the mesh X-axis facing towards +Z.</item>
    /// <item>EPAL_NEGATIVE_X - Lock the mesh X-axis facing towards -X.</item>
    /// <item>EPAL_NEGATIVE_Y - Lock the mesh X-axis facing towards -Y.</item>
    /// <item>EPAL_NEGATIVE_Z - Lock the mesh X-axis facing towards -Z.</item>
    /// <item>EPAL_ROTATE_X - Ignored for mesh emitters. Treated as EPAL_NONE.</item>
    /// <item>EPAL_ROTATE_Y - Ignored for mesh emitters. Treated as EPAL_NONE.</item>
    /// <item>EPAL_ROTATE_Z - Ignored for mesh emitters. Treated as EPAL_NONE.</item>
    /// </list>
    /// </summary>
    public unsafe BmSDK.Engine.ParticleModuleOrientationAxisLock.EParticleAxisLock AxisLockOption
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleModuleOrientationAxisLock.EParticleAxisLock>(Ptr + 65); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 65); }
    }

    /// <summary>
    /// The axis of the mesh to point up when camera facing the X-axis.
    /// <list type="bullet">
    /// <item>CameraFacing_NoneUP No attempt to face an axis up or down.</item>
    /// <item>CameraFacing_ZUp Z-axis of the mesh should attempt to point up.</item>
    /// <item>CameraFacing_NegativeZUp Z-axis of the mesh should attempt to point down.</item>
    /// <item>CameraFacing_YUp Y-axis of the mesh should attempt to point up.</item>
    /// <item>CameraFacing_NegativeYUp Y-axis of the mesh should attempt to point down.</item>
    /// </list>
    /// </summary>
    public unsafe BmSDK.Engine.ParticleModuleTypeDataMesh.EMeshCameraFacingUpAxis CameraFacingUpAxisOption
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleModuleTypeDataMesh.EMeshCameraFacingUpAxis>(Ptr + 66); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 66); }
    }

    /// <summary>
    /// The camera facing option to use:
    /// <br/>All camera facing options without locked axis assume X-axis will be facing the camera.
    /// <br/>XAxisFacing_NoUp - X-axis camera facing, no attempt to face an axis up or down.
    /// <br/>XAxisFacing_ZUp - X-axis camera facing, Z-axis of the mesh should attempt to point up.
    /// <br/>XAxisFacing_NegativeZUp - X-axis camera facing, Z-axis of the mesh should attempt to point down.
    /// <br/>XAxisFacing_YUp - X-axis camera facing, Y-axis of the mesh should attempt to point up.
    /// <br/>XAxisFacing_NegativeYUp - X-axis camera facing, Y-axis of the mesh should attempt to point down. All axis-locked camera facing options assume the AxisLockOption is set. EPAL_NONE will be treated as EPAL_X.
    /// <br/>LockedAxis_ZAxisFacing - X-axis locked on AxisLockOption axis, rotate Z-axis of the mesh to face towards camera.
    /// <br/>LockedAxis_NegativeZAxisFacing - X-axis locked on AxisLockOption axis, rotate Z-axis of the mesh to face away from camera.
    /// <br/>LockedAxis_YAxisFacing - X-axis locked on AxisLockOption axis, rotate Y-axis of the mesh to face towards camera.
    /// <br/>LockedAxis_NegativeYAxisFacing - X-axis locked on AxisLockOption axis, rotate Y-axis of the mesh to face away from camera. All velocity-aligned options do NOT require the ScreenAlignment be set to PSA_Velocity.
    /// <br/>Doing so will result in additional work being performed... (it will orient the mesh twice).
    /// <br/>VelocityAligned_ZAxisFacing - X-axis aligned to the velocity, rotate the Z-axis of the mesh to face towards camera.
    /// <br/>VelocityAligned_NegativeZAxisFacing - X-axis aligned to the velocity, rotate the Z-axis of the mesh to face away from camera.
    /// <br/>VelocityAligned_YAxisFacing - X-axis aligned to the velocity, rotate the Y-axis of the mesh to face towards camera.
    /// <br/>VelocityAligned_NegativeYAxisFacing - X-axis aligned to the velocity, rotate the Y-axis of the mesh to face away from camera.
    /// </summary>
    public unsafe BmSDK.Engine.ParticleModuleTypeDataMesh.EMeshCameraFacingOptions CameraFacingOption
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleModuleTypeDataMesh.EMeshCameraFacingOptions>(Ptr + 67); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 67); }
    }

    /// <summary>
    /// The 'pre' rotation pitch (in degrees) to apply to the static mesh used.
    /// </summary>
    public unsafe float Pitch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 68); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 68); }
    }

    /// <summary>
    /// The 'pre' rotation roll (in degrees) to apply to the static mesh used.
    /// </summary>
    public unsafe float Roll
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    /// <summary>
    /// The 'pre' rotation yaw (in degrees) to apply to the static mesh used.
    /// </summary>
    public unsafe float Yaw
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 76); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 76); }
    }
}
