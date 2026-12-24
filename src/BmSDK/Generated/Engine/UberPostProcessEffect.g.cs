namespace BmSDK.Engine;

/// <summary>
/// Uber post process effect
/// </summary>
public partial class UberPostProcessEffect : BmSDK.Engine.DOFBloomMotionBlurEffect, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UberPostProcessEffect", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UberPostProcessEffect.
    /// </summary>
    public static UberPostProcessEffect DefaultObject => (UberPostProcessEffect)StaticClass().DefaultObject;

    internal UberPostProcessEffect() { }

    /// <summary>
    /// Constructs a new UberPostProcessEffect
    /// </summary>
    public UberPostProcessEffect(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, UberPostProcessEffect Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UberPostProcessEffect(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UberPostProcessEffect>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UberPostProcessEffect>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UberPostProcessEffect>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UberPostProcessEffect>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UberPostProcessEffect>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UberPostProcessEffect>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UberPostProcessEffect>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UberPostProcessEffect>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    /// <summary>
    /// Allows to specify the tone mapper function which maps HDR colors into the LDR color range.
    /// </summary>
    public enum ETonemapperType : byte
    {
        Tonemapper_Off = 0,
        Tonemapper_Filmic = 1,
        Tonemapper_Customizable = 2,
        Tonemapper_MAX = 3,
    }

    public unsafe ref System.Numerics.Vector3 SceneShadows
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 180);

    public unsafe ref System.Numerics.Vector3 SceneHighLights
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 192);

    public unsafe ref System.Numerics.Vector3 SceneMidTones
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 204);

    public unsafe float SceneDesaturation
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 216); }
    }

    public unsafe ref System.Numerics.Vector3 SceneColorize
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 220);

    /// <summary>
    /// Allows to specify the tone mapper function which maps HDR colors into the LDR color range.
    /// </summary>
    public unsafe BmSDK.Engine.UberPostProcessEffect.ETonemapperType TonemapperType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UberPostProcessEffect.ETonemapperType>(Ptr + 232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 232); }
    }

    /// <summary>
    /// This tonemapper property allows to specify the HDR brightness value that is mapping to the maximum LDR value. Brighter values will be
    /// mapped to white (good values are in the range 2 to 16). Only affects the "Customizable" tonemapper.
    /// </summary>
    public unsafe float TonemapperRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 236); }
    }

    /// <summary>
    /// This tonemapper property allows to adjust the mapping of the darker colors (tonemapper toe).
    /// As the adjustment is independent per color channel it can introduce slight shifts color and saturation changes.
    /// Only affects the "Customizable" tonemapper.
    /// <br/>0=linear .. 1=crushed darks (more filmic)
    /// </summary>
    public unsafe float TonemapperToeFactor
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }

    /// <summary>
    /// Scale the input for the tonemapper. Only used if a tonemapper is specified.
    /// &gt;=0, 0:black, 1(default), &gt;1 brighter
    /// </summary>
    public unsafe float TonemapperScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 244); }
    }

    /// <summary>
    /// The radius of the soft edge for motion blur. A value bigger than 0 enables the soft edge motion blur. The method improves motion blur
    /// by blurring the silhuette of moving objects. The method works in screen space. Therefore the performance of the method only depends
    /// on screen size, not on the object/vertex/triangle count.
    /// </summary>
    public unsafe float MotionBlurSoftEdgeKernelSize
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 248); }
    }

    /// <summary>
    /// Whether the image grain (noise) is enabled, to fight 8 bit quantization artifacts and to simulate film grain (scaled by SceneImageGrainScale)
    /// </summary>
    public unsafe bool bEnableImageGrain
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 252) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 252); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 252); }
    }

    public unsafe bool bEnableHDRTonemapper
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 252) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 252); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 252); }
    }

    /// <summary>
    /// Image grain scale, only affects the darks, &gt;=0, 0:none, 1(strong) should be less than 1
    /// </summary>
    public unsafe float SceneImageGrainScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    /// <summary>
    /// To adjust the bloom to get an extra inner, more sharp glow.
    /// <br/>0=off
    /// If this feature is used, it might costs additional performance depending on the bloom radius.
    /// However in some cases it might get faster as the bigger radius is done in lower resolution.
    /// The actual weight is computed as the ratio between all bloom weights.
    /// </summary>
    public unsafe float BloomWeightSmall
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 260); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 260); }
    }

    /// <summary>
    /// To adjust the bloom shape to reduce the extra inner and outer weight.
    /// Should be bigger than 0.
    /// However in some cases it might get faster as the bigger radius is done in lower resolution.
    /// The actual weight is computed as the ratio between all bloom weights.
    /// </summary>
    public unsafe float BloomWeightMedium
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 264); }
    }

    /// <summary>
    /// To adjust the bloom to get an extra outer, more wide spread glow.
    /// <br/>0=off
    /// If this feature is used, it might costs additional performance depending on the bloom radius.
    /// However in some cases it might get faster as the bigger radius is done in lower resolution.
    /// The actual weight is computed as the ratio between all bloom weights.
    /// </summary>
    public unsafe float BloomWeightLarge
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 268); }
    }

    /// <summary>
    /// Scales the small kernel size. A good number is in the range from 0.1 to 0.5.
    /// This property is only used if BloomWeightSmall specifies some weight.
    /// </summary>
    public unsafe float BloomSizeScaleSmall
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 272); }
    }

    /// <summary>
    /// Scales the medium kernel size. A good number is in the range from 0.5 to 1.5.
    /// </summary>
    public unsafe float BloomSizeScaleMedium
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 276); }
    }

    /// <summary>
    /// Scales the large kernel size. A good number is in the range from 2 to 4.
    /// This property is only used if BloomWeightLarge specifies some weight.
    /// </summary>
    public unsafe float BloomSizeScaleLarge
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 280); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 280); }
    }

    public unsafe float SceneHDRTonemapperScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 284); }
    }
}
