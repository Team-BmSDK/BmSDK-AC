#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RGFxMovieUI_MainMenu<br/>
/// (size = 688)
/// (flags = 18)
/// </summary>
public partial class RGFxMovieUI_MainMenu : BmSDK.BmGame.RGFxMovieUI, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RGFxMovieUI_MainMenu", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieUI_MainMenu.
    /// </summary>
    public static RGFxMovieUI_MainMenu DefaultObject => (RGFxMovieUI_MainMenu)StaticClass().DefaultObject;

    internal RGFxMovieUI_MainMenu() { }

    /// <summary>
    /// Constructs a new RGFxMovieUI_MainMenu
    /// </summary>
    public RGFxMovieUI_MainMenu(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieUI_MainMenu Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieUI_MainMenu(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_MainMenu>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_MainMenu>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_MainMenu>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_MainMenu>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_MainMenu>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_MainMenu>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_MainMenu>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieUI_MainMenu>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_CheckInfoTicker;
    /// <summary>
    /// Function: CheckInfoTicker
    /// </summary>
    public unsafe virtual BmSDK.FString CheckInfoTicker()
    {
        if (__fn_CheckInfoTicker?.IsValid != true) __fn_CheckInfoTicker = this.FindFunction("CheckInfoTicker", true);
        var funcManaged = __fn_CheckInfoTicker;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FetchCurrentProfileData;
    /// <summary>
    /// Function: FetchCurrentProfileData
    /// </summary>
    public unsafe virtual int FetchCurrentProfileData(BmSDK.FString TargetPathFull)
    {
        if (__fn_FetchCurrentProfileData?.IsValid != true) __fn_FetchCurrentProfileData = this.FindFunction("FetchCurrentProfileData", true);
        var funcManaged = __fn_FetchCurrentProfileData;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPathFull, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GetCurrentPercentage;
    /// <summary>
    /// Function: GetCurrentPercentage
    /// </summary>
    public unsafe virtual BmSDK.FString GetCurrentPercentage()
    {
        if (__fn_GetCurrentPercentage?.IsValid != true) __fn_GetCurrentPercentage = this.FindFunction("GetCurrentPercentage", true);
        var funcManaged = __fn_GetCurrentPercentage;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FetchNickname;
    /// <summary>
    /// Function: FetchNickname
    /// </summary>
    public unsafe virtual BmSDK.FString FetchNickname()
    {
        if (__fn_FetchNickname?.IsValid != true) __fn_FetchNickname = this.FindFunction("FetchNickname", true);
        var funcManaged = __fn_FetchNickname;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetGridButtonContext;
    /// <summary>
    /// Function: GetGridButtonContext
    /// </summary>
    public unsafe override BmSDK.FString GetGridButtonContext(int ButtonId)
    {
        if (__name_GetGridButtonContext.Index == 0) __name_GetGridButtonContext = new("GetGridButtonContext");
        var funcManaged = this.FindFunction(__name_GetGridButtonContext, false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ButtonId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_OnTick;
    /// <summary>
    /// Function: OnTick
    /// </summary>
    public unsafe override void OnTick()
    {
        if (__name_OnTick.Index == 0) __name_OnTick = new("OnTick");
        var funcManaged = this.FindFunction(__name_OnTick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnFadeCompleted_Callback;
    /// <summary>
    /// Function: OnFadeCompleted_Callback
    /// </summary>
    public unsafe override void OnFadeCompleted_Callback()
    {
        if (__name_OnFadeCompleted_Callback.Index == 0) __name_OnFadeCompleted_Callback = new("OnFadeCompleted_Callback");
        var funcManaged = this.FindFunction(__name_OnFadeCompleted_Callback, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PS3SignIn;
    /// <summary>
    /// Function: PS3SignIn
    /// </summary>
    public unsafe virtual void PS3SignIn()
    {
        if (__fn_PS3SignIn?.IsValid != true) __fn_PS3SignIn = this.FindFunction("PS3SignIn", true);
        var funcManaged = __fn_PS3SignIn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PopupRequester_Callback;
    /// <summary>
    /// Function: PopupRequester_Callback
    /// </summary>
    public unsafe override void PopupRequester_Callback(BmSDK.BmGame.RGFxMoviePopupRequester ThePopUpMsg, int ButtonId)
    {
        if (__name_PopupRequester_Callback.Index == 0) __name_PopupRequester_Callback = new("PopupRequester_Callback");
        var funcManaged = this.FindFunction(__name_PopupRequester_Callback, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ThePopUpMsg, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ButtonId, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FadeTrigger;
    /// <summary>
    /// Function: FadeTrigger
    /// </summary>
    public unsafe virtual void FadeTrigger(int Mode)
    {
        if (__fn_FadeTrigger?.IsValid != true) __fn_FadeTrigger = this.FindFunction("FadeTrigger", true);
        var funcManaged = __fn_FadeTrigger;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Mode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ControllerImageLoaded_CB;
    /// <summary>
    /// Function: ControllerImageLoaded_CB
    /// </summary>
    public unsafe override void ControllerImageLoaded_CB()
    {
        if (__name_ControllerImageLoaded_CB.Index == 0) __name_ControllerImageLoaded_CB = new("ControllerImageLoaded_CB");
        var funcManaged = this.FindFunction(__name_ControllerImageLoaded_CB, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnClicked;
    /// <summary>
    /// Function: OnClicked
    /// </summary>
    public unsafe override void OnClicked(int inID)
    {
        if (__name_OnClicked.Index == 0) __name_OnClicked = new("OnClicked");
        var funcManaged = this.FindFunction(__name_OnClicked, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CatwomanRequiredToPlay;
    /// <summary>
    /// Function: CatwomanRequiredToPlay
    /// </summary>
    public unsafe virtual void CatwomanRequiredToPlay()
    {
        if (__fn_CatwomanRequiredToPlay?.IsValid != true) __fn_CatwomanRequiredToPlay = this.FindFunction("CatwomanRequiredToPlay", true);
        var funcManaged = __fn_CatwomanRequiredToPlay;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsStoryActive;
    /// <summary>
    /// Function: IsStoryActive
    /// </summary>
    public unsafe virtual bool IsStoryActive()
    {
        if (__fn_IsStoryActive?.IsValid != true) __fn_IsStoryActive = this.FindFunction("IsStoryActive", true);
        var funcManaged = __fn_IsStoryActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GotoRiddler;
    /// <summary>
    /// Function: GotoRiddler
    /// </summary>
    public unsafe virtual void GotoRiddler()
    {
        if (__fn_GotoRiddler?.IsValid != true) __fn_GotoRiddler = this.FindFunction("GotoRiddler", true);
        var funcManaged = __fn_GotoRiddler;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnClosed;
    /// <summary>
    /// Function: OnClosed
    /// </summary>
    public unsafe override void OnClosed()
    {
        if (__name_OnClosed.Index == 0) __name_OnClosed = new("OnClosed");
        var funcManaged = this.FindFunction(__name_OnClosed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenMarketPlace;
    /// <summary>
    /// Function: OpenMarketPlace
    /// </summary>
    public unsafe virtual void OpenMarketPlace()
    {
        if (__fn_OpenMarketPlace?.IsValid != true) __fn_OpenMarketPlace = this.FindFunction("OpenMarketPlace", true);
        var funcManaged = __fn_OpenMarketPlace;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnY;
    /// <summary>
    /// Function: OnY
    /// </summary>
    public unsafe virtual void OnY()
    {
        if (__fn_OnY?.IsValid != true) __fn_OnY = this.FindFunction("OnY", true);
        var funcManaged = __fn_OnY;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenDebugLevelSelect;
    /// <summary>
    /// Function: OpenDebugLevelSelect
    /// </summary>
    public unsafe virtual void OpenDebugLevelSelect()
    {
        if (__fn_OpenDebugLevelSelect?.IsValid != true) __fn_OpenDebugLevelSelect = this.FindFunction("OpenDebugLevelSelect", true);
        var funcManaged = __fn_OpenDebugLevelSelect;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateDLCPrompt;
    /// <summary>
    /// Function: UpdateDLCPrompt
    /// </summary>
    public unsafe virtual void UpdateDLCPrompt()
    {
        if (__fn_UpdateDLCPrompt?.IsValid != true) __fn_UpdateDLCPrompt = this.FindFunction("UpdateDLCPrompt", true);
        var funcManaged = __fn_UpdateDLCPrompt;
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
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocPlay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsStoryDLCNew;
    /// <summary>
    /// Function: IsStoryDLCNew
    /// </summary>
    public unsafe virtual bool IsStoryDLCNew()
    {
        if (__fn_IsStoryDLCNew?.IsValid != true) __fn_IsStoryDLCNew = this.FindFunction("IsStoryDLCNew", true);
        var funcManaged = __fn_IsStoryDLCNew;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsJustStory;
    /// <summary>
    /// Function: IsJustStory
    /// </summary>
    public unsafe virtual bool IsJustStory(int Id)
    {
        if (__fn_IsJustStory?.IsValid != true) __fn_IsJustStory = this.FindFunction("IsJustStory", true);
        var funcManaged = __fn_IsJustStory;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsStoryDLCUnlocked;
    /// <summary>
    /// Function: IsStoryDLCUnlocked
    /// </summary>
    public unsafe virtual bool IsStoryDLCUnlocked()
    {
        if (__fn_IsStoryDLCUnlocked?.IsValid != true) __fn_IsStoryDLCUnlocked = this.FindFunction("IsStoryDLCUnlocked", true);
        var funcManaged = __fn_IsStoryDLCUnlocked;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsNewChallenge;
    /// <summary>
    /// Function: IsNewChallenge
    /// </summary>
    public unsafe virtual bool IsNewChallenge()
    {
        if (__fn_IsNewChallenge?.IsValid != true) __fn_IsNewChallenge = this.FindFunction("IsNewChallenge", true);
        var funcManaged = __fn_IsNewChallenge;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsChallengeLocked;
    /// <summary>
    /// Function: IsChallengeLocked
    /// </summary>
    public unsafe virtual bool IsChallengeLocked()
    {
        if (__fn_IsChallengeLocked?.IsValid != true) __fn_IsChallengeLocked = this.FindFunction("IsChallengeLocked", true);
        var funcManaged = __fn_IsChallengeLocked;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsNewGallery;
    /// <summary>
    /// Function: IsNewGallery
    /// </summary>
    public unsafe virtual bool IsNewGallery()
    {
        if (__fn_IsNewGallery?.IsValid != true) __fn_IsNewGallery = this.FindFunction("IsNewGallery", true);
        var funcManaged = __fn_IsNewGallery;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsGalleryUnlocked;
    /// <summary>
    /// Function: IsGalleryUnlocked
    /// </summary>
    public unsafe virtual bool IsGalleryUnlocked()
    {
        if (__fn_IsGalleryUnlocked?.IsValid != true) __fn_IsGalleryUnlocked = this.FindFunction("IsGalleryUnlocked", true);
        var funcManaged = __fn_IsGalleryUnlocked;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsNewCatwomanEpisode;
    /// <summary>
    /// Function: IsNewCatwomanEpisode
    /// </summary>
    public unsafe virtual bool IsNewCatwomanEpisode()
    {
        if (__fn_IsNewCatwomanEpisode?.IsValid != true) __fn_IsNewCatwomanEpisode = this.FindFunction("IsNewCatwomanEpisode", true);
        var funcManaged = __fn_IsNewCatwomanEpisode;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsNewCharacterViewer;
    /// <summary>
    /// Function: IsNewCharacterViewer
    /// </summary>
    public unsafe virtual bool IsNewCharacterViewer()
    {
        if (__fn_IsNewCharacterViewer?.IsValid != true) __fn_IsNewCharacterViewer = this.FindFunction("IsNewCharacterViewer", true);
        var funcManaged = __fn_IsNewCharacterViewer;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsCharacterViewerUnlocked;
    /// <summary>
    /// Function: IsCharacterViewerUnlocked
    /// </summary>
    public unsafe virtual bool IsCharacterViewerUnlocked()
    {
        if (__fn_IsCharacterViewerUnlocked?.IsValid != true) __fn_IsCharacterViewerUnlocked = this.FindFunction("IsCharacterViewerUnlocked", true);
        var funcManaged = __fn_IsCharacterViewerUnlocked;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OnBack;
    /// <summary>
    /// Function: OnBack
    /// </summary>
    public unsafe override void OnBack()
    {
        if (__name_OnBack.Index == 0) __name_OnBack = new("OnBack");
        var funcManaged = this.FindFunction(__name_OnBack, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TransitionForwards;
    /// <summary>
    /// Function: TransitionForwards
    /// </summary>
    public unsafe override void TransitionForwards(BmSDK.FString EventName, bool bClose)
    {
        if (__name_TransitionForwards.Index == 0) __name_TransitionForwards = new("TransitionForwards");
        var funcManaged = this.FindFunction(__name_TransitionForwards, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bClose, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// IntProperty: FadeMode
    /// </summary>
    public unsafe int FadeMode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }

    /// <summary>
    /// ByteProperty: PopupType
    /// </summary>
    public unsafe BmSDK.BmScript.RGFxMovieUI_MainMenu.MMPopTypes PopupType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RGFxMovieUI_MainMenu.MMPopTypes>(Ptr + 664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 664); }
    }

    /// <summary>
    /// ByteProperty: HeadedTo
    /// </summary>
    public unsafe BmSDK.BmScript.RGFxMovieUI_MainMenu.MMHeadedTo HeadedTo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RGFxMovieUI_MainMenu.MMHeadedTo>(Ptr + 665); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 665); }
    }

    /// <summary>
    /// BoolProperty: bPS3BeginSignIn
    /// </summary>
    public unsafe bool bPS3BeginSignIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 668); }
    }

    /// <summary>
    /// BoolProperty: bPS3LoggingIn
    /// </summary>
    public unsafe bool bPS3LoggingIn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 668); }
    }

    /// <summary>
    /// BoolProperty: bChallengesNew
    /// </summary>
    public unsafe bool bChallengesNew
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 668); }
    }

    /// <summary>
    /// BoolProperty: bDLCStoriesNew
    /// </summary>
    public unsafe bool bDLCStoriesNew
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 668); }
    }

    /// <summary>
    /// BoolProperty: bIsSaveInProgress
    /// </summary>
    public unsafe bool bIsSaveInProgress
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 668); }
    }

    /// <summary>
    /// BoolProperty: bShouldResetInputWhenReturnFromGuide
    /// </summary>
    public unsafe bool bShouldResetInputWhenReturnFromGuide
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 668); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 668); }
    }

    /// <summary>
    /// ObjectProperty: CMan
    /// </summary>
    public unsafe BmSDK.BmGame.RChallengeManager CMan
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RChallengeManager>(Ptr + 672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 672); }
    }

    /// <summary>
    /// IntProperty: UnlockedChallengeCount
    /// </summary>
    public unsafe int UnlockedChallengeCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 676); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 676); }
    }

    /// <summary>
    /// IntProperty: DLCStoryCount
    /// </summary>
    public unsafe int DLCStoryCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 680); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 680); }
    }

    /// <summary>
    /// ObjectProperty: ActivePopup
    /// </summary>
    public unsafe BmSDK.BmGame.RGFxMoviePopupRequester ActivePopup
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMoviePopupRequester>(Ptr + 684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 684); }
    }

    /// <summary>
    /// Enum: MMHeadedTo
    /// </summary>
    public enum MMHeadedTo : byte
    {
        MMHeadedNowhere = 0,
        MMHeadedToPSN = 1,
        MMHeadedToWBID = 2,
        MMHeadedTo_MAX = 3,
    }

    /// <summary>
    /// Enum: MMPopTypes
    /// </summary>
    public enum MMPopTypes : byte
    {
        MMPopType_None = 0,
        MMPopType_Exit = 1,
        MMPopType_BackFromMain = 2,
        MMPopType_PS3_Riddler = 3,
        MMPopType_NewGame = 4,
        MMPopType_NewGamePlus = 5,
        MMPopType_NewGame_VS = 6,
        MMPopType_NoContinueWithoutCatwoman = 7,
        MMPopType_CatwomanInfo = 8,
        MMPopType_GoToStore = 9,
        MMPopType_GoOnlineForStore = 10,
        MMPopType_PS3SignIn = 11,
        MMPopType_PS3_WBID = 12,
        MMPopType_Story1New = 13,
        MMPopType_MAX = 14,
    }

    /// <summary>
    /// Enum: MainMenuItems
    /// </summary>
    public enum MainMenuItems : byte
    {
        MMI_None = 0,
        MMI_NewGame = 1,
        MMI_Continue = 2,
        MMI_NewGamePlus = 3,
        MMI_ContinuePlus = 4,
        MMI_Riddler = 5,
        MMI_Characters = 6,
        MMI_ConceptGallery = 7,
        MMI_Synopsis = 8,
        MMI_CatwomanEPs = 9,
        MMI_StoryDLC1New = 10,
        MMI_StoryDLC1Continue = 11,
        MMI_StoryDLCMenu = 12,
        MMI_WBID = 13,
        MMI_LIVE = 14,
        MMI_Exit = 15,
        MMI_OptionsMenu = 16,
        MMI_Credits = 17,
        MMI_Stats = 18,
        MMI_VSlice = 19,
        MMI_MAX = 20,
    }
}
