#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RHudExtensionAlerts<br/>
/// (size = 208)
/// (flags = 18)
/// </summary>
public partial class RHudExtensionAlerts : BmSDK.BmGame.RHudExtension, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RHudExtensionAlerts", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RHudExtensionAlerts.
    /// </summary>
    public static RHudExtensionAlerts DefaultObject => (RHudExtensionAlerts)StaticClass().DefaultObject;

    internal RHudExtensionAlerts() { }

    /// <summary>
    /// Constructs a new RHudExtensionAlerts
    /// </summary>
    public RHudExtensionAlerts(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RHudExtensionAlerts Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RHudExtensionAlerts(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionAlerts>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionAlerts>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionAlerts>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionAlerts>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionAlerts>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionAlerts>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RHudExtensionAlerts>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RHudExtensionAlerts>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SetInvestigateModeActive;
    /// <summary>
    /// Function: SetInvestigateModeActive
    /// </summary>
    public unsafe virtual void SetInvestigateModeActive(bool InvModeActive)
    {
        if (__fn_SetInvestigateModeActive?.IsValid != true) __fn_SetInvestigateModeActive = this.FindFunction("SetInvestigateModeActive", true);
        var funcManaged = __fn_SetInvestigateModeActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InvModeActive, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetIsInvestigateModeAuto;
    /// <summary>
    /// Function: SetIsInvestigateModeAuto
    /// </summary>
    public unsafe virtual void SetIsInvestigateModeAuto()
    {
        if (__fn_SetIsInvestigateModeAuto?.IsValid != true) __fn_SetIsInvestigateModeAuto = this.FindFunction("SetIsInvestigateModeAuto", true);
        var funcManaged = __fn_SetIsInvestigateModeAuto;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMovieState;
    /// <summary>
    /// Function: SetMovieState
    /// </summary>
    public unsafe virtual void SetMovieState(BmSDK.FString movie_name, BmSDK.FString target_frame)
    {
        if (__fn_SetMovieState?.IsValid != true) __fn_SetMovieState = this.FindFunction("SetMovieState", true);
        var funcManaged = __fn_SetMovieState;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(movie_name, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(target_frame, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideForensicAlert;
    /// <summary>
    /// Function: HideForensicAlert
    /// </summary>
    public unsafe virtual void HideForensicAlert()
    {
        if (__fn_HideForensicAlert?.IsValid != true) __fn_HideForensicAlert = this.FindFunction("HideForensicAlert", true);
        var funcManaged = __fn_HideForensicAlert;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetForensicAlert;
    /// <summary>
    /// Function: SetForensicAlert
    /// </summary>
    public unsafe virtual void SetForensicAlert(BmSDK.FString forensic_text)
    {
        if (__fn_SetForensicAlert?.IsValid != true) __fn_SetForensicAlert = this.FindFunction("SetForensicAlert", true);
        var funcManaged = __fn_SetForensicAlert;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(forensic_text, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideAudioAlert;
    /// <summary>
    /// Function: HideAudioAlert
    /// </summary>
    public unsafe virtual void HideAudioAlert()
    {
        if (__fn_HideAudioAlert?.IsValid != true) __fn_HideAudioAlert = this.FindFunction("HideAudioAlert", true);
        var funcManaged = __fn_HideAudioAlert;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRingingPhoneAngleAndDistance;
    /// <summary>
    /// Function: SetRingingPhoneAngleAndDistance
    /// </summary>
    public unsafe virtual void SetRingingPhoneAngleAndDistance(float the_angle, int distance_metres)
    {
        if (__fn_SetRingingPhoneAngleAndDistance?.IsValid != true) __fn_SetRingingPhoneAngleAndDistance = this.FindFunction("SetRingingPhoneAngleAndDistance", true);
        var funcManaged = __fn_SetRingingPhoneAngleAndDistance;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_angle, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(distance_metres, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRingingPhoneDetail;
    /// <summary>
    /// Function: SetRingingPhoneDetail
    /// </summary>
    public unsafe virtual void SetRingingPhoneDetail(BmSDK.FString telephone_number)
    {
        if (__fn_SetRingingPhoneDetail?.IsValid != true) __fn_SetRingingPhoneDetail = this.FindFunction("SetRingingPhoneDetail", true);
        var funcManaged = __fn_SetRingingPhoneDetail;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(telephone_number, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInterceptAngleAndRange;
    /// <summary>
    /// Function: SetInterceptAngleAndRange
    /// </summary>
    public unsafe virtual void SetInterceptAngleAndRange(float intercept_angle, int distance_metres)
    {
        if (__fn_SetInterceptAngleAndRange?.IsValid != true) __fn_SetInterceptAngleAndRange = this.FindFunction("SetInterceptAngleAndRange", true);
        var funcManaged = __fn_SetInterceptAngleAndRange;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(intercept_angle, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(distance_metres, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRadioInterceptAlert;
    /// <summary>
    /// Function: SetRadioInterceptAlert
    /// </summary>
    public unsafe virtual void SetRadioInterceptAlert(BmSDK.FString text1, BmSDK.FString text2)
    {
        if (__fn_SetRadioInterceptAlert?.IsValid != true) __fn_SetRadioInterceptAlert = this.FindFunction("SetRadioInterceptAlert", true);
        var funcManaged = __fn_SetRadioInterceptAlert;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(text1, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(text2, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetAudioFrame;
    /// <summary>
    /// Function: SetAudioFrame
    /// </summary>
    public unsafe virtual void SetAudioFrame(BmSDK.FString new_frame)
    {
        if (__fn_SetAudioFrame?.IsValid != true) __fn_SetAudioFrame = this.FindFunction("SetAudioFrame", true);
        var funcManaged = __fn_SetAudioFrame;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_frame, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Close;
    /// <summary>
    /// Function: Close
    /// </summary>
    public unsafe override void Close()
    {
        if (__name_Close.Index == 0) __name_Close = new("Close");
        var funcManaged = this.FindFunction(__name_Close, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Init;
    /// <summary>
    /// Function: Init
    /// </summary>
    public unsafe override bool Init(BmSDK.BmGame.RPlayerController _RPC, BmSDK.FString _ExtensionName, BmSDK.FString _ExtensionPath)
    {
        if (__name_Init.Index == 0) __name_Init = new("Init");
        var funcManaged = this.FindFunction(__name_Init, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_RPC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionPath, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    /// <summary>
    /// ObjectProperty: MovieInfo
    /// </summary>
    public unsafe BmSDK.GFxUI.SwfMovie MovieInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GFxUI.SwfMovie>(Ptr + 132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 132); }
    }

    /// <summary>
    /// StrProperty: AudioSurvFrame
    /// </summary>
    public unsafe BmSDK.FString AudioSurvFrame
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 136); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetAudioText
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetAudioText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 148); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetInterceptAngle
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetInterceptAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 160); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetTrailText
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetTrailText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 172); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetMovieState
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetMovieState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 184); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 184); }
    }

    /// <summary>
    /// StrProperty: CachedFunction_SetPhoneAngle
    /// </summary>
    public unsafe BmSDK.FString CachedFunction_SetPhoneAngle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 196); }
    }
}
