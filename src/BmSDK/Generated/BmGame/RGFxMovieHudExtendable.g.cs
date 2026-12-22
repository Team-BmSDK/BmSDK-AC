#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieHudExtendable<br/>
/// (size = 612)
/// (flags = 134217874)
/// </summary>
public partial class RGFxMovieHudExtendable : BmSDK.BmGame.RGFxMovie, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieHudExtendable", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieHudExtendable.
    /// </summary>
    public static RGFxMovieHudExtendable DefaultObject => (RGFxMovieHudExtendable)StaticClass().DefaultObject;

    internal RGFxMovieHudExtendable() { }

    /// <summary>
    /// Constructs a new RGFxMovieHudExtendable
    /// </summary>
    public RGFxMovieHudExtendable(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieHudExtendable Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieHudExtendable(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieHudExtendable>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieHudExtendable>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieHudExtendable>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieHudExtendable>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieHudExtendable>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieHudExtendable>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieHudExtendable>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieHudExtendable>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SetInfoText;
    /// <summary>
    /// Function: SetInfoText
    /// </summary>
    public unsafe virtual void SetInfoText(BmSDK.FString Label, BmSDK.BmGame.RGFxMovieHudExtendable.JustifyText Justification, int TextColour)
    {
        if (__fn_SetInfoText?.IsValid != true) __fn_SetInfoText = this.FindFunction("SetInfoText", true);
        var funcManaged = __fn_SetInfoText;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Justification, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextColour, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetClockTimer;
    /// <summary>
    /// Function: SetClockTimer
    /// </summary>
    public unsafe virtual void SetClockTimer(BmSDK.FString Text, bool bVisible, bool bWarning)
    {
        if (__fn_SetClockTimer?.IsValid != true) __fn_SetClockTimer = this.FindFunction("SetClockTimer", true);
        var funcManaged = __fn_SetClockTimer;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Text, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWarning, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReFetchAndBuildPrompts;
    /// <summary>
    /// Function: ReFetchAndBuildPrompts
    /// </summary>
    public unsafe virtual void ReFetchAndBuildPrompts()
    {
        if (__fn_ReFetchAndBuildPrompts?.IsValid != true) __fn_ReFetchAndBuildPrompts = this.FindFunction("ReFetchAndBuildPrompts", true);
        var funcManaged = __fn_ReFetchAndBuildPrompts;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RebuildPrompts;
    /// <summary>
    /// Function: RebuildPrompts
    /// </summary>
    public unsafe virtual void RebuildPrompts()
    {
        if (__fn_RebuildPrompts?.IsValid != true) __fn_RebuildPrompts = this.FindFunction("RebuildPrompts", true);
        var funcManaged = __fn_RebuildPrompts;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMainPrompt;
    /// <summary>
    /// Function: SetMainPrompt
    /// </summary>
    public unsafe virtual void SetMainPrompt(int Id, BmSDK.FString Label, float Alpha, float TextAlpha)
    {
        if (__fn_SetMainPrompt?.IsValid != true) __fn_SetMainPrompt = this.FindFunction("SetMainPrompt", true);
        var funcManaged = __fn_SetMainPrompt;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Alpha, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextAlpha, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPrompt;
    /// <summary>
    /// Function: SetPrompt
    /// </summary>
    public unsafe virtual void SetPrompt(int Id, BmSDK.FString Label, float Alpha, float TextAlpha)
    {
        if (__fn_SetPrompt?.IsValid != true) __fn_SetPrompt = this.FindFunction("SetPrompt", true);
        var funcManaged = __fn_SetPrompt;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Alpha, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TextAlpha, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReLayoutPrompts;
    /// <summary>
    /// Function: ReLayoutPrompts
    /// </summary>
    public unsafe virtual void ReLayoutPrompts()
    {
        if (__fn_ReLayoutPrompts?.IsValid != true) __fn_ReLayoutPrompts = this.FindFunction("ReLayoutPrompts", true);
        var funcManaged = __fn_ReLayoutPrompts;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearPrompts;
    /// <summary>
    /// Function: ClearPrompts
    /// </summary>
    public unsafe virtual void ClearPrompts()
    {
        if (__fn_ClearPrompts?.IsValid != true) __fn_ClearPrompts = this.FindFunction("ClearPrompts", true);
        var funcManaged = __fn_ClearPrompts;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DefaultCursorDepth;
    /// <summary>
    /// Function: DefaultCursorDepth
    /// </summary>
    public unsafe static float DefaultCursorDepth()
    {
        if (__fn_DefaultCursorDepth?.IsValid != true) __fn_DefaultCursorDepth = StaticClass().DefaultObject.FindFunction("DefaultCursorDepth", true);
        var funcManaged = __fn_DefaultCursorDepth;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OnCloseDownloadingCodes;
    /// <summary>
    /// Function: OnCloseDownloadingCodes
    /// </summary>
    public unsafe virtual void OnCloseDownloadingCodes()
    {
        if (__fn_OnCloseDownloadingCodes?.IsValid != true) __fn_OnCloseDownloadingCodes = this.FindFunction("OnCloseDownloadingCodes", true);
        var funcManaged = __fn_OnCloseDownloadingCodes;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnCloseExtraHUD;
    /// <summary>
    /// Function: OnCloseExtraHUD
    /// </summary>
    public unsafe virtual void OnCloseExtraHUD()
    {
        if (__fn_OnCloseExtraHUD?.IsValid != true) __fn_OnCloseExtraHUD = this.FindFunction("OnCloseExtraHUD", true);
        var funcManaged = __fn_OnCloseExtraHUD;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceShowMap;
    /// <summary>
    /// Function: ForceShowMap
    /// </summary>
    public unsafe virtual void ForceShowMap(BmSDK.FString ObjectParam)
    {
        if (__fn_ForceShowMap?.IsValid != true) __fn_ForceShowMap = this.FindFunction("ForceShowMap", true);
        var funcManaged = __fn_ForceShowMap;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ObjectParam, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ObjectivesPromptCallback;
    /// <summary>
    /// Function: ObjectivesPromptCallback
    /// </summary>
    public unsafe virtual BmSDK.FString ObjectivesPromptCallback(BmSDK.FString KeyType)
    {
        if (__fn_ObjectivesPromptCallback?.IsValid != true) __fn_ObjectivesPromptCallback = this.FindFunction("ObjectivesPromptCallback", true);
        var funcManaged = __fn_ObjectivesPromptCallback;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KeyType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_ObjectivesCallback_PulseCompassIndicator;
    /// <summary>
    /// Function: ObjectivesCallback_PulseCompassIndicator
    /// </summary>
    public unsafe virtual void ObjectivesCallback_PulseCompassIndicator()
    {
        if (__fn_ObjectivesCallback_PulseCompassIndicator?.IsValid != true) __fn_ObjectivesCallback_PulseCompassIndicator = this.FindFunction("ObjectivesCallback_PulseCompassIndicator", true);
        var funcManaged = __fn_ObjectivesCallback_PulseCompassIndicator;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EvidenceItemIdentified;
    /// <summary>
    /// Function: EvidenceItemIdentified
    /// </summary>
    public unsafe virtual void EvidenceItemIdentified()
    {
        if (__fn_EvidenceItemIdentified?.IsValid != true) __fn_EvidenceItemIdentified = this.FindFunction("EvidenceItemIdentified", true);
        var funcManaged = __fn_EvidenceItemIdentified;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EvidenceScanClose;
    /// <summary>
    /// Function: EvidenceScanClose
    /// </summary>
    public unsafe virtual void EvidenceScanClose()
    {
        if (__fn_EvidenceScanClose?.IsValid != true) __fn_EvidenceScanClose = this.FindFunction("EvidenceScanClose", true);
        var funcManaged = __fn_EvidenceScanClose;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetMovieFocus;
    /// <summary>
    /// Function: SetMovieFocus
    /// </summary>
    public unsafe virtual void SetMovieFocus(bool State)
    {
        if (__fn_SetMovieFocus?.IsValid != true) __fn_SetMovieFocus = this.FindFunction("SetMovieFocus", true);
        var funcManaged = __fn_SetMovieFocus;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(State, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EvidenceScanned;
    /// <summary>
    /// Function: EvidenceScanned
    /// </summary>
    public unsafe virtual void EvidenceScanned()
    {
        if (__fn_EvidenceScanned?.IsValid != true) __fn_EvidenceScanned = this.FindFunction("EvidenceScanned", true);
        var funcManaged = __fn_EvidenceScanned;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EvidenceScannedCompleted;
    /// <summary>
    /// Function: EvidenceScannedCompleted
    /// </summary>
    public unsafe virtual void EvidenceScannedCompleted()
    {
        if (__fn_EvidenceScannedCompleted?.IsValid != true) __fn_EvidenceScannedCompleted = this.FindFunction("EvidenceScannedCompleted", true);
        var funcManaged = __fn_EvidenceScannedCompleted;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ScannerPercentageUpdate;
    /// <summary>
    /// Function: ScannerPercentageUpdate
    /// </summary>
    public unsafe virtual void ScannerPercentageUpdate(int NewCompletionPercentage)
    {
        if (__fn_ScannerPercentageUpdate?.IsValid != true) __fn_ScannerPercentageUpdate = this.FindFunction("ScannerPercentageUpdate", true);
        var funcManaged = __fn_ScannerPercentageUpdate;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewCompletionPercentage, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ScannerScanComplete;
    /// <summary>
    /// Function: ScannerScanComplete
    /// </summary>
    public unsafe virtual void ScannerScanComplete()
    {
        if (__fn_ScannerScanComplete?.IsValid != true) __fn_ScannerScanComplete = this.FindFunction("ScannerScanComplete", true);
        var funcManaged = __fn_ScannerScanComplete;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ContentsTicked;
    /// <summary>
    /// Function: ContentsTicked
    /// </summary>
    public unsafe virtual void ContentsTicked()
    {
        if (__fn_ContentsTicked?.IsValid != true) __fn_ContentsTicked = this.FindFunction("ContentsTicked", true);
        var funcManaged = __fn_ContentsTicked;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetScannerVisible;
    /// <summary>
    /// Function: SetScannerVisible
    /// </summary>
    public unsafe virtual void SetScannerVisible(bool bVisible)
    {
        if (__fn_SetScannerVisible?.IsValid != true) __fn_SetScannerVisible = this.FindFunction("SetScannerVisible", true);
        var funcManaged = __fn_SetScannerVisible;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetEvidenceDetail;
    /// <summary>
    /// Function: SetEvidenceDetail
    /// </summary>
    public unsafe virtual void SetEvidenceDetail(BmSDK.GFxUI.SwfMovie _CurrentEvidenceDetail)
    {
        if (__fn_SetEvidenceDetail?.IsValid != true) __fn_SetEvidenceDetail = this.FindFunction("SetEvidenceDetail", true);
        var funcManaged = __fn_SetEvidenceDetail;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_CurrentEvidenceDetail, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetContentsType;
    /// <summary>
    /// Function: SetContentsType
    /// </summary>
    public unsafe virtual void SetContentsType(BmSDK.FString contents_type)
    {
        if (__fn_SetContentsType?.IsValid != true) __fn_SetContentsType = this.FindFunction("SetContentsType", true);
        var funcManaged = __fn_SetContentsType;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(contents_type, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetScannerPrompt;
    /// <summary>
    /// Function: SetScannerPrompt
    /// </summary>
    public unsafe virtual void SetScannerPrompt(BmSDK.BmGame.RHudExtensionInvestigate.ScannerPrompt ScanID)
    {
        if (__fn_SetScannerPrompt?.IsValid != true) __fn_SetScannerPrompt = this.FindFunction("SetScannerPrompt", true);
        var funcManaged = __fn_SetScannerPrompt;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScanID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnCloseInvestigate;
    /// <summary>
    /// Function: OnCloseInvestigate
    /// </summary>
    public unsafe virtual void OnCloseInvestigate()
    {
        if (__fn_OnCloseInvestigate?.IsValid != true) __fn_OnCloseInvestigate = this.FindFunction("OnCloseInvestigate", true);
        var funcManaged = __fn_OnCloseInvestigate;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInfoCursor;
    /// <summary>
    /// Function: SetInfoCursor
    /// </summary>
    public unsafe virtual void SetInfoCursor(float X, float Y, float ViewDepth, BmSDK.FString actorName, BmSDK.FString Title, BmSDK.FString Message, bool bWarningColour)
    {
        if (__fn_SetInfoCursor?.IsValid != true) __fn_SetInfoCursor = this.FindFunction("SetInfoCursor", true);
        var funcManaged = __fn_SetInfoCursor;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(X, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Y, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewDepth, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(actorName, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Title, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWarningColour, paramsPtr + 48);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNPCCountString;
    /// <summary>
    /// Function: GetNPCCountString
    /// </summary>
    public unsafe virtual BmSDK.FString GetNPCCountString(int Armed, int UnArmed)
    {
        if (__fn_GetNPCCountString?.IsValid != true) __fn_GetNPCCountString = this.FindFunction("GetNPCCountString", true);
        var funcManaged = __fn_GetNPCCountString;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Armed, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UnArmed, paramsPtr + 4);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_CloseGenericObjectiveHud;
    /// <summary>
    /// Function: CloseGenericObjectiveHud
    /// </summary>
    public unsafe virtual void CloseGenericObjectiveHud()
    {
        if (__fn_CloseGenericObjectiveHud?.IsValid != true) __fn_CloseGenericObjectiveHud = this.FindFunction("CloseGenericObjectiveHud", true);
        var funcManaged = __fn_CloseGenericObjectiveHud;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NewObjectivesMovie;
    /// <summary>
    /// Function: NewObjectivesMovie
    /// </summary>
    public unsafe virtual void NewObjectivesMovie()
    {
        if (__fn_NewObjectivesMovie?.IsValid != true) __fn_NewObjectivesMovie = this.FindFunction("NewObjectivesMovie", true);
        var funcManaged = __fn_NewObjectivesMovie;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseInterceptHud;
    /// <summary>
    /// Function: CloseInterceptHud
    /// </summary>
    public unsafe virtual void CloseInterceptHud()
    {
        if (__fn_CloseInterceptHud?.IsValid != true) __fn_CloseInterceptHud = this.FindFunction("CloseInterceptHud", true);
        var funcManaged = __fn_CloseInterceptHud;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseRobotScanMovie;
    /// <summary>
    /// Function: CloseRobotScanMovie
    /// </summary>
    public unsafe virtual void CloseRobotScanMovie()
    {
        if (__fn_CloseRobotScanMovie?.IsValid != true) __fn_CloseRobotScanMovie = this.FindFunction("CloseRobotScanMovie", true);
        var funcManaged = __fn_CloseRobotScanMovie;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PickupSuccessfullyScanned;
    /// <summary>
    /// Function: PickupSuccessfullyScanned
    /// </summary>
    public unsafe virtual void PickupSuccessfullyScanned()
    {
        if (__fn_PickupSuccessfullyScanned?.IsValid != true) __fn_PickupSuccessfullyScanned = this.FindFunction("PickupSuccessfullyScanned", true);
        var funcManaged = __fn_PickupSuccessfullyScanned;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseInformantMovie;
    /// <summary>
    /// Function: CloseInformantMovie
    /// </summary>
    public unsafe virtual void CloseInformantMovie()
    {
        if (__fn_CloseInformantMovie?.IsValid != true) __fn_CloseInformantMovie = this.FindFunction("CloseInformantMovie", true);
        var funcManaged = __fn_CloseInformantMovie;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOnInformantHighlight;
    /// <summary>
    /// Function: TurnOnInformantHighlight
    /// </summary>
    public unsafe virtual void TurnOnInformantHighlight()
    {
        if (__fn_TurnOnInformantHighlight?.IsValid != true) __fn_TurnOnInformantHighlight = this.FindFunction("TurnOnInformantHighlight", true);
        var funcManaged = __fn_TurnOnInformantHighlight;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TurnOffReticle;
    /// <summary>
    /// Function: TurnOffReticle
    /// </summary>
    public unsafe virtual void TurnOffReticle(int subject_index)
    {
        if (__fn_TurnOffReticle?.IsValid != true) __fn_TurnOffReticle = this.FindFunction("TurnOffReticle", true);
        var funcManaged = __fn_TurnOffReticle;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(subject_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseObjectivesMovie;
    /// <summary>
    /// Function: CloseObjectivesMovie
    /// </summary>
    public unsafe virtual void CloseObjectivesMovie()
    {
        if (__fn_CloseObjectivesMovie?.IsValid != true) __fn_CloseObjectivesMovie = this.FindFunction("CloseObjectivesMovie", true);
        var funcManaged = __fn_CloseObjectivesMovie;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseBossHud;
    /// <summary>
    /// Function: CloseBossHud
    /// </summary>
    public unsafe virtual void CloseBossHud()
    {
        if (__fn_CloseBossHud?.IsValid != true) __fn_CloseBossHud = this.FindFunction("CloseBossHud", true);
        var funcManaged = __fn_CloseBossHud;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseRoomMovie;
    /// <summary>
    /// Function: CloseRoomMovie
    /// </summary>
    public unsafe virtual void CloseRoomMovie()
    {
        if (__fn_CloseRoomMovie?.IsValid != true) __fn_CloseRoomMovie = this.FindFunction("CloseRoomMovie", true);
        var funcManaged = __fn_CloseRoomMovie;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CleanUpForCutscene;
    /// <summary>
    /// Function: CleanUpForCutscene
    /// </summary>
    public unsafe virtual void CleanUpForCutscene()
    {
        if (__fn_CleanUpForCutscene?.IsValid != true) __fn_CleanUpForCutscene = this.FindFunction("CleanUpForCutscene", true);
        var funcManaged = __fn_CleanUpForCutscene;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetGameTime;
    /// <summary>
    /// Function: GetGameTime
    /// </summary>
    public unsafe virtual float GetGameTime()
    {
        if (__fn_GetGameTime?.IsValid != true) __fn_GetGameTime = this.FindFunction("GetGameTime", true);
        var funcManaged = __fn_GetGameTime;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetSwfMovieFullName;
    /// <summary>
    /// Function: GetSwfMovieFullName
    /// </summary>
    public unsafe virtual BmSDK.FString GetSwfMovieFullName(BmSDK.GFxUI.SwfMovie TestMovie)
    {
        if (__fn_GetSwfMovieFullName?.IsValid != true) __fn_GetSwfMovieFullName = this.FindFunction("GetSwfMovieFullName", true);
        var funcManaged = __fn_GetSwfMovieFullName;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestMovie, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsModuleReady;
    /// <summary>
    /// Function: IsModuleReady
    /// </summary>
    public unsafe virtual int IsModuleReady(BmSDK.FString _ExtensionName)
    {
        if (__fn_IsModuleReady?.IsValid != true) __fn_IsModuleReady = this.FindFunction("IsModuleReady", true);
        var funcManaged = __fn_IsModuleReady;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_SetModuleFlagString;
    /// <summary>
    /// Function: SetModuleFlagString
    /// </summary>
    public unsafe virtual void SetModuleFlagString(BmSDK.FString _ExtensionName, BmSDK.FString _FlagName, BmSDK.FString _FlagValue)
    {
        if (__fn_SetModuleFlagString?.IsValid != true) __fn_SetModuleFlagString = this.FindFunction("SetModuleFlagString", true);
        var funcManaged = __fn_SetModuleFlagString;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_FlagName, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_FlagValue, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetModuleFlagInt;
    /// <summary>
    /// Function: SetModuleFlagInt
    /// </summary>
    public unsafe virtual void SetModuleFlagInt(BmSDK.FString _ExtensionName, BmSDK.FString _FlagName, int _FlagValue)
    {
        if (__fn_SetModuleFlagInt?.IsValid != true) __fn_SetModuleFlagInt = this.FindFunction("SetModuleFlagInt", true);
        var funcManaged = __fn_SetModuleFlagInt;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_FlagName, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_FlagValue, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetModuleFlagBoolean;
    /// <summary>
    /// Function: SetModuleFlagBoolean
    /// </summary>
    public unsafe virtual void SetModuleFlagBoolean(BmSDK.FString _ExtensionName, BmSDK.FString _FlagName, bool _FlagValue)
    {
        if (__fn_SetModuleFlagBoolean?.IsValid != true) __fn_SetModuleFlagBoolean = this.FindFunction("SetModuleFlagBoolean", true);
        var funcManaged = __fn_SetModuleFlagBoolean;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_FlagName, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_FlagValue, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AutoAdjustExtension;
    /// <summary>
    /// Function: AutoAdjustExtension
    /// </summary>
    public unsafe virtual void AutoAdjustExtension(BmSDK.FString _ExtensionName)
    {
        if (__fn_AutoAdjustExtension?.IsValid != true) __fn_AutoAdjustExtension = this.FindFunction("AutoAdjustExtension", true);
        var funcManaged = __fn_AutoAdjustExtension;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DeleteHudExtension;
    /// <summary>
    /// Function: DeleteHudExtension
    /// </summary>
    public unsafe virtual void DeleteHudExtension(BmSDK.FString _ExtensionName)
    {
        if (__fn_DeleteHudExtension?.IsValid != true) __fn_DeleteHudExtension = this.FindFunction("DeleteHudExtension", true);
        var funcManaged = __fn_DeleteHudExtension;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateHudExtension;
    /// <summary>
    /// Function: CreateHudExtension
    /// </summary>
    public unsafe virtual void CreateHudExtension(BmSDK.FString _ExtensionName, BmSDK.FString _ExtensionPath)
    {
        if (__fn_CreateHudExtension?.IsValid != true) __fn_CreateHudExtension = this.FindFunction("CreateHudExtension", true);
        var funcManaged = __fn_CreateHudExtension;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionPath, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateHudExtensionFromSwfMovie;
    /// <summary>
    /// Function: CreateHudExtensionFromSwfMovie
    /// </summary>
    public unsafe virtual void CreateHudExtensionFromSwfMovie(BmSDK.FString _ExtensionName, BmSDK.GFxUI.SwfMovie _ExtensionPath)
    {
        if (__fn_CreateHudExtensionFromSwfMovie?.IsValid != true) __fn_CreateHudExtensionFromSwfMovie = this.FindFunction("CreateHudExtensionFromSwfMovie", true);
        var funcManaged = __fn_CreateHudExtensionFromSwfMovie;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ExtensionPath, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpHudExtensions;
    /// <summary>
    /// Function: DumpHudExtensions
    /// </summary>
    public unsafe virtual void DumpHudExtensions()
    {
        if (__fn_DumpHudExtensions?.IsValid != true) __fn_DumpHudExtensions = this.FindFunction("DumpHudExtensions", true);
        var funcManaged = __fn_DumpHudExtensions;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSelectiveVisibilityModule;
    /// <summary>
    /// Function: SetSelectiveVisibilityModule
    /// </summary>
    public unsafe virtual void SetSelectiveVisibilityModule(BmSDK.FString module_name)
    {
        if (__fn_SetSelectiveVisibilityModule?.IsValid != true) __fn_SetSelectiveVisibilityModule = this.FindFunction("SetSelectiveVisibilityModule", true);
        var funcManaged = __fn_SetSelectiveVisibilityModule;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(module_name, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendVisibilityToFlash;
    /// <summary>
    /// Function: SendVisibilityToFlash
    /// </summary>
    public unsafe virtual void SendVisibilityToFlash(bool bVisible)
    {
        if (__fn_SendVisibilityToFlash?.IsValid != true) __fn_SendVisibilityToFlash = this.FindFunction("SendVisibilityToFlash", true);
        var funcManaged = __fn_SendVisibilityToFlash;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetVisibilityAuto;
    /// <summary>
    /// Function: SetVisibilityAuto
    /// </summary>
    public unsafe virtual void SetVisibilityAuto()
    {
        if (__fn_SetVisibilityAuto?.IsValid != true) __fn_SetVisibilityAuto = this.FindFunction("SetVisibilityAuto", true);
        var funcManaged = __fn_SetVisibilityAuto;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateHudVisibility;
    /// <summary>
    /// Function: UpdateHudVisibility
    /// </summary>
    public unsafe override void UpdateHudVisibility(bool bVisible)
    {
        if (__name_UpdateHudVisibility.Index == 0) __name_UpdateHudVisibility = new("UpdateHudVisibility");
        var funcManaged = this.FindFunction(__name_UpdateHudVisibility, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ManuallySetHudVisibility;
    /// <summary>
    /// Function: ManuallySetHudVisibility
    /// </summary>
    public unsafe virtual void ManuallySetHudVisibility(bool bVisible)
    {
        if (__fn_ManuallySetHudVisibility?.IsValid != true) __fn_ManuallySetHudVisibility = this.FindFunction("ManuallySetHudVisibility", true);
        var funcManaged = __fn_ManuallySetHudVisibility;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVisible, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetInvestigateModeAuto;
    /// <summary>
    /// Function: SetInvestigateModeAuto
    /// </summary>
    public unsafe virtual void SetInvestigateModeAuto()
    {
        if (__fn_SetInvestigateModeAuto?.IsValid != true) __fn_SetInvestigateModeAuto = this.FindFunction("SetInvestigateModeAuto", true);
        var funcManaged = __fn_SetInvestigateModeAuto;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnClose;
    /// <summary>
    /// Function: OnClose
    /// </summary>
    public unsafe override void OnClose()
    {
        if (__name_OnClose.Index == 0) __name_OnClose = new("OnClose");
        var funcManaged = this.FindFunction(__name_OnClose, false);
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

    /// <summary>
    /// Enum: ObjIcon
    /// </summary>
    public enum ObjIcon : byte
    {
        OI_Arrow = 0,
        OI_Ticked = 1,
        OI_Unlocked = 2,
        OI_SideStory = 3,
        OI_SideStoryTick = 4,
        OI_PointOfInterest = 5,
        OI_ARTraining = 6,
        OI_Waypoint = 7,
        OI_Switchpoint = 8,
        OI_MAX = 9,
    }

    /// <summary>
    /// Enum: JustifyText
    /// </summary>
    public enum JustifyText : byte
    {
        JT_Left = 0,
        JT_Center = 1,
        JT_Right = 2,
        JT_Align = 3,
        JT_MAX = 4,
    }

    /// <summary>
    /// ArrayProperty: HealthBars
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RHudExtensionHealth> HealthBars
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RHudExtensionHealth>>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// ArrayProperty: GadgetSelects
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RHudExtensionGadgets> GadgetSelects
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RHudExtensionGadgets>>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// ArrayProperty: HudTargets
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RHudExtensionTargets> HudTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RHudExtensionTargets>>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// ObjectProperty: Bespoke
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionChallengeBespoke Bespoke
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionChallengeBespoke>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// ObjectProperty: AlertsMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionAlerts AlertsMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionAlerts>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }

    /// <summary>
    /// ObjectProperty: CrimeSceneMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionCrimeSceneInfo CrimeSceneMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionCrimeSceneInfo>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// ObjectProperty: RoomNameMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionRoomName RoomNameMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionRoomName>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// ObjectProperty: ObjectivesMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionObjectives ObjectivesMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionObjectives>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }

    /// <summary>
    /// ObjectProperty: InformantsMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionInformants InformantsMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionInformants>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    /// <summary>
    /// ObjectProperty: RobotScanMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionRobotScan RobotScanMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionRobotScan>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// ObjectProperty: ObjectiveTrackingMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionObjectiveTracking ObjectiveTrackingMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionObjectiveTracking>(Ptr + 560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 560); }
    }

    /// <summary>
    /// ObjectProperty: BossHudMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionBossHud BossHudMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionBossHud>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }

    /// <summary>
    /// ObjectProperty: InvestigateMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionInvestigate InvestigateMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionInvestigate>(Ptr + 568); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 568); }
    }

    /// <summary>
    /// ObjectProperty: ScannerMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionScanner ScannerMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionScanner>(Ptr + 572); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 572); }
    }

    /// <summary>
    /// ObjectProperty: ContentsMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionContents ContentsMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionContents>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }

    /// <summary>
    /// ObjectProperty: GeneralMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionGeneral GeneralMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionGeneral>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    /// <summary>
    /// ObjectProperty: ExtraMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionExtra ExtraMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionExtra>(Ptr + 584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 584); }
    }

    /// <summary>
    /// ObjectProperty: DownloadingCodesMovie
    /// </summary>
    public unsafe BmSDK.BmGame.RHudExtensionDownloadingCodes DownloadingCodesMovie
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHudExtensionDownloadingCodes>(Ptr + 588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 588); }
    }

    /// <summary>
    /// BoolProperty: bHudVisibilityGame
    /// </summary>
    public unsafe bool bHudVisibilityGame
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 592); }
    }

    /// <summary>
    /// BoolProperty: bHudVisibilityManual
    /// </summary>
    public unsafe bool bHudVisibilityManual
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 592); }
    }

    /// <summary>
    /// BoolProperty: bCommonElementsInitialised
    /// </summary>
    public unsafe bool bCommonElementsInitialised
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 592); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 592); }
    }

    /// <summary>
    /// ArrayProperty: CharacterAcronyms
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> CharacterAcronyms
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 596); }
    }

    /// <summary>
    /// IntProperty: iInitialiseDelayCountdown
    /// </summary>
    public unsafe int iInitialiseDelayCountdown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 608); }
    }
}
