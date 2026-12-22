#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieCampaignProgress<br/>
/// (size = 496)
/// (flags = 18)
/// </summary>
public partial class RGFxMovieCampaignProgress : BmSDK.BmGame.RGFxMovie, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieCampaignProgress", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieCampaignProgress.
    /// </summary>
    public static RGFxMovieCampaignProgress DefaultObject => (RGFxMovieCampaignProgress)StaticClass().DefaultObject;

    internal RGFxMovieCampaignProgress() { }

    /// <summary>
    /// Constructs a new RGFxMovieCampaignProgress
    /// </summary>
    public RGFxMovieCampaignProgress(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieCampaignProgress Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieCampaignProgress(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieCampaignProgress>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieCampaignProgress>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieCampaignProgress>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieCampaignProgress>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieCampaignProgress>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieCampaignProgress>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieCampaignProgress>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieCampaignProgress>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SetCampaignComplete;
    /// <summary>
    /// Function: SetCampaignComplete
    /// </summary>
    public unsafe virtual void SetCampaignComplete(bool CampaignComplete, int TotalMedals, int MaxMedals, int PreviousBest)
    {
        if (__fn_SetCampaignComplete?.IsValid != true) __fn_SetCampaignComplete = this.FindFunction("SetCampaignComplete", true);
        var funcManaged = __fn_SetCampaignComplete;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CampaignComplete, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TotalMedals, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxMedals, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PreviousBest, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CampaignCompleteAuto;
    /// <summary>
    /// Function: CampaignCompleteAuto
    /// </summary>
    public unsafe virtual void CampaignCompleteAuto(bool CurrentRoundComplete)
    {
        if (__fn_CampaignCompleteAuto?.IsValid != true) __fn_CampaignCompleteAuto = this.FindFunction("CampaignCompleteAuto", true);
        var funcManaged = __fn_CampaignCompleteAuto;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentRoundComplete, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetTotalMedals;
    /// <summary>
    /// Function: GetTotalMedals
    /// </summary>
    public unsafe virtual int GetTotalMedals(BmSDK.BmGame.RChallengeManager ChalMan)
    {
        if (__fn_GetTotalMedals?.IsValid != true) __fn_GetTotalMedals = this.FindFunction("GetTotalMedals", true);
        var funcManaged = __fn_GetTotalMedals;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChalMan, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_FreeRetry;
    /// <summary>
    /// Function: FreeRetry
    /// </summary>
    public unsafe virtual void FreeRetry()
    {
        if (__fn_FreeRetry?.IsValid != true) __fn_FreeRetry = this.FindFunction("FreeRetry", true);
        var funcManaged = __fn_FreeRetry;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpendRetry;
    /// <summary>
    /// Function: SpendRetry
    /// </summary>
    public unsafe virtual void SpendRetry()
    {
        if (__fn_SpendRetry?.IsValid != true) __fn_SpendRetry = this.FindFunction("SpendRetry", true);
        var funcManaged = __fn_SpendRetry;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BankPlusMedals;
    /// <summary>
    /// Function: BankPlusMedals
    /// </summary>
    public unsafe virtual void BankPlusMedals()
    {
        if (__fn_BankPlusMedals?.IsValid != true) __fn_BankPlusMedals = this.FindFunction("BankPlusMedals", true);
        var funcManaged = __fn_BankPlusMedals;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPlusMedalCount;
    /// <summary>
    /// Function: SetPlusMedalCount
    /// </summary>
    public unsafe virtual void SetPlusMedalCount(int new_count)
    {
        if (__fn_SetPlusMedalCount?.IsValid != true) __fn_SetPlusMedalCount = this.FindFunction("SetPlusMedalCount", true);
        var funcManaged = __fn_SetPlusMedalCount;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(new_count, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRoundInfo;
    /// <summary>
    /// Function: SetRoundInfo
    /// </summary>
    public unsafe virtual void SetRoundInfo(int round_index, int map_index, int medals_earned)
    {
        if (__fn_SetRoundInfo?.IsValid != true) __fn_SetRoundInfo = this.FindFunction("SetRoundInfo", true);
        var funcManaged = __fn_SetRoundInfo;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(round_index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(map_index, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(medals_earned, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCampaignInfo;
    /// <summary>
    /// Function: SetCampaignInfo
    /// </summary>
    public unsafe virtual void SetCampaignInfo(int curr_round, int total_retries)
    {
        if (__fn_SetCampaignInfo?.IsValid != true) __fn_SetCampaignInfo = this.FindFunction("SetCampaignInfo", true);
        var funcManaged = __fn_SetCampaignInfo;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(curr_round, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(total_retries, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetRoundMedals;
    /// <summary>
    /// Function: GetRoundMedals
    /// </summary>
    public unsafe virtual int GetRoundMedals(int round_index)
    {
        if (__fn_GetRoundMedals?.IsValid != true) __fn_GetRoundMedals = this.FindFunction("GetRoundMedals", true);
        var funcManaged = __fn_GetRoundMedals;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(round_index, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_RequestCampaignInfo;
    /// <summary>
    /// Function: RequestCampaignInfo
    /// </summary>
    public unsafe virtual void RequestCampaignInfo()
    {
        if (__fn_RequestCampaignInfo?.IsValid != true) __fn_RequestCampaignInfo = this.FindFunction("RequestCampaignInfo", true);
        var funcManaged = __fn_RequestCampaignInfo;
        byte* paramsPtr = stackalloc byte[8];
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
