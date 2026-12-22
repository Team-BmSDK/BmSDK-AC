#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RAEC_Attack_Chase<br/>
/// (size = 564)
/// (flags = 8388626)
/// </summary>
public partial class RAEC_Attack_Chase : BmSDK.BmGame.RAEC_SubGroup, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RAEC_Attack_Chase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RAEC_Attack_Chase.
    /// </summary>
    public static RAEC_Attack_Chase DefaultObject => (RAEC_Attack_Chase)StaticClass().DefaultObject;

    internal RAEC_Attack_Chase() { }

    /// <summary>
    /// Constructs a new RAEC_Attack_Chase
    /// </summary>
    public RAEC_Attack_Chase(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RAEC_Attack_Chase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Chase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Chase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Chase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Chase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Chase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Chase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Chase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Chase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_GetFenceNodeLockFor;
    /// <summary>
    /// Function: GetFenceNodeLockFor
    /// </summary>
    public unsafe virtual bool GetFenceNodeLockFor(BmSDK.BmGame.RBMAIController TestCon, BmSDK.BmGame.RBMPathNode_FenceJumpProxy TargetNode, System.Numerics.Vector3 LockPos)
    {
        if (__fn_GetFenceNodeLockFor?.IsValid != true) __fn_GetFenceNodeLockFor = this.FindFunction("GetFenceNodeLockFor", true);
        var funcManaged = __fn_GetFenceNodeLockFor;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestCon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetNode, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LockPos, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_DoChaseInProgressBark;
    /// <summary>
    /// Function: DoChaseInProgressBark
    /// </summary>
    public unsafe virtual void DoChaseInProgressBark()
    {
        if (__fn_DoChaseInProgressBark?.IsValid != true) __fn_DoChaseInProgressBark = this.FindFunction("DoChaseInProgressBark", true);
        var funcManaged = __fn_DoChaseInProgressBark;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StopDistantRunners;
    /// <summary>
    /// Function: StopDistantRunners
    /// </summary>
    public unsafe virtual void StopDistantRunners()
    {
        if (__fn_StopDistantRunners?.IsValid != true) __fn_StopDistantRunners = this.FindFunction("StopDistantRunners", true);
        var funcManaged = __fn_StopDistantRunners;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DropPriorityDueToVantageEscape;
    /// <summary>
    /// Function: DropPriorityDueToVantageEscape
    /// </summary>
    public unsafe virtual void DropPriorityDueToVantageEscape()
    {
        if (__fn_DropPriorityDueToVantageEscape?.IsValid != true) __fn_DropPriorityDueToVantageEscape = this.FindFunction("DropPriorityDueToVantageEscape", true);
        var funcManaged = __fn_DropPriorityDueToVantageEscape;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateSmokeAEC;
    /// <summary>
    /// Function: CreateSmokeAEC
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RAEC_Attack_Smoke CreateSmokeAEC(BmSDK.BmGame.RSmokeScreen NewSmokeScreen)
    {
        if (__fn_CreateSmokeAEC?.IsValid != true) __fn_CreateSmokeAEC = this.FindFunction("CreateSmokeAEC", true);
        var funcManaged = __fn_CreateSmokeAEC;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewSmokeScreen, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAEC_Attack_Smoke>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_AreOtherPawnsInRadius;
    /// <summary>
    /// Function: AreOtherPawnsInRadius
    /// </summary>
    public unsafe virtual bool AreOtherPawnsInRadius(System.Numerics.Vector3 ExplodePoint, float ExplodeRadius)
    {
        if (__fn_AreOtherPawnsInRadius?.IsValid != true) __fn_AreOtherPawnsInRadius = this.FindFunction("AreOtherPawnsInRadius", true);
        var funcManaged = __fn_AreOtherPawnsInRadius;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExplodePoint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExplodeRadius, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_IsSafeToThrowGrenade;
    /// <summary>
    /// Function: IsSafeToThrowGrenade
    /// </summary>
    public unsafe virtual bool IsSafeToThrowGrenade(float ShortestDistToRunToTarget)
    {
        if (__fn_IsSafeToThrowGrenade?.IsValid != true) __fn_IsSafeToThrowGrenade = this.FindFunction("IsSafeToThrowGrenade", true);
        var funcManaged = __fn_IsSafeToThrowGrenade;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ShortestDistToRunToTarget, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_TryAssignVentThrower;
    /// <summary>
    /// Function: TryAssignVentThrower
    /// </summary>
    public unsafe virtual bool TryAssignVentThrower(out System.Numerics.Vector3 NewChasePos)
    {
        if (__fn_TryAssignVentThrower?.IsValid != true) __fn_TryAssignVentThrower = this.FindFunction("TryAssignVentThrower", true);
        var funcManaged = __fn_TryAssignVentThrower;
        byte* paramsPtr = stackalloc byte[56];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        NewChasePos = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_FindTunnelFunnelToGrenade;
    /// <summary>
    /// Function: FindTunnelFunnelToGrenade
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RTunnelFunnel FindTunnelFunnelToGrenade()
    {
        if (__fn_FindTunnelFunnelToGrenade?.IsValid != true) __fn_FindTunnelFunnelToGrenade = this.FindFunction("FindTunnelFunnelToGrenade", true);
        var funcManaged = __fn_FindTunnelFunnelToGrenade;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RTunnelFunnel>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TryGrenadeThrow;
    /// <summary>
    /// Function: TryGrenadeThrow
    /// </summary>
    public unsafe virtual bool TryGrenadeThrow()
    {
        if (__fn_TryGrenadeThrow?.IsValid != true) __fn_TryGrenadeThrow = this.FindFunction("TryGrenadeThrow", true);
        var funcManaged = __fn_TryGrenadeThrow;
        byte* paramsPtr = stackalloc byte[88];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_InitThugEdgeSearch;
    /// <summary>
    /// Function: InitThugEdgeSearch
    /// </summary>
    public unsafe virtual void InitThugEdgeSearch(int TS_j)
    {
        if (__fn_InitThugEdgeSearch?.IsValid != true) __fn_InitThugEdgeSearch = this.FindFunction("InitThugEdgeSearch", true);
        var funcManaged = __fn_InitThugEdgeSearch;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TS_j, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitEdgeSearchMultiNavHandleWrapper;
    /// <summary>
    /// Function: InitEdgeSearchMultiNavHandleWrapper
    /// </summary>
    public unsafe virtual void InitEdgeSearchMultiNavHandleWrapper()
    {
        if (__fn_InitEdgeSearchMultiNavHandleWrapper?.IsValid != true) __fn_InitEdgeSearchMultiNavHandleWrapper = this.FindFunction("InitEdgeSearchMultiNavHandleWrapper", true);
        var funcManaged = __fn_InitEdgeSearchMultiNavHandleWrapper;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PostLadderChaseAssign;
    /// <summary>
    /// Function: PostLadderChaseAssign
    /// </summary>
    public unsafe virtual void PostLadderChaseAssign(BmSDK.BmGame.RBMAIController C)
    {
        if (__fn_PostLadderChaseAssign?.IsValid != true) __fn_PostLadderChaseAssign = this.FindFunction("PostLadderChaseAssign", true);
        var funcManaged = __fn_PostLadderChaseAssign;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetBestPushPastRootChild;
    /// <summary>
    /// Function: GetBestPushPastRootChild
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RChasePoint GetBestPushPastRootChild(BmSDK.BmGame.RChasePoint TestChasePoint, float TargetDepth, float DepthSoFar)
    {
        if (__fn_GetBestPushPastRootChild?.IsValid != true) __fn_GetBestPushPastRootChild = this.FindFunction("GetBestPushPastRootChild", true);
        var funcManaged = __fn_GetBestPushPastRootChild;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestChasePoint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetDepth, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DepthSoFar, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RChasePoint>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_MarkAssigned;
    /// <summary>
    /// Function: MarkAssigned
    /// </summary>
    public unsafe virtual void MarkAssigned(BmSDK.BmGame.RChasePoint LatestChildChasePoint, BmSDK.BmGame.RChasePoint AlreadyDoneChasePoint)
    {
        if (__fn_MarkAssigned?.IsValid != true) __fn_MarkAssigned = this.FindFunction("MarkAssigned", true);
        var funcManaged = __fn_MarkAssigned;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LatestChildChasePoint, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AlreadyDoneChasePoint, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitChaser;
    /// <summary>
    /// Function: InitChaser
    /// </summary>
    public unsafe virtual void InitChaser(BmSDK.BmGame.RBMAIController C, bool bForceThroughChaseRoot = default, float RootDist = default)
    {
        if (__fn_InitChaser?.IsValid != true) __fn_InitChaser = this.FindFunction("InitChaser", true);
        var funcManaged = __fn_InitChaser;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceThroughChaseRoot, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RootDist, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearChaseSearch;
    /// <summary>
    /// Function: ClearChaseSearch
    /// </summary>
    public unsafe virtual void ClearChaseSearch()
    {
        if (__fn_ClearChaseSearch?.IsValid != true) __fn_ClearChaseSearch = this.FindFunction("ClearChaseSearch", true);
        var funcManaged = __fn_ClearChaseSearch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearThugEdgeRequests;
    /// <summary>
    /// Function: ClearThugEdgeRequests
    /// </summary>
    public unsafe virtual void ClearThugEdgeRequests()
    {
        if (__fn_ClearThugEdgeRequests?.IsValid != true) __fn_ClearThugEdgeRequests = this.FindFunction("ClearThugEdgeRequests", true);
        var funcManaged = __fn_ClearThugEdgeRequests;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearEdgeSearch;
    /// <summary>
    /// Function: ClearEdgeSearch
    /// </summary>
    public unsafe virtual void ClearEdgeSearch()
    {
        if (__fn_ClearEdgeSearch?.IsValid != true) __fn_ClearEdgeSearch = this.FindFunction("ClearEdgeSearch", true);
        var funcManaged = __fn_ClearEdgeSearch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearGrenVentRequests;
    /// <summary>
    /// Function: ClearGrenVentRequests
    /// </summary>
    public unsafe virtual void ClearGrenVentRequests()
    {
        if (__fn_ClearGrenVentRequests?.IsValid != true) __fn_ClearGrenVentRequests = this.FindFunction("ClearGrenVentRequests", true);
        var funcManaged = __fn_ClearGrenVentRequests;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearChaseRootRequests;
    /// <summary>
    /// Function: ClearChaseRootRequests
    /// </summary>
    public unsafe virtual void ClearChaseRootRequests()
    {
        if (__fn_ClearChaseRootRequests?.IsValid != true) __fn_ClearChaseRootRequests = this.FindFunction("ClearChaseRootRequests", true);
        var funcManaged = __fn_ClearChaseRootRequests;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearAllNavRequests;
    /// <summary>
    /// Function: ClearAllNavRequests
    /// </summary>
    public unsafe virtual void ClearAllNavRequests()
    {
        if (__fn_ClearAllNavRequests?.IsValid != true) __fn_ClearAllNavRequests = this.FindFunction("ClearAllNavRequests", true);
        var funcManaged = __fn_ClearAllNavRequests;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FinishChaseFor;
    /// <summary>
    /// Function: FinishChaseFor
    /// </summary>
    public unsafe virtual void FinishChaseFor(BmSDK.BmGame.RAEC_Attack_Sub_Chase FinishedSub)
    {
        if (__fn_FinishChaseFor?.IsValid != true) __fn_FinishChaseFor = this.FindFunction("FinishChaseFor", true);
        var funcManaged = __fn_FinishChaseFor;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinishedSub, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindInterceptMeetFollowerChasePoint;
    /// <summary>
    /// Function: FindInterceptMeetFollowerChasePoint
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RChasePoint FindInterceptMeetFollowerChasePoint(BmSDK.BmGame.RChasePoint TestCP)
    {
        if (__fn_FindInterceptMeetFollowerChasePoint?.IsValid != true) __fn_FindInterceptMeetFollowerChasePoint = this.FindFunction("FindInterceptMeetFollowerChasePoint", true);
        var funcManaged = __fn_FindInterceptMeetFollowerChasePoint;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestCP, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RChasePoint>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_FindBestChildChasePoint;
    /// <summary>
    /// Function: FindBestChildChasePoint
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RChasePoint FindBestChildChasePoint(BmSDK.BmGame.RAEC_Attack_Sub_Chase Arrivee, BmSDK.BmGame.RChasePoint TestCP)
    {
        if (__fn_FindBestChildChasePoint?.IsValid != true) __fn_FindBestChildChasePoint = this.FindFunction("FindBestChildChasePoint", true);
        var funcManaged = __fn_FindBestChildChasePoint;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Arrivee, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestCP, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RChasePoint>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_GetScoreForBranchPoint;
    /// <summary>
    /// Function: GetScoreForBranchPoint
    /// </summary>
    public unsafe virtual float GetScoreForBranchPoint(BmSDK.BmGame.RAEC_Attack_Sub_Chase Arrivee, BmSDK.BmGame.RChasePoint TestCP)
    {
        if (__fn_GetScoreForBranchPoint?.IsValid != true) __fn_GetScoreForBranchPoint = this.FindFunction("GetScoreForBranchPoint", true);
        var funcManaged = __fn_GetScoreForBranchPoint;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Arrivee, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestCP, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_GetNextChasePointFor;
    /// <summary>
    /// Function: GetNextChasePointFor
    /// </summary>
    public unsafe virtual bool GetNextChasePointFor(BmSDK.BmGame.RAEC_Attack_Sub_Chase Arrivee, out BmSDK.BmGame.RChasePoint NextChasePoint)
    {
        if (__fn_GetNextChasePointFor?.IsValid != true) __fn_GetNextChasePointFor = this.FindFunction("GetNextChasePointFor", true);
        var funcManaged = __fn_GetNextChasePointFor;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Arrivee, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        NextChasePoint = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RChasePoint>(paramsPtr + 4);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_InitUnreachableChaseHandling;
    /// <summary>
    /// Function: InitUnreachableChaseHandling
    /// </summary>
    public unsafe virtual void InitUnreachableChaseHandling()
    {
        if (__fn_InitUnreachableChaseHandling?.IsValid != true) __fn_InitUnreachableChaseHandling = this.FindFunction("InitUnreachableChaseHandling", true);
        var funcManaged = __fn_InitUnreachableChaseHandling;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CullBranchesHeadingAwayFromPlayer;
    /// <summary>
    /// Function: CullBranchesHeadingAwayFromPlayer
    /// </summary>
    public unsafe virtual void CullBranchesHeadingAwayFromPlayer()
    {
        if (__fn_CullBranchesHeadingAwayFromPlayer?.IsValid != true) __fn_CullBranchesHeadingAwayFromPlayer = this.FindFunction("CullBranchesHeadingAwayFromPlayer", true);
        var funcManaged = __fn_CullBranchesHeadingAwayFromPlayer;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChaseSearchFailed;
    /// <summary>
    /// Function: ChaseSearchFailed
    /// </summary>
    public unsafe virtual void ChaseSearchFailed(BmSDK.BmGame.RChaseLocationSearch CompletedSearch)
    {
        if (__fn_ChaseSearchFailed?.IsValid != true) __fn_ChaseSearchFailed = this.FindFunction("ChaseSearchFailed", true);
        var funcManaged = __fn_ChaseSearchFailed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CompletedSearch, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChaseSearchDone;
    /// <summary>
    /// Function: ChaseSearchDone
    /// </summary>
    public unsafe virtual void ChaseSearchDone(BmSDK.BmGame.RChaseLocationSearch CompletedSearch)
    {
        if (__fn_ChaseSearchDone?.IsValid != true) __fn_ChaseSearchDone = this.FindFunction("ChaseSearchDone", true);
        var funcManaged = __fn_ChaseSearchDone;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CompletedSearch, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChaseFailAlert;
    /// <summary>
    /// Function: ChaseFailAlert
    /// </summary>
    public unsafe virtual void ChaseFailAlert()
    {
        if (__fn_ChaseFailAlert?.IsValid != true) __fn_ChaseFailAlert = this.FindFunction("ChaseFailAlert", true);
        var funcManaged = __fn_ChaseFailAlert;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitVentPathSearch;
    /// <summary>
    /// Function: InitVentPathSearch
    /// </summary>
    public unsafe virtual void InitVentPathSearch()
    {
        if (__fn_InitVentPathSearch?.IsValid != true) __fn_InitVentPathSearch = this.FindFunction("InitVentPathSearch", true);
        var funcManaged = __fn_InitVentPathSearch;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitChaseRootSearch;
    /// <summary>
    /// Function: InitChaseRootSearch
    /// </summary>
    public unsafe virtual void InitChaseRootSearch()
    {
        if (__fn_InitChaseRootSearch?.IsValid != true) __fn_InitChaseRootSearch = this.FindFunction("InitChaseRootSearch", true);
        var funcManaged = __fn_InitChaseRootSearch;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindOverLookFences;
    /// <summary>
    /// Function: FindOverLookFences
    /// </summary>
    public unsafe virtual void FindOverLookFences(System.Numerics.Vector3 EstimatedPlayerPos)
    {
        if (__fn_FindOverLookFences?.IsValid != true) __fn_FindOverLookFences = this.FindFunction("FindOverLookFences", true);
        var funcManaged = __fn_FindOverLookFences;
        byte* paramsPtr = stackalloc byte[92];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EstimatedPlayerPos, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitEdgeWatchFinder;
    /// <summary>
    /// Function: InitEdgeWatchFinder
    /// </summary>
    public unsafe virtual void InitEdgeWatchFinder()
    {
        if (__fn_InitEdgeWatchFinder?.IsValid != true) __fn_InitEdgeWatchFinder = this.FindFunction("InitEdgeWatchFinder", true);
        var funcManaged = __fn_InitEdgeWatchFinder;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitChaseTreeFinder;
    /// <summary>
    /// Function: InitChaseTreeFinder
    /// </summary>
    public unsafe virtual void InitChaseTreeFinder(BmSDK.BmGame.RLadder DangerLadder = default)
    {
        if (__fn_InitChaseTreeFinder?.IsValid != true) __fn_InitChaseTreeFinder = this.FindFunction("InitChaseTreeFinder", true);
        var funcManaged = __fn_InitChaseTreeFinder;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DangerLadder, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetDangerLadder;
    /// <summary>
    /// Function: GetDangerLadder
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RLadder GetDangerLadder()
    {
        if (__fn_GetDangerLadder?.IsValid != true) __fn_GetDangerLadder = this.FindFunction("GetDangerLadder", true);
        var funcManaged = __fn_GetDangerLadder;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RLadder>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_InitCeilingWatchAndWait;
    /// <summary>
    /// Function: InitCeilingWatchAndWait
    /// </summary>
    public unsafe virtual void InitCeilingWatchAndWait()
    {
        if (__name_InitCeilingWatchAndWait.Index == 0) __name_InitCeilingWatchAndWait = new("InitCeilingWatchAndWait");
        var funcManaged = this.FindFunction(__name_InitCeilingWatchAndWait, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PrepChase;
    /// <summary>
    /// Function: PrepChase
    /// </summary>
    public unsafe virtual void PrepChase()
    {
        if (__fn_PrepChase?.IsValid != true) __fn_PrepChase = this.FindFunction("PrepChase", true);
        var funcManaged = __fn_PrepChase;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryDrawChaseState;
    /// <summary>
    /// Function: TryDrawChaseState
    /// </summary>
    public unsafe virtual void TryDrawChaseState()
    {
        if (__fn_TryDrawChaseState?.IsValid != true) __fn_TryDrawChaseState = this.FindFunction("TryDrawChaseState", true);
        var funcManaged = __fn_TryDrawChaseState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyFinished;
    /// <summary>
    /// Function: NotifyFinished
    /// </summary>
    public unsafe override void NotifyFinished(BmSDK.BmGame.RBMAIController FinishedCon, BmSDK.BmGame.RBMAIAction FinishedAction)
    {
        if (__name_NotifyFinished.Index == 0) __name_NotifyFinished = new("NotifyFinished");
        var funcManaged = this.FindFunction(__name_NotifyFinished, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinishedCon, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FinishedAction, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_VillainStolen;
    /// <summary>
    /// Function: VillainStolen
    /// </summary>
    public unsafe override void VillainStolen(BmSDK.BmGame.RBMAIController Stolen)
    {
        if (__name_VillainStolen.Index == 0) __name_VillainStolen = new("VillainStolen");
        var funcManaged = this.FindFunction(__name_VillainStolen, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Stolen, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetThoughts;
    /// <summary>
    /// Function: GetThoughts
    /// </summary>
    public unsafe override void GetThoughts(out BmSDK.TArray<BmSDK.Engine.Actor.FThought> ThoughtList)
    {
        if (__name_GetThoughts.Index == 0) __name_GetThoughts = new("GetThoughts");
        var funcManaged = this.FindFunction(__name_GetThoughts, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ThoughtList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor.FThought>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_AreAttackersActive;
    /// <summary>
    /// Function: AreAttackersActive
    /// </summary>
    public unsafe virtual bool AreAttackersActive()
    {
        if (__fn_AreAttackersActive?.IsValid != true) __fn_AreAttackersActive = this.FindFunction("AreAttackersActive", true);
        var funcManaged = __fn_AreAttackersActive;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_RemoveChild;
    /// <summary>
    /// Function: RemoveChild
    /// </summary>
    public unsafe override void RemoveChild(BmSDK.BmGame.RAlertEventCoordinatorBase RemAEC)
    {
        if (__name_RemoveChild.Index == 0) __name_RemoveChild = new("RemoveChild");
        var funcManaged = this.FindFunction(__name_RemoveChild, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RemAEC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreStreamOut;
    /// <summary>
    /// Function: PreStreamOut
    /// </summary>
    public unsafe override void PreStreamOut()
    {
        if (__name_PreStreamOut.Index == 0) __name_PreStreamOut = new("PreStreamOut");
        var funcManaged = this.FindFunction(__name_PreStreamOut, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetTargetPlayer;
    /// <summary>
    /// Function: SetTargetPlayer
    /// </summary>
    public unsafe virtual void SetTargetPlayer(BmSDK.BmGame.RPawnPlayer NewTargetPlayer)
    {
        if (__fn_SetTargetPlayer?.IsValid != true) __fn_SetTargetPlayer = this.FindFunction("SetTargetPlayer", true);
        var funcManaged = __fn_SetTargetPlayer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTargetPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostBeginPlay;
    /// <summary>
    /// Function: PostBeginPlay
    /// </summary>
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: TargetPlayer
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnPlayer TargetPlayer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayer>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    /// <summary>
    /// BoolProperty: bChasingFromSighting
    /// </summary>
    public unsafe bool bChasingFromSighting
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: bChaseTreeReady
    /// </summary>
    public unsafe bool bChaseTreeReady
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: bChaseTreeGood
    /// </summary>
    public unsafe bool bChaseTreeGood
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// BoolProperty: bChaseAfterGrenade
    /// </summary>
    public unsafe bool bChaseAfterGrenade
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 456); }
    }

    /// <summary>
    /// ObjectProperty: ChaseLocSearch
    /// </summary>
    public unsafe BmSDK.BmGame.RChaseLocationSearch ChaseLocSearch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RChaseLocationSearch>(Ptr + 460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 460); }
    }

    /// <summary>
    /// StructProperty: LastChaseStart
    /// </summary>
    public unsafe ref System.Numerics.Vector3 LastChaseStart
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 464);

    /// <summary>
    /// ArrayProperty: ChaseRootRequest
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RNavigationHandle> ChaseRootRequest
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RNavigationHandle>>(Ptr + 476); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 476); }
    }

    /// <summary>
    /// ObjectProperty: VentGrenadeTarget
    /// </summary>
    public unsafe BmSDK.BmGame.RTunnelFunnel VentGrenadeTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RTunnelFunnel>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }

    /// <summary>
    /// ArrayProperty: GrenVentSearch
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RMultiNavHandleWrapper> GrenVentSearch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RMultiNavHandleWrapper>>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }

    /// <summary>
    /// ObjectProperty: GrenadeCon
    /// </summary>
    public unsafe BmSDK.BmGame.RBMAIController GrenadeCon
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMAIController>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    /// <summary>
    /// ArrayProperty: OverLookFence
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RBMPathNode_FenceJumpProxy> OverLookFence
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RBMPathNode_FenceJumpProxy>>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// ArrayProperty: OverLookFencePos
    /// </summary>
    public unsafe BmSDK.TArray<System.Numerics.Vector3> OverLookFencePos
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.Numerics.Vector3>>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// ObjectProperty: EdgeSearch
    /// </summary>
    public unsafe BmSDK.BmGame.RAttackEdgeSearch EdgeSearch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAttackEdgeSearch>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// IntProperty: ThugEdgeSearchIndex
    /// </summary>
    public unsafe int ThugEdgeSearchIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }

    /// <summary>
    /// ArrayProperty: ThugEdgeSearch
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RMultiNavHandleWrapper> ThugEdgeSearch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RMultiNavHandleWrapper>>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// ObjectProperty: AEC_WatchAndWait
    /// </summary>
    public unsafe BmSDK.BmGame.RAEC_Attack_WatchAndWait AEC_WatchAndWait
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAEC_Attack_WatchAndWait>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    /// <summary>
    /// ObjectProperty: AEC_LadderChase
    /// </summary>
    public unsafe BmSDK.BmGame.RAEC_Attack_LadderChase AEC_LadderChase
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAEC_Attack_LadderChase>(Ptr + 556); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 556); }
    }

    /// <summary>
    /// FloatProperty: LastChaseEndTime
    /// </summary>
    public unsafe float LastChaseEndTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 560); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 560); }
    }
}
