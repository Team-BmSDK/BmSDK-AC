namespace BmSDK.Engine;

public partial class RadialBlurComponent : BmSDK.Engine.ActorComponent, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.RadialBlurComponent", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RadialBlurComponent.
    /// </summary>
    public static RadialBlurComponent DefaultObject => (RadialBlurComponent)StaticClass().DefaultObject;

    internal RadialBlurComponent() { }

    /// <summary>
    /// Constructs a new RadialBlurComponent
    /// </summary>
    public RadialBlurComponent(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RadialBlurComponent Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RadialBlurComponent(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RadialBlurComponent>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RadialBlurComponent>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RadialBlurComponent>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RadialBlurComponent>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RadialBlurComponent>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RadialBlurComponent>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RadialBlurComponent>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RadialBlurComponent>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_OnUpdatePropertyBlurOpacity;
    /// <summary>
    /// Called from matinee code when BlurOpacity property changes.
    /// </summary>
    public unsafe virtual void OnUpdatePropertyBlurOpacity()
    {
        if (__fn_OnUpdatePropertyBlurOpacity?.IsValid != true) __fn_OnUpdatePropertyBlurOpacity = this.FindFunction("OnUpdatePropertyBlurOpacity", true);
        var funcManaged = __fn_OnUpdatePropertyBlurOpacity;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnUpdatePropertyBlurFalloffExponent;
    /// <summary>
    /// Called from matinee code when BlurFalloffExponent property changes.
    /// </summary>
    public unsafe virtual void OnUpdatePropertyBlurFalloffExponent()
    {
        if (__fn_OnUpdatePropertyBlurFalloffExponent?.IsValid != true) __fn_OnUpdatePropertyBlurFalloffExponent = this.FindFunction("OnUpdatePropertyBlurFalloffExponent", true);
        var funcManaged = __fn_OnUpdatePropertyBlurFalloffExponent;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnUpdatePropertyBlurScale;
    /// <summary>
    /// Called from matinee code when BlurScale property changes.
    /// </summary>
    public unsafe virtual void OnUpdatePropertyBlurScale()
    {
        if (__fn_OnUpdatePropertyBlurScale?.IsValid != true) __fn_OnUpdatePropertyBlurScale = this.FindFunction("OnUpdatePropertyBlurScale", true);
        var funcManaged = __fn_OnUpdatePropertyBlurScale;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetBlurOpacity;
    /// <summary>
    /// Set new blur opacity. And reattach component.
    /// </summary>
    /// <param name="InBlurOpacity">
    /// Amount to alpha blend the blur effect with the existing scene
    /// </param>
    public unsafe virtual void SetBlurOpacity(float InBlurOpacity)
    {
        if (__fn_SetBlurOpacity?.IsValid != true) __fn_SetBlurOpacity = this.FindFunction("SetBlurOpacity", true);
        var funcManaged = __fn_SetBlurOpacity;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InBlurOpacity, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_SetBlurFalloffExponent;
    /// <summary>
    /// Set new blur falloff exponent. And reattach component.
    /// </summary>
    /// <param name="InBlurFalloffExponent">
    /// Exponent for falloff rate of blur vectors
    /// </param>
    public unsafe virtual void SetBlurFalloffExponent(float InBlurFalloffExponent)
    {
        if (__fn_SetBlurFalloffExponent?.IsValid != true) __fn_SetBlurFalloffExponent = this.FindFunction("SetBlurFalloffExponent", true);
        var funcManaged = __fn_SetBlurFalloffExponent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InBlurFalloffExponent, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.Function __fn_SetBlurScale;
    /// <summary>
    /// Set new blur scale. And reattach component.
    /// </summary>
    /// <param name="InBlurScale">
    /// Scale for the overall blur vectors
    /// </param>
    public unsafe virtual void SetBlurScale(float InBlurScale)
    {
        if (__fn_SetBlurScale?.IsValid != true) __fn_SetBlurScale = this.FindFunction("SetBlurScale", true);
        var funcManaged = __fn_SetBlurScale;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InBlurScale, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    /// <summary>
    /// Material to affect radial blur opacity/color
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInterface Material
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInterface>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    /// <summary>
    /// Scene DPG determines order in which effect is drawn
    /// </summary>
    public unsafe BmSDK.Engine.Scene.ESceneDepthPriorityGroup DepthPriorityGroup
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Scene.ESceneDepthPriorityGroup>(Ptr + 76); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 76); }
    }

    /// <summary>
    /// Scale for the overall blur vectors
    /// </summary>
    public unsafe float BlurScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 80); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 80); }
    }

    /// <summary>
    /// Exponent for falloff rate of blur vectors
    /// </summary>
    public unsafe float BlurFalloffExponent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    /// <summary>
    /// Amount to alpha blend the blur effect with the existing scene
    /// </summary>
    public unsafe float BlurOpacity
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 88); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 88); }
    }

    /// <summary>
    /// Max distance where effect is rendered. If further than this then culled
    /// </summary>
    public unsafe float MaxCullDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 92); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 92); }
    }

    /// <summary>
    /// Rate of falloff based on distance from view origin
    /// </summary>
    public unsafe float DistanceFalloffExponent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 96); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }
    }

    /// <summary>
    /// if TRUE then radial blur vectors are rendered to the velocity buffer instead of being used to manually sampling scene color values
    /// </summary>
    public unsafe bool bRenderAsVelocity
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 100) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 100); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 100); }
    }

    /// <summary>
    /// if TRUE the effect is enabled and rendered in the scene
    /// </summary>
    public unsafe bool bEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 100) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 100); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 100); }
    }

    /// <summary>
    /// The current parent to world transform of the component
    /// </summary>
    public unsafe ref BmSDK.GameObject.FMatrix LocalToWorld
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FMatrix>(Ptr + 112);
}
