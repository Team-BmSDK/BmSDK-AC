namespace BmSDK.Engine;

/// <summary>
/// A screen space ambient occlusion implementation.
/// </summary>
public partial class AmbientOcclusionEffect : BmSDK.Engine.PostProcessEffect, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.AmbientOcclusionEffect", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as AmbientOcclusionEffect.
    /// </summary>
    public static AmbientOcclusionEffect DefaultObject => (AmbientOcclusionEffect)StaticClass().DefaultObject;

    internal AmbientOcclusionEffect() { }

    /// <summary>
    /// Constructs a new AmbientOcclusionEffect
    /// </summary>
    public AmbientOcclusionEffect(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, AmbientOcclusionEffect Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected AmbientOcclusionEffect(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AmbientOcclusionEffect>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AmbientOcclusionEffect>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AmbientOcclusionEffect>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AmbientOcclusionEffect>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AmbientOcclusionEffect>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AmbientOcclusionEffect>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<AmbientOcclusionEffect>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<AmbientOcclusionEffect>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    public enum EAmbientOcclusionQuality : byte
    {
        AO_High = 0,
        AO_Medium = 1,
        AO_Low = 2,
        AO_MAX = 3,
    }

    public unsafe float RSContrast
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    public unsafe float RSRadiusMax
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 88); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 88); }
    }

    public unsafe float RSRadiusMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 92); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 92); }
    }

    public unsafe float RSRadiusScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 96); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }
    }

    public unsafe float RSDepthTestRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 100); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 100); }
    }

    public unsafe float RSEdgeThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 104); }
    }

    /// <summary>
    /// The color that will replace scene color where there is a lot of occlusion.
    /// </summary>
    public unsafe ref BmSDK.GameObject.FLinearColor OcclusionColor
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FLinearColor>(Ptr + 108);

    /// <summary>
    /// Power to apply to the calculated occlusion value.
    /// Higher powers result in more contrast, but will need other factors like OcclusionScale to be tweaked as well.
    /// </summary>
    public unsafe float OcclusionPower
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 124); }
    }

    /// <summary>
    /// Scale to apply to the calculated occlusion value.
    /// </summary>
    public unsafe float OcclusionScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 128); }
    }

    /// <summary>
    /// Bias to apply to the calculated occlusion value.
    /// </summary>
    public unsafe float OcclusionBias
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 132); }
    }

    /// <summary>
    /// Minimum occlusion value after all other transforms have been applied.
    /// </summary>
    public unsafe float MinOcclusion
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 136); }
    }

    /// <summary>
    /// SSAO2 is SSAO with quality improvements, it is now the new method so the flag is no longer needed
    /// </summary>
    public unsafe bool SSAO2
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 140) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 140); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 140); }
    }

    /// <summary>
    /// SSAO quality improvements, less noise, more detail, no darkening of flat surfaces, no overbright on convex, parameter retweak needed
    /// </summary>
    public unsafe bool bAngleBasedSSAO
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 140) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 140); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 140); }
    }

    /// <summary>
    /// Distance to check around each pixel for occluders, in world units.
    /// </summary>
    public unsafe float OcclusionRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 144); }
    }

    /// <summary>
    /// Attenuation factor that determines how much to weigh in samples based on distance, larger values result in a faster falloff over distance.
    /// </summary>
    public unsafe float OcclusionAttenuation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 148); }
    }

    /// <summary>
    /// Quality of the ambient occlusion effect. Low quality gives the best performance and is appropriate for gameplay.
    /// Medium quality smooths noise between frames at a slightly higher performance cost. High quality uses extra samples to preserve detail.
    /// </summary>
    public unsafe BmSDK.Engine.AmbientOcclusionEffect.EAmbientOcclusionQuality OcclusionQuality
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AmbientOcclusionEffect.EAmbientOcclusionQuality>(Ptr + 152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 152); }
    }

    /// <summary>
    /// Distance at which to start fading out the occlusion factor, in world units.
    /// This is useful for hiding distant artifacts on skyboxes.
    /// </summary>
    public unsafe float OcclusionFadeoutMinDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 156); }
    }

    /// <summary>
    /// Distance at which the occlusion factor should be fully faded, in world units.
    /// </summary>
    public unsafe float OcclusionFadeoutMaxDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 160); }
    }

    /// <summary>
    /// Distance in front of a pixel that an occluder must be to be considered a different object, in world units.
    /// This threshold is used to identify halo regions around nearby objects, for example a first person weapon.
    /// </summary>
    public unsafe float HaloDistanceThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 164); }
    }

    /// <summary>
    /// Scale factor to increase HaloDistanceThreshold for distant pixels.
    /// A value of .001 would result in HaloDistanceThreshold being 1 unit larger at a distance of 1000 world units.
    /// </summary>
    public unsafe float HaloDistanceScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 168); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 168); }
    }

    /// <summary>
    /// Occlusion factor to assign to samples determined to be contributing to a halo.
    /// 0 would result in full occlusion for that sample, increasing values map to quadratically decreasing occlusion values.
    /// </summary>
    public unsafe float HaloOcclusion
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 172); }
    }

    /// <summary>
    /// Difference in depth that two pixels must be to be considered an edge, and therefore not blurred across, in world units.
    /// </summary>
    public unsafe float EdgeDistanceThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 176); }
    }

    /// <summary>
    /// Scale factor to increase EdgeDistanceThreshold for distant pixels.
    /// A value of .001 would result in EdgeDistanceThreshold being 1 unit larger at a distance of 1000 world units.
    /// </summary>
    public unsafe float EdgeDistanceScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 180); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 180); }
    }

    /// <summary>
    /// Distance in world units which should map to the kernel size in screen space.
    /// This is useful to reduce filter kernel size for distant pixels and keep detail, at the cost of leaving more noise in the result.
    /// </summary>
    public unsafe float FilterDistanceScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 184); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 184); }
    }

    /// <summary>
    /// Size of the blur filter, in pixels.
    /// </summary>
    public unsafe int FilterSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 188); }
    }

    /// <summary>
    /// Time in which the occlusion history should approximately converge.
    /// Longer times (.5s) allow more smoothing between frames and less noise but history streaking is more noticeable.
    /// 0 means the feature is off (less GPU performance and memory overhead)
    /// </summary>
    public unsafe float HistoryConvergenceTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 192); }
    }

    /// <summary>
    /// Time in which the weight history should approximately converge.
    /// </summary>
    public unsafe float HistoryWeightConvergenceTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 196); }
    }
}
