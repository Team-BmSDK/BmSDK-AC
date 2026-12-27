namespace BmSDK.Engine;

/// <summary>
/// Object within playercontroller that manages "cheat" commands only spawned in single player mode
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
    /// debug command which prints out stats about memory usage by covernodes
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
    /// toggles AI logging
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
    /// debug command, prints all active navmesh obstaces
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
    /// enables a timer to do periodic navmesh verification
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
    /// debug command, will draw all edges that are not supported for the passed pawn class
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
    /// debug command, verifies that all path objects and path obstacls are valid (E.G.) that they haven't been deleted, but left registered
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
    /// This will have all ActivateSystem function calls emit a warnf so you can see that name of the particlesystem being played.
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
    /// This will have all PlaySound function calls emit a warnf so you can see that name of the soundcue being played.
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
    /// This is not an actor, so we need a stand in for PostBeginPlay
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
    /// tries to path from the player's current position to the position the player is looking at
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
    /// Changes the OS specific logging level
    /// </summary>
    /// <param name="DebugLevel">
    /// the new debug level to use
    /// </param>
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
    /// Logs the current session state for the game type and online layer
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
    /// Switch controller to debug camera without locking gameplay and with locking local player controller input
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
    /// Toggle between debug camera/player camera without locking gameplay and with locking local player controller input.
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
    /// streaming level debugging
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
    /// Give player all available weapons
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
    /// remember spot for path testing (display path using ShowDebug)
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
    /// This will break all Fractured meshes in the map in a way to maximize memory usage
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
    /// Util for ensuring at least one piece is broken of each FSM in level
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
    /// Util for fracturing meshes within an area of the player.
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
    /// Give a specified weapon to the Pawn.
    /// <br/>If weapon is not carried by player, then it is created. Weapon given is returned as the function's return parmater.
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
    /// Kill non-player pawns and their controllers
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
    /// Sets maximum ammo on all weapons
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
    public unsafe virtual void Ghost()
    {
        if (__fn_Ghost?.IsValid != true) __fn_Ghost = this.FindFunction("Ghost", true);
        var funcManaged = __fn_Ghost;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Walk;
    public unsafe virtual void Walk()
    {
        if (__fn_Walk?.IsValid != true) __fn_Walk = this.FindFunction("Walk", true);
        var funcManaged = __fn_Walk;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Fly;
    public unsafe virtual void Fly()
    {
        if (__fn_Fly?.IsValid != true) __fn_Fly = this.FindFunction("Fly", true);
        var funcManaged = __fn_Fly;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Amphibious;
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
    /// Stop interpolation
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
    /// Scale the player's size to be F * default size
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
    /// Teleport to surface player is looking at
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
    public unsafe virtual void KillViewedActor()
    {
        if (__fn_KillViewedActor?.IsValid != true) __fn_KillViewedActor = this.FindFunction("KillViewedActor", true);
        var funcManaged = __fn_KillViewedActor;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_WriteToLog;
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
    /// Dumps the pause state of the game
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
    /// Debug camera - used to have independent camera without stopping gameplay
    /// </summary>
    public unsafe BmSDK.Engine.DebugCameraController DebugCameraControllerRef
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.DebugCameraController>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }

    public unsafe BmSDK.Class DebugCameraControllerClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 48); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }
    }

    public unsafe BmSDK.FString ViewingFrom
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 52); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 52); }
    }

    public unsafe BmSDK.FString OwnCamera
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 64); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 64); }
    }
}
