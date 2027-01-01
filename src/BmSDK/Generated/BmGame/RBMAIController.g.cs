namespace BmSDK.BmGame;

public partial class RBMAIController : BmSDK.Engine.AIController, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RBMAIController", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RBMAIController.
    /// </summary>
    public static RBMAIController DefaultObject => (RBMAIController)StaticClass().DefaultObject;

    internal RBMAIController() { }

    /// <summary>
    /// Constructs a new RBMAIController
    /// </summary>
    public RBMAIController(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RBMAIController(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMAIController>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMAIController>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMAIController>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMAIController>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMAIController>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMAIController>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMAIController>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMAIController>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_IdleConfigIsBlockingLowPriorityPred;
    public unsafe virtual bool IdleConfigIsBlockingLowPriorityPred()
    {
        if (__fn_IdleConfigIsBlockingLowPriorityPred?.IsValid != true) __fn_IdleConfigIsBlockingLowPriorityPred = this.FindFunction("IdleConfigIsBlockingLowPriorityPred", true);
        var funcManaged = __fn_IdleConfigIsBlockingLowPriorityPred;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TakedownCancelled;
    public unsafe virtual void TakedownCancelled()
    {
        if (__fn_TakedownCancelled?.IsValid != true) __fn_TakedownCancelled = this.FindFunction("TakedownCancelled", true);
        var funcManaged = __fn_TakedownCancelled;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyGunJamDiscovered;
    public unsafe virtual void NotifyGunJamDiscovered()
    {
        if (__fn_NotifyGunJamDiscovered?.IsValid != true) __fn_NotifyGunJamDiscovered = this.FindFunction("NotifyGunJamDiscovered", true);
        var funcManaged = __fn_NotifyGunJamDiscovered;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsPredThugInSmoke;
    public unsafe virtual bool IsPredThugInSmoke()
    {
        if (__fn_IsPredThugInSmoke?.IsValid != true) __fn_IsPredThugInSmoke = this.FindFunction("IsPredThugInSmoke", true);
        var funcManaged = __fn_IsPredThugInSmoke;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_NotifyPathEdgeReached;
    public unsafe virtual void NotifyPathEdgeReached(BmSDK.BmGame.RBMAIAction NotifyAction, BmSDK.BmGame.RNavigationHandle NotifyHandle, int EdgeID)
    {
        if (__fn_NotifyPathEdgeReached?.IsValid != true) __fn_NotifyPathEdgeReached = this.FindFunction("NotifyPathEdgeReached", true);
        var funcManaged = __fn_NotifyPathEdgeReached;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NotifyAction, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NotifyHandle, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EdgeID, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyPathFound;
    public unsafe virtual void NotifyPathFound(BmSDK.BmGame.RBMAIAction NotifyAction, BmSDK.BmGame.RNavigationHandle NotifyHandle)
    {
        if (__fn_NotifyPathFound?.IsValid != true) __fn_NotifyPathFound = this.FindFunction("NotifyPathFound", true);
        var funcManaged = __fn_NotifyPathFound;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NotifyAction, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NotifyHandle, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyEvent;
    public unsafe virtual void NotifyEvent(BmSDK.BmGame.RBMAIAction NotifyAction, BmSDK.FString EventType)
    {
        if (__fn_NotifyEvent?.IsValid != true) __fn_NotifyEvent = this.FindFunction("NotifyEvent", true);
        var funcManaged = __fn_NotifyEvent;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NotifyAction, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyFailed;
    public unsafe virtual void NotifyFailed(BmSDK.BmGame.RBMAIAction FinishedAction)
    {
        if (__fn_NotifyFailed?.IsValid != true) __fn_NotifyFailed = this.FindFunction("NotifyFailed", true);
        var funcManaged = __fn_NotifyFailed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinishedAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyStopped;
    public unsafe virtual void NotifyStopped(BmSDK.BmGame.RBMAIAction FinishedAction)
    {
        if (__fn_NotifyStopped?.IsValid != true) __fn_NotifyStopped = this.FindFunction("NotifyStopped", true);
        var funcManaged = __fn_NotifyStopped;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinishedAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyFinished;
    public unsafe virtual void NotifyFinished(BmSDK.BmGame.RBMAIAction FinishedAction)
    {
        if (__fn_NotifyFinished?.IsValid != true) __fn_NotifyFinished = this.FindFunction("NotifyFinished", true);
        var funcManaged = __fn_NotifyFinished;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinishedAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SeenAnotherThug;
    public unsafe virtual void SeenAnotherThug(BmSDK.BmGame.RPawnVillain SeenPawn)
    {
        if (__fn_SeenAnotherThug?.IsValid != true) __fn_SeenAnotherThug = this.FindFunction("SeenAnotherThug", true);
        var funcManaged = __fn_SeenAnotherThug;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SeenPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishGlance;
    public unsafe virtual void FinishGlance()
    {
        if (__fn_FinishGlance?.IsValid != true) __fn_FinishGlance = this.FindFunction("FinishGlance", true);
        var funcManaged = __fn_FinishGlance;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateGlanceTarget;
    public unsafe virtual void UpdateGlanceTarget(BmSDK.BmGame.AlertInstance NewBestGlanceable, int NewGlancePriority)
    {
        if (__fn_UpdateGlanceTarget?.IsValid != true) __fn_UpdateGlanceTarget = this.FindFunction("UpdateGlanceTarget", true);
        var funcManaged = __fn_UpdateGlanceTarget;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewBestGlanceable, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewGlancePriority, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PawnBumpedByPlayer;
    public unsafe virtual void PawnBumpedByPlayer(BmSDK.BmGame.RPawnPlayer Player)
    {
        if (__fn_PawnBumpedByPlayer?.IsValid != true) __fn_PawnBumpedByPlayer = this.FindFunction("PawnBumpedByPlayer", true);
        var funcManaged = __fn_PawnBumpedByPlayer;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Player, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndPredator;
    public unsafe virtual void EndPredator()
    {
        if (__fn_EndPredator?.IsValid != true) __fn_EndPredator = this.FindFunction("EndPredator", true);
        var funcManaged = __fn_EndPredator;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsClaimedBy;
    public unsafe virtual bool IsClaimedBy(BmSDK.BmGame.RAlertEventCoordinatorBase TestCoord)
    {
        if (__fn_IsClaimedBy?.IsValid != true) __fn_IsClaimedBy = this.FindFunction("IsClaimedBy", true);
        var funcManaged = __fn_IsClaimedBy;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestCoord, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_LowerCurrentPriority;
    public unsafe virtual void LowerCurrentPriority()
    {
        if (__fn_LowerCurrentPriority?.IsValid != true) __fn_LowerCurrentPriority = this.FindFunction("LowerCurrentPriority", true);
        var funcManaged = __fn_LowerCurrentPriority;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdatePriority;
    public unsafe virtual void UpdatePriority(int NewPriority)
    {
        if (__fn_UpdatePriority?.IsValid != true) __fn_UpdatePriority = this.FindFunction("UpdatePriority", true);
        var funcManaged = __fn_UpdatePriority;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPriority, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SuccessfullyClaimedBy;
    public unsafe virtual bool SuccessfullyClaimedBy(BmSDK.BmGame.RAlertEventCoordinatorBase NewCoord, int NewPriority, bool bForceClaim = default)
    {
        if (__fn_SuccessfullyClaimedBy?.IsValid != true) __fn_SuccessfullyClaimedBy = this.FindFunction("SuccessfullyClaimedBy", true);
        var funcManaged = __fn_SuccessfullyClaimedBy;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewCoord, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPriority, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceClaim, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_CanBeClaimedBy;
    public unsafe virtual bool CanBeClaimedBy(int NewPriority)
    {
        if (__fn_CanBeClaimedBy?.IsValid != true) __fn_CanBeClaimedBy = this.FindFunction("CanBeClaimedBy", true);
        var funcManaged = __fn_CanBeClaimedBy;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPriority, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsLitePredThug;
    public unsafe virtual bool IsLitePredThug()
    {
        if (__fn_IsLitePredThug?.IsValid != true) __fn_IsLitePredThug = this.FindFunction("IsLitePredThug", true);
        var funcManaged = __fn_IsLitePredThug;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_NotifyGunEmpty;
    public unsafe virtual void NotifyGunEmpty()
    {
        if (__fn_NotifyGunEmpty?.IsValid != true) __fn_NotifyGunEmpty = this.FindFunction("NotifyGunEmpty", true);
        var funcManaged = __fn_NotifyGunEmpty;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetUpNotify;
    public unsafe virtual void GetUpNotify()
    {
        if (__fn_GetUpNotify?.IsValid != true) __fn_GetUpNotify = this.FindFunction("GetUpNotify", true);
        var funcManaged = __fn_GetUpNotify;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinalBlowFinished;
    public unsafe virtual void FinalBlowFinished()
    {
        if (__fn_FinalBlowFinished?.IsValid != true) __fn_FinalBlowFinished = this.FindFunction("FinalBlowFinished", true);
        var funcManaged = __fn_FinalBlowFinished;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinalBlowTarget;
    public unsafe virtual void FinalBlowTarget()
    {
        if (__fn_FinalBlowTarget?.IsValid != true) __fn_FinalBlowTarget = this.FindFunction("FinalBlowTarget", true);
        var funcManaged = __fn_FinalBlowTarget;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsBeingTakenDown;
    public unsafe virtual void IsBeingTakenDown()
    {
        if (__fn_IsBeingTakenDown?.IsValid != true) __fn_IsBeingTakenDown = this.FindFunction("IsBeingTakenDown", true);
        var funcManaged = __fn_IsBeingTakenDown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayHangAttackScream;
    public unsafe virtual void PlayHangAttackScream()
    {
        if (__fn_PlayHangAttackScream?.IsValid != true) __fn_PlayHangAttackScream = this.FindFunction("PlayHangAttackScream", true);
        var funcManaged = __fn_PlayHangAttackScream;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanBatmanGrab;
    public unsafe virtual BmSDK.BmGame.RBMAIController.BatmanGrabType CanBatmanGrab()
    {
        if (__name_CanBatmanGrab.Index == 0) __name_CanBatmanGrab = new("CanBatmanGrab");
        var funcManaged = this.FindFunction(__name_CanBatmanGrab, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMAIController.BatmanGrabType>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_BroadcastBatmanSpottedToSnipers;
    public unsafe virtual void BroadcastBatmanSpottedToSnipers()
    {
        if (__fn_BroadcastBatmanSpottedToSnipers?.IsValid != true) __fn_BroadcastBatmanSpottedToSnipers = this.FindFunction("BroadcastBatmanSpottedToSnipers", true);
        var funcManaged = __fn_BroadcastBatmanSpottedToSnipers;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PredThugDisarmed;
    public unsafe virtual void PredThugDisarmed()
    {
        if (__fn_PredThugDisarmed?.IsValid != true) __fn_PredThugDisarmed = this.FindFunction("PredThugDisarmed", true);
        var funcManaged = __fn_PredThugDisarmed;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetupNoisyTakedownWithNoReaction;
    public unsafe virtual void SetupNoisyTakedownWithNoReaction(BmSDK.BmGame.RBMAIController.CasualtyScreamReason ScreamReason)
    {
        if (__fn_SetupNoisyTakedownWithNoReaction?.IsValid != true) __fn_SetupNoisyTakedownWithNoReaction = this.FindFunction("SetupNoisyTakedownWithNoReaction", true);
        var funcManaged = __fn_SetupNoisyTakedownWithNoReaction;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreamReason, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoNoisyTakedown;
    public unsafe virtual void DoNoisyTakedown(BmSDK.BmGame.RBMAIController.CasualtyScreamReason ScreamReason)
    {
        if (__fn_DoNoisyTakedown?.IsValid != true) __fn_DoNoisyTakedown = this.FindFunction("DoNoisyTakedown", true);
        var funcManaged = __fn_DoNoisyTakedown;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ScreamReason, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearAlerts;
    public unsafe virtual void ClearAlerts()
    {
        if (__fn_ClearAlerts?.IsValid != true) __fn_ClearAlerts = this.FindFunction("ClearAlerts", true);
        var funcManaged = __fn_ClearAlerts;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddAlert;
    public unsafe virtual void AddAlert(BmSDK.Engine.Actor NewActor, System.Numerics.Vector3 NewLocation, BmSDK.BmGame.AlertInstance.InterruptType NewType, bool bAddIfNew = default, float BackDateTime = default)
    {
        if (__fn_AddAlert?.IsValid != true) __fn_AddAlert = this.FindFunction("AddAlert", true);
        var funcManaged = __fn_AddAlert;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewActor, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewLocation, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewType, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAddIfNew, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BackDateTime, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveAlertActor;
    public unsafe virtual void RemoveAlertActor(BmSDK.Engine.Actor ExAlertActor)
    {
        if (__fn_RemoveAlertActor?.IsValid != true) __fn_RemoveAlertActor = this.FindFunction("RemoveAlertActor", true);
        var funcManaged = __fn_RemoveAlertActor;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExAlertActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddNewAlertActor;
    public unsafe virtual void AddNewAlertActor(BmSDK.Engine.Actor NewAlertActor)
    {
        if (__fn_AddNewAlertActor?.IsValid != true) __fn_AddNewAlertActor = this.FindFunction("AddNewAlertActor", true);
        var funcManaged = __fn_AddNewAlertActor;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewAlertActor, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FireSeenEvents;
    public unsafe virtual void FireSeenEvents()
    {
        if (__fn_FireSeenEvents?.IsValid != true) __fn_FireSeenEvents = this.FindFunction("FireSeenEvents", true);
        var funcManaged = __fn_FireSeenEvents;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldIgnoreSilentPredator;
    public unsafe virtual bool ShouldIgnoreSilentPredator()
    {
        if (__fn_ShouldIgnoreSilentPredator?.IsValid != true) __fn_ShouldIgnoreSilentPredator = this.FindFunction("ShouldIgnoreSilentPredator", true);
        var funcManaged = __fn_ShouldIgnoreSilentPredator;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RoomFearChanged;
    public unsafe virtual void RoomFearChanged(BmSDK.BmGame.RBMRoomAIState.VillainFearLevel NewLevel)
    {
        if (__fn_RoomFearChanged?.IsValid != true) __fn_RoomFearChanged = this.FindFunction("RoomFearChanged", true);
        var funcManaged = __fn_RoomFearChanged;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewLevel, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetAnimationFearLevel;
    public unsafe virtual BmSDK.BmGame.RBMRoomAIState.VillainFearLevel GetAnimationFearLevel()
    {
        if (__fn_GetAnimationFearLevel?.IsValid != true) __fn_GetAnimationFearLevel = this.FindFunction("GetAnimationFearLevel", true);
        var funcManaged = __fn_GetAnimationFearLevel;
        byte* paramsPtr = stackalloc byte[2];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMRoomAIState.VillainFearLevel>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetDialogueFearLevel;
    public unsafe virtual BmSDK.BmGame.RBMRoomAIState.VillainFearLevel GetDialogueFearLevel()
    {
        if (__fn_GetDialogueFearLevel?.IsValid != true) __fn_GetDialogueFearLevel = this.FindFunction("GetDialogueFearLevel", true);
        var funcManaged = __fn_GetDialogueFearLevel;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMRoomAIState.VillainFearLevel>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetBarkPriority;
    public unsafe virtual int GetBarkPriority(BmSDK.BmGame.RBMAIController.BarkType BarkIndex)
    {
        if (__fn_GetBarkPriority?.IsValid != true) __fn_GetBarkPriority = this.FindFunction("GetBarkPriority", true);
        var funcManaged = __fn_GetBarkPriority;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BarkIndex, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_OnStopSpeech;
    public unsafe virtual void OnStopSpeech(BmSDK.BmGame.RBMSeqAct_StopSpeech SpeechAction)
    {
        if (__fn_OnStopSpeech?.IsValid != true) __fn_OnStopSpeech = this.FindFunction("OnStopSpeech", true);
        var funcManaged = __fn_OnStopSpeech;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeechCombined;
    public unsafe virtual void PlaySpeechCombined(BmSDK.BmGame.RSeqAct_PlaySpeechCombined SpeechAction)
    {
        if (__fn_PlaySpeechCombined?.IsValid != true) __fn_PlaySpeechCombined = this.FindFunction("PlaySpeechCombined", true);
        var funcManaged = __fn_PlaySpeechCombined;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnPlaySpeech;
    public unsafe virtual void OnPlaySpeech(BmSDK.BmGame.RBMSeqAct_PlaySpeech SpeechAction)
    {
        if (__fn_OnPlaySpeech?.IsValid != true) __fn_OnPlaySpeech = this.FindFunction("OnPlaySpeech", true);
        var funcManaged = __fn_OnPlaySpeech;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechAction, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlaySpeechGeneric;
    public unsafe virtual void PlaySpeechGeneric(BmSDK.Engine.RDialogueLine DialogueLine, bool bInterruptCurrentSpeech, BmSDK.BmGame.RSeqAct_PlaySpeechBase SpeechAction)
    {
        if (__fn_PlaySpeechGeneric?.IsValid != true) __fn_PlaySpeechGeneric = this.FindFunction("PlaySpeechGeneric", true);
        var funcManaged = __fn_PlaySpeechGeneric;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DialogueLine, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInterruptCurrentSpeech, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpeechAction, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddFlagsForNumberOfGargs;
    public unsafe virtual void AddFlagsForNumberOfGargs(out BmSDK.BmGame.RBarkFlagBase ContextFlags)
    {
        if (__fn_AddFlagsForNumberOfGargs?.IsValid != true) __fn_AddFlagsForNumberOfGargs = this.FindFunction("AddFlagsForNumberOfGargs", true);
        var funcManaged = __fn_AddFlagsForNumberOfGargs;
        byte* paramsPtr = stackalloc byte[20];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ContextFlags);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ContextFlags, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ContextFlags = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBarkFlagBase>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_SetEnvironmentFlags;
    public unsafe virtual void SetEnvironmentFlags(out BmSDK.BmGame.RBarkFlagBase FB)
    {
        if (__fn_SetEnvironmentFlags?.IsValid != true) __fn_SetEnvironmentFlags = this.FindFunction("SetEnvironmentFlags", true);
        var funcManaged = __fn_SetEnvironmentFlags;
        byte* paramsPtr = stackalloc byte[16];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out FB);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FB, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        FB = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBarkFlagBase>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_PlayExclaimBark;
    public unsafe virtual bool PlayExclaimBark(int TestPriority)
    {
        if (__fn_PlayExclaimBark?.IsValid != true) __fn_PlayExclaimBark = this.FindFunction("PlayExclaimBark", true);
        var funcManaged = __fn_PlayExclaimBark;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPriority, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PlayBarkFromIndex;
    public unsafe virtual bool PlayBarkFromIndex(BmSDK.BmGame.RBMAIController.BarkType CueIndex, BmSDK.Engine.Actor BarkSubject = default, BmSDK.TArray<BmSDK.BmGame.RBarkFlagBase.FBarkFlag> ExtraFlags = default, bool bIsFollowOn = default)
    {
        if (__fn_PlayBarkFromIndex?.IsValid != true) __fn_PlayBarkFromIndex = this.FindFunction("PlayBarkFromIndex", true);
        var funcManaged = __fn_PlayBarkFromIndex;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CueIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BarkSubject, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExtraFlags, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsFollowOn, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_PlayBarkFromIndexIfQuiet;
    public unsafe virtual void PlayBarkFromIndexIfQuiet(BmSDK.BmGame.RBMAIController.BarkType CueIndex, BmSDK.TArray<BmSDK.BmGame.RBarkFlagBase.FBarkFlag> ExtraFlags = default)
    {
        if (__fn_PlayBarkFromIndexIfQuiet?.IsValid != true) __fn_PlayBarkFromIndexIfQuiet = this.FindFunction("PlayBarkFromIndexIfQuiet", true);
        var funcManaged = __fn_PlayBarkFromIndexIfQuiet;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CueIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExtraFlags, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayTannoyResponseBark;
    public unsafe virtual void PlayTannoyResponseBark(BmSDK.BmGame.RGameInfo.ThugResponseType ResponseType)
    {
        if (__fn_PlayTannoyResponseBark?.IsValid != true) __fn_PlayTannoyResponseBark = this.FindFunction("PlayTannoyResponseBark", true);
        var funcManaged = __fn_PlayTannoyResponseBark;
        byte* paramsPtr = stackalloc byte[2];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ResponseType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayRandomBark;
    public unsafe virtual bool PlayRandomBark()
    {
        if (__fn_PlayRandomBark?.IsValid != true) __fn_PlayRandomBark = this.FindFunction("PlayRandomBark", true);
        var funcManaged = __fn_PlayRandomBark;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DrawViewCone;
    public unsafe virtual void DrawViewCone()
    {
        if (__fn_DrawViewCone?.IsValid != true) __fn_DrawViewCone = this.FindFunction("DrawViewCone", true);
        var funcManaged = __fn_DrawViewCone;
        byte* paramsPtr = stackalloc byte[100];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetThoughts;
    public unsafe virtual void GetThoughts(out BmSDK.TArray<BmSDK.Engine.Actor.FThought> ThoughtList)
    {
        if (__fn_GetThoughts?.IsValid != true) __fn_GetThoughts = this.FindFunction("GetThoughts", true);
        var funcManaged = __fn_GetThoughts;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ThoughtList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor.FThought>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_AddThought;
    public unsafe virtual void AddThought(out BmSDK.TArray<BmSDK.Engine.Actor.FThought> ThoughtList, BmSDK.FString ThoughtText, int R = default, int G = default, int B = default)
    {
        if (__fn_AddThought?.IsValid != true) __fn_AddThought = this.FindFunction("AddThought", true);
        var funcManaged = __fn_AddThought;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ThoughtText, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(R, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(G, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(B, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ThoughtList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor.FThought>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.FName __name_RemoveFromAIManager;
    public unsafe override void RemoveFromAIManager()
    {
        if (__name_RemoveFromAIManager.Index == 0) __name_RemoveFromAIManager = new("RemoveFromAIManager");
        var funcManaged = this.FindFunction(__name_RemoveFromAIManager, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanCheckFalling;
    public unsafe virtual bool CanCheckFalling()
    {
        if (__fn_CanCheckFalling?.IsValid != true) __fn_CanCheckFalling = this.FindFunction("CanCheckFalling", true);
        var funcManaged = __fn_CanCheckFalling;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DodgeLineLaunchKick;
    public unsafe virtual bool DodgeLineLaunchKick(BmSDK.BmGame.RPawnPlayer Attacker, System.Numerics.Vector3 KickDirection)
    {
        if (__fn_DodgeLineLaunchKick?.IsValid != true) __fn_DodgeLineLaunchKick = this.FindFunction("DodgeLineLaunchKick", true);
        var funcManaged = __fn_DodgeLineLaunchKick;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KickDirection, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_DodgeDropAttack;
    public unsafe virtual bool DodgeDropAttack(BmSDK.BmGame.RPawnPlayer Attacker)
    {
        if (__fn_DodgeDropAttack?.IsValid != true) __fn_DodgeDropAttack = this.FindFunction("DodgeDropAttack", true);
        var funcManaged = __fn_DodgeDropAttack;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CheckDodgeProjectile;
    public unsafe virtual bool CheckDodgeProjectile(BmSDK.BmGame.RPawn Thrower, BmSDK.FName TargetBone, System.Numerics.Vector3 ProjPos, int BatarangID, bool bForceDodge = default, bool bSteerableProj = default)
    {
        if (__fn_CheckDodgeProjectile?.IsValid != true) __fn_CheckDodgeProjectile = this.FindFunction("CheckDodgeProjectile", true);
        var funcManaged = __fn_CheckDodgeProjectile;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Thrower, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetBone, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ProjPos, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BatarangID, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceDodge, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSteerableProj, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 36);
    }

    private static BmSDK.Function __fn_GetDodgeClass;
    public unsafe virtual BmSDK.Class GetDodgeClass()
    {
        if (__fn_GetDodgeClass?.IsValid != true) __fn_GetDodgeClass = this.FindFunction("GetDodgeClass", true);
        var funcManaged = __fn_GetDodgeClass;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CanDodgeProjectile;
    public unsafe virtual bool CanDodgeProjectile(System.Numerics.Vector3 ThrownFromPos, int CheckBatarangID)
    {
        if (__fn_CanDodgeProjectile?.IsValid != true) __fn_CanDodgeProjectile = this.FindFunction("CanDodgeProjectile", true);
        var funcManaged = __fn_CanDodgeProjectile;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ThrownFromPos, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CheckBatarangID, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_BlockAttack;
    public unsafe virtual void BlockAttack(BmSDK.BmGame.RPawnCombat Attacker, BmSDK.Class dmgType = default)
    {
        if (__fn_BlockAttack?.IsValid != true) __fn_BlockAttack = this.FindFunction("BlockAttack", true);
        var funcManaged = __fn_BlockAttack;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PrepareToBlockAttack;
    public unsafe virtual void PrepareToBlockAttack(BmSDK.BmGame.RPawnCombat Attacker)
    {
        if (__fn_PrepareToBlockAttack?.IsValid != true) __fn_PrepareToBlockAttack = this.FindFunction("PrepareToBlockAttack", true);
        var funcManaged = __fn_PrepareToBlockAttack;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RepelAttack;
    public unsafe virtual void RepelAttack(BmSDK.BmGame.RPawnCombat Attacker)
    {
        if (__fn_RepelAttack?.IsValid != true) __fn_RepelAttack = this.FindFunction("RepelAttack", true);
        var funcManaged = __fn_RepelAttack;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HandleFreezeClusterGrenadeHit;
    public unsafe virtual bool HandleFreezeClusterGrenadeHit(BmSDK.BmGame.RPawnPlayer Player, System.Numerics.Vector3 HitNormal)
    {
        if (__name_HandleFreezeClusterGrenadeHit.Index == 0) __name_HandleFreezeClusterGrenadeHit = new("HandleFreezeClusterGrenadeHit");
        var funcManaged = this.FindFunction(__name_HandleFreezeClusterGrenadeHit, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Player, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.FName __name_HandleFreezeBlastHit;
    public unsafe virtual bool HandleFreezeBlastHit(BmSDK.BmGame.RPawnPlayer Player, System.Numerics.Vector3 HitNormal, BmSDK.BmGame.RFreezeSprayProjectile Proj = default, bool bInstantFreeze = default)
    {
        if (__name_HandleFreezeBlastHit.Index == 0) __name_HandleFreezeBlastHit = new("HandleFreezeBlastHit");
        var funcManaged = this.FindFunction(__name_HandleFreezeBlastHit, false);
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Player, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Proj, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInstantFreeze, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_TakeElectricityDamage;
    public unsafe virtual void TakeElectricityDamage(System.Numerics.Vector3 HitLocation, System.Numerics.Vector3 HitNormal, BmSDK.Engine.Actor HitActor = default, bool bKill = default, BmSDK.Class dmgType = default)
    {
        if (__fn_TakeElectricityDamage?.IsValid != true) __fn_TakeElectricityDamage = this.FindFunction("TakeElectricityDamage", true);
        var funcManaged = __fn_TakeElectricityDamage;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitActor, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKill, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GoRagdoll;
    public unsafe virtual void GoRagdoll(BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo, BmSDK.BmGame.RGameInfo.RagdollStunType NewStunType = default, bool bKill = default)
    {
        if (__fn_GoRagdoll?.IsValid != true) __fn_GoRagdoll = this.FindFunction("GoRagdoll", true);
        var funcManaged = __fn_GoRagdoll;
        byte* paramsPtr = stackalloc byte[280];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgInfo, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewStunType, paramsPtr + 244);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKill, paramsPtr + 248);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsStunned;
    public unsafe virtual bool IsStunned()
    {
        if (__fn_IsStunned?.IsValid != true) __fn_IsStunned = this.FindFunction("IsStunned", true);
        var funcManaged = __fn_IsStunned;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetStunnedRagdoll;
    public unsafe virtual void SetStunnedRagdoll(bool bNewValue)
    {
        if (__fn_SetStunnedRagdoll?.IsValid != true) __fn_SetStunnedRagdoll = this.FindFunction("SetStunnedRagdoll", true);
        var funcManaged = __fn_SetStunnedRagdoll;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewValue, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Redirected;
    public unsafe virtual void Redirected()
    {
        if (__fn_Redirected?.IsValid != true) __fn_Redirected = this.FindFunction("Redirected", true);
        var funcManaged = __fn_Redirected;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanBeHitInCombat;
    public unsafe virtual bool CanBeHitInCombat(BmSDK.BmGame.RDamageType DamageType)
    {
        if (__fn_CanBeHitInCombat?.IsValid != true) __fn_CanBeHitInCombat = this.FindFunction("CanBeHitInCombat", true);
        var funcManaged = __fn_CanBeHitInCombat;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CombatMoveInitialised;
    public unsafe virtual void CombatMoveInitialised(BmSDK.BmGame.RCombatMove NewMove)
    {
        if (__fn_CombatMoveInitialised?.IsValid != true) __fn_CombatMoveInitialised = this.FindFunction("CombatMoveInitialised", true);
        var funcManaged = __fn_CombatMoveInitialised;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetCM;
    public unsafe virtual BmSDK.BmGame.RBMCombatManager GetCM()
    {
        if (__fn_GetCM?.IsValid != true) __fn_GetCM = this.FindFunction("GetCM", true);
        var funcManaged = __fn_GetCM;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMCombatManager>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_DemoteBehaviour;
    public unsafe virtual void DemoteBehaviour(BmSDK.BmGame.RBMBehaviour BehaviourToDemote)
    {
        if (__name_DemoteBehaviour.Index == 0) __name_DemoteBehaviour = new("DemoteBehaviour");
        var funcManaged = this.FindFunction(__name_DemoteBehaviour, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehaviourToDemote, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_InstantExitBehaviour;
    public unsafe virtual void InstantExitBehaviour(BmSDK.BmGame.RBMBehaviour BehaviourToExit, bool bCallEndInterrupt = default)
    {
        if (__name_InstantExitBehaviour.Index == 0) __name_InstantExitBehaviour = new("InstantExitBehaviour");
        var funcManaged = this.FindFunction(__name_InstantExitBehaviour, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehaviourToExit, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCallEndInterrupt, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickBehaviour;
    public unsafe virtual void TickBehaviour(float DeltaTime)
    {
        if (__fn_TickBehaviour?.IsValid != true) __fn_TickBehaviour = this.FindFunction("TickBehaviour", true);
        var funcManaged = __fn_TickBehaviour;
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

    private static BmSDK.Function __fn_PointIsValidLookatPos;
    public unsafe virtual bool PointIsValidLookatPos(System.Numerics.Vector3 TestPos, bool bDoTrace = default)
    {
        if (__fn_PointIsValidLookatPos?.IsValid != true) __fn_PointIsValidLookatPos = this.FindFunction("PointIsValidLookatPos", true);
        var funcManaged = __fn_PointIsValidLookatPos;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPos, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDoTrace, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_GetDirectionOfFocus;
    public unsafe virtual System.Numerics.Vector3 GetDirectionOfFocus()
    {
        if (__fn_GetDirectionOfFocus?.IsValid != true) __fn_GetDirectionOfFocus = this.FindFunction("GetDirectionOfFocus", true);
        var funcManaged = __fn_GetDirectionOfFocus;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SpawnDefaultBehaviour;
    public unsafe virtual void SpawnDefaultBehaviour()
    {
        if (__fn_SpawnDefaultBehaviour?.IsValid != true) __fn_SpawnDefaultBehaviour = this.FindFunction("SpawnDefaultBehaviour", true);
        var funcManaged = __fn_SpawnDefaultBehaviour;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetEntryAnim;
    public unsafe virtual BmSDK.FName GetEntryAnim()
    {
        if (__fn_GetEntryAnim?.IsValid != true) __fn_GetEntryAnim = this.FindFunction("GetEntryAnim", true);
        var funcManaged = __fn_GetEntryAnim;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetEntryAnimSet;
    public unsafe virtual BmSDK.Engine.AnimSet GetEntryAnimSet()
    {
        if (__fn_GetEntryAnimSet?.IsValid != true) __fn_GetEntryAnimSet = this.FindFunction("GetEntryAnimSet", true);
        var funcManaged = __fn_GetEntryAnimSet;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsValidSpeaker;
    public unsafe virtual bool IsValidSpeaker()
    {
        if (__fn_IsValidSpeaker?.IsValid != true) __fn_IsValidSpeaker = this.FindFunction("IsValidSpeaker", true);
        var funcManaged = __fn_IsValidSpeaker;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ProcessWeaponChange;
    public unsafe virtual void ProcessWeaponChange()
    {
        if (__fn_ProcessWeaponChange?.IsValid != true) __fn_ProcessWeaponChange = this.FindFunction("ProcessWeaponChange", true);
        var funcManaged = __fn_ProcessWeaponChange;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_WeaponChanged;
    public unsafe virtual void WeaponChanged()
    {
        if (__fn_WeaponChanged?.IsValid != true) __fn_WeaponChanged = this.FindFunction("WeaponChanged", true);
        var funcManaged = __fn_WeaponChanged;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldCombatantForceCombatCamera;
    public unsafe virtual bool ShouldCombatantForceCombatCamera()
    {
        if (__fn_ShouldCombatantForceCombatCamera?.IsValid != true) __fn_ShouldCombatantForceCombatCamera = this.FindFunction("ShouldCombatantForceCombatCamera", true);
        var funcManaged = __fn_ShouldCombatantForceCombatCamera;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ShouldCombatantLockDoors;
    public unsafe virtual bool ShouldCombatantLockDoors()
    {
        if (__fn_ShouldCombatantLockDoors?.IsValid != true) __fn_ShouldCombatantLockDoors = this.FindFunction("ShouldCombatantLockDoors", true);
        var funcManaged = __fn_ShouldCombatantLockDoors;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClearCombatBehaviour;
    public unsafe virtual void ClearCombatBehaviour(BmSDK.BmGame.RBMBehaviour_Combat CombatBehaviourToClear)
    {
        if (__fn_ClearCombatBehaviour?.IsValid != true) __fn_ClearCombatBehaviour = this.FindFunction("ClearCombatBehaviour", true);
        var funcManaged = __fn_ClearCombatBehaviour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CombatBehaviourToClear, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCombatBehaviour;
    public unsafe virtual void SetCombatBehaviour(BmSDK.BmGame.RBMBehaviour_Combat NewCombatBehaviour)
    {
        if (__fn_SetCombatBehaviour?.IsValid != true) __fn_SetCombatBehaviour = this.FindFunction("SetCombatBehaviour", true);
        var funcManaged = __fn_SetCombatBehaviour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewCombatBehaviour, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindAndUseWanderPoint;
    public unsafe virtual bool FindAndUseWanderPoint()
    {
        if (__fn_FindAndUseWanderPoint?.IsValid != true) __fn_FindAndUseWanderPoint = this.FindFunction("FindAndUseWanderPoint", true);
        var funcManaged = __fn_FindAndUseWanderPoint;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetNextWanderPoint;
    public unsafe virtual BmSDK.BmGame.RWanderPoint GetNextWanderPoint()
    {
        if (__fn_GetNextWanderPoint?.IsValid != true) __fn_GetNextWanderPoint = this.FindFunction("GetNextWanderPoint", true);
        var funcManaged = __fn_GetNextWanderPoint;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RWanderPoint>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SpawnPostFleeIdleBehaviour;
    public unsafe virtual void SpawnPostFleeIdleBehaviour(bool bInstant = default)
    {
        if (__fn_SpawnPostFleeIdleBehaviour?.IsValid != true) __fn_SpawnPostFleeIdleBehaviour = this.FindFunction("SpawnPostFleeIdleBehaviour", true);
        var funcManaged = __fn_SpawnPostFleeIdleBehaviour;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInstant, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnFleeBehaviour;
    public unsafe virtual void SpawnFleeBehaviour(bool bInstant = default)
    {
        if (__fn_SpawnFleeBehaviour?.IsValid != true) __fn_SpawnFleeBehaviour = this.FindFunction("SpawnFleeBehaviour", true);
        var funcManaged = __fn_SpawnFleeBehaviour;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInstant, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnCombatBehaviour;
    public unsafe virtual void SpawnCombatBehaviour()
    {
        if (__fn_SpawnCombatBehaviour?.IsValid != true) __fn_SpawnCombatBehaviour = this.FindFunction("SpawnCombatBehaviour", true);
        var funcManaged = __fn_SpawnCombatBehaviour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ExitCombat;
    public unsafe virtual void ExitCombat()
    {
        if (__fn_ExitCombat?.IsValid != true) __fn_ExitCombat = this.FindFunction("ExitCombat", true);
        var funcManaged = __fn_ExitCombat;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnterCombat;
    public unsafe virtual void EnterCombat(bool bCanReactFirst = default, bool bForceIntoCombat = default)
    {
        if (__fn_EnterCombat?.IsValid != true) __fn_EnterCombat = this.FindFunction("EnterCombat", true);
        var funcManaged = __fn_EnterCombat;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCanReactFirst, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceIntoCombat, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EnterCombatWithDefaults;
    public unsafe virtual void EnterCombatWithDefaults()
    {
        if (__fn_EnterCombatWithDefaults?.IsValid != true) __fn_EnterCombatWithDefaults = this.FindFunction("EnterCombatWithDefaults", true);
        var funcManaged = __fn_EnterCombatWithDefaults;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DelayedEnterCombat;
    public unsafe virtual void DelayedEnterCombat(float Delay)
    {
        if (__fn_DelayedEnterCombat?.IsValid != true) __fn_DelayedEnterCombat = this.FindFunction("DelayedEnterCombat", true);
        var funcManaged = __fn_DelayedEnterCombat;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Delay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayEnterCombatCue;
    public unsafe virtual void PlayEnterCombatCue()
    {
        if (__fn_PlayEnterCombatCue?.IsValid != true) __fn_PlayEnterCombatCue = this.FindFunction("PlayEnterCombatCue", true);
        var funcManaged = __fn_PlayEnterCombatCue;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HandleNoise;
    public unsafe virtual void HandleNoise(BmSDK.BmGame.RPawnPlayer PlayerInstigator)
    {
        if (__fn_HandleNoise?.IsValid != true) __fn_HandleNoise = this.FindFunction("HandleNoise", true);
        var funcManaged = __fn_HandleNoise;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerInstigator, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetBehaviourCustomEyeLocation;
    public unsafe virtual System.Numerics.Vector3 GetBehaviourCustomEyeLocation()
    {
        if (__fn_GetBehaviourCustomEyeLocation?.IsValid != true) __fn_GetBehaviourCustomEyeLocation = this.FindFunction("GetBehaviourCustomEyeLocation", true);
        var funcManaged = __fn_GetBehaviourCustomEyeLocation;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AdjustAnimatedAimDir;
    public unsafe virtual System.Numerics.Vector3 AdjustAnimatedAimDir(System.Numerics.Vector3 AnimatedDir)
    {
        if (__fn_AdjustAnimatedAimDir?.IsValid != true) __fn_AdjustAnimatedAimDir = this.FindFunction("AdjustAnimatedAimDir", true);
        var funcManaged = __fn_AdjustAnimatedAimDir;
        byte* paramsPtr = stackalloc byte[88];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AnimatedDir, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_DoPlayerLookAt;
    public unsafe virtual void DoPlayerLookAt(float DeltaTime)
    {
        if (__fn_DoPlayerLookAt?.IsValid != true) __fn_DoPlayerLookAt = this.FindFunction("DoPlayerLookAt", true);
        var funcManaged = __fn_DoPlayerLookAt;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanLookAtPlayer;
    public unsafe virtual bool CanLookAtPlayer(BmSDK.BmGame.RPawnPlayer PlayerPawn)
    {
        if (__fn_CanLookAtPlayer?.IsValid != true) __fn_CanLookAtPlayer = this.FindFunction("CanLookAtPlayer", true);
        var funcManaged = __fn_CanLookAtPlayer;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetAlertText;
    public unsafe virtual BmSDK.FString GetAlertText(BmSDK.BmGame.AlertInstance Al)
    {
        if (__fn_GetAlertText?.IsValid != true) __fn_GetAlertText = this.FindFunction("GetAlertText", true);
        var funcManaged = __fn_GetAlertText;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Al, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetLOSText;
    public unsafe virtual bool GetLOSText(BmSDK.Engine.Actor TestActor, out BmSDK.FString LOSString, out byte R, out byte G, out byte B)
    {
        if (__fn_GetLOSText?.IsValid != true) __fn_GetLOSText = this.FindFunction("GetLOSText", true);
        var funcManaged = __fn_GetLOSText;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestActor, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out R);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(R, paramsPtr + 16);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out G);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(G, paramsPtr + 17);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out B);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(B, paramsPtr + 18);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        LOSString = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
        R = BmSDK.Framework.MarshalUtil.ToManaged<byte>(paramsPtr + 16);
        G = BmSDK.Framework.MarshalUtil.ToManaged<byte>(paramsPtr + 17);
        B = BmSDK.Framework.MarshalUtil.ToManaged<byte>(paramsPtr + 18);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_TriggerPawnActivatedEvent;
    public unsafe virtual void TriggerPawnActivatedEvent()
    {
        if (__fn_TriggerPawnActivatedEvent?.IsValid != true) __fn_TriggerPawnActivatedEvent = this.FindFunction("TriggerPawnActivatedEvent", true);
        var funcManaged = __fn_TriggerPawnActivatedEvent;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerPawnEvent;
    public unsafe virtual bool TriggerPawnEvent(BmSDK.Class EventClass)
    {
        if (__fn_TriggerPawnEvent?.IsValid != true) __fn_TriggerPawnEvent = this.FindFunction("TriggerPawnEvent", true);
        var funcManaged = __fn_TriggerPawnEvent;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_OutputBehaviourStack;
    public unsafe virtual void OutputBehaviourStack()
    {
        if (__fn_OutputBehaviourStack?.IsValid != true) __fn_OutputBehaviourStack = this.FindFunction("OutputBehaviourStack", true);
        var funcManaged = __fn_OutputBehaviourStack;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ExitConditionActivated;
    public unsafe virtual void ExitConditionActivated(BmSDK.FString ExitConditionString)
    {
        if (__fn_ExitConditionActivated?.IsValid != true) __fn_ExitConditionActivated = this.FindFunction("ExitConditionActivated", true);
        var funcManaged = __fn_ExitConditionActivated;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExitConditionString, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddToBehaviourHistory;
    public unsafe virtual void AddToBehaviourHistory(BmSDK.FString BehaviourInfoString)
    {
        if (__fn_AddToBehaviourHistory?.IsValid != true) __fn_AddToBehaviourHistory = this.FindFunction("AddToBehaviourHistory", true);
        var funcManaged = __fn_AddToBehaviourHistory;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehaviourInfoString, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetBehaviourOfClass;
    public unsafe virtual BmSDK.BmGame.RBMBehaviour GetBehaviourOfClass(BmSDK.Class TestClass, bool bExact = default)
    {
        if (__fn_GetBehaviourOfClass?.IsValid != true) __fn_GetBehaviourOfClass = this.FindFunction("GetBehaviourOfClass", true);
        var funcManaged = __fn_GetBehaviourOfClass;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bExact, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_HasBehaviourOfClass;
    public unsafe virtual bool HasBehaviourOfClass(BmSDK.Class TestClass, bool bExact = default)
    {
        if (__fn_HasBehaviourOfClass?.IsValid != true) __fn_HasBehaviourOfClass = this.FindFunction("HasBehaviourOfClass", true);
        var funcManaged = __fn_HasBehaviourOfClass;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bExact, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_RemoveBehaviourFromList;
    public unsafe virtual void RemoveBehaviourFromList(BmSDK.BmGame.RBMBehaviour BehaviourToRemove)
    {
        if (__fn_RemoveBehaviourFromList?.IsValid != true) __fn_RemoveBehaviourFromList = this.FindFunction("RemoveBehaviourFromList", true);
        var funcManaged = __fn_RemoveBehaviourFromList;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehaviourToRemove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetLastBehaviour;
    public unsafe virtual BmSDK.BmGame.RBMBehaviour GetLastBehaviour()
    {
        if (__fn_GetLastBehaviour?.IsValid != true) __fn_GetLastBehaviour = this.FindFunction("GetLastBehaviour", true);
        var funcManaged = __fn_GetLastBehaviour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TryClearSpecialMoves;
    public unsafe virtual void TryClearSpecialMoves()
    {
        if (__fn_TryClearSpecialMoves?.IsValid != true) __fn_TryClearSpecialMoves = this.FindFunction("TryClearSpecialMoves", true);
        var funcManaged = __fn_TryClearSpecialMoves;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearSpawnedBehaviours;
    public unsafe virtual void ClearSpawnedBehaviours()
    {
        if (__fn_ClearSpawnedBehaviours?.IsValid != true) __fn_ClearSpawnedBehaviours = this.FindFunction("ClearSpawnedBehaviours", true);
        var funcManaged = __fn_ClearSpawnedBehaviours;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearBehavioursOfClass;
    public unsafe virtual void ClearBehavioursOfClass(BmSDK.Class TestClass, bool bExact = default)
    {
        if (__fn_ClearBehavioursOfClass?.IsValid != true) __fn_ClearBehavioursOfClass = this.FindFunction("ClearBehavioursOfClass", true);
        var funcManaged = __fn_ClearBehavioursOfClass;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bExact, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearInterruptBehaviours;
    public unsafe virtual void ClearInterruptBehaviours(bool bCallEndInterrupt = default)
    {
        if (__fn_ClearInterruptBehaviours?.IsValid != true) __fn_ClearInterruptBehaviours = this.FindFunction("ClearInterruptBehaviours", true);
        var funcManaged = __fn_ClearInterruptBehaviours;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCallEndInterrupt, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearNonInterruptBehaviours;
    public unsafe virtual void ClearNonInterruptBehaviours()
    {
        if (__fn_ClearNonInterruptBehaviours?.IsValid != true) __fn_ClearNonInterruptBehaviours = this.FindFunction("ClearNonInterruptBehaviours", true);
        var funcManaged = __fn_ClearNonInterruptBehaviours;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearBehaviourList;
    public unsafe virtual void ClearBehaviourList()
    {
        if (__fn_ClearBehaviourList?.IsValid != true) __fn_ClearBehaviourList = this.FindFunction("ClearBehaviourList", true);
        var funcManaged = __fn_ClearBehaviourList;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.Function __fn_RemoveExitCondition;
    public unsafe virtual void RemoveExitCondition(BmSDK.BmGame.RBMExitCondition ToRemove)
    {
        if (__fn_RemoveExitCondition?.IsValid != true) __fn_RemoveExitCondition = this.FindFunction("RemoveExitCondition", true);
        var funcManaged = __fn_RemoveExitCondition;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ToRemove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddExitCondition;
    public unsafe virtual void AddExitCondition(BmSDK.BmGame.RBMExitCondition NewExitCondition)
    {
        if (__fn_AddExitCondition?.IsValid != true) __fn_AddExitCondition = this.FindFunction("AddExitCondition", true);
        var funcManaged = __fn_AddExitCondition;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewExitCondition, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnBehaviour;
    public unsafe virtual BmSDK.BmGame.RBMBehaviour SpawnBehaviour(BmSDK.Class BehaviourClass, BmSDK.BmGame.RBMBehaviour ParentBehaviour = default)
    {
        if (__fn_SpawnBehaviour?.IsValid != true) __fn_SpawnBehaviour = this.FindFunction("SpawnBehaviour", true);
        var funcManaged = __fn_SpawnBehaviour;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehaviourClass, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ParentBehaviour, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_ActivateSpawnedBehaviour;
    public unsafe virtual void ActivateSpawnedBehaviour(BmSDK.BmGame.RBMBehaviour SpawnedBehaviour)
    {
        if (__fn_ActivateSpawnedBehaviour?.IsValid != true) __fn_ActivateSpawnedBehaviour = this.FindFunction("ActivateSpawnedBehaviour", true);
        var funcManaged = __fn_ActivateSpawnedBehaviour;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpawnedBehaviour, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateSpawnedBehaviour;
    public unsafe virtual BmSDK.BmGame.RBMBehaviour CreateSpawnedBehaviour(BmSDK.Class BehaviourClass)
    {
        if (__fn_CreateSpawnedBehaviour?.IsValid != true) __fn_CreateSpawnedBehaviour = this.FindFunction("CreateSpawnedBehaviour", true);
        var funcManaged = __fn_CreateSpawnedBehaviour;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehaviourClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_RegisterSpawnedBehaviour;
    public unsafe virtual void RegisterSpawnedBehaviour(BmSDK.BmGame.RBMBehaviour NewBehaviour)
    {
        if (__fn_RegisterSpawnedBehaviour?.IsValid != true) __fn_RegisterSpawnedBehaviour = this.FindFunction("RegisterSpawnedBehaviour", true);
        var funcManaged = __fn_RegisterSpawnedBehaviour;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewBehaviour, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PriorityIsGreaterThan;
    public unsafe virtual bool PriorityIsGreaterThan(BmSDK.BmGame.RBMBehaviour BehA, BmSDK.BmGame.RBMBehaviour BehB)
    {
        if (__fn_PriorityIsGreaterThan?.IsValid != true) __fn_PriorityIsGreaterThan = this.FindFunction("PriorityIsGreaterThan", true);
        var funcManaged = __fn_PriorityIsGreaterThan;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehA, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehB, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_RegisterNewBehaviour;
    public unsafe virtual void RegisterNewBehaviour(BmSDK.BmGame.RBMBehaviour NewBehaviour, bool bInsertAtEnd = default)
    {
        if (__fn_RegisterNewBehaviour?.IsValid != true) __fn_RegisterNewBehaviour = this.FindFunction("RegisterNewBehaviour", true);
        var funcManaged = __fn_RegisterNewBehaviour;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewBehaviour, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInsertAtEnd, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HandleNewBehaviour;
    public unsafe virtual void HandleNewBehaviour(BmSDK.BmGame.RBMBehaviour NewBehaviour)
    {
        if (__name_HandleNewBehaviour.Index == 0) __name_HandleNewBehaviour = new("HandleNewBehaviour");
        var funcManaged = this.FindFunction(__name_HandleNewBehaviour, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewBehaviour, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CleanUpBeforeRemove;
    public unsafe virtual void CleanUpBeforeRemove()
    {
        if (__fn_CleanUpBeforeRemove?.IsValid != true) __fn_CleanUpBeforeRemove = this.FindFunction("CleanUpBeforeRemove", true);
        var funcManaged = __fn_CleanUpBeforeRemove;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PawnDied;
    public unsafe override void PawnDied(BmSDK.Engine.Pawn inPawn)
    {
        if (__name_PawnDied.Index == 0) __name_PawnDied = new("PawnDied");
        var funcManaged = this.FindFunction(__name_PawnDied, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UnPossess;
    public unsafe override void UnPossess()
    {
        if (__name_UnPossess.Index == 0) __name_UnPossess = new("UnPossess");
        var funcManaged = this.FindFunction(__name_UnPossess, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PostInitCharacter;
    public unsafe virtual void PostInitCharacter()
    {
        if (__fn_PostInitCharacter?.IsValid != true) __fn_PostInitCharacter = this.FindFunction("PostInitCharacter", true);
        var funcManaged = __fn_PostInitCharacter;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReRegisterController;
    public unsafe virtual void ReRegisterController()
    {
        if (__fn_ReRegisterController?.IsValid != true) __fn_ReRegisterController = this.FindFunction("ReRegisterController", true);
        var funcManaged = __fn_ReRegisterController;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Possess;
    public unsafe override void Possess(BmSDK.Engine.Pawn inPawn, bool bVehicleTransition)
    {
        if (__name_Possess.Index == 0) __name_Possess = new("Possess");
        var funcManaged = this.FindFunction(__name_Possess, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(inPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVehicleTransition, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickMe;
    public unsafe virtual void TickMe()
    {
        if (__fn_TickMe?.IsValid != true) __fn_TickMe = this.FindFunction("TickMe", true);
        var funcManaged = __fn_TickMe;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostBeginPlay;
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsBatarangable;
    public unsafe virtual bool IsBatarangable()
    {
        if (__fn_IsBatarangable?.IsValid != true) __fn_IsBatarangable = this.FindFunction("IsBatarangable", true);
        var funcManaged = __fn_IsBatarangable;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetTickIsDisabled;
    public unsafe override void SetTickIsDisabled(bool bInDisabled)
    {
        if (__name_SetTickIsDisabled.Index == 0) __name_SetTickIsDisabled = new("SetTickIsDisabled");
        var funcManaged = this.FindFunction(__name_SetTickIsDisabled, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInDisabled, paramsPtr + 0);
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

    private static BmSDK.Function __fn_FindRailingForPoint;
    public unsafe virtual BmSDK.BmGame.RBMPathNode_FenceJump FindRailingForPoint(System.Numerics.Vector3 LockPoint, out System.Numerics.Vector3 LockPosition)
    {
        if (__fn_FindRailingForPoint?.IsValid != true) __fn_FindRailingForPoint = this.FindFunction("FindRailingForPoint", true);
        var funcManaged = __fn_FindRailingForPoint;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LockPoint, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out LockPosition);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LockPosition, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        LockPosition = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMPathNode_FenceJump>(paramsPtr + 24);
    }

    private static BmSDK.FName __name_CalcVisibilityFor;
    public unsafe virtual BmSDK.BmGame.AlertInstance.VisibilityCategory CalcVisibilityFor(BmSDK.Engine.Actor A, System.Numerics.Vector3 Checkpoint = default, float CanSeePercent = default, System.Numerics.Vector3 LookDir = default)
    {
        if (__name_CalcVisibilityFor.Index == 0) __name_CalcVisibilityFor = new("CalcVisibilityFor");
        var funcManaged = this.FindFunction(__name_CalcVisibilityFor, false);
        byte* paramsPtr = stackalloc byte[33];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(A, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Checkpoint, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CanSeePercent, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LookDir, paramsPtr + 20);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.AlertInstance.VisibilityCategory>(paramsPtr + 32);
    }

    private static BmSDK.Function __fn_FindAlertFor;
    public unsafe virtual BmSDK.BmGame.AlertInstance FindAlertFor(BmSDK.Engine.Actor A)
    {
        if (__fn_FindAlertFor?.IsValid != true) __fn_FindAlertFor = this.FindFunction("FindAlertFor", true);
        var funcManaged = __fn_FindAlertFor;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(A, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.AlertInstance>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_FindAlertForPlayer;
    public unsafe virtual BmSDK.BmGame.AlertInstance FindAlertForPlayer()
    {
        if (__fn_FindAlertForPlayer?.IsValid != true) __fn_FindAlertForPlayer = this.FindFunction("FindAlertForPlayer", true);
        var funcManaged = __fn_FindAlertForPlayer;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.AlertInstance>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PawnInStasis;
    public unsafe virtual bool PawnInStasis()
    {
        if (__fn_PawnInStasis?.IsValid != true) __fn_PawnInStasis = this.FindFunction("PawnInStasis", true);
        var funcManaged = __fn_PawnInStasis;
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

    private static BmSDK.Function __fn_ShutDownBehaviour;
    public unsafe virtual void ShutDownBehaviour(BmSDK.BmGame.RBMBehaviour BehaviourToExit, bool bCallEndInterrupt = default)
    {
        if (__fn_ShutDownBehaviour?.IsValid != true) __fn_ShutDownBehaviour = this.FindFunction("ShutDownBehaviour", true);
        var funcManaged = __fn_ShutDownBehaviour;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BehaviourToExit, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCallEndInterrupt, paramsPtr + 4);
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

    private static BmSDK.Function __fn_GetAIManager;
    public unsafe virtual BmSDK.BmGame.RBMAIManager GetAIManager()
    {
        if (__fn_GetAIManager?.IsValid != true) __fn_GetAIManager = this.FindFunction("GetAIManager", true);
        var funcManaged = __fn_GetAIManager;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMAIManager>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DoFaceFXForFear;
    public unsafe virtual void DoFaceFXForFear()
    {
        if (__fn_DoFaceFXForFear?.IsValid != true) __fn_DoFaceFXForFear = this.FindFunction("DoFaceFXForFear", true);
        var funcManaged = __fn_DoFaceFXForFear;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.Function __fn_GetSilentPredatorGlanceStanceName;
    public unsafe virtual BmSDK.FName GetSilentPredatorGlanceStanceName()
    {
        if (__fn_GetSilentPredatorGlanceStanceName?.IsValid != true) __fn_GetSilentPredatorGlanceStanceName = this.FindFunction("GetSilentPredatorGlanceStanceName", true);
        var funcManaged = __fn_GetSilentPredatorGlanceStanceName;
        byte* paramsPtr = stackalloc byte[8];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetSilentPredatorStanceName;
    public unsafe virtual BmSDK.FName GetSilentPredatorStanceName()
    {
        if (__fn_GetSilentPredatorStanceName?.IsValid != true) __fn_GetSilentPredatorStanceName = this.FindFunction("GetSilentPredatorStanceName", true);
        var funcManaged = __fn_GetSilentPredatorStanceName;
        byte* paramsPtr = stackalloc byte[8];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ProcessSpottableAlerts;
    public unsafe virtual void ProcessSpottableAlerts(float DeltaTime)
    {
        if (__fn_ProcessSpottableAlerts?.IsValid != true) __fn_ProcessSpottableAlerts = this.FindFunction("ProcessSpottableAlerts", true);
        var funcManaged = __fn_ProcessSpottableAlerts;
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

    private static BmSDK.Function __fn_GetVisionCheckEyeLoc;
    public unsafe virtual System.Numerics.Vector3 GetVisionCheckEyeLoc()
    {
        if (__fn_GetVisionCheckEyeLoc?.IsValid != true) __fn_GetVisionCheckEyeLoc = this.FindFunction("GetVisionCheckEyeLoc", true);
        var funcManaged = __fn_GetVisionCheckEyeLoc;
        byte* paramsPtr = stackalloc byte[12];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetViewDir;
    public unsafe virtual System.Numerics.Vector3 GetViewDir(bool bFixUpAnimAimDir = default)
    {
        if (__fn_GetViewDir?.IsValid != true) __fn_GetViewDir = this.FindFunction("GetViewDir", true);
        var funcManaged = __fn_GetViewDir;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFixUpAnimAimDir, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsPointInFOVWithLookDir;
    public unsafe virtual BmSDK.BmGame.RBMAIController.FOVcategory IsPointInFOVWithLookDir(System.Numerics.Vector3 TestPos, System.Numerics.Vector3 LookDir, bool bUseActualAimDirForCloseCheck = default)
    {
        if (__fn_IsPointInFOVWithLookDir?.IsValid != true) __fn_IsPointInFOVWithLookDir = this.FindFunction("IsPointInFOVWithLookDir", true);
        var funcManaged = __fn_IsPointInFOVWithLookDir;
        byte* paramsPtr = stackalloc byte[29];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPos, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LookDir, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bUseActualAimDirForCloseCheck, paramsPtr + 24);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMAIController.FOVcategory>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_IsInFOV;
    public unsafe virtual BmSDK.BmGame.RBMAIController.FOVcategory IsInFOV(BmSDK.Engine.Actor TestActor, bool bFixUpAnimAimDir = default, bool bUseActualAimDirForCloseCheck = default)
    {
        if (__fn_IsInFOV?.IsValid != true) __fn_IsInFOV = this.FindFunction("IsInFOV", true);
        var funcManaged = __fn_IsInFOV;
        byte* paramsPtr = stackalloc byte[13];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestActor, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFixUpAnimAimDir, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bUseActualAimDirForCloseCheck, paramsPtr + 8);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMAIController.FOVcategory>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_GetBehaviour;
    public unsafe virtual BmSDK.BmGame.RBMBehaviour GetBehaviour(int Index = default)
    {
        if (__fn_GetBehaviour?.IsValid != true) __fn_GetBehaviour = this.FindFunction("GetBehaviour", true);
        var funcManaged = __fn_GetBehaviour;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Index, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour>(paramsPtr + 4);
    }

    public enum CasualtyScreamReason : byte
    {
        CSR_Generic = 0,
        CSR_Fell = 1,
        CSR_WallExplode = 2,
        CSR_ThroughWall = 3,
        CSR_FromGrate = 4,
        CSR_Shocked = 5,
        CSR_MAX = 6,
    }

    public enum BRAECReactionType : byte
    {
        BRAEC_Batarang = 0,
        BRAEC_SteerableBatarang = 1,
        BRAEC_ShockBatarang = 2,
        BRAEC_BreakingGlass = 3,
        BRAEC_Generator = 4,
        BRAEC_MAX = 5,
    }

    public enum FOVcategory : byte
    {
        FOV_None = 0,
        FOV_Peripheral = 1,
        FOV_Central = 2,
        FOV_MAX = 3,
    }

    public enum BarkType : byte
    {
        BARK_SPOTTED = 0,
        BARK_SPOTTEDCHASE = 1,
        BARK_POSTBATARANG = 2,
        BARK_WATCHBATARANG = 3,
        BARK_WATCHBATARANGEND = 4,
        BARK_CHASEBATMAN = 5,
        BARK_BATMANVANTAGEESCAPE = 6,
        BARK_BATMANVANTAGEESCAPEREPLY = 7,
        BARK_SCREAM = 8,
        BARK_GUNFIRE = 9,
        BARK_GUNRELOAD = 10,
        BARK_BATINVANTAGE = 11,
        BARK_BATINVENT = 12,
        BARK_PANICKING = 13,
        BARK_GUARDPANICKING = 14,
        BARK_LETMEDOWN = 15,
        BARK_MANDOWN_DISCOVER = 16,
        BARK_MANDOWN_CONSOLE = 17,
        BARK_MANDOWN_CONVERSE = 18,
        BARK_MANDOWN_DISPERSE = 19,
        BARK_MANUP_DISCOVER = 20,
        BARK_MANUP_CONSOLE = 21,
        BARK_MANUP_DISPERSE = 22,
        BARK_MANDOWN_REFUSE = 23,
        BARK_CHECKWALL_DISCOVER_FLOOR = 24,
        BARK_CHECKWALL_DISCOVER_WALL = 25,
        BARK_CHECKWALL_DISCOVER_CEILING = 26,
        BARK_CHECKWALL_DISCOVER_NEARMISS = 27,
        BARK_CHECKWALL_INVESTIGATE = 28,
        BARK_CHECKWALL_CONVERSE = 29,
        BARK_CHECKWALL_DISPERSE = 30,
        BARK_CALLBUDDY = 31,
        BARK_CHECKSONICBATARANG = 32,
        BARK_WHATISITSONICBATARANG = 33,
        BARK_FOUNDSONICBATARANG = 34,
        BARK_IMPATIENTSONICBATARANG = 35,
        BARK_FOLLOWUPSONICBATARANG = 36,
        BARK_BATARANGNEARMISS = 37,
        BARK_POSTJOKERTANNOY = 38,
        BARK_STARTGUARD = 39,
        BARK_HANGTAKEDOWN = 40,
        BARK_STRUNGUP = 41,
        BARK_STRUNGABANDONED = 42,
        BARK_GUNSTARTLE_START = 43,
        BARK_GUNSTARTLE_END = 44,
        BARK_HEARDTAKEDOWN = 45,
        BARK_POSTTAKEDOWNTANNOY = 46,
        BARK_DEADENDCHECKED = 47,
        BARK_BATMANDEAD = 48,
        BARK_FLANK = 49,
        BARK_GRAPPLENOVANTAGE = 50,
        BARK_BMJUMPEDDOWN = 51,
        BARK_NERVOUSCHATSTART = 52,
        BARK_NERVOUSCHATREPLY = 53,
        BARK_LOSTBATMAN = 54,
        BARK_THROWGRENADE = 55,
        BARK_VENTGRENADE = 56,
        BARK_STARTGARGSMASH = 57,
        BARK_STARTGARGSMASHWITHHANGCAS = 58,
        BARK_DOINGGARGSMASH = 59,
        BARK_THERMALCHECK = 60,
        BARK_THERMALCHECKFAIL = 61,
        BARK_PLACEMINE = 62,
        BARK_MINEDISABLED = 63,
        BARK_TURNOFFBOOTH_FIRST = 64,
        BARK_TURNOFFBOOTH_REPEAT = 65,
        BARK_IGNOREBOOTH = 66,
        BARK_GRABHOSTAGE = 67,
        BARK_HOSTAGEMISSING_NOGROUP = 68,
        BARK_HOSTAGEMISSING_ONE = 69,
        BARK_HOSTAGEMISSING_TWO = 70,
        BARK_HOSTAGEMISSING_THREE = 71,
        BARK_LASTMANHOSTAGE = 72,
        BARK_HOSTAGECHATTER = 73,
        BARK_MANDOWN_ARMOURED_DISCOVER = 74,
        BARK_MANDOWN_ARMOURED_BRAG = 75,
        BARK_MANDOWN_ARMOURED_DISPERSE = 76,
        BARK_MANDOWN_REFUSE_ARMOURED = 77,
        BARK_MANDOWN_ARMOURED_MOCKTERRORTHUG = 78,
        BARK_MANDOWN_DISCOVER_KICK = 79,
        BARK_MANDOWN_KICKCAS = 80,
        BARK_LITEPREDCALM = 81,
        BARK_FIXJAMMER = 82,
        BARK_FIXMINE = 83,
        BARK_FIXGOGGLES = 84,
        BARK_HEARDJAMMEREXPLODE = 85,
        BARK_SAWTHUGFROMCORNER = 86,
        BARK_SAWTHUGFROMCORNERREPLY = 87,
        BARK_SEARCHLIGHTCOWER = 88,
        BARK_HOSTAGETAKERSEENGADGET = 89,
        BARK_TANNOYJAMFIRST = 90,
        BARK_TANNOYJAMREPEAT = 91,
        BARK_TANNOYJAMREPLY = 92,
        BARK_EXTINGUISHEREXPLODE_FIRST = 93,
        BARK_EXTINGUISHEREXPLODE_REPEAT = 94,
        BARK_CAUGHTINSMOKE = 95,
        BARK_SMOKEESCAPE = 96,
        BARK_SMOKEDISMISS = 97,
        BARK_SPOTFROZENTHUG = 98,
        BARK_RESCUEDFROMICE = 99,
        BARK_MINEEXPLODE = 100,
        BARK_MINEEXPLODECHECKED = 101,
        BARK_GUNJAM = 102,
        BARK_MAX = 103,
    }

    public enum BatmanGrabType : byte
    {
        BGT_NoGrab = 0,
        BGT_Grab = 1,
        BGT_FailedGrab = 2,
        BGT_MAX = 3,
    }

    public enum PoseMirroredBehaviour : byte
    {
        PMB_DontCare = 0,
        PMB_NotMirrored = 1,
        PMB_Mirrored = 2,
        PMB_MAX = 3,
    }

    public unsafe BmSDK.BmGame.RBMPawnAI PawnAI
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMPawnAI>(Ptr + 860); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 860); }
    }

    public unsafe BmSDK.BmGame.RPawnVillain PawnVillain
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 864); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 864); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMBehaviour> BehaviourList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMBehaviour>>(Ptr + 868); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 868); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMExitCondition> ExitConditionList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMExitCondition>>(Ptr + 880); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 880); }
    }

    public unsafe bool bDeactivatingBehaviour
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bRegistered
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bHasHadBehaviour
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bInCombat
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bWeaponChanged
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bHadCombatBehaviour
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bUseCombatAreas
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bStoreIdleConfig
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bFinalBlowFaceFX
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bCachedSeenSeqEvents
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bPlayedEnterCombatSound
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bBehaviourControlledTick
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bCachedIsStunned
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bVisionIsBlocked
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bDeliberateLookAway
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bStunnedRagdoll
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bLookedAtPlayer
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bUseHeadBoneAsViewDir
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bForceShortenPathCheck
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bHasSeenBMDuringAlert
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bBehaviourCustomEyeLocation
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bBumpedLastPawnMoveTick
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bHaveCachedAnimatedAimDir
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe bool bBehaviourIsRunningAEC
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 892); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 892); }
    }

    public unsafe int TriggerActivationEventFrames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 896); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 896); }
    }

    public unsafe BmSDK.Class DefaultBehaviourClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 900); }
    }

    public unsafe BmSDK.BmGame.RBMBehaviour_Combat CombatBehaviour
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour_Combat>(Ptr + 904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 904); }
    }

    public unsafe BmSDK.BmGame.RBMBehaviour StoredIdleConfig
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour>(Ptr + 908); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 908); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.SequenceObject> SeenSeqEvents
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.SequenceObject>>(Ptr + 912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 912); }
    }

    public unsafe float TimeSinceActivatedSeenEvents
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 924); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 924); }
    }

    public unsafe BmSDK.BmGame.AlertInstance CachedPlayerAlert
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.AlertInstance>(Ptr + 928); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 928); }
    }

    public unsafe BmSDK.BmGame.RBMBehaviour InterruptingBehaviour
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour>(Ptr + 932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 932); }
    }

    public unsafe float SuspectLimit
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 936); }
    }

    public unsafe float SpottedLimit
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 940); }
    }

    public unsafe float MinCanSeePercent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 944); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 944); }
    }

    public unsafe float SimpleFOVCheckRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 948); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 948); }
    }

    public unsafe float Attack360AwarenessRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 952); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 952); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.AlertInstance> CurrentAlert
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.AlertInstance>>(Ptr + 956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 956); }
    }

    public unsafe float AlertPriorityTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 968); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 968); }
    }

    public unsafe float LastBarkTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 972); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 972); }
    }

    public unsafe int LastBarkPriority
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 976); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 976); }
    }

    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMAIController> NeighbourList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMAIController>>(Ptr + 980); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 980); }
    }

    public unsafe float LookAtPlayerTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 992); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 992); }
    }

    public unsafe float LookAtPlayerDistance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 996); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 996); }
    }

    public unsafe float LastSearchInvestigateMoveTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1000); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1000); }
    }

    public unsafe BmSDK.FName HeadBone
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 1004); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1004); }
    }

    public unsafe BmSDK.FName NervousIdleVariantName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 1012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1012); }
    }

    public unsafe BmSDK.BmGame.RHidePoint SpecialWatchVPoint
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RHidePoint>(Ptr + 1020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1020); }
    }

    public unsafe BmSDK.FName NoStateName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 1024); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1024); }
    }

    public unsafe float BumpedTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1032); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1032); }
    }

    public unsafe ref System.Numerics.Vector3 CachedAnimatedAimDir
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 1036);

    public unsafe float LastCheckUnconsciousThugTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 1048); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1048); }
    }

    public unsafe BmSDK.BmGame.RBMBehaviour_ActionQueue PredQueue
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour_ActionQueue>(Ptr + 1052); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1052); }
    }

    public unsafe BmSDK.BmGame.RAlertEventCoordinatorBase CurrentEvent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAlertEventCoordinatorBase>(Ptr + 1056); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1056); }
    }

    public unsafe int CurrentPriority
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1060); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1060); }
    }

    public unsafe BmSDK.BmGame.RBMAIManager AIManager
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMAIManager>(Ptr + 1064); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1064); }
    }
}
