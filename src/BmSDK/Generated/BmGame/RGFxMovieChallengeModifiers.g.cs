#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieChallengeModifiers<br/>
/// (size = 496)
/// (flags = 18)
/// </summary>
public partial class RGFxMovieChallengeModifiers : BmSDK.BmGame.RGFxMovie, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieChallengeModifiers", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieChallengeModifiers.
    /// </summary>
    public static RGFxMovieChallengeModifiers DefaultObject => (RGFxMovieChallengeModifiers)StaticClass().DefaultObject;

    internal RGFxMovieChallengeModifiers() { }

    /// <summary>
    /// Constructs a new RGFxMovieChallengeModifiers
    /// </summary>
    public RGFxMovieChallengeModifiers(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieChallengeModifiers Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieChallengeModifiers(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeModifiers>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeModifiers>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeModifiers>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeModifiers>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeModifiers>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeModifiers>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeModifiers>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeModifiers>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_OnFadeCompleted_Callback;
    /// <summary>
    /// Function: OnFadeCompleted_Callback
    /// </summary>
    public unsafe override void OnFadeCompleted_Callback()
    {
        if (__name_OnFadeCompleted_Callback.Index == 0) __name_OnFadeCompleted_Callback = new("OnFadeCompleted_Callback");
        var funcManaged = this.FindFunction(__name_OnFadeCompleted_Callback, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RefreshPrompts;
    /// <summary>
    /// Function: RefreshPrompts
    /// </summary>
    public unsafe virtual void RefreshPrompts()
    {
        if (__fn_RefreshPrompts?.IsValid != true) __fn_RefreshPrompts = this.FindFunction("RefreshPrompts", true);
        var funcManaged = __fn_RefreshPrompts;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CallAbortFunction;
    /// <summary>
    /// Function: CallAbortFunction
    /// </summary>
    public unsafe virtual void CallAbortFunction()
    {
        if (__fn_CallAbortFunction?.IsValid != true) __fn_CallAbortFunction = this.FindFunction("CallAbortFunction", true);
        var funcManaged = __fn_CallAbortFunction;
        byte* paramsPtr = stackalloc byte[4];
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

    private static BmSDK.FName __name_FE_IsCatwoman;
    /// <summary>
    /// Function: FE_IsCatwoman
    /// </summary>
    public unsafe virtual bool FE_IsCatwoman()
    {
        if (__name_FE_IsCatwoman.Index == 0) __name_FE_IsCatwoman = new("FE_IsCatwoman");
        var funcManaged = this.FindFunction(__name_FE_IsCatwoman, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ShowAbortPopup;
    /// <summary>
    /// Function: ShowAbortPopup
    /// </summary>
    public unsafe virtual void ShowAbortPopup()
    {
        if (__fn_ShowAbortPopup?.IsValid != true) __fn_ShowAbortPopup = this.FindFunction("ShowAbortPopup", true);
        var funcManaged = __fn_ShowAbortPopup;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetGoalTitles;
    /// <summary>
    /// Function: GetGoalTitles
    /// </summary>
    public unsafe virtual void GetGoalTitles(int Round, BmSDK.FString TargetPath)
    {
        if (__fn_GetGoalTitles?.IsValid != true) __fn_GetGoalTitles = this.FindFunction("GetGoalTitles", true);
        var funcManaged = __fn_GetGoalTitles;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Round, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPath, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetChallengeDetails;
    /// <summary>
    /// Function: SetChallengeDetails
    /// </summary>
    public unsafe virtual void SetChallengeDetails(int ChallengeIndex, int CurrentRound)
    {
        if (__fn_SetChallengeDetails?.IsValid != true) __fn_SetChallengeDetails = this.FindFunction("SetChallengeDetails", true);
        var funcManaged = __fn_SetChallengeDetails;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChallengeIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentRound, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRankedInstructions;
    /// <summary>
    /// Function: SetRankedInstructions
    /// </summary>
    public unsafe virtual void SetRankedInstructions(BmSDK.TArray<BmSDK.FString> RankedInstructionsText)
    {
        if (__fn_SetRankedInstructions?.IsValid != true) __fn_SetRankedInstructions = this.FindFunction("SetRankedInstructions", true);
        var funcManaged = __fn_SetRankedInstructions;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RankedInstructionsText, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNumModifiersAvailable;
    /// <summary>
    /// Function: SetNumModifiersAvailable
    /// </summary>
    public unsafe virtual void SetNumModifiersAvailable(int NumAvailable)
    {
        if (__fn_SetNumModifiersAvailable?.IsValid != true) __fn_SetNumModifiersAvailable = this.FindFunction("SetNumModifiersAvailable", true);
        var funcManaged = __fn_SetNumModifiersAvailable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumAvailable, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishedSync;
    /// <summary>
    /// Function: FinishedSync
    /// </summary>
    public unsafe virtual void FinishedSync()
    {
        if (__fn_FinishedSync?.IsValid != true) __fn_FinishedSync = this.FindFunction("FinishedSync", true);
        var funcManaged = __fn_FinishedSync;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NoteEntryUsed;
    /// <summary>
    /// Function: NoteEntryUsed
    /// </summary>
    public unsafe virtual void NoteEntryUsed(int entry_index)
    {
        if (__fn_NoteEntryUsed?.IsValid != true) __fn_NoteEntryUsed = this.FindFunction("NoteEntryUsed", true);
        var funcManaged = __fn_NoteEntryUsed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(entry_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddTileEntryAuto;
    /// <summary>
    /// Function: AddTileEntryAuto
    /// </summary>
    public unsafe virtual void AddTileEntryAuto(int entry_index)
    {
        if (__fn_AddTileEntryAuto?.IsValid != true) __fn_AddTileEntryAuto = this.FindFunction("AddTileEntryAuto", true);
        var funcManaged = __fn_AddTileEntryAuto;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(entry_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRoundsRemaining;
    /// <summary>
    /// Function: SetRoundsRemaining
    /// </summary>
    public unsafe virtual void SetRoundsRemaining(int rounds_remaining)
    {
        if (__fn_SetRoundsRemaining?.IsValid != true) __fn_SetRoundsRemaining = this.FindFunction("SetRoundsRemaining", true);
        var funcManaged = __fn_SetRoundsRemaining;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(rounds_remaining, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetChallengeMode;
    /// <summary>
    /// Function: SetChallengeMode
    /// </summary>
    public unsafe virtual void SetChallengeMode(int challenge_type_mode)
    {
        if (__fn_SetChallengeMode?.IsValid != true) __fn_SetChallengeMode = this.FindFunction("SetChallengeMode", true);
        var funcManaged = __fn_SetChallengeMode;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(challenge_type_mode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnCloseHUD;
    /// <summary>
    /// Function: OnCloseHUD
    /// </summary>
    public unsafe virtual void OnCloseHUD()
    {
        if (__fn_OnCloseHUD?.IsValid != true) __fn_OnCloseHUD = this.FindFunction("OnCloseHUD", true);
        var funcManaged = __fn_OnCloseHUD;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CloseScreen;
    /// <summary>
    /// Function: CloseScreen
    /// </summary>
    public unsafe virtual void CloseScreen()
    {
        if (__fn_CloseScreen?.IsValid != true) __fn_CloseScreen = this.FindFunction("CloseScreen", true);
        var funcManaged = __fn_CloseScreen;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Hide;
    /// <summary>
    /// Function: Hide
    /// </summary>
    public unsafe virtual void Hide()
    {
        if (__fn_Hide?.IsValid != true) __fn_Hide = this.FindFunction("Hide", true);
        var funcManaged = __fn_Hide;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_show;
    /// <summary>
    /// Function: show
    /// </summary>
    public unsafe virtual void show(int Mode)
    {
        if (__fn_show?.IsValid != true) __fn_show = this.FindFunction("show", true);
        var funcManaged = __fn_show;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Mode, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideItem;
    /// <summary>
    /// Function: HideItem
    /// </summary>
    public unsafe virtual void HideItem(BmSDK.FString ItemName)
    {
        if (__fn_HideItem?.IsValid != true) __fn_HideItem = this.FindFunction("HideItem", true);
        var funcManaged = __fn_HideItem;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowItem;
    /// <summary>
    /// Function: ShowItem
    /// </summary>
    public unsafe virtual void ShowItem(BmSDK.FString ItemName)
    {
        if (__fn_ShowItem?.IsValid != true) __fn_ShowItem = this.FindFunction("ShowItem", true);
        var funcManaged = __fn_ShowItem;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KismetControlsInOut;
    /// <summary>
    /// Function: KismetControlsInOut
    /// </summary>
    public unsafe virtual void KismetControlsInOut(bool bTrue)
    {
        if (__fn_KismetControlsInOut?.IsValid != true) __fn_KismetControlsInOut = this.FindFunction("KismetControlsInOut", true);
        var funcManaged = __fn_KismetControlsInOut;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTrue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetTickRealTime;
    /// <summary>
    /// Function: SetTickRealTime
    /// </summary>
    public unsafe virtual void SetTickRealTime(bool bRealTime)
    {
        if (__fn_SetTickRealTime?.IsValid != true) __fn_SetTickRealTime = this.FindFunction("SetTickRealTime", true);
        var funcManaged = __fn_SetTickRealTime;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRealTime, paramsPtr + 0);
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
}
