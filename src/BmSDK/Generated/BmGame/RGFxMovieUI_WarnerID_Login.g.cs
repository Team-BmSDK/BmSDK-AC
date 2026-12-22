#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieUI_WarnerID_Login<br/>
/// (size = 688)
/// (flags = 134217874)
/// </summary>
public partial class RGFxMovieUI_WarnerID_Login : BmSDK.BmGame.RGFxMovieUI, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieUI_WarnerID_Login", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieUI_WarnerID_Login.
    /// </summary>
    public static RGFxMovieUI_WarnerID_Login DefaultObject => (RGFxMovieUI_WarnerID_Login)StaticClass().DefaultObject;

    internal RGFxMovieUI_WarnerID_Login() { }

    /// <summary>
    /// Constructs a new RGFxMovieUI_WarnerID_Login
    /// </summary>
    public RGFxMovieUI_WarnerID_Login(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieUI_WarnerID_Login Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieUI_WarnerID_Login(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_WarnerID_Login>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_WarnerID_Login>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_WarnerID_Login>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_WarnerID_Login>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_WarnerID_Login>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_WarnerID_Login>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_WarnerID_Login>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_WarnerID_Login>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_CloseScreen;
    /// <summary>
    /// Function: CloseScreen
    /// </summary>
    public unsafe override void CloseScreen()
    {
        if (__name_CloseScreen.Index == 0) __name_CloseScreen = new("CloseScreen");
        var funcManaged = this.FindFunction(__name_CloseScreen, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LaunchedFromMainMenu;
    /// <summary>
    /// Function: LaunchedFromMainMenu
    /// </summary>
    public unsafe virtual bool LaunchedFromMainMenu()
    {
        if (__fn_LaunchedFromMainMenu?.IsValid != true) __fn_LaunchedFromMainMenu = this.FindFunction("LaunchedFromMainMenu", true);
        var funcManaged = __fn_LaunchedFromMainMenu;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_AllDone;
    /// <summary>
    /// Function: AllDone
    /// </summary>
    public unsafe virtual void AllDone()
    {
        if (__name_AllDone.Index == 0) __name_AllDone = new("AllDone");
        var funcManaged = this.FindFunction(__name_AllDone, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Init;
    /// <summary>
    /// Function: Init
    /// </summary>
    public unsafe override void Init(BmSDK.Engine.LocalPlayer LocPlay = default)
    {
        if (__name_Init.Index == 0) __name_Init = new("Init");
        var funcManaged = this.FindFunction(__name_Init, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ExtraEvent;
    /// <summary>
    /// Function: ExtraEvent
    /// </summary>
    public unsafe virtual void ExtraEvent(BmSDK.FString Arguments)
    {
        if (__name_ExtraEvent.Index == 0) __name_ExtraEvent = new("ExtraEvent");
        var funcManaged = this.FindFunction(__name_ExtraEvent, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Arguments, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PrivacyTextCallback;
    /// <summary>
    /// Function: PrivacyTextCallback
    /// </summary>
    public unsafe virtual void PrivacyTextCallback(BmSDK.FString PrivacyText)
    {
        if (__name_PrivacyTextCallback.Index == 0) __name_PrivacyTextCallback = new("PrivacyTextCallback");
        var funcManaged = this.FindFunction(__name_PrivacyTextCallback, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PrivacyText, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_WBIDCallback;
    /// <summary>
    /// Function: WBIDCallback
    /// </summary>
    public unsafe virtual void WBIDCallback(bool bWasSuccessful)
    {
        if (__name_WBIDCallback.Index == 0) __name_WBIDCallback = new("WBIDCallback");
        var funcManaged = this.FindFunction(__name_WBIDCallback, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ExtraFunction;
    /// <summary>
    /// Function: ExtraFunction
    /// </summary>
    public unsafe virtual bool ExtraFunction(BmSDK.FString Arguments)
    {
        if (__name_ExtraFunction.Index == 0) __name_ExtraFunction = new("ExtraFunction");
        var funcManaged = this.FindFunction(__name_ExtraFunction, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Arguments, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_AttemptWBIDGetEntitlements;
    /// <summary>
    /// Function: AttemptWBIDGetEntitlements
    /// </summary>
    public unsafe virtual bool AttemptWBIDGetEntitlements()
    {
        if (__fn_AttemptWBIDGetEntitlements?.IsValid != true) __fn_AttemptWBIDGetEntitlements = this.FindFunction("AttemptWBIDGetEntitlements", true);
        var funcManaged = __fn_AttemptWBIDGetEntitlements;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RequestLegalsText;
    /// <summary>
    /// Function: RequestLegalsText
    /// </summary>
    public unsafe virtual bool RequestLegalsText()
    {
        if (__fn_RequestLegalsText?.IsValid != true) __fn_RequestLegalsText = this.FindFunction("RequestLegalsText", true);
        var funcManaged = __fn_RequestLegalsText;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AttemptWBIDResetPassword;
    /// <summary>
    /// Function: AttemptWBIDResetPassword
    /// </summary>
    public unsafe virtual bool AttemptWBIDResetPassword()
    {
        if (__fn_AttemptWBIDResetPassword?.IsValid != true) __fn_AttemptWBIDResetPassword = this.FindFunction("AttemptWBIDResetPassword", true);
        var funcManaged = __fn_AttemptWBIDResetPassword;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AttemptCreateNewWBID;
    /// <summary>
    /// Function: AttemptCreateNewWBID
    /// </summary>
    public unsafe virtual bool AttemptCreateNewWBID()
    {
        if (__fn_AttemptCreateNewWBID?.IsValid != true) __fn_AttemptCreateNewWBID = this.FindFunction("AttemptCreateNewWBID", true);
        var funcManaged = __fn_AttemptCreateNewWBID;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AttemptWBIDLogin;
    /// <summary>
    /// Function: AttemptWBIDLogin
    /// </summary>
    public unsafe virtual bool AttemptWBIDLogin()
    {
        if (__fn_AttemptWBIDLogin?.IsValid != true) __fn_AttemptWBIDLogin = this.FindFunction("AttemptWBIDLogin", true);
        var funcManaged = __fn_AttemptWBIDLogin;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AttemptWBIDAutoLogin;
    /// <summary>
    /// Function: AttemptWBIDAutoLogin
    /// </summary>
    public unsafe virtual bool AttemptWBIDAutoLogin()
    {
        if (__fn_AttemptWBIDAutoLogin?.IsValid != true) __fn_AttemptWBIDAutoLogin = this.FindFunction("AttemptWBIDAutoLogin", true);
        var funcManaged = __fn_AttemptWBIDAutoLogin;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CheckAlreadyLoggedIn;
    /// <summary>
    /// Function: CheckAlreadyLoggedIn
    /// </summary>
    public unsafe virtual bool CheckAlreadyLoggedIn()
    {
        if (__fn_CheckAlreadyLoggedIn?.IsValid != true) __fn_CheckAlreadyLoggedIn = this.FindFunction("CheckAlreadyLoggedIn", true);
        var funcManaged = __fn_CheckAlreadyLoggedIn;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TerminateWBIDSystem;
    /// <summary>
    /// Function: TerminateWBIDSystem
    /// </summary>
    public unsafe virtual bool TerminateWBIDSystem()
    {
        if (__fn_TerminateWBIDSystem?.IsValid != true) __fn_TerminateWBIDSystem = this.FindFunction("TerminateWBIDSystem", true);
        var funcManaged = __fn_TerminateWBIDSystem;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetIsWBIDInitialized;
    /// <summary>
    /// Function: GetIsWBIDInitialized
    /// </summary>
    public unsafe virtual bool GetIsWBIDInitialized()
    {
        if (__name_GetIsWBIDInitialized.Index == 0) __name_GetIsWBIDInitialized = new("GetIsWBIDInitialized");
        var funcManaged = this.FindFunction(__name_GetIsWBIDInitialized, false);
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetIsInitializingWBID;
    /// <summary>
    /// Function: GetIsInitializingWBID
    /// </summary>
    public unsafe virtual bool GetIsInitializingWBID()
    {
        if (__name_GetIsInitializingWBID.Index == 0) __name_GetIsInitializingWBID = new("GetIsInitializingWBID");
        var funcManaged = this.FindFunction(__name_GetIsInitializingWBID, false);
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_InitWBIDSystem;
    /// <summary>
    /// Function: InitWBIDSystem
    /// </summary>
    public unsafe virtual bool InitWBIDSystem()
    {
        if (__fn_InitWBIDSystem?.IsValid != true) __fn_InitWBIDSystem = this.FindFunction("InitWBIDSystem", true);
        var funcManaged = __fn_InitWBIDSystem;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    /// <summary>
    /// IntProperty: LocalUserNum
    /// </summary>
    public unsafe int LocalUserNum
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }

    /// <summary>
    /// StrProperty: WBIDEmailAddress
    /// </summary>
    public unsafe BmSDK.FString WBIDEmailAddress
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 664); }
    }

    /// <summary>
    /// StrProperty: WBIDPassword
    /// </summary>
    public unsafe BmSDK.FString WBIDPassword
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 676); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 676); }
    }
}
