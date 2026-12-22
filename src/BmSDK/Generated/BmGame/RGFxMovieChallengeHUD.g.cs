#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RGFxMovieChallengeHUD<br/>
/// (size = 724)
/// (flags = 18)
/// </summary>
public partial class RGFxMovieChallengeHUD : BmSDK.BmGame.RGFxMovie, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RGFxMovieChallengeHUD", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGFxMovieChallengeHUD.
    /// </summary>
    public static RGFxMovieChallengeHUD DefaultObject => (RGFxMovieChallengeHUD)StaticClass().DefaultObject;

    internal RGFxMovieChallengeHUD() { }

    /// <summary>
    /// Constructs a new RGFxMovieChallengeHUD
    /// </summary>
    public RGFxMovieChallengeHUD(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RGFxMovieChallengeHUD Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGFxMovieChallengeHUD(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeHUD>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeHUD>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeHUD>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeHUD>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeHUD>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeHUD>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeHUD>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGFxMovieChallengeHUD>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_RequestH2HCombatData;
    /// <summary>
    /// Function: RequestH2HCombatData
    /// </summary>
    public unsafe virtual void RequestH2HCombatData()
    {
        if (__fn_RequestH2HCombatData?.IsValid != true) __fn_RequestH2HCombatData = this.FindFunction("RequestH2HCombatData", true);
        var funcManaged = __fn_RequestH2HCombatData;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowH2HCombatComplete;
    /// <summary>
    /// Function: ShowH2HCombatComplete
    /// </summary>
    public unsafe virtual void ShowH2HCombatComplete()
    {
        if (__fn_ShowH2HCombatComplete?.IsValid != true) __fn_ShowH2HCombatComplete = this.FindFunction("ShowH2HCombatComplete", true);
        var funcManaged = __fn_ShowH2HCombatComplete;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StatsContinueNoWait;
    /// <summary>
    /// Function: StatsContinueNoWait
    /// </summary>
    public unsafe virtual void StatsContinueNoWait()
    {
        if (__fn_StatsContinueNoWait?.IsValid != true) __fn_StatsContinueNoWait = this.FindFunction("StatsContinueNoWait", true);
        var funcManaged = __fn_StatsContinueNoWait;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StatsWaitFurther;
    /// <summary>
    /// Function: StatsWaitFurther
    /// </summary>
    public unsafe virtual void StatsWaitFurther()
    {
        if (__fn_StatsWaitFurther?.IsValid != true) __fn_StatsWaitFurther = this.FindFunction("StatsWaitFurther", true);
        var funcManaged = __fn_StatsWaitFurther;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Error_StatsTimeOut;
    /// <summary>
    /// Function: Error_StatsTimeOut
    /// </summary>
    public unsafe virtual void Error_StatsTimeOut()
    {
        if (__fn_Error_StatsTimeOut?.IsValid != true) __fn_Error_StatsTimeOut = this.FindFunction("Error_StatsTimeOut", true);
        var funcManaged = __fn_Error_StatsTimeOut;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerSave;
    /// <summary>
    /// Function: TriggerSave
    /// </summary>
    public unsafe virtual void TriggerSave(bool bToMemoryOnly)
    {
        if (__fn_TriggerSave?.IsValid != true) __fn_TriggerSave = this.FindFunction("TriggerSave", true);
        var funcManaged = __fn_TriggerSave;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bToMemoryOnly, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsWritingStats;
    /// <summary>
    /// Function: IsWritingStats
    /// </summary>
    public unsafe virtual bool IsWritingStats()
    {
        if (__fn_IsWritingStats?.IsValid != true) __fn_IsWritingStats = this.FindFunction("IsWritingStats", true);
        var funcManaged = __fn_IsWritingStats;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ChallengeYRetry;
    /// <summary>
    /// Function: ChallengeYRetry
    /// </summary>
    public unsafe virtual void ChallengeYRetry()
    {
        if (__fn_ChallengeYRetry?.IsValid != true) __fn_ChallengeYRetry = this.FindFunction("ChallengeYRetry", true);
        var funcManaged = __fn_ChallengeYRetry;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestEnduranceScore;
    /// <summary>
    /// Function: RequestEnduranceScore
    /// </summary>
    public unsafe virtual void RequestEnduranceScore()
    {
        if (__fn_RequestEnduranceScore?.IsValid != true) __fn_RequestEnduranceScore = this.FindFunction("RequestEnduranceScore", true);
        var funcManaged = __fn_RequestEnduranceScore;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnduranceDone;
    /// <summary>
    /// Function: EnduranceDone
    /// </summary>
    public unsafe virtual void EnduranceDone()
    {
        if (__fn_EnduranceDone?.IsValid != true) __fn_EnduranceDone = this.FindFunction("EnduranceDone", true);
        var funcManaged = __fn_EnduranceDone;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EnduranceDoneCallback;
    /// <summary>
    /// Function: EnduranceDoneCallback
    /// </summary>
    public unsafe virtual void EnduranceDoneCallback()
    {
        if (__name_EnduranceDoneCallback.Index == 0) __name_EnduranceDoneCallback = new("EnduranceDoneCallback");
        var funcManaged = this.FindFunction(__name_EnduranceDoneCallback, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowEnduranceComplete;
    /// <summary>
    /// Function: ShowEnduranceComplete
    /// </summary>
    public unsafe virtual void ShowEnduranceComplete()
    {
        if (__fn_ShowEnduranceComplete?.IsValid != true) __fn_ShowEnduranceComplete = this.FindFunction("ShowEnduranceComplete", true);
        var funcManaged = __fn_ShowEnduranceComplete;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Flash_HandleStatsWrite;
    /// <summary>
    /// Function: Flash_HandleStatsWrite
    /// </summary>
    public unsafe virtual void Flash_HandleStatsWrite()
    {
        if (__fn_Flash_HandleStatsWrite?.IsValid != true) __fn_Flash_HandleStatsWrite = this.FindFunction("Flash_HandleStatsWrite", true);
        var funcManaged = __fn_Flash_HandleStatsWrite;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StoreCampaignProgress;
    /// <summary>
    /// Function: StoreCampaignProgress
    /// </summary>
    public unsafe virtual void StoreCampaignProgress()
    {
        if (__name_StoreCampaignProgress.Index == 0) __name_StoreCampaignProgress = new("StoreCampaignProgress");
        var funcManaged = this.FindFunction(__name_StoreCampaignProgress, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PredatorGoalsClosed;
    /// <summary>
    /// Function: PredatorGoalsClosed
    /// </summary>
    public unsafe virtual void PredatorGoalsClosed()
    {
        if (__fn_PredatorGoalsClosed?.IsValid != true) __fn_PredatorGoalsClosed = this.FindFunction("PredatorGoalsClosed", true);
        var funcManaged = __fn_PredatorGoalsClosed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClosePredatorChallenge;
    /// <summary>
    /// Function: ClosePredatorChallenge
    /// </summary>
    public unsafe virtual void ClosePredatorChallenge(bool bAltF4)
    {
        if (__fn_ClosePredatorChallenge?.IsValid != true) __fn_ClosePredatorChallenge = this.FindFunction("ClosePredatorChallenge", true);
        var funcManaged = __fn_ClosePredatorChallenge;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAltF4, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PredatorWinDone;
    /// <summary>
    /// Function: PredatorWinDone
    /// </summary>
    public unsafe virtual void PredatorWinDone()
    {
        if (__fn_PredatorWinDone?.IsValid != true) __fn_PredatorWinDone = this.FindFunction("PredatorWinDone", true);
        var funcManaged = __fn_PredatorWinDone;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PredatorWinDoneCallback;
    /// <summary>
    /// Function: PredatorWinDoneCallback
    /// </summary>
    public unsafe virtual void PredatorWinDoneCallback()
    {
        if (__name_PredatorWinDoneCallback.Index == 0) __name_PredatorWinDoneCallback = new("PredatorWinDoneCallback");
        var funcManaged = this.FindFunction(__name_PredatorWinDoneCallback, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestPredatorData;
    /// <summary>
    /// Function: RequestPredatorData
    /// </summary>
    public unsafe virtual void RequestPredatorData()
    {
        if (__fn_RequestPredatorData?.IsValid != true) __fn_RequestPredatorData = this.FindFunction("RequestPredatorData", true);
        var funcManaged = __fn_RequestPredatorData;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowPredatorWon;
    /// <summary>
    /// Function: ShowPredatorWon
    /// </summary>
    public unsafe virtual void ShowPredatorWon()
    {
        if (__fn_ShowPredatorWon?.IsValid != true) __fn_ShowPredatorWon = this.FindFunction("ShowPredatorWon", true);
        var funcManaged = __fn_ShowPredatorWon;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendPredatorGoals;
    /// <summary>
    /// Function: SendPredatorGoals
    /// </summary>
    public unsafe virtual void SendPredatorGoals(bool bTickOff)
    {
        if (__fn_SendPredatorGoals?.IsValid != true) __fn_SendPredatorGoals = this.FindFunction("SendPredatorGoals", true);
        var funcManaged = __fn_SendPredatorGoals;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTickOff, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePredatorHUDGoals;
    /// <summary>
    /// Function: UpdatePredatorHUDGoals
    /// </summary>
    public unsafe virtual void UpdatePredatorHUDGoals()
    {
        if (__fn_UpdatePredatorHUDGoals?.IsValid != true) __fn_UpdatePredatorHUDGoals = this.FindFunction("UpdatePredatorHUDGoals", true);
        var funcManaged = __fn_UpdatePredatorHUDGoals;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnableClientsideClock;
    /// <summary>
    /// Function: EnableClientsideClock
    /// </summary>
    public unsafe virtual void EnableClientsideClock()
    {
        if (__fn_EnableClientsideClock?.IsValid != true) __fn_EnableClientsideClock = this.FindFunction("EnableClientsideClock", true);
        var funcManaged = __fn_EnableClientsideClock;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPredatorTimer;
    /// <summary>
    /// Function: SetPredatorTimer
    /// </summary>
    public unsafe virtual void SetPredatorTimer(float NewValue, bool ShowOnHud = default)
    {
        if (__fn_SetPredatorTimer?.IsValid != true) __fn_SetPredatorTimer = this.FindFunction("SetPredatorTimer", true);
        var funcManaged = __fn_SetPredatorTimer;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewValue, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ShowOnHud, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AchievedGoal;
    /// <summary>
    /// Function: AchievedGoal
    /// </summary>
    public unsafe virtual bool AchievedGoal(int GoalIndex)
    {
        if (__fn_AchievedGoal?.IsValid != true) __fn_AchievedGoal = this.FindFunction("AchievedGoal", true);
        var funcManaged = __fn_AchievedGoal;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GoalIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_SetGoalGAs;
    /// <summary>
    /// Function: SetGoalGAs
    /// </summary>
    public unsafe virtual void SetGoalGAs(BmSDK.BmGame.RGameInfo.EGameAction GoalGA1, BmSDK.BmGame.RGameInfo.EGameAction GoalGA2, BmSDK.BmGame.RGameInfo.EGameAction GoalGA3)
    {
        if (__fn_SetGoalGAs?.IsValid != true) __fn_SetGoalGAs = this.FindFunction("SetGoalGAs", true);
        var funcManaged = __fn_SetGoalGAs;
        byte* paramsPtr = stackalloc byte[3];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GoalGA1, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GoalGA2, paramsPtr + 1);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GoalGA3, paramsPtr + 2);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetGoalIDFromGA;
    /// <summary>
    /// Function: GetGoalIDFromGA
    /// </summary>
    public unsafe virtual int GetGoalIDFromGA(BmSDK.BmGame.RGameInfo.EGameAction GA)
    {
        if (__fn_GetGoalIDFromGA?.IsValid != true) __fn_GetGoalIDFromGA = this.FindFunction("GetGoalIDFromGA", true);
        var funcManaged = __fn_GetGoalIDFromGA;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GA, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_WaveCompletedDone;
    /// <summary>
    /// Function: WaveCompletedDone
    /// </summary>
    public unsafe virtual void WaveCompletedDone()
    {
        if (__fn_WaveCompletedDone?.IsValid != true) __fn_WaveCompletedDone = this.FindFunction("WaveCompletedDone", true);
        var funcManaged = __fn_WaveCompletedDone;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_WaveCompleteDoneCallback;
    /// <summary>
    /// Function: WaveCompleteDoneCallback
    /// </summary>
    public unsafe virtual void WaveCompleteDoneCallback()
    {
        if (__name_WaveCompleteDoneCallback.Index == 0) __name_WaveCompleteDoneCallback = new("WaveCompleteDoneCallback");
        var funcManaged = this.FindFunction(__name_WaveCompleteDoneCallback, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestWaveData;
    /// <summary>
    /// Function: RequestWaveData
    /// </summary>
    public unsafe virtual void RequestWaveData()
    {
        if (__fn_RequestWaveData?.IsValid != true) __fn_RequestWaveData = this.FindFunction("RequestWaveData", true);
        var funcManaged = __fn_RequestWaveData;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendWaveDataP2;
    /// <summary>
    /// Function: SendWaveDataP2
    /// </summary>
    public unsafe virtual void SendWaveDataP2(int WaveNumber, int Score, int Variation, int inVariationBonus, int WaveBonus, int EndlessBonus, int ChallengeBonus, int Medal, int GadgetVariation, int GadgetVariationBonus)
    {
        if (__fn_SendWaveDataP2?.IsValid != true) __fn_SendWaveDataP2 = this.FindFunction("SendWaveDataP2", true);
        var funcManaged = __fn_SendWaveDataP2;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WaveNumber, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Score, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Variation, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inVariationBonus, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WaveBonus, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndlessBonus, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChallengeBonus, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Medal, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetVariation, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetVariationBonus, paramsPtr + 36);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendWaveData;
    /// <summary>
    /// Function: SendWaveData
    /// </summary>
    public unsafe virtual void SendWaveData(int WaveNumber, int Score, int Variation, int inVariationBonus, int WaveBonus, int EndlessBonus, int ChallengeBonus, int Medal, int GadgetVariation, int GadgetVariationBonus)
    {
        if (__fn_SendWaveData?.IsValid != true) __fn_SendWaveData = this.FindFunction("SendWaveData", true);
        var funcManaged = __fn_SendWaveData;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WaveNumber, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Score, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Variation, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inVariationBonus, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WaveBonus, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndlessBonus, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ChallengeBonus, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Medal, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetVariation, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetVariationBonus, paramsPtr + 36);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetKeyListener;
    /// <summary>
    /// Function: ResetKeyListener
    /// </summary>
    public unsafe virtual void ResetKeyListener()
    {
        if (__fn_ResetKeyListener?.IsValid != true) __fn_ResetKeyListener = this.FindFunction("ResetKeyListener", true);
        var funcManaged = __fn_ResetKeyListener;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCurrentRoundMedalCount;
    /// <summary>
    /// Function: SetCurrentRoundMedalCount
    /// </summary>
    public unsafe virtual void SetCurrentRoundMedalCount(int num_medals)
    {
        if (__fn_SetCurrentRoundMedalCount?.IsValid != true) __fn_SetCurrentRoundMedalCount = this.FindFunction("SetCurrentRoundMedalCount", true);
        var funcManaged = __fn_SetCurrentRoundMedalCount;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(num_medals, paramsPtr + 0);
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

    private static BmSDK.Function __fn_ShouldWaitForCampaignResults;
    /// <summary>
    /// Function: ShouldWaitForCampaignResults
    /// </summary>
    public unsafe virtual bool ShouldWaitForCampaignResults()
    {
        if (__fn_ShouldWaitForCampaignResults?.IsValid != true) __fn_ShouldWaitForCampaignResults = this.FindFunction("ShouldWaitForCampaignResults", true);
        var funcManaged = __fn_ShouldWaitForCampaignResults;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CallCampaignRestartFunction;
    /// <summary>
    /// Function: CallCampaignRestartFunction
    /// </summary>
    public unsafe virtual void CallCampaignRestartFunction()
    {
        if (__fn_CallCampaignRestartFunction?.IsValid != true) __fn_CallCampaignRestartFunction = this.FindFunction("CallCampaignRestartFunction", true);
        var funcManaged = __fn_CallCampaignRestartFunction;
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

    private static BmSDK.Function __fn_ShowRestartPopup;
    /// <summary>
    /// Function: ShowRestartPopup
    /// </summary>
    public unsafe virtual void ShowRestartPopup(BmSDK.FString ASCallbackFunction)
    {
        if (__fn_ShowRestartPopup?.IsValid != true) __fn_ShowRestartPopup = this.FindFunction("ShowRestartPopup", true);
        var funcManaged = __fn_ShowRestartPopup;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ASCallbackFunction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetFreeMedalActive;
    /// <summary>
    /// Function: SetFreeMedalActive
    /// </summary>
    public unsafe virtual void SetFreeMedalActive()
    {
        if (__fn_SetFreeMedalActive?.IsValid != true) __fn_SetFreeMedalActive = this.FindFunction("SetFreeMedalActive", true);
        var funcManaged = __fn_SetFreeMedalActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerFinalWavePrompt;
    /// <summary>
    /// Function: TriggerFinalWavePrompt
    /// </summary>
    public unsafe virtual void TriggerFinalWavePrompt()
    {
        if (__fn_TriggerFinalWavePrompt?.IsValid != true) __fn_TriggerFinalWavePrompt = this.FindFunction("TriggerFinalWavePrompt", true);
        var funcManaged = __fn_TriggerFinalWavePrompt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowWaveCompleteMulti;
    /// <summary>
    /// Function: ShowWaveCompleteMulti
    /// </summary>
    public unsafe virtual void ShowWaveCompleteMulti()
    {
        if (__fn_ShowWaveCompleteMulti?.IsValid != true) __fn_ShowWaveCompleteMulti = this.FindFunction("ShowWaveCompleteMulti", true);
        var funcManaged = __fn_ShowWaveCompleteMulti;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowWaveCompleteMultiTrigger;
    /// <summary>
    /// Function: ShowWaveCompleteMultiTrigger
    /// </summary>
    public unsafe virtual void ShowWaveCompleteMultiTrigger()
    {
        if (__fn_ShowWaveCompleteMultiTrigger?.IsValid != true) __fn_ShowWaveCompleteMultiTrigger = this.FindFunction("ShowWaveCompleteMultiTrigger", true);
        var funcManaged = __fn_ShowWaveCompleteMultiTrigger;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowWaveComplete;
    /// <summary>
    /// Function: ShowWaveComplete
    /// </summary>
    public unsafe virtual void ShowWaveComplete()
    {
        if (__fn_ShowWaveComplete?.IsValid != true) __fn_ShowWaveComplete = this.FindFunction("ShowWaveComplete", true);
        var funcManaged = __fn_ShowWaveComplete;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowWaveCompleteTrigger;
    /// <summary>
    /// Function: ShowWaveCompleteTrigger
    /// </summary>
    public unsafe virtual void ShowWaveCompleteTrigger()
    {
        if (__fn_ShowWaveCompleteTrigger?.IsValid != true) __fn_ShowWaveCompleteTrigger = this.FindFunction("ShowWaveCompleteTrigger", true);
        var funcManaged = __fn_ShowWaveCompleteTrigger;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideCombatGoals;
    /// <summary>
    /// Function: HideCombatGoals
    /// </summary>
    public unsafe virtual void HideCombatGoals()
    {
        if (__fn_HideCombatGoals?.IsValid != true) __fn_HideCombatGoals = this.FindFunction("HideCombatGoals", true);
        var funcManaged = __fn_HideCombatGoals;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCombatGoalsMode;
    /// <summary>
    /// Function: SetCombatGoalsMode
    /// </summary>
    public unsafe virtual void SetCombatGoalsMode(bool is_game)
    {
        if (__fn_SetCombatGoalsMode?.IsValid != true) __fn_SetCombatGoalsMode = this.FindFunction("SetCombatGoalsMode", true);
        var funcManaged = __fn_SetCombatGoalsMode;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_game, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowPersonalBestPrivate;
    /// <summary>
    /// Function: ShowPersonalBestPrivate
    /// </summary>
    public unsafe virtual void ShowPersonalBestPrivate(bool TypeIsPersonalBest)
    {
        if (__fn_ShowPersonalBestPrivate?.IsValid != true) __fn_ShowPersonalBestPrivate = this.FindFunction("ShowPersonalBestPrivate", true);
        var funcManaged = __fn_ShowPersonalBestPrivate;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TypeIsPersonalBest, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowPersonalBest;
    /// <summary>
    /// Function: ShowPersonalBest
    /// </summary>
    public unsafe virtual void ShowPersonalBest(bool bLeaderboard)
    {
        if (__fn_ShowPersonalBest?.IsValid != true) __fn_ShowPersonalBest = this.FindFunction("ShowPersonalBest", true);
        var funcManaged = __fn_ShowPersonalBest;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bLeaderboard, paramsPtr + 0);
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

    private static BmSDK.Function __fn_SetPrompt;
    /// <summary>
    /// Function: SetPrompt
    /// </summary>
    public unsafe virtual void SetPrompt(int Id, BmSDK.FString Label)
    {
        if (__fn_SetPrompt?.IsValid != true) __fn_SetPrompt = this.FindFunction("SetPrompt", true);
        var funcManaged = __fn_SetPrompt;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Label, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChallengeRetryUI;
    /// <summary>
    /// Function: ChallengeRetryUI
    /// </summary>
    public unsafe virtual void ChallengeRetryUI()
    {
        if (__fn_ChallengeRetryUI?.IsValid != true) __fn_ChallengeRetryUI = this.FindFunction("ChallengeRetryUI", true);
        var funcManaged = __fn_ChallengeRetryUI;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowLost;
    /// <summary>
    /// Function: ShowLost
    /// </summary>
    public unsafe virtual void ShowLost()
    {
        if (__fn_ShowLost?.IsValid != true) __fn_ShowLost = this.FindFunction("ShowLost", true);
        var funcManaged = __fn_ShowLost;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetChallengeStatsColumns;
    /// <summary>
    /// Function: SetChallengeStatsColumns
    /// </summary>
    public unsafe virtual void SetChallengeStatsColumns(BmSDK.FString Title1, BmSDK.FString Title2)
    {
        if (__fn_SetChallengeStatsColumns?.IsValid != true) __fn_SetChallengeStatsColumns = this.FindFunction("SetChallengeStatsColumns", true);
        var funcManaged = __fn_SetChallengeStatsColumns;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Title1, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Title2, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendChallengeStat;
    /// <summary>
    /// Function: SendChallengeStat
    /// </summary>
    public unsafe virtual void SendChallengeStat(int player_index, int stat_index, BmSDK.FString stat_name, BmSDK.FString stat_value, int stat_param)
    {
        if (__fn_SendChallengeStat?.IsValid != true) __fn_SendChallengeStat = this.FindFunction("SendChallengeStat", true);
        var funcManaged = __fn_SendChallengeStat;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(player_index, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(stat_index, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(stat_name, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(stat_value, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(stat_param, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNumChallengeStats;
    /// <summary>
    /// Function: SetNumChallengeStats
    /// </summary>
    public unsafe virtual void SetNumChallengeStats(int num_stats)
    {
        if (__fn_SetNumChallengeStats?.IsValid != true) __fn_SetNumChallengeStats = this.FindFunction("SetNumChallengeStats", true);
        var funcManaged = __fn_SetNumChallengeStats;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(num_stats, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetChallengeStatsTypeIsCombat;
    /// <summary>
    /// Function: SetChallengeStatsTypeIsCombat
    /// </summary>
    public unsafe virtual void SetChallengeStatsTypeIsCombat(bool is_combat)
    {
        if (__fn_SetChallengeStatsTypeIsCombat?.IsValid != true) __fn_SetChallengeStatsTypeIsCombat = this.FindFunction("SetChallengeStatsTypeIsCombat", true);
        var funcManaged = __fn_SetChallengeStatsTypeIsCombat;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_combat, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RequestChallengeStats;
    /// <summary>
    /// Function: RequestChallengeStats
    /// </summary>
    public unsafe virtual void RequestChallengeStats()
    {
        if (__fn_RequestChallengeStats?.IsValid != true) __fn_RequestChallengeStats = this.FindFunction("RequestChallengeStats", true);
        var funcManaged = __fn_RequestChallengeStats;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetTimeString;
    /// <summary>
    /// Function: GetTimeString
    /// </summary>
    public unsafe virtual BmSDK.FString GetTimeString(int TimeNumber)
    {
        if (__fn_GetTimeString?.IsValid != true) __fn_GetTimeString = this.FindFunction("GetTimeString", true);
        var funcManaged = __fn_GetTimeString;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TimeNumber, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PublishChallengeStats;
    /// <summary>
    /// Function: PublishChallengeStats
    /// </summary>
    public unsafe virtual void PublishChallengeStats()
    {
        if (__fn_PublishChallengeStats?.IsValid != true) __fn_PublishChallengeStats = this.FindFunction("PublishChallengeStats", true);
        var funcManaged = __fn_PublishChallengeStats;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowSplitscreenLine;
    /// <summary>
    /// Function: ShowSplitscreenLine
    /// </summary>
    public unsafe virtual void ShowSplitscreenLine(bool bShow)
    {
        if (__fn_ShowSplitscreenLine?.IsValid != true) __fn_ShowSplitscreenLine = this.FindFunction("ShowSplitscreenLine", true);
        var funcManaged = __fn_ShowSplitscreenLine;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShow, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IntroDone;
    /// <summary>
    /// Function: IntroDone
    /// </summary>
    public unsafe virtual void IntroDone()
    {
        if (__fn_IntroDone?.IsValid != true) __fn_IntroDone = this.FindFunction("IntroDone", true);
        var funcManaged = __fn_IntroDone;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IntroDoneCallback;
    /// <summary>
    /// Function: IntroDoneCallback
    /// </summary>
    public unsafe virtual void IntroDoneCallback()
    {
        if (__name_IntroDoneCallback.Index == 0) __name_IntroDoneCallback = new("IntroDoneCallback");
        var funcManaged = this.FindFunction(__name_IntroDoneCallback, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetIntroText;
    /// <summary>
    /// Function: SetIntroText
    /// </summary>
    public unsafe virtual void SetIntroText(BmSDK.FString Text)
    {
        if (__fn_SetIntroText?.IsValid != true) __fn_SetIntroText = this.FindFunction("SetIntroText", true);
        var funcManaged = __fn_SetIntroText;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Text, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowIntro;
    /// <summary>
    /// Function: ShowIntro
    /// </summary>
    public unsafe virtual void ShowIntro()
    {
        if (__fn_ShowIntro?.IsValid != true) __fn_ShowIntro = this.FindFunction("ShowIntro", true);
        var funcManaged = __fn_ShowIntro;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndWaveOrWinDisplay;
    /// <summary>
    /// Function: EndWaveOrWinDisplay
    /// </summary>
    public unsafe virtual void EndWaveOrWinDisplay()
    {
        if (__fn_EndWaveOrWinDisplay?.IsValid != true) __fn_EndWaveOrWinDisplay = this.FindFunction("EndWaveOrWinDisplay", true);
        var funcManaged = __fn_EndWaveOrWinDisplay;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickPredatorItem;
    /// <summary>
    /// Function: TickPredatorItem
    /// </summary>
    public unsafe virtual void TickPredatorItem(int Id)
    {
        if (__fn_TickPredatorItem?.IsValid != true) __fn_TickPredatorItem = this.FindFunction("TickPredatorItem", true);
        var funcManaged = __fn_TickPredatorItem;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddPredatorItem;
    /// <summary>
    /// Function: AddPredatorItem
    /// </summary>
    public unsafe virtual void AddPredatorItem(int Id, BmSDK.FString Description)
    {
        if (__fn_AddPredatorItem?.IsValid != true) __fn_AddPredatorItem = this.FindFunction("AddPredatorItem", true);
        var funcManaged = __fn_AddPredatorItem;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Id, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Description, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetGadgetsDisabled;
    /// <summary>
    /// Function: SetGadgetsDisabled
    /// </summary>
    public unsafe virtual void SetGadgetsDisabled(bool are_disabled)
    {
        if (__name_SetGadgetsDisabled.Index == 0) __name_SetGadgetsDisabled = new("SetGadgetsDisabled");
        var funcManaged = this.FindFunction(__name_SetGadgetsDisabled, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(are_disabled, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowGoals;
    /// <summary>
    /// Function: ShowGoals
    /// </summary>
    public unsafe virtual void ShowGoals(bool bShow)
    {
        if (__fn_ShowGoals?.IsValid != true) __fn_ShowGoals = this.FindFunction("ShowGoals", true);
        var funcManaged = __fn_ShowGoals;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShow, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetTime;
    /// <summary>
    /// Function: SetTime
    /// </summary>
    public unsafe virtual void SetTime(float inTimeSecs)
    {
        if (__fn_SetTime?.IsValid != true) __fn_SetTime = this.FindFunction("SetTime", true);
        var funcManaged = __fn_SetTime;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inTimeSecs, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCombinedCombo;
    /// <summary>
    /// Function: SetCombinedCombo
    /// </summary>
    public unsafe virtual void SetCombinedCombo(int Value, bool bPowerUp)
    {
        if (__fn_SetCombinedCombo?.IsValid != true) __fn_SetCombinedCombo = this.FindFunction("SetCombinedCombo", true);
        var funcManaged = __fn_SetCombinedCombo;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Value, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPowerUp, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCombo;
    /// <summary>
    /// Function: SetCombo
    /// </summary>
    public unsafe virtual void SetCombo(int ColourID, int ComboNumber, int ComboValue, BmSDK.FString movename)
    {
        if (__fn_SetCombo?.IsValid != true) __fn_SetCombo = this.FindFunction("SetCombo", true);
        var funcManaged = __fn_SetCombo;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ColourID, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ComboNumber, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ComboValue, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(movename, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetScore;
    /// <summary>
    /// Function: SetScore
    /// </summary>
    public unsafe virtual void SetScore(int Score)
    {
        if (__fn_SetScore?.IsValid != true) __fn_SetScore = this.FindFunction("SetScore", true);
        var funcManaged = __fn_SetScore;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Score, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCampaignProgressVisible;
    /// <summary>
    /// Function: SetCampaignProgressVisible
    /// </summary>
    public unsafe virtual void SetCampaignProgressVisible(bool is_visible)
    {
        if (__fn_SetCampaignProgressVisible?.IsValid != true) __fn_SetCampaignProgressVisible = this.FindFunction("SetCampaignProgressVisible", true);
        var funcManaged = __fn_SetCampaignProgressVisible;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(is_visible, paramsPtr + 0);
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

    private static BmSDK.FName __name_SetTickRealTime;
    /// <summary>
    /// Function: SetTickRealTime
    /// </summary>
    public unsafe virtual void SetTickRealTime(bool bRealTime)
    {
        if (__name_SetTickRealTime.Index == 0) __name_SetTickRealTime = new("SetTickRealTime");
        var funcManaged = this.FindFunction(__name_SetTickRealTime, false);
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

    private static BmSDK.Function __fn_ForceFocus;
    /// <summary>
    /// Function: ForceFocus
    /// </summary>
    public unsafe virtual void ForceFocus(bool GiveFocus)
    {
        if (__fn_ForceFocus?.IsValid != true) __fn_ForceFocus = this.FindFunction("ForceFocus", true);
        var funcManaged = __fn_ForceFocus;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GiveFocus, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNumStarsSinglePlayer;
    /// <summary>
    /// Function: SetNumStarsSinglePlayer
    /// </summary>
    public unsafe virtual void SetNumStarsSinglePlayer(int num_stars, bool Snap)
    {
        if (__fn_SetNumStarsSinglePlayer?.IsValid != true) __fn_SetNumStarsSinglePlayer = this.FindFunction("SetNumStarsSinglePlayer", true);
        var funcManaged = __fn_SetNumStarsSinglePlayer;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(num_stars, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Snap, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetPlayerControllerTimerVisible;
    /// <summary>
    /// Function: SetPlayerControllerTimerVisible
    /// </summary>
    public unsafe virtual void SetPlayerControllerTimerVisible(bool bVis)
    {
        if (__name_SetPlayerControllerTimerVisible.Index == 0) __name_SetPlayerControllerTimerVisible = new("SetPlayerControllerTimerVisible");
        var funcManaged = this.FindFunction(__name_SetPlayerControllerTimerVisible, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVis, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideScore;
    /// <summary>
    /// Function: HideScore
    /// </summary>
    public unsafe virtual void HideScore()
    {
        if (__fn_HideScore?.IsValid != true) __fn_HideScore = this.FindFunction("HideScore", true);
        var funcManaged = __fn_HideScore;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowScore;
    /// <summary>
    /// Function: ShowScore
    /// </summary>
    public unsafe virtual void ShowScore()
    {
        if (__fn_ShowScore?.IsValid != true) __fn_ShowScore = this.FindFunction("ShowScore", true);
        var funcManaged = __fn_ShowScore;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsFinalWave;
    /// <summary>
    /// Function: IsFinalWave
    /// </summary>
    public unsafe virtual bool IsFinalWave()
    {
        if (__fn_IsFinalWave?.IsValid != true) __fn_IsFinalWave = this.FindFunction("IsFinalWave", true);
        var funcManaged = __fn_IsFinalWave;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetMedalScores;
    /// <summary>
    /// Function: SetMedalScores
    /// </summary>
    public unsafe virtual void SetMedalScores(int NewBronzeScore, int NewSilverScore, int NewGoldScore)
    {
        if (__fn_SetMedalScores?.IsValid != true) __fn_SetMedalScores = this.FindFunction("SetMedalScores", true);
        var funcManaged = __fn_SetMedalScores;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewBronzeScore, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewSilverScore, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewGoldScore, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SendMedalScores;
    /// <summary>
    /// Function: SendMedalScores
    /// </summary>
    public unsafe virtual void SendMedalScores(int NewBronzeScore, int NewSilverScore, int NewGoldScore)
    {
        if (__fn_SendMedalScores?.IsValid != true) __fn_SendMedalScores = this.FindFunction("SendMedalScores", true);
        var funcManaged = __fn_SendMedalScores;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewBronzeScore, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewSilverScore, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewGoldScore, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddWaveInfo;
    /// <summary>
    /// Function: AddWaveInfo
    /// </summary>
    public unsafe virtual void AddWaveInfo(int Player, int WaveScore, int VariationScore, int VariationCount, int GadgetVariationScore, int GadgetVariationCount, int NoHitBonus, int EndlessComboBonus, int NeverHitBonus)
    {
        if (__fn_AddWaveInfo?.IsValid != true) __fn_AddWaveInfo = this.FindFunction("AddWaveInfo", true);
        var funcManaged = __fn_AddWaveInfo;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Player, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WaveScore, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(VariationScore, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(VariationCount, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetVariationScore, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GadgetVariationCount, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NoHitBonus, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndlessComboBonus, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NeverHitBonus, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetNumberOfWaves;
    /// <summary>
    /// Function: SetNumberOfWaves
    /// </summary>
    public unsafe virtual void SetNumberOfWaves(int NewNumberOfWaves)
    {
        if (__fn_SetNumberOfWaves?.IsValid != true) __fn_SetNumberOfWaves = this.FindFunction("SetNumberOfWaves", true);
        var funcManaged = __fn_SetNumberOfWaves;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewNumberOfWaves, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSubtitlesSuppressed;
    /// <summary>
    /// Function: SetSubtitlesSuppressed
    /// </summary>
    public unsafe virtual void SetSubtitlesSuppressed(bool Suppress)
    {
        if (__fn_SetSubtitlesSuppressed?.IsValid != true) __fn_SetSubtitlesSuppressed = this.FindFunction("SetSubtitlesSuppressed", true);
        var funcManaged = __fn_SetSubtitlesSuppressed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Suppress, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: ChallengeModeEnum
    /// </summary>
    public enum ChallengeModeEnum : byte
    {
        ChM_Unspecified = 0,
        ChM_Predator = 1,
        ChM_Combat = 2,
        ChM_PushYourLuckCombat = 3,
        ChM_MAX = 4,
    }

    /// <summary>
    /// IntProperty: NumberOfWaves
    /// </summary>
    public unsafe int NumberOfWaves
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// IntProperty: TotalScore
    /// </summary>
    public unsafe int TotalScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }

    /// <summary>
    /// ArrayProperty: LastWaveNumber
    /// </summary>
    public unsafe BmSDK.TArray<int> LastWaveNumber
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    /// <summary>
    /// ArrayProperty: LastWaveScore
    /// </summary>
    public unsafe BmSDK.TArray<int> LastWaveScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    /// <summary>
    /// ArrayProperty: LastVariationCount
    /// </summary>
    public unsafe BmSDK.TArray<int> LastVariationCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    /// <summary>
    /// ArrayProperty: LastVariationScore
    /// </summary>
    public unsafe BmSDK.TArray<int> LastVariationScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// ArrayProperty: LastGadgetVariationCount
    /// </summary>
    public unsafe BmSDK.TArray<int> LastGadgetVariationCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    /// <summary>
    /// ArrayProperty: LastGadgetVariationScore
    /// </summary>
    public unsafe BmSDK.TArray<int> LastGadgetVariationScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }

    /// <summary>
    /// ArrayProperty: LastWaveBonus
    /// </summary>
    public unsafe BmSDK.TArray<int> LastWaveBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }

    /// <summary>
    /// ArrayProperty: LastChallengeBonus
    /// </summary>
    public unsafe BmSDK.TArray<int> LastChallengeBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 588); }
    }

    /// <summary>
    /// ArrayProperty: LastEndlessComboBonus
    /// </summary>
    public unsafe BmSDK.TArray<int> LastEndlessComboBonus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 600); }
    }

    /// <summary>
    /// IntProperty: LastMedal
    /// </summary>
    public unsafe int LastMedal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 612); }
    }

    /// <summary>
    /// IntProperty: BronzeScore
    /// </summary>
    public unsafe int BronzeScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 616); }
    }

    /// <summary>
    /// IntProperty: SilverScore
    /// </summary>
    public unsafe int SilverScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 620); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 620); }
    }

    /// <summary>
    /// IntProperty: GoldScore
    /// </summary>
    public unsafe int GoldScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 624); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 624); }
    }

    /// <summary>
    /// ArrayProperty: GoalIDs
    /// </summary>
    public unsafe BmSDK.TArray<int> GoalIDs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 628); }
    }

    /// <summary>
    /// ArrayProperty: GoalStatus
    /// </summary>
    public unsafe BmSDK.TArray<int> GoalStatus
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 640); }
    }

    /// <summary>
    /// FloatProperty: PredatorTime
    /// </summary>
    public unsafe float PredatorTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 652); }
    }

    /// <summary>
    /// BoolProperty: bNoPause
    /// </summary>
    public unsafe bool bNoPause
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 656) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 656); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 656); }
    }

    /// <summary>
    /// BoolProperty: SubtitlesWereOriginallyOn
    /// </summary>
    public unsafe bool SubtitlesWereOriginallyOn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 656) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 656); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 656); }
    }

    /// <summary>
    /// StrProperty: CampaignRestartFunction
    /// </summary>
    public unsafe BmSDK.FString CampaignRestartFunction
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }

    /// <summary>
    /// ByteProperty: CurrentChallengeMode
    /// </summary>
    public unsafe BmSDK.BmGame.RGFxMovieChallengeHUD.ChallengeModeEnum CurrentChallengeMode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGFxMovieChallengeHUD.ChallengeModeEnum>(Ptr + 672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 672); }
    }

    /// <summary>
    /// DelegateProperty: __IntroDoneCallback__Delegate
    /// </summary>
    public unsafe System.IntPtr __IntroDoneCallback__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 676); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 676); }
    }

    /// <summary>
    /// DelegateProperty: __WaveCompleteDoneCallback__Delegate
    /// </summary>
    public unsafe System.IntPtr __WaveCompleteDoneCallback__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 688); }
    }

    /// <summary>
    /// DelegateProperty: __PredatorWinDoneCallback__Delegate
    /// </summary>
    public unsafe System.IntPtr __PredatorWinDoneCallback__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 700); }
    }

    /// <summary>
    /// DelegateProperty: __EnduranceDoneCallback__Delegate
    /// </summary>
    public unsafe System.IntPtr __EnduranceDoneCallback__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 712); }
    }
}
