#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.Engine;

/// <summary>
/// Class: CheatManager<br/>
/// (size = 76)
/// (flags = 134217906)
/// </summary>
public partial class CheatManager : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.CheatManager", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as CheatManager.
    /// </summary>
    public static CheatManager DefaultObject => (CheatManager)StaticClass().DefaultObject;

    internal CheatManager() { }

    /// <summary>
    /// Constructs a new CheatManager
    /// </summary>
    public CheatManager(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, CheatManager Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected CheatManager(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<CheatManager>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<CheatManager>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<CheatManager>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<CheatManager>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<CheatManager>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<CheatManager>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<CheatManager>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<CheatManager>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_DumpCoverStats;
    /// <summary>
    /// Function: DumpCoverStats
    /// </summary>
    public unsafe virtual void DumpCoverStats()
    {
        if (__fn_DumpCoverStats?.IsValid != true) __fn_DumpCoverStats = this.FindFunction("DumpCoverStats", true);
        var funcManaged = __fn_DumpCoverStats;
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

    private static BmSDK.Function __fn_ToggleAILogging;
    /// <summary>
    /// Function: ToggleAILogging
    /// </summary>
    public unsafe virtual void ToggleAILogging()
    {
        if (__fn_ToggleAILogging?.IsValid != true) __fn_ToggleAILogging = this.FindFunction("ToggleAILogging", true);
        var funcManaged = __fn_ToggleAILogging;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PrintNavMeshObstacles;
    /// <summary>
    /// Function: PrintNavMeshObstacles
    /// </summary>
    public unsafe virtual void PrintNavMeshObstacles()
    {
        if (__fn_PrintNavMeshObstacles?.IsValid != true) __fn_PrintNavMeshObstacles = this.FindFunction("PrintNavMeshObstacles", true);
        var funcManaged = __fn_PrintNavMeshObstacles;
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

    private static BmSDK.Function __fn_NavMeshVerification;
    /// <summary>
    /// Function: NavMeshVerification
    /// </summary>
    public unsafe virtual void NavMeshVerification(float interval = default)
    {
        if (__fn_NavMeshVerification?.IsValid != true) __fn_NavMeshVerification = this.FindFunction("NavMeshVerification", true);
        var funcManaged = __fn_NavMeshVerification;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(interval, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawUnsupportingEdges;
    /// <summary>
    /// Function: DrawUnsupportingEdges
    /// </summary>
    public unsafe virtual void DrawUnsupportingEdges(BmSDK.FString PawnClassName)
    {
        if (__fn_DrawUnsupportingEdges?.IsValid != true) __fn_DrawUnsupportingEdges = this.FindFunction("DrawUnsupportingEdges", true);
        var funcManaged = __fn_DrawUnsupportingEdges;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PawnClassName, paramsPtr + 0);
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

    private static BmSDK.Function __fn_VerifyNavMeshObjects;
    /// <summary>
    /// Function: VerifyNavMeshObjects
    /// </summary>
    public unsafe virtual void VerifyNavMeshObjects()
    {
        if (__fn_VerifyNavMeshObjects?.IsValid != true) __fn_VerifyNavMeshObjects = this.FindFunction("VerifyNavMeshObjects", true);
        var funcManaged = __fn_VerifyNavMeshObjects;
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

    private static BmSDK.Function __fn_LogParticleActivateSystemCalls;
    /// <summary>
    /// Function: LogParticleActivateSystemCalls
    /// </summary>
    public unsafe virtual void LogParticleActivateSystemCalls(bool bShouldLog)
    {
        if (__fn_LogParticleActivateSystemCalls?.IsValid != true) __fn_LogParticleActivateSystemCalls = this.FindFunction("LogParticleActivateSystemCalls", true);
        var funcManaged = __fn_LogParticleActivateSystemCalls;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShouldLog, paramsPtr + 0);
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

    private static BmSDK.Function __fn_LogPlaySoundCalls;
    /// <summary>
    /// Function: LogPlaySoundCalls
    /// </summary>
    public unsafe virtual void LogPlaySoundCalls(bool bShouldLog)
    {
        if (__fn_LogPlaySoundCalls?.IsValid != true) __fn_LogPlaySoundCalls = this.FindFunction("LogPlaySoundCalls", true);
        var funcManaged = __fn_LogPlaySoundCalls;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShouldLog, paramsPtr + 0);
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

    private static BmSDK.FName __name_InitCheatManager;
    /// <summary>
    /// Function: InitCheatManager
    /// </summary>
    public unsafe virtual void InitCheatManager()
    {
        if (__name_InitCheatManager.Index == 0) __name_InitCheatManager = new("InitCheatManager");
        var funcManaged = this.FindFunction(__name_InitCheatManager, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_VerbosePathDebug;
    /// <summary>
    /// Function: VerbosePathDebug
    /// </summary>
    public unsafe virtual void VerbosePathDebug()
    {
        if (__fn_VerbosePathDebug?.IsValid != true) __fn_VerbosePathDebug = this.FindFunction("VerbosePathDebug", true);
        var funcManaged = __fn_VerbosePathDebug;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestNavMeshPath;
    /// <summary>
    /// Function: TestNavMeshPath
    /// </summary>
    public unsafe virtual void TestNavMeshPath(bool bDrawPath = default)
    {
        if (__fn_TestNavMeshPath?.IsValid != true) __fn_TestNavMeshPath = this.FindFunction("TestNavMeshPath", true);
        var funcManaged = __fn_TestNavMeshPath;
        byte* paramsPtr = stackalloc byte[68];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDrawPath, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CE;
    /// <summary>
    /// Function: CE
    /// </summary>
    public unsafe virtual void CE(BmSDK.FName EventName = default)
    {
        if (__fn_CE?.IsValid != true) __fn_CE = this.FindFunction("CE", true);
        var funcManaged = __fn_CE;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CauseEvent;
    /// <summary>
    /// Function: CauseEvent
    /// </summary>
    public unsafe virtual void CauseEvent(BmSDK.FName EventName = default)
    {
        if (__fn_CauseEvent?.IsValid != true) __fn_CauseEvent = this.FindFunction("CauseEvent", true);
        var funcManaged = __fn_CauseEvent;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Online;
    /// <summary>
    /// Function: Online
    /// </summary>
    public unsafe virtual void Online(int Command, int Parameter = default)
    {
        if (__fn_Online?.IsValid != true) __fn_Online = this.FindFunction("Online", true);
        var funcManaged = __fn_Online;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Command, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Parameter, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetOnlineDebugLevel;
    /// <summary>
    /// Function: SetOnlineDebugLevel
    /// </summary>
    public unsafe virtual void SetOnlineDebugLevel(int DebugLevel)
    {
        if (__fn_SetOnlineDebugLevel?.IsValid != true) __fn_SetOnlineDebugLevel = this.FindFunction("SetOnlineDebugLevel", true);
        var funcManaged = __fn_SetOnlineDebugLevel;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DebugLevel, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpOnlineSessionState;
    /// <summary>
    /// Function: DumpOnlineSessionState
    /// </summary>
    public unsafe virtual void DumpOnlineSessionState()
    {
        if (__fn_DumpOnlineSessionState?.IsValid != true) __fn_DumpOnlineSessionState = this.FindFunction("DumpOnlineSessionState", true);
        var funcManaged = __fn_DumpOnlineSessionState;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TestLevel;
    /// <summary>
    /// Function: TestLevel
    /// </summary>
    public unsafe virtual void TestLevel()
    {
        if (__fn_TestLevel?.IsValid != true) __fn_TestLevel = this.FindFunction("TestLevel", true);
        var funcManaged = __fn_TestLevel;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EnableDebugCamera;
    /// <summary>
    /// Function: EnableDebugCamera
    /// </summary>
    public unsafe virtual void EnableDebugCamera()
    {
        if (__name_EnableDebugCamera.Index == 0) __name_EnableDebugCamera = new("EnableDebugCamera");
        var funcManaged = this.FindFunction(__name_EnableDebugCamera, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ToggleDebugCamera;
    /// <summary>
    /// Function: ToggleDebugCamera
    /// </summary>
    public unsafe virtual void ToggleDebugCamera(bool bDestroy = default)
    {
        if (__fn_ToggleDebugCamera?.IsValid != true) __fn_ToggleDebugCamera = this.FindFunction("ToggleDebugCamera", true);
        var funcManaged = __fn_ToggleDebugCamera;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDestroy, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StreamLevelOut;
    /// <summary>
    /// Function: StreamLevelOut
    /// </summary>
    public unsafe virtual void StreamLevelOut(BmSDK.FName PackageName)
    {
        if (__fn_StreamLevelOut?.IsValid != true) __fn_StreamLevelOut = this.FindFunction("StreamLevelOut", true);
        var funcManaged = __fn_StreamLevelOut;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PackageName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnlyLoadLevel;
    /// <summary>
    /// Function: OnlyLoadLevel
    /// </summary>
    public unsafe virtual void OnlyLoadLevel(BmSDK.FName PackageName)
    {
        if (__fn_OnlyLoadLevel?.IsValid != true) __fn_OnlyLoadLevel = this.FindFunction("OnlyLoadLevel", true);
        var funcManaged = __fn_OnlyLoadLevel;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PackageName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StreamLevelIn;
    /// <summary>
    /// Function: StreamLevelIn
    /// </summary>
    public unsafe virtual void StreamLevelIn(BmSDK.FName PackageName)
    {
        if (__fn_StreamLevelIn?.IsValid != true) __fn_StreamLevelIn = this.FindFunction("StreamLevelIn", true);
        var funcManaged = __fn_StreamLevelIn;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PackageName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetLevelStreamingStatus;
    /// <summary>
    /// Function: SetLevelStreamingStatus
    /// </summary>
    public unsafe virtual void SetLevelStreamingStatus(BmSDK.FName PackageName, bool bShouldBeLoaded, bool bShouldBeVisible)
    {
        if (__fn_SetLevelStreamingStatus?.IsValid != true) __fn_SetLevelStreamingStatus = this.FindFunction("SetLevelStreamingStatus", true);
        var funcManaged = __fn_SetLevelStreamingStatus;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PackageName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShouldBeLoaded, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bShouldBeVisible, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AllWeapons;
    /// <summary>
    /// Function: AllWeapons
    /// </summary>
    public unsafe virtual void AllWeapons()
    {
        if (__name_AllWeapons.Index == 0) __name_AllWeapons = new("AllWeapons");
        var funcManaged = this.FindFunction(__name_AllWeapons, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ViewActor;
    /// <summary>
    /// Function: ViewActor
    /// </summary>
    public unsafe virtual void ViewActor(BmSDK.FName actorName)
    {
        if (__fn_ViewActor?.IsValid != true) __fn_ViewActor = this.FindFunction("ViewActor", true);
        var funcManaged = __fn_ViewActor;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(actorName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ViewPlayer;
    /// <summary>
    /// Function: ViewPlayer
    /// </summary>
    public unsafe virtual void ViewPlayer(BmSDK.FString S)
    {
        if (__fn_ViewPlayer?.IsValid != true) __fn_ViewPlayer = this.FindFunction("ViewPlayer", true);
        var funcManaged = __fn_ViewPlayer;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(S, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ViewSelf;
    /// <summary>
    /// Function: ViewSelf
    /// </summary>
    public unsafe virtual void ViewSelf(bool bQuiet = default)
    {
        if (__fn_ViewSelf?.IsValid != true) __fn_ViewSelf = this.FindFunction("ViewSelf", true);
        var funcManaged = __fn_ViewSelf;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bQuiet, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RememberSpot;
    /// <summary>
    /// Function: RememberSpot
    /// </summary>
    public unsafe virtual void RememberSpot()
    {
        if (__fn_RememberSpot?.IsValid != true) __fn_RememberSpot = this.FindFunction("RememberSpot", true);
        var funcManaged = __fn_RememberSpot;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FractureAllMeshesToMaximizeMemoryUsage;
    /// <summary>
    /// Function: FractureAllMeshesToMaximizeMemoryUsage
    /// </summary>
    public unsafe virtual void FractureAllMeshesToMaximizeMemoryUsage()
    {
        if (__fn_FractureAllMeshesToMaximizeMemoryUsage?.IsValid != true) __fn_FractureAllMeshesToMaximizeMemoryUsage = this.FindFunction("FractureAllMeshesToMaximizeMemoryUsage", true);
        var funcManaged = __fn_FractureAllMeshesToMaximizeMemoryUsage;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FractureAllMeshes;
    /// <summary>
    /// Function: FractureAllMeshes
    /// </summary>
    public unsafe virtual void FractureAllMeshes()
    {
        if (__fn_FractureAllMeshes?.IsValid != true) __fn_FractureAllMeshes = this.FindFunction("FractureAllMeshes", true);
        var funcManaged = __fn_FractureAllMeshes;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DestroyFractures;
    /// <summary>
    /// Function: DestroyFractures
    /// </summary>
    public unsafe virtual void DestroyFractures(float Radius = default)
    {
        if (__fn_DestroyFractures?.IsValid != true) __fn_DestroyFractures = this.FindFunction("DestroyFractures", true);
        var funcManaged = __fn_DestroyFractures;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Radius, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayersOnly;
    /// <summary>
    /// Function: PlayersOnly
    /// </summary>
    public unsafe virtual void PlayersOnly()
    {
        if (__fn_PlayersOnly?.IsValid != true) __fn_PlayersOnly = this.FindFunction("PlayersOnly", true);
        var funcManaged = __fn_PlayersOnly;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GiveWeapon;
    /// <summary>
    /// Function: GiveWeapon
    /// </summary>
    public unsafe virtual BmSDK.Engine.Weapon GiveWeapon(BmSDK.FString WeaponClassStr)
    {
        if (__fn_GiveWeapon?.IsValid != true) __fn_GiveWeapon = this.FindFunction("GiveWeapon", true);
        var funcManaged = __fn_GiveWeapon;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponClassStr, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Weapon>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_Summon;
    /// <summary>
    /// Function: Summon
    /// </summary>
    public unsafe virtual void Summon(BmSDK.FString ClassName)
    {
        if (__fn_Summon?.IsValid != true) __fn_Summon = this.FindFunction("Summon", true);
        var funcManaged = __fn_Summon;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ClassName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillPawns;
    /// <summary>
    /// Function: KillPawns
    /// </summary>
    public unsafe virtual void KillPawns()
    {
        if (__fn_KillPawns?.IsValid != true) __fn_KillPawns = this.FindFunction("KillPawns", true);
        var funcManaged = __fn_KillPawns;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillAllPawns;
    /// <summary>
    /// Function: KillAllPawns
    /// </summary>
    public unsafe virtual void KillAllPawns(BmSDK.Class aClass)
    {
        if (__fn_KillAllPawns?.IsValid != true) __fn_KillAllPawns = this.FindFunction("KillAllPawns", true);
        var funcManaged = __fn_KillAllPawns;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(aClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillAll;
    /// <summary>
    /// Function: KillAll
    /// </summary>
    public unsafe virtual void KillAll(BmSDK.Class aClass)
    {
        if (__fn_KillAll?.IsValid != true) __fn_KillAll = this.FindFunction("KillAll", true);
        var funcManaged = __fn_KillAll;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(aClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSpeed;
    /// <summary>
    /// Function: SetSpeed
    /// </summary>
    public unsafe virtual void SetSpeed(float F)
    {
        if (__fn_SetSpeed?.IsValid != true) __fn_SetSpeed = this.FindFunction("SetSpeed", true);
        var funcManaged = __fn_SetSpeed;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(F, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetGravity;
    /// <summary>
    /// Function: SetGravity
    /// </summary>
    public unsafe virtual void SetGravity(float F)
    {
        if (__fn_SetGravity?.IsValid != true) __fn_SetGravity = this.FindFunction("SetGravity", true);
        var funcManaged = __fn_SetGravity;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(F, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetJumpZ;
    /// <summary>
    /// Function: SetJumpZ
    /// </summary>
    public unsafe virtual void SetJumpZ(float F)
    {
        if (__fn_SetJumpZ?.IsValid != true) __fn_SetJumpZ = this.FindFunction("SetJumpZ", true);
        var funcManaged = __fn_SetJumpZ;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(F, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Slomo;
    /// <summary>
    /// Function: Slomo
    /// </summary>
    public unsafe virtual void Slomo(float T)
    {
        if (__name_Slomo.Index == 0) __name_Slomo = new("Slomo");
        var funcManaged = this.FindFunction(__name_Slomo, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(T, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_God;
    /// <summary>
    /// Function: God
    /// </summary>
    public unsafe virtual void God()
    {
        if (__fn_God?.IsValid != true) __fn_God = this.FindFunction("God", true);
        var funcManaged = __fn_God;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AllAmmo;
    /// <summary>
    /// Function: AllAmmo
    /// </summary>
    public unsafe virtual void AllAmmo()
    {
        if (__name_AllAmmo.Index == 0) __name_AllAmmo = new("AllAmmo");
        var funcManaged = this.FindFunction(__name_AllAmmo, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Ghost;
    /// <summary>
    /// Function: Ghost
    /// </summary>
    public unsafe virtual void Ghost()
    {
        if (__fn_Ghost?.IsValid != true) __fn_Ghost = this.FindFunction("Ghost", true);
        var funcManaged = __fn_Ghost;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Walk;
    /// <summary>
    /// Function: Walk
    /// </summary>
    public unsafe virtual void Walk()
    {
        if (__fn_Walk?.IsValid != true) __fn_Walk = this.FindFunction("Walk", true);
        var funcManaged = __fn_Walk;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Fly;
    /// <summary>
    /// Function: Fly
    /// </summary>
    public unsafe virtual void Fly()
    {
        if (__fn_Fly?.IsValid != true) __fn_Fly = this.FindFunction("Fly", true);
        var funcManaged = __fn_Fly;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Amphibious;
    /// <summary>
    /// Function: Amphibious
    /// </summary>
    public unsafe virtual void Amphibious()
    {
        if (__fn_Amphibious?.IsValid != true) __fn_Amphibious = this.FindFunction("Amphibious", true);
        var funcManaged = __fn_Amphibious;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EndPath;
    /// <summary>
    /// Function: EndPath
    /// </summary>
    public unsafe virtual void EndPath()
    {
        if (__name_EndPath.Index == 0) __name_EndPath = new("EndPath");
        var funcManaged = this.FindFunction(__name_EndPath, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChangeSize;
    /// <summary>
    /// Function: ChangeSize
    /// </summary>
    public unsafe virtual void ChangeSize(float F)
    {
        if (__fn_ChangeSize?.IsValid != true) __fn_ChangeSize = this.FindFunction("ChangeSize", true);
        var funcManaged = __fn_ChangeSize;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(F, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Teleport;
    /// <summary>
    /// Function: Teleport
    /// </summary>
    public unsafe virtual void Teleport()
    {
        if (__name_Teleport.Index == 0) __name_Teleport = new("Teleport");
        var funcManaged = this.FindFunction(__name_Teleport, false);
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KillViewedActor;
    /// <summary>
    /// Function: KillViewedActor
    /// </summary>
    public unsafe virtual void KillViewedActor()
    {
        if (__fn_KillViewedActor?.IsValid != true) __fn_KillViewedActor = this.FindFunction("KillViewedActor", true);
        var funcManaged = __fn_KillViewedActor;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_WriteToLog;
    /// <summary>
    /// Function: WriteToLog
    /// </summary>
    public unsafe virtual void WriteToLog(BmSDK.FString Param)
    {
        if (__fn_WriteToLog?.IsValid != true) __fn_WriteToLog = this.FindFunction("WriteToLog", true);
        var funcManaged = __fn_WriteToLog;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Param, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FreezeFrame;
    /// <summary>
    /// Function: FreezeFrame
    /// </summary>
    public unsafe virtual void FreezeFrame(float Delay)
    {
        if (__fn_FreezeFrame?.IsValid != true) __fn_FreezeFrame = this.FindFunction("FreezeFrame", true);
        var funcManaged = __fn_FreezeFrame;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Delay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ListDynamicActors;
    /// <summary>
    /// Function: ListDynamicActors
    /// </summary>
    public unsafe virtual void ListDynamicActors()
    {
        if (__name_ListDynamicActors.Index == 0) __name_ListDynamicActors = new("ListDynamicActors");
        var funcManaged = this.FindFunction(__name_ListDynamicActors, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugPause;
    /// <summary>
    /// Function: DebugPause
    /// </summary>
    public unsafe virtual void DebugPause()
    {
        if (__fn_DebugPause?.IsValid != true) __fn_DebugPause = this.FindFunction("DebugPause", true);
        var funcManaged = __fn_DebugPause;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DebugAI;
    /// <summary>
    /// Function: DebugAI
    /// </summary>
    public unsafe virtual void DebugAI(BmSDK.FName Category = default)
    {
        if (__name_DebugAI.Index == 0) __name_DebugAI = new("DebugAI");
        var funcManaged = this.FindFunction(__name_DebugAI, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Category, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: DebugCameraControllerRef
    /// </summary>
    public unsafe BmSDK.Engine.DebugCameraController DebugCameraControllerRef
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.DebugCameraController>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }

    /// <summary>
    /// ClassProperty: DebugCameraControllerClass
    /// </summary>
    public unsafe BmSDK.Class DebugCameraControllerClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 48); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }
    }

    /// <summary>
    /// StrProperty: ViewingFrom
    /// </summary>
    public unsafe BmSDK.FString ViewingFrom
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 52); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 52); }
    }

    /// <summary>
    /// StrProperty: OwnCamera
    /// </summary>
    public unsafe BmSDK.FString OwnCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 64); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 64); }
    }
}
