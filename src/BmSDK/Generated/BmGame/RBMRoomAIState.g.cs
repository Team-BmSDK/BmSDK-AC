#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RBMRoomAIState<br/>
/// (size = 372)
/// (flags = 134217874)
/// </summary>
public partial class RBMRoomAIState : BmSDK.Engine.ActorComponent, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RBMRoomAIState", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RBMRoomAIState.
    /// </summary>
    public static RBMRoomAIState DefaultObject => (RBMRoomAIState)StaticClass().DefaultObject;

    internal RBMRoomAIState() { }

    /// <summary>
    /// Constructs a new RBMRoomAIState
    /// </summary>
    public RBMRoomAIState(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RBMRoomAIState Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RBMRoomAIState(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMRoomAIState>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMRoomAIState>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMRoomAIState>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMRoomAIState>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMRoomAIState>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMRoomAIState>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMRoomAIState>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMRoomAIState>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_ClearPredatorVariation;
    /// <summary>
    /// Function: ClearPredatorVariation
    /// </summary>
    public unsafe virtual void ClearPredatorVariation()
    {
        if (__name_ClearPredatorVariation.Index == 0) __name_ClearPredatorVariation = new("ClearPredatorVariation");
        var funcManaged = this.FindFunction(__name_ClearPredatorVariation, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetPredatorVariationBonus;
    /// <summary>
    /// Function: GetPredatorVariationBonus
    /// </summary>
    public unsafe virtual int GetPredatorVariationBonus()
    {
        if (__name_GetPredatorVariationBonus.Index == 0) __name_GetPredatorVariationBonus = new("GetPredatorVariationBonus");
        var funcManaged = this.FindFunction(__name_GetPredatorVariationBonus, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_AddPredatorTakedown;
    /// <summary>
    /// Function: AddPredatorTakedown
    /// </summary>
    public unsafe virtual void AddPredatorTakedown(BmSDK.BmGame.RGameInfo.EGameAction Action)
    {
        if (__name_AddPredatorTakedown.Index == 0) __name_AddPredatorTakedown = new("AddPredatorTakedown");
        var funcManaged = this.FindFunction(__name_AddPredatorTakedown, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Action, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNearestThugToPlayer;
    /// <summary>
    /// Function: GetNearestThugToPlayer
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RBMAIController GetNearestThugToPlayer()
    {
        if (__fn_GetNearestThugToPlayer?.IsValid != true) __fn_GetNearestThugToPlayer = this.FindFunction("GetNearestThugToPlayer", true);
        var funcManaged = __fn_GetNearestThugToPlayer;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMAIController>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DoLitePredCalmBark;
    /// <summary>
    /// Function: DoLitePredCalmBark
    /// </summary>
    public unsafe virtual void DoLitePredCalmBark()
    {
        if (__fn_DoLitePredCalmBark?.IsValid != true) __fn_DoLitePredCalmBark = this.FindFunction("DoLitePredCalmBark", true);
        var funcManaged = __fn_DoLitePredCalmBark;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetLitePredNumLeftFlagValue;
    /// <summary>
    /// Function: GetLitePredNumLeftFlagValue
    /// </summary>
    public unsafe virtual BmSDK.FString GetLitePredNumLeftFlagValue()
    {
        if (__fn_GetLitePredNumLeftFlagValue?.IsValid != true) __fn_GetLitePredNumLeftFlagValue = this.FindFunction("GetLitePredNumLeftFlagValue", true);
        var funcManaged = __fn_GetLitePredNumLeftFlagValue;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RegisterThrownObject_Pred;
    /// <summary>
    /// Function: RegisterThrownObject_Pred
    /// </summary>
    public unsafe virtual void RegisterThrownObject_Pred(BmSDK.BmGame.RBMCombatThrownObject_Predator NewThrown)
    {
        if (__fn_RegisterThrownObject_Pred?.IsValid != true) __fn_RegisterThrownObject_Pred = this.FindFunction("RegisterThrownObject_Pred", true);
        var funcManaged = __fn_RegisterThrownObject_Pred;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewThrown, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ManDownTannoyActive;
    /// <summary>
    /// Function: ManDownTannoyActive
    /// </summary>
    public unsafe virtual bool ManDownTannoyActive()
    {
        if (__fn_ManDownTannoyActive?.IsValid != true) __fn_ManDownTannoyActive = this.FindFunction("ManDownTannoyActive", true);
        var funcManaged = __fn_ManDownTannoyActive;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_HasArmbands;
    /// <summary>
    /// Function: HasArmbands
    /// </summary>
    public unsafe virtual bool HasArmbands()
    {
        if (__fn_HasArmbands?.IsValid != true) __fn_HasArmbands = this.FindFunction("HasArmbands", true);
        var funcManaged = __fn_HasArmbands;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetTannoyWait;
    /// <summary>
    /// Function: GetTannoyWait
    /// </summary>
    public unsafe virtual float GetTannoyWait()
    {
        if (__fn_GetTannoyWait?.IsValid != true) __fn_GetTannoyWait = this.FindFunction("GetTannoyWait", true);
        var funcManaged = __fn_GetTannoyWait;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetBleepWait;
    /// <summary>
    /// Function: GetBleepWait
    /// </summary>
    public unsafe virtual float GetBleepWait()
    {
        if (__fn_GetBleepWait?.IsValid != true) __fn_GetBleepWait = this.FindFunction("GetBleepWait", true);
        var funcManaged = __fn_GetBleepWait;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_UnregisterMine;
    /// <summary>
    /// Function: UnregisterMine
    /// </summary>
    public unsafe virtual void UnregisterMine(BmSDK.BmGame.RThugMineBase ExMine)
    {
        if (__fn_UnregisterMine?.IsValid != true) __fn_UnregisterMine = this.FindFunction("UnregisterMine", true);
        var funcManaged = __fn_UnregisterMine;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExMine, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterMine;
    /// <summary>
    /// Function: RegisterMine
    /// </summary>
    public unsafe virtual void RegisterMine(BmSDK.BmGame.RThugMineBase NewMine)
    {
        if (__fn_RegisterMine?.IsValid != true) __fn_RegisterMine = this.FindFunction("RegisterMine", true);
        var funcManaged = __fn_RegisterMine;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMine, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterLitePredPatrol;
    /// <summary>
    /// Function: RegisterLitePredPatrol
    /// </summary>
    public unsafe virtual void RegisterLitePredPatrol(BmSDK.BmGame.RPatrolPoint_LitePred NewPatrol)
    {
        if (__fn_RegisterLitePredPatrol?.IsValid != true) __fn_RegisterLitePredPatrol = this.FindFunction("RegisterLitePredPatrol", true);
        var funcManaged = __fn_RegisterLitePredPatrol;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPatrol, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideVantagePlayersWhoAreNotAttackedOrChased;
    /// <summary>
    /// Function: HideVantagePlayersWhoAreNotAttackedOrChased
    /// </summary>
    public unsafe virtual void HideVantagePlayersWhoAreNotAttackedOrChased()
    {
        if (__fn_HideVantagePlayersWhoAreNotAttackedOrChased?.IsValid != true) __fn_HideVantagePlayersWhoAreNotAttackedOrChased = this.FindFunction("HideVantagePlayersWhoAreNotAttackedOrChased", true);
        var funcManaged = __fn_HideVantagePlayersWhoAreNotAttackedOrChased;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsAPlayerBeingAttackedOrChased;
    /// <summary>
    /// Function: IsAPlayerBeingAttackedOrChased
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RGameRI.EPredAttackState IsAPlayerBeingAttackedOrChased()
    {
        if (__fn_IsAPlayerBeingAttackedOrChased?.IsValid != true) __fn_IsAPlayerBeingAttackedOrChased = this.FindFunction("IsAPlayerBeingAttackedOrChased", true);
        var funcManaged = __fn_IsAPlayerBeingAttackedOrChased;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameRI.EPredAttackState>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FireSightLostEvents;
    /// <summary>
    /// Function: FireSightLostEvents
    /// </summary>
    public unsafe virtual void FireSightLostEvents()
    {
        if (__fn_FireSightLostEvents?.IsValid != true) __fn_FireSightLostEvents = this.FindFunction("FireSightLostEvents", true);
        var funcManaged = __fn_FireSightLostEvents;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerHostageEndOfWaveEvents;
    /// <summary>
    /// Function: TriggerHostageEndOfWaveEvents
    /// </summary>
    public unsafe virtual void TriggerHostageEndOfWaveEvents()
    {
        if (__fn_TriggerHostageEndOfWaveEvents?.IsValid != true) __fn_TriggerHostageEndOfWaveEvents = this.FindFunction("TriggerHostageEndOfWaveEvents", true);
        var funcManaged = __fn_TriggerHostageEndOfWaveEvents;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForScriptedLastThugEvents;
    /// <summary>
    /// Function: CheckForScriptedLastThugEvents
    /// </summary>
    public unsafe virtual void CheckForScriptedLastThugEvents()
    {
        if (__fn_CheckForScriptedLastThugEvents?.IsValid != true) __fn_CheckForScriptedLastThugEvents = this.FindFunction("CheckForScriptedLastThugEvents", true);
        var funcManaged = __fn_CheckForScriptedLastThugEvents;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckIfWeNeedToFastTrackTannoy;
    /// <summary>
    /// Function: CheckIfWeNeedToFastTrackTannoy
    /// </summary>
    public unsafe virtual void CheckIfWeNeedToFastTrackTannoy()
    {
        if (__fn_CheckIfWeNeedToFastTrackTannoy?.IsValid != true) __fn_CheckIfWeNeedToFastTrackTannoy = this.FindFunction("CheckIfWeNeedToFastTrackTannoy", true);
        var funcManaged = __fn_CheckIfWeNeedToFastTrackTannoy;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearRearGuard;
    /// <summary>
    /// Function: ClearRearGuard
    /// </summary>
    public unsafe virtual void ClearRearGuard()
    {
        if (__fn_ClearRearGuard?.IsValid != true) __fn_ClearRearGuard = this.FindFunction("ClearRearGuard", true);
        var funcManaged = __fn_ClearRearGuard;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRearGuard;
    /// <summary>
    /// Function: SetRearGuard
    /// </summary>
    public unsafe virtual void SetRearGuard(BmSDK.BmGame.RAEC_Search_Sub_Follower NewRearguard)
    {
        if (__fn_SetRearGuard?.IsValid != true) __fn_SetRearGuard = this.FindFunction("SetRearGuard", true);
        var funcManaged = __fn_SetRearGuard;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewRearguard, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanAllowNewRearguard;
    /// <summary>
    /// Function: CanAllowNewRearguard
    /// </summary>
    public unsafe virtual bool CanAllowNewRearguard()
    {
        if (__fn_CanAllowNewRearguard?.IsValid != true) __fn_CanAllowNewRearguard = this.FindFunction("CanAllowNewRearguard", true);
        var funcManaged = __fn_CanAllowNewRearguard;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AllowMagicReload;
    /// <summary>
    /// Function: AllowMagicReload
    /// </summary>
    public unsafe virtual bool AllowMagicReload()
    {
        if (__fn_AllowMagicReload?.IsValid != true) __fn_AllowMagicReload = this.FindFunction("AllowMagicReload", true);
        var funcManaged = __fn_AllowMagicReload;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_BackdatedAwarenessToAllVillains;
    /// <summary>
    /// Function: BackdatedAwarenessToAllVillains
    /// </summary>
    public unsafe virtual void BackdatedAwarenessToAllVillains(BmSDK.Engine.Actor AlertingActor, System.Numerics.Vector3 OldLoc, float BackDateTime)
    {
        if (__fn_BackdatedAwarenessToAllVillains?.IsValid != true) __fn_BackdatedAwarenessToAllVillains = this.FindFunction("BackdatedAwarenessToAllVillains", true);
        var funcManaged = __fn_BackdatedAwarenessToAllVillains;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AlertingActor, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OldLoc, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BackDateTime, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetDiscoveredSilentTakedownCount;
    /// <summary>
    /// Function: GetDiscoveredSilentTakedownCount
    /// </summary>
    public unsafe virtual int GetDiscoveredSilentTakedownCount()
    {
        if (__fn_GetDiscoveredSilentTakedownCount?.IsValid != true) __fn_GetDiscoveredSilentTakedownCount = this.FindFunction("GetDiscoveredSilentTakedownCount", true);
        var funcManaged = __fn_GetDiscoveredSilentTakedownCount;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetFearTakedownCount;
    /// <summary>
    /// Function: GetFearTakedownCount
    /// </summary>
    public unsafe virtual int GetFearTakedownCount()
    {
        if (__fn_GetFearTakedownCount?.IsValid != true) __fn_GetFearTakedownCount = this.FindFunction("GetFearTakedownCount", true);
        var funcManaged = __fn_GetFearTakedownCount;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IncDiscoveredSilentTakedownCount;
    /// <summary>
    /// Function: IncDiscoveredSilentTakedownCount
    /// </summary>
    public unsafe virtual void IncDiscoveredSilentTakedownCount(BmSDK.BmGame.RPawnVillain Victim)
    {
        if (__fn_IncDiscoveredSilentTakedownCount?.IsValid != true) __fn_IncDiscoveredSilentTakedownCount = this.FindFunction("IncDiscoveredSilentTakedownCount", true);
        var funcManaged = __fn_IncDiscoveredSilentTakedownCount;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IncFearTakedownCount;
    /// <summary>
    /// Function: IncFearTakedownCount
    /// </summary>
    public unsafe virtual void IncFearTakedownCount(BmSDK.BmGame.RPawnVillain Victim)
    {
        if (__fn_IncFearTakedownCount?.IsValid != true) __fn_IncFearTakedownCount = this.FindFunction("IncFearTakedownCount", true);
        var funcManaged = __fn_IncFearTakedownCount;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Victim, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearNavSearchIndex;
    /// <summary>
    /// Function: ClearNavSearchIndex
    /// </summary>
    public unsafe virtual void ClearNavSearchIndex(BmSDK.BmGame.RBMAIController Searcher)
    {
        if (__fn_ClearNavSearchIndex?.IsValid != true) __fn_ClearNavSearchIndex = this.FindFunction("ClearNavSearchIndex", true);
        var funcManaged = __fn_ClearNavSearchIndex;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Searcher, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNonStaticHostileCount;
    /// <summary>
    /// Function: GetNonStaticHostileCount
    /// </summary>
    public unsafe virtual int GetNonStaticHostileCount()
    {
        if (__fn_GetNonStaticHostileCount?.IsValid != true) __fn_GetNonStaticHostileCount = this.FindFunction("GetNonStaticHostileCount", true);
        var funcManaged = __fn_GetNonStaticHostileCount;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetHostileCount;
    /// <summary>
    /// Function: GetHostileCount
    /// </summary>
    public unsafe virtual int GetHostileCount(bool bIgnoreDeadPawns = default)
    {
        if (__fn_GetHostileCount?.IsValid != true) __fn_GetHostileCount = this.FindFunction("GetHostileCount", true);
        var funcManaged = __fn_GetHostileCount;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIgnoreDeadPawns, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_SendFearLevelChange;
    /// <summary>
    /// Function: SendFearLevelChange
    /// </summary>
    public unsafe virtual void SendFearLevelChange()
    {
        if (__fn_SendFearLevelChange?.IsValid != true) __fn_SendFearLevelChange = this.FindFunction("SendFearLevelChange", true);
        var funcManaged = __fn_SendFearLevelChange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PropagateRoomwideAlert;
    /// <summary>
    /// Function: PropagateRoomwideAlert
    /// </summary>
    public unsafe virtual void PropagateRoomwideAlert(BmSDK.BmGame.AlertInstance.InterruptType Type = default, BmSDK.Engine.Actor Source = default)
    {
        if (__fn_PropagateRoomwideAlert?.IsValid != true) __fn_PropagateRoomwideAlert = this.FindFunction("PropagateRoomwideAlert", true);
        var funcManaged = __fn_PropagateRoomwideAlert;
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Type, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Source, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetRoomFlags;
    /// <summary>
    /// Function: SetRoomFlags
    /// </summary>
    public unsafe virtual void SetRoomFlags(out BmSDK.BmGame.RBarkFlagBase FB)
    {
        if (__fn_SetRoomFlags?.IsValid != true) __fn_SetRoomFlags = this.FindFunction("SetRoomFlags", true);
        var funcManaged = __fn_SetRoomFlags;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        FB = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBarkFlagBase>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_TakedownLevelIsOneShortOfTerrified;
    /// <summary>
    /// Function: TakedownLevelIsOneShortOfTerrified
    /// </summary>
    public unsafe virtual bool TakedownLevelIsOneShortOfTerrified()
    {
        if (__fn_TakedownLevelIsOneShortOfTerrified?.IsValid != true) __fn_TakedownLevelIsOneShortOfTerrified = this.FindFunction("TakedownLevelIsOneShortOfTerrified", true);
        var funcManaged = __fn_TakedownLevelIsOneShortOfTerrified;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetFearLevelAsString;
    /// <summary>
    /// Function: GetFearLevelAsString
    /// </summary>
    public unsafe virtual BmSDK.FString GetFearLevelAsString(BmSDK.BmGame.RBMRoomAIState.VillainFearLevel TestFearLevel)
    {
        if (__fn_GetFearLevelAsString?.IsValid != true) __fn_GetFearLevelAsString = this.FindFunction("GetFearLevelAsString", true);
        var funcManaged = __fn_GetFearLevelAsString;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestFearLevel, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetTakedownFearLevel;
    /// <summary>
    /// Function: GetTakedownFearLevel
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RBMRoomAIState.VillainFearLevel GetTakedownFearLevel()
    {
        if (__fn_GetTakedownFearLevel?.IsValid != true) __fn_GetTakedownFearLevel = this.FindFunction("GetTakedownFearLevel", true);
        var funcManaged = __fn_GetTakedownFearLevel;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMRoomAIState.VillainFearLevel>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetTerrifiedLevel;
    /// <summary>
    /// Function: GetTerrifiedLevel
    /// </summary>
    public unsafe virtual int GetTerrifiedLevel()
    {
        if (__fn_GetTerrifiedLevel?.IsValid != true) __fn_GetTerrifiedLevel = this.FindFunction("GetTerrifiedLevel", true);
        var funcManaged = __fn_GetTerrifiedLevel;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AllTakedownsDiscovered;
    /// <summary>
    /// Function: AllTakedownsDiscovered
    /// </summary>
    public unsafe virtual bool AllTakedownsDiscovered()
    {
        if (__fn_AllTakedownsDiscovered?.IsValid != true) __fn_AllTakedownsDiscovered = this.FindFunction("AllTakedownsDiscovered", true);
        var funcManaged = __fn_AllTakedownsDiscovered;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TotalKnownTakedownCount;
    /// <summary>
    /// Function: TotalKnownTakedownCount
    /// </summary>
    public unsafe virtual int TotalKnownTakedownCount()
    {
        if (__fn_TotalKnownTakedownCount?.IsValid != true) __fn_TotalKnownTakedownCount = this.FindFunction("TotalKnownTakedownCount", true);
        var funcManaged = __fn_TotalKnownTakedownCount;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PrepareNewWave;
    /// <summary>
    /// Function: PrepareNewWave
    /// </summary>
    public unsafe virtual void PrepareNewWave()
    {
        if (__fn_PrepareNewWave?.IsValid != true) __fn_PrepareNewWave = this.FindFunction("PrepareNewWave", true);
        var funcManaged = __fn_PrepareNewWave;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanStealFrom;
    /// <summary>
    /// Function: CanStealFrom
    /// </summary>
    public unsafe virtual bool CanStealFrom(int GPIndex, BmSDK.BmGame.RBMPawnAI TestPawn, float StealerDist)
    {
        if (__fn_CanStealFrom?.IsValid != true) __fn_CanStealFrom = this.FindFunction("CanStealFrom", true);
        var funcManaged = __fn_CanStealFrom;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GPIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StealerDist, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_FindNumGuardPointsAssigned;
    /// <summary>
    /// Function: FindNumGuardPointsAssigned
    /// </summary>
    public unsafe virtual int FindNumGuardPointsAssigned()
    {
        if (__fn_FindNumGuardPointsAssigned?.IsValid != true) __fn_FindNumGuardPointsAssigned = this.FindFunction("FindNumGuardPointsAssigned", true);
        var funcManaged = __fn_FindNumGuardPointsAssigned;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FindBestAssignablePointFor;
    /// <summary>
    /// Function: FindBestAssignablePointFor
    /// </summary>
    public unsafe virtual BmSDK.Engine.Actor FindBestAssignablePointFor(BmSDK.BmGame.RBMPawnAI TestPawn)
    {
        if (__fn_FindBestAssignablePointFor?.IsValid != true) __fn_FindBestAssignablePointFor = this.FindFunction("FindBestAssignablePointFor", true);
        var funcManaged = __fn_FindBestAssignablePointFor;
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ThisThugShouldSmashGenerators;
    /// <summary>
    /// Function: ThisThugShouldSmashGenerators
    /// </summary>
    public unsafe virtual bool ThisThugShouldSmashGenerators(BmSDK.BmGame.RBMPawnAI TestPawn)
    {
        if (__fn_ThisThugShouldSmashGenerators?.IsValid != true) __fn_ThisThugShouldSmashGenerators = this.FindFunction("ThisThugShouldSmashGenerators", true);
        var funcManaged = __fn_ThisThugShouldSmashGenerators;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetBestDestroyGeneratorPointsFromAPS;
    /// <summary>
    /// Function: GetBestDestroyGeneratorPointsFromAPS
    /// </summary>
    public unsafe virtual void GetBestDestroyGeneratorPointsFromAPS(out BmSDK.TArray<System.Numerics.Vector3> BestPoints)
    {
        if (__fn_GetBestDestroyGeneratorPointsFromAPS?.IsValid != true) __fn_GetBestDestroyGeneratorPointsFromAPS = this.FindFunction("GetBestDestroyGeneratorPointsFromAPS", true);
        var funcManaged = __fn_GetBestDestroyGeneratorPointsFromAPS;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        BestPoints = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.Numerics.Vector3>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_GetUncachedGenerator;
    /// <summary>
    /// Function: GetUncachedGenerator
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RMagneticSurfaceSMBase GetUncachedGenerator()
    {
        if (__fn_GetUncachedGenerator?.IsValid != true) __fn_GetUncachedGenerator = this.FindFunction("GetUncachedGenerator", true);
        var funcManaged = __fn_GetUncachedGenerator;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RMagneticSurfaceSMBase>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TickGeneratorPointCaching;
    /// <summary>
    /// Function: TickGeneratorPointCaching
    /// </summary>
    public unsafe virtual void TickGeneratorPointCaching()
    {
        if (__fn_TickGeneratorPointCaching?.IsValid != true) __fn_TickGeneratorPointCaching = this.FindFunction("TickGeneratorPointCaching", true);
        var funcManaged = __fn_TickGeneratorPointCaching;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ThisThugShouldSmashGargoyles;
    /// <summary>
    /// Function: ThisThugShouldSmashGargoyles
    /// </summary>
    public unsafe virtual bool ThisThugShouldSmashGargoyles(BmSDK.BmGame.RBMPawnAI TestPawn, bool bStartIfFree = default)
    {
        if (__fn_ThisThugShouldSmashGargoyles?.IsValid != true) __fn_ThisThugShouldSmashGargoyles = this.FindFunction("ThisThugShouldSmashGargoyles", true);
        var funcManaged = __fn_ThisThugShouldSmashGargoyles;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bStartIfFree, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_GetBestDestroyVantagePointsFromAPS;
    /// <summary>
    /// Function: GetBestDestroyVantagePointsFromAPS
    /// </summary>
    public unsafe virtual void GetBestDestroyVantagePointsFromAPS(out BmSDK.TArray<System.Numerics.Vector3> BestPoints)
    {
        if (__fn_GetBestDestroyVantagePointsFromAPS?.IsValid != true) __fn_GetBestDestroyVantagePointsFromAPS = this.FindFunction("GetBestDestroyVantagePointsFromAPS", true);
        var funcManaged = __fn_GetBestDestroyVantagePointsFromAPS;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        BestPoints = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.Numerics.Vector3>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_GetUncachedVantage;
    /// <summary>
    /// Function: GetUncachedVantage
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RHidePoint GetUncachedVantage()
    {
        if (__fn_GetUncachedVantage?.IsValid != true) __fn_GetUncachedVantage = this.FindFunction("GetUncachedVantage", true);
        var funcManaged = __fn_GetUncachedVantage;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TickVantagePointCaching;
    /// <summary>
    /// Function: TickVantagePointCaching
    /// </summary>
    public unsafe virtual void TickVantagePointCaching()
    {
        if (__fn_TickVantagePointCaching?.IsValid != true) __fn_TickVantagePointCaching = this.FindFunction("TickVantagePointCaching", true);
        var funcManaged = __fn_TickVantagePointCaching;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CullExcessGuns;
    /// <summary>
    /// Function: CullExcessGuns
    /// </summary>
    public unsafe virtual void CullExcessGuns()
    {
        if (__fn_CullExcessGuns?.IsValid != true) __fn_CullExcessGuns = this.FindFunction("CullExcessGuns", true);
        var funcManaged = __fn_CullExcessGuns;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickGuardPointAssigner;
    /// <summary>
    /// Function: TickGuardPointAssigner
    /// </summary>
    public unsafe virtual void TickGuardPointAssigner(float DeltaTime)
    {
        if (__fn_TickGuardPointAssigner?.IsValid != true) __fn_TickGuardPointAssigner = this.FindFunction("TickGuardPointAssigner", true);
        var funcManaged = __fn_TickGuardPointAssigner;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GameInfoTick;
    /// <summary>
    /// Function: GameInfoTick
    /// </summary>
    public unsafe virtual void GameInfoTick(float DeltaTime)
    {
        if (__fn_GameInfoTick?.IsValid != true) __fn_GameInfoTick = this.FindFunction("GameInfoTick", true);
        var funcManaged = __fn_GameInfoTick;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForTooManyStaticGuards;
    /// <summary>
    /// Function: CheckForTooManyStaticGuards
    /// </summary>
    public unsafe virtual void CheckForTooManyStaticGuards()
    {
        if (__fn_CheckForTooManyStaticGuards?.IsValid != true) __fn_CheckForTooManyStaticGuards = this.FindFunction("CheckForTooManyStaticGuards", true);
        var funcManaged = __fn_CheckForTooManyStaticGuards;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnregisterSpotable;
    /// <summary>
    /// Function: UnregisterSpotable
    /// </summary>
    public unsafe virtual void UnregisterSpotable(BmSDK.Engine.Actor ExSpotable)
    {
        if (__fn_UnregisterSpotable?.IsValid != true) __fn_UnregisterSpotable = this.FindFunction("UnregisterSpotable", true);
        var funcManaged = __fn_UnregisterSpotable;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExSpotable, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterSpotable;
    /// <summary>
    /// Function: RegisterSpotable
    /// </summary>
    public unsafe virtual void RegisterSpotable(BmSDK.Engine.Actor NewSpotable)
    {
        if (__fn_RegisterSpotable?.IsValid != true) __fn_RegisterSpotable = this.FindFunction("RegisterSpotable", true);
        var funcManaged = __fn_RegisterSpotable;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewSpotable, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_JammerRestored;
    /// <summary>
    /// Function: JammerRestored
    /// </summary>
    public unsafe virtual void JammerRestored()
    {
        if (__fn_JammerRestored?.IsValid != true) __fn_JammerRestored = this.FindFunction("JammerRestored", true);
        var funcManaged = __fn_JammerRestored;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_JammerDisabled;
    /// <summary>
    /// Function: JammerDisabled
    /// </summary>
    public unsafe virtual void JammerDisabled()
    {
        if (__fn_JammerDisabled?.IsValid != true) __fn_JammerDisabled = this.FindFunction("JammerDisabled", true);
        var funcManaged = __fn_JammerDisabled;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveController;
    /// <summary>
    /// Function: RemoveController
    /// </summary>
    public unsafe virtual void RemoveController(BmSDK.BmGame.RBMAIController ToRemove)
    {
        if (__fn_RemoveController?.IsValid != true) __fn_RemoveController = this.FindFunction("RemoveController", true);
        var funcManaged = __fn_RemoveController;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ToRemove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddController;
    /// <summary>
    /// Function: AddController
    /// </summary>
    public unsafe virtual void AddController(BmSDK.BmGame.RBMAIController NewController)
    {
        if (__fn_AddController?.IsValid != true) __fn_AddController = this.FindFunction("AddController", true);
        var funcManaged = __fn_AddController;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewController, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterDistCheckActor;
    /// <summary>
    /// Function: RegisterDistCheckActor
    /// </summary>
    public unsafe virtual void RegisterDistCheckActor(BmSDK.Engine.Actor NewDCA)
    {
        if (__fn_RegisterDistCheckActor?.IsValid != true) __fn_RegisterDistCheckActor = this.FindFunction("RegisterDistCheckActor", true);
        var funcManaged = __fn_RegisterDistCheckActor;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewDCA, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Init;
    /// <summary>
    /// Function: Init
    /// </summary>
    public unsafe virtual void Init()
    {
        if (__fn_Init?.IsValid != true) __fn_Init = this.FindFunction("Init", true);
        var funcManaged = __fn_Init;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateMineAndArmbandFX;
    /// <summary>
    /// Function: UpdateMineAndArmbandFX
    /// </summary>
    public unsafe virtual void UpdateMineAndArmbandFX(float DeltaTime)
    {
        if (__fn_UpdateMineAndArmbandFX?.IsValid != true) __fn_UpdateMineAndArmbandFX = this.FindFunction("UpdateMineAndArmbandFX", true);
        var funcManaged = __fn_UpdateMineAndArmbandFX;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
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
    /// Struct: FTakedownGroup
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public partial record struct FTakedownGroup
    {
        /// <summary>
        /// ArrayProperty: GroupActions
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.BmGame.RGameInfo.EGameAction> GroupActions
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RGameInfo.EGameAction>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }
    }

    /// <summary>
    /// Enum: VillainFearLevel
    /// </summary>
    public enum VillainFearLevel : byte
    {
        VFL_Cocky = 0,
        VFL_Nervous = 1,
        VFL_Terrified = 2,
        VFL_MAX = 3,
    }

    /// <summary>
    /// Struct: FPawnToDistPointDistRef
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FPawnToDistPointDistRef
    {
        /// <summary>
        /// ObjectProperty: ThugPawnAI
        /// </summary>
        public unsafe BmSDK.BmGame.RBMPawnAI ThugPawnAI
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMPawnAI>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// ArrayProperty: DistCheckDist
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.BmGame.RBMRoomAIState.FDistCheckPointDist> DistCheckDist
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMRoomAIState.FDistCheckPointDist>>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }
    }

    /// <summary>
    /// Struct: FDistCheckPointDist
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 8)]
    public partial record struct FDistCheckPointDist
    {
        /// <summary>
        /// FloatProperty: Dist
        /// </summary>
        public unsafe float Dist
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// ObjectProperty: DistCheckPoint
        /// </summary>
        public unsafe BmSDK.Engine.Actor DistCheckPoint
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Actor>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }
    }

    /// <summary>
    /// ArrayProperty: SpotableList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> SpotableList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    /// <summary>
    /// ArrayProperty: NavSearchIndex
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMAIController> NavSearchIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMAIController>>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    /// <summary>
    /// IntProperty: PanicLevel
    /// </summary>
    public unsafe int PanicLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 96); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }
    }

    /// <summary>
    /// StrProperty: PanicReasonText
    /// </summary>
    public unsafe BmSDK.FString PanicReasonText
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 100); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 100); }
    }

    /// <summary>
    /// FloatProperty: LastUpdateTime
    /// </summary>
    public unsafe float LastUpdateTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 112); }
    }

    /// <summary>
    /// BoolProperty: bBatmanSeen
    /// </summary>
    public unsafe bool bBatmanSeen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bBatmanSeenInVantage
    /// </summary>
    public unsafe bool bBatmanSeenInVantage
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bHasDoneManDown
    /// </summary>
    public unsafe bool bHasDoneManDown
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bHasDoneGunStartle
    /// </summary>
    public unsafe bool bHasDoneGunStartle
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bHasSeenBatarangedExtinguisher
    /// </summary>
    public unsafe bool bHasSeenBatarangedExtinguisher
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bOneSmashOnly
    /// </summary>
    public unsafe bool bOneSmashOnly
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bSmashGenerators
    /// </summary>
    public unsafe bool bSmashGenerators
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bCachedAllVantagePointPositions
    /// </summary>
    public unsafe bool bCachedAllVantagePointPositions
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bCachedAllGeneratorPointPositions
    /// </summary>
    public unsafe bool bCachedAllGeneratorPointPositions
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bDoneBreakout
    /// </summary>
    public unsafe bool bDoneBreakout
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bCachedSightLostSeqEvents
    /// </summary>
    public unsafe bool bCachedSightLostSeqEvents
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bThugKickedCas
    /// </summary>
    public unsafe bool bThugKickedCas
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bPlayedMineDisabledBark
    /// </summary>
    public unsafe bool bPlayedMineDisabledBark
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bFireSeenWhenSightLevelDecays
    /// </summary>
    public unsafe bool bFireSeenWhenSightLevelDecays
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bHostagePreviouslyTaken
    /// </summary>
    public unsafe bool bHostagePreviouslyTaken
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// BoolProperty: bCanLockDoors
    /// </summary>
    public unsafe bool bCanLockDoors
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 116); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 116); }
    }

    /// <summary>
    /// IntProperty: FearTakedownCount
    /// </summary>
    public unsafe int FearTakedownCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 120); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 120); }
    }

    /// <summary>
    /// IntProperty: DiscoveredSilentTakedownCount
    /// </summary>
    public unsafe int DiscoveredSilentTakedownCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 124); }
    }

    /// <summary>
    /// IntProperty: HostileCount
    /// </summary>
    public unsafe int HostileCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 128); }
    }

    /// <summary>
    /// ArrayProperty: ControllerList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMAIController> ControllerList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMAIController>>(Ptr + 132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 132); }
    }

    /// <summary>
    /// IntProperty: IntimidationTakedownsPerformed
    /// </summary>
    public unsafe int IntimidationTakedownsPerformed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 144); }
    }

    /// <summary>
    /// ArrayProperty: LocalDistCheckPoints
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> LocalDistCheckPoints
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 148); }
    }

    /// <summary>
    /// ArrayProperty: DistCheckPointAssignSearch
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMRoomAIState.FPawnToDistPointDistRef> DistCheckPointAssignSearch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMRoomAIState.FPawnToDistPointDistRef>>(Ptr + 160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 160); }
    }

    /// <summary>
    /// ObjectProperty: DistCheckPointNavHandle
    /// </summary>
    public unsafe BmSDK.BmGame.RNavigationHandle DistCheckPointNavHandle
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RNavigationHandle>(Ptr + 172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 172); }
    }

    /// <summary>
    /// IntProperty: GuardSearchCurrentPawn
    /// </summary>
    public unsafe int GuardSearchCurrentPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 176); }
    }

    /// <summary>
    /// IntProperty: GuardSearchCurrentPoint
    /// </summary>
    public unsafe int GuardSearchCurrentPoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 180); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 180); }
    }

    /// <summary>
    /// ArrayProperty: DeadThugs
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RPawnVillain> DeadThugs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPawnVillain>>(Ptr + 184); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 184); }
    }

    /// <summary>
    /// IntProperty: NumSilentTakedowns
    /// </summary>
    public unsafe int NumSilentTakedowns
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 196); }
    }

    /// <summary>
    /// ObjectProperty: ActiveRearguard
    /// </summary>
    public unsafe BmSDK.BmGame.RAEC_Search_Sub_Follower ActiveRearguard
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAEC_Search_Sub_Follower>(Ptr + 200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 200); }
    }

    /// <summary>
    /// IntProperty: ActiveJammerCount
    /// </summary>
    public unsafe int ActiveJammerCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 204); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 204); }
    }

    /// <summary>
    /// ObjectProperty: GargSmashPawn
    /// </summary>
    public unsafe BmSDK.BmGame.RBMPawnAI GargSmashPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMPawnAI>(Ptr + 208); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 208); }
    }

    /// <summary>
    /// ObjectProperty: TargetGarg
    /// </summary>
    public unsafe BmSDK.BmGame.RHidePoint TargetGarg
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(Ptr + 212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 212); }
    }

    /// <summary>
    /// ObjectProperty: GeneratorSmashPawn
    /// </summary>
    public unsafe BmSDK.BmGame.RBMPawnAI GeneratorSmashPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMPawnAI>(Ptr + 216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 216); }
    }

    /// <summary>
    /// ByteProperty: FearLevel
    /// </summary>
    public unsafe BmSDK.BmGame.RBMRoomAIState.VillainFearLevel FearLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMRoomAIState.VillainFearLevel>(Ptr + 220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 220); }
    }

    /// <summary>
    /// ObjectProperty: DialogueCoordinator
    /// </summary>
    public unsafe BmSDK.BmGame.RBMDialogueCoordinator DialogueCoordinator
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMDialogueCoordinator>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }

    /// <summary>
    /// FloatProperty: GuardBarkTimer
    /// </summary>
    public unsafe float GuardBarkTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }

    /// <summary>
    /// IntProperty: RandMaxTerrified
    /// </summary>
    public unsafe int RandMaxTerrified
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 232); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 232); }
    }

    /// <summary>
    /// ObjectProperty: CurrentCacheVantage
    /// </summary>
    public unsafe BmSDK.BmGame.RHidePoint CurrentCacheVantage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(Ptr + 236); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 236); }
    }

    /// <summary>
    /// ObjectProperty: CurrentCacheGenerator
    /// </summary>
    public unsafe BmSDK.BmGame.RMagneticSurfaceSMBase CurrentCacheGenerator
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RMagneticSurfaceSMBase>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }

    /// <summary>
    /// ObjectProperty: APS
    /// </summary>
    public unsafe BmSDK.BmGame.RAttackPointSearch APS
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAttackPointSearch>(Ptr + 244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 244); }
    }

    /// <summary>
    /// ObjectProperty: CoordinatorParent
    /// </summary>
    public unsafe BmSDK.BmGame.RAEC_Parent CoordinatorParent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAEC_Parent>(Ptr + 248); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 248); }
    }

    /// <summary>
    /// FloatProperty: TimeSinceLastReloadBark
    /// </summary>
    public unsafe float TimeSinceLastReloadBark
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 252); }
    }

    /// <summary>
    /// FloatProperty: MinTimeBetweenReloadBarks
    /// </summary>
    public unsafe float MinTimeBetweenReloadBarks
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    /// <summary>
    /// ArrayProperty: SeenSeqEvents
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.SequenceObject> SeenSeqEvents
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.SequenceObject>>(Ptr + 260); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 260); }
    }

    /// <summary>
    /// ArrayProperty: ActiveMines
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RThugMineBase> ActiveMines
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RThugMineBase>>(Ptr + 272); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 272); }
    }

    /// <summary>
    /// ArrayProperty: ThrownObjectList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMCombatThrownObject_Predator> ThrownObjectList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMCombatThrownObject_Predator>>(Ptr + 284); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 284); }
    }

    /// <summary>
    /// ArrayProperty: VantageCheckHistory
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RHidePoint> VantageCheckHistory
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RHidePoint>>(Ptr + 296); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 296); }
    }

    /// <summary>
    /// FloatProperty: LastThermalCheckBarkTime
    /// </summary>
    public unsafe float LastThermalCheckBarkTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 308); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 308); }
    }

    /// <summary>
    /// FloatProperty: LastCornerExitBarkTime
    /// </summary>
    public unsafe float LastCornerExitBarkTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 312); }
    }

    /// <summary>
    /// FloatProperty: LastMineSafeReactionBarkTime
    /// </summary>
    public unsafe float LastMineSafeReactionBarkTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 316); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 316); }
    }

    /// <summary>
    /// ArrayProperty: PatrolList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RPatrolPoint_LitePred> PatrolList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RPatrolPoint_LitePred>>(Ptr + 320); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 320); }
    }

    /// <summary>
    /// FloatProperty: LiteAlertTime
    /// </summary>
    public unsafe float LiteAlertTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 332); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 332); }
    }

    /// <summary>
    /// ArrayProperty: ValidTakedownActions
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RGameInfo.EGameAction> ValidTakedownActions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RGameInfo.EGameAction>>(Ptr + 336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 336); }
    }

    /// <summary>
    /// ArrayProperty: TakedownGroups
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMRoomAIState.FTakedownGroup> TakedownGroups
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMRoomAIState.FTakedownGroup>>(Ptr + 348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 348); }
    }

    /// <summary>
    /// ArrayProperty: TakedownsPerformed
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RGameInfo.EGameAction> TakedownsPerformed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RGameInfo.EGameAction>>(Ptr + 360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 360); }
    }
}
