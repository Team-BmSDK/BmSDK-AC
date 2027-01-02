namespace BmSDK.Engine;

/// <summary>
/// The GameInfo defines the game being played: the game rules, scoring, what actors are allowed to exist in this game type, and who may enter the game. While the GameInfo class is the public interface, much of this functionality is delegated to several classes to allow easy modification of specific game components. These classes include GameInfo, AccessControl, Mutator, and BroadcastHandler. A GameInfo actor is instantiated when the level is initialized for gameplay (in C++ UGameEngine::LoadMap() ). The class of this GameInfo actor is determined by (in order) either the URL ?game=xxx, or the DefaultGame entry in the game's .ini file (in the Engine.Engine section), unless its a network game in which case the DefaultServerGame entry is used. The GameType used can be overridden in the GameInfo script event SetGameType(), called on the game class picked by the above process.
/// </summary>
public partial class GameInfo : BmSDK.Engine.Info, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.GameInfo", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as GameInfo.
    /// </summary>
    public static GameInfo DefaultObject => (GameInfo)StaticClass().DefaultObject;

    internal GameInfo() { }

    /// <summary>
    /// Constructs a new GameInfo
    /// </summary>
    public GameInfo(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected GameInfo(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameInfo>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameInfo>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameInfo>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameInfo>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameInfo>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameInfo>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameInfo>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameInfo>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_OnEngineHasLoaded;
    /// <summary>
    /// Notifies the game code that the engine has finished loading. This function will only be called one time only.
    /// </summary>
    public unsafe virtual void OnEngineHasLoaded()
    {
        if (__name_OnEngineHasLoaded.Index == 0) __name_OnEngineHasLoaded = new("OnEngineHasLoaded");
        var funcManaged = this.FindFunction(__name_OnEngineHasLoaded, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetGameTimePlayed;
    public unsafe virtual float GetGameTimePlayed()
    {
        if (__name_GetGameTimePlayed.Index == 0) __name_GetGameTimePlayed = new("GetGameTimePlayed");
        var funcManaged = this.FindFunction(__name_GetGameTimePlayed, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OnServerCreateComplete;
    /// <summary>
    /// Notifies us of the game being registered successfully or not
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session that was created
    /// </param>
    /// <param name="bWasSuccessful">
    /// flag telling us whether it worked or not
    /// </param>
    public unsafe virtual void OnServerCreateComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__fn_OnServerCreateComplete?.IsValid != true) __fn_OnServerCreateComplete = this.FindFunction("OnServerCreateComplete", true);
        var funcManaged = __fn_OnServerCreateComplete;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterServer;
    /// <summary>
    /// Registers the dedicated server with the online service
    /// </summary>
    public unsafe virtual void RegisterServer()
    {
        if (__fn_RegisterServer?.IsValid != true) __fn_RegisterServer = this.FindFunction("RegisterServer", true);
        var funcManaged = __fn_RegisterServer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoginChange;
    /// <summary>
    /// Used to tell the game when the autologin has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// ignored
    /// </param>
    public unsafe virtual void OnLoginChange(byte LocalUserNum)
    {
        if (__fn_OnLoginChange?.IsValid != true) __fn_OnLoginChange = this.FindFunction("OnLoginChange", true);
        var funcManaged = __fn_OnLoginChange;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoginFailed;
    /// <summary>
    /// Called if the autologin fails
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="ErrorCode">
    /// the async error code that occurred
    /// </param>
    public unsafe virtual void OnLoginFailed(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineServerConnectionStatus ErrorCode)
    {
        if (__fn_OnLoginFailed?.IsValid != true) __fn_OnLoginFailed = this.FindFunction("OnLoginFailed", true);
        var funcManaged = __fn_OnLoginFailed;
        byte* paramsPtr = stackalloc byte[2];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ErrorCode, paramsPtr + 1);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearAutoLoginDelegates;
    /// <summary>
    /// Clears the login delegates once the login process has passed or failed
    /// </summary>
    public unsafe virtual void ClearAutoLoginDelegates()
    {
        if (__fn_ClearAutoLoginDelegates?.IsValid != true) __fn_ClearAutoLoginDelegates = this.FindFunction("ClearAutoLoginDelegates", true);
        var funcManaged = __fn_ClearAutoLoginDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MatineeCancelled;
    /// <summary>
    /// Called when this PC is in cinematic mode, and its matinee is cancelled by the user.
    /// </summary>
    public unsafe virtual void MatineeCancelled()
    {
        if (__name_MatineeCancelled.Index == 0) __name_MatineeCancelled = new("MatineeCancelled");
        var funcManaged = this.FindFunction(__name_MatineeCancelled, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RecalculateSkillRating;
    /// <summary>
    /// Used by the game type to update the advertised skill for this game
    /// </summary>
    public unsafe virtual void RecalculateSkillRating()
    {
        if (__name_RecalculateSkillRating.Index == 0) __name_RecalculateSkillRating = new("RecalculateSkillRating");
        var funcManaged = this.FindFunction(__name_RecalculateSkillRating, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyArbitratedMatchEnd;
    /// <summary>
    /// Tells all clients to disconnect and then goes to the menu
    /// </summary>
    public unsafe virtual void NotifyArbitratedMatchEnd()
    {
        if (__fn_NotifyArbitratedMatchEnd?.IsValid != true) __fn_NotifyArbitratedMatchEnd = this.FindFunction("NotifyArbitratedMatchEnd", true);
        var funcManaged = __fn_NotifyArbitratedMatchEnd;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_MatchIsInProgress;
    public unsafe virtual bool MatchIsInProgress()
    {
        if (__name_MatchIsInProgress.Index == 0) __name_MatchIsInProgress = new("MatchIsInProgress");
        var funcManaged = this.FindFunction(__name_MatchIsInProgress, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ArbitrationRegistrationComplete;
    /// <summary>
    /// Empty implementation of the code that handles the callback for completion
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// whether the call worked or not
    /// </param>
    public unsafe virtual void ArbitrationRegistrationComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_ArbitrationRegistrationComplete.Index == 0) __name_ArbitrationRegistrationComplete = new("ArbitrationRegistrationComplete");
        var funcManaged = this.FindFunction(__name_ArbitrationRegistrationComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RegisterServerForArbitration;
    /// <summary>
    /// Empty implementation of the code that registers the server for arbitration
    /// </summary>
    public unsafe virtual void RegisterServerForArbitration()
    {
        if (__name_RegisterServerForArbitration.Index == 0) __name_RegisterServerForArbitration = new("RegisterServerForArbitration");
        var funcManaged = this.FindFunction(__name_RegisterServerForArbitration, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartArbitratedMatch;
    /// <summary>
    /// Empty implementation of the code that starts an arbitrated match
    /// </summary>
    public unsafe virtual void StartArbitratedMatch()
    {
        if (__name_StartArbitratedMatch.Index == 0) __name_StartArbitratedMatch = new("StartArbitratedMatch");
        var funcManaged = this.FindFunction(__name_StartArbitratedMatch, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartArbitrationRegistration;
    /// <summary>
    /// Empty implementation of the code that kicks off async registration
    /// </summary>
    public unsafe virtual void StartArbitrationRegistration()
    {
        if (__name_StartArbitrationRegistration.Index == 0) __name_StartArbitrationRegistration = new("StartArbitrationRegistration");
        var funcManaged = this.FindFunction(__name_StartArbitrationRegistration, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ProcessClientRegistrationCompletion;
    /// <summary>
    /// This is a base (empty) implementation of the completion notification
    /// </summary>
    /// <param name="PC">
    /// the player controller to mark as done
    /// </param>
    /// <param name="bWasSuccessful">
    /// whether the PC was able to register for arbitration or not
    /// </param>
    public unsafe virtual void ProcessClientRegistrationCompletion(BmSDK.Engine.PlayerController PC, bool bWasSuccessful)
    {
        if (__name_ProcessClientRegistrationCompletion.Index == 0) __name_ProcessClientRegistrationCompletion = new("ProcessClientRegistrationCompletion");
        var funcManaged = this.FindFunction(__name_ProcessClientRegistrationCompletion, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateGameSettingsCounts;
    /// <summary>
    /// Updates the online subsystem's information for player counts so that LAN matches can show the correct player counts
    /// </summary>
    public unsafe virtual void UpdateGameSettingsCounts()
    {
        if (__fn_UpdateGameSettingsCounts?.IsValid != true) __fn_UpdateGameSettingsCounts = this.FindFunction("UpdateGameSettingsCounts", true);
        var funcManaged = __fn_UpdateGameSettingsCounts;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSeamlessTravelViewTarget;
    public unsafe virtual void SetSeamlessTravelViewTarget(BmSDK.Engine.PlayerController PC)
    {
        if (__fn_SetSeamlessTravelViewTarget?.IsValid != true) __fn_SetSeamlessTravelViewTarget = this.FindFunction("SetSeamlessTravelViewTarget", true);
        var funcManaged = __fn_SetSeamlessTravelViewTarget;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HandleSeamlessTravelPlayer;
    /// <summary>
    /// handles reinitializing players that remained through a seamless level transition called from C++ for players that finished loading after the server
    /// </summary>
    /// <param name="C">
    /// the Controller to handle
    /// </param>
    public unsafe virtual void HandleSeamlessTravelPlayer(out BmSDK.Engine.Controller C)
    {
        if (__name_HandleSeamlessTravelPlayer.Index == 0) __name_HandleSeamlessTravelPlayer = new("HandleSeamlessTravelPlayer");
        var funcManaged = this.FindFunction(__name_HandleSeamlessTravelPlayer, false);
        byte* paramsPtr = stackalloc byte[32];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out C);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        C = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Controller>(paramsPtr + 0);
        return;
    }

    private static BmSDK.FName __name_UpdateGameSettings;
    /// <summary>
    /// Used to update any changes in game settings that need to be published to players that are searching for games
    /// </summary>
    public unsafe virtual void UpdateGameSettings()
    {
        if (__name_UpdateGameSettings.Index == 0) __name_UpdateGameSettings = new("UpdateGameSettings");
        var funcManaged = this.FindFunction(__name_UpdateGameSettings, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PostSeamlessTravel;
    /// <summary>
    /// called after a seamless level transition has been completed on the *new* GameInfo used to reinitialize players already in the game as they won't have *Login() called on them
    /// </summary>
    public unsafe virtual void PostSeamlessTravel()
    {
        if (__fn_PostSeamlessTravel?.IsValid != true) __fn_PostSeamlessTravel = this.FindFunction("PostSeamlessTravel", true);
        var funcManaged = __fn_PostSeamlessTravel;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwapPlayerControllers;
    /// <summary>
    /// used to swap a viewport/connection's PlayerControllers when seamless travelling and the new gametype's controller class is different than the previous
    /// <br/>includes network handling
    /// </summary>
    /// <param name="OldPC">
    /// the old PC that should be discarded
    /// </param>
    /// <param name="NewPC">
    /// the new PC that should be used for the player
    /// </param>
    public unsafe virtual void SwapPlayerControllers(BmSDK.Engine.PlayerController OldPC, BmSDK.Engine.PlayerController NewPC)
    {
        if (__fn_SwapPlayerControllers?.IsValid != true) __fn_SwapPlayerControllers = this.FindFunction("SwapPlayerControllers", true);
        var funcManaged = __fn_SwapPlayerControllers;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OldPC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPC, paramsPtr + 4);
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

    private static BmSDK.Function __fn_GetSeamlessTravelActorList;
    /// <summary>
    /// called on server during seamless level transitions to get the list of Actors that should be moved into the new level PlayerControllers, Role &lt; ROLE_Authority Actors, and any non-Actors that are inside an Actor that is in the list (i.e. Object.Outer == Actor in the list)
    /// <br/>are all autmoatically moved regardless of whether they're included here
    /// <br/>only dynamic (!bStatic and !bNoDelete) actors in the PersistentLevel may be moved (this includes all actors spawned during gameplay) this is called for both parts of the transition because actors might change while in the middle (e.g. players might join or leave the game)
    /// <br/>See: also PlayerController::GetSeamlessTravelActorList() (the function that's called on clients)
    /// </summary>
    /// <param name="bToEntry">
    /// true if we are going from old level -&gt; entry, false if we are going from entry -&gt; new level
    /// </param>
    /// <param name="ActorList">
    /// (out) list of actors to maintain
    /// </param>
    public unsafe virtual void GetSeamlessTravelActorList(bool bToEntry, out BmSDK.TArray<BmSDK.Engine.Actor> ActorList)
    {
        if (__fn_GetSeamlessTravelActorList?.IsValid != true) __fn_GetSeamlessTravelActorList = this.FindFunction("GetSeamlessTravelActorList", true);
        var funcManaged = __fn_GetSeamlessTravelActorList;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bToEntry, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ActorList = BmSDK.TArray<BmSDK.Engine.Actor>.TakeResult(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_OverridePRI;
    /// <summary>
    /// override as needed properties of NewPRI with properties from OldPRI which were assigned during the login process
    /// </summary>
    public unsafe virtual void OverridePRI(BmSDK.Engine.PlayerController PC, BmSDK.Engine.PlayerReplicationInfo OldPRI)
    {
        if (__fn_OverridePRI?.IsValid != true) __fn_OverridePRI = this.FindFunction("OverridePRI", true);
        var funcManaged = __fn_OverridePRI;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OldPRI, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindInactivePRI;
    /// <summary>
    /// returns the PRI associated with this re-entering player
    /// </summary>
    public unsafe virtual bool FindInactivePRI(BmSDK.Engine.PlayerController PC)
    {
        if (__fn_FindInactivePRI?.IsValid != true) __fn_FindInactivePRI = this.FindFunction("FindInactivePRI", true);
        var funcManaged = __fn_FindInactivePRI;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_AddInactivePRI;
    /// <summary>
    /// Add PRI to the inactive list, remove from the active list
    /// </summary>
    public unsafe virtual void AddInactivePRI(BmSDK.Engine.PlayerReplicationInfo PRI, BmSDK.Engine.PlayerController PC)
    {
        if (__fn_AddInactivePRI?.IsValid != true) __fn_AddInactivePRI = this.FindFunction("AddInactivePRI", true);
        var funcManaged = __fn_AddInactivePRI;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PRI, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostCommitMapChange;
    /// <summary>
    /// Called from C++'s CommitMapChange after unloading previous level and loading new level+sublevels
    /// </summary>
    public unsafe virtual void PostCommitMapChange()
    {
        if (__name_PostCommitMapChange.Index == 0) __name_PostCommitMapChange = new("PostCommitMapChange");
        var funcManaged = this.FindFunction(__name_PostCommitMapChange, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreCommitMapChange;
    /// <summary>
    /// Called from C++'s CommitMapChange before unloading previous level
    /// </summary>
    /// <param name="PreviousMapName">
    /// Name of the previous persistent level
    /// </param>
    /// <param name="NextMapName">
    /// Name of the persistent level being streamed to
    /// </param>
    public unsafe virtual void PreCommitMapChange(BmSDK.FString PreviousMapName, BmSDK.FString NextMapName)
    {
        if (__name_PreCommitMapChange.Index == 0) __name_PreCommitMapChange = new("PreCommitMapChange");
        var funcManaged = this.FindFunction(__name_PreCommitMapChange, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PreviousMapName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NextMapName, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AllowPausing;
    /// <returns>
    /// TRUE if the player is allowed to pause the game.
    /// </returns>
    public unsafe virtual bool AllowPausing(BmSDK.Engine.PlayerController PC = default)
    {
        if (__fn_AllowPausing?.IsValid != true) __fn_AllowPausing = this.FindFunction("AllowPausing", true);
        var funcManaged = __fn_AllowPausing;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_AllowCheats;
    public unsafe virtual bool AllowCheats(BmSDK.Engine.PlayerController P)
    {
        if (__name_AllowCheats.Index == 0) __name_AllowCheats = new("AllowCheats");
        var funcManaged = this.FindFunction(__name_AllowCheats, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(P, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PlayerCanRestart;
    /// <summary>
    /// Player Can be restarted ?
    /// </summary>
    public unsafe virtual bool PlayerCanRestart(BmSDK.Engine.PlayerController aPlayer)
    {
        if (__fn_PlayerCanRestart?.IsValid != true) __fn_PlayerCanRestart = this.FindFunction("PlayerCanRestart", true);
        var funcManaged = __fn_PlayerCanRestart;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(aPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_PlayerCanRestartGame;
    public unsafe virtual bool PlayerCanRestartGame(BmSDK.Engine.PlayerController aPlayer)
    {
        if (__fn_PlayerCanRestartGame?.IsValid != true) __fn_PlayerCanRestartGame = this.FindFunction("PlayerCanRestartGame", true);
        var funcManaged = __fn_PlayerCanRestartGame;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(aPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ModifyScoreKill;
    /// <summary>
    /// For subclasses which don't call GameInfo.ScoreKill()
    /// </summary>
    public unsafe virtual void ModifyScoreKill(BmSDK.Engine.Controller Killer, BmSDK.Engine.Controller Other)
    {
        if (__fn_ModifyScoreKill?.IsValid != true) __fn_ModifyScoreKill = this.FindFunction("ModifyScoreKill", true);
        var funcManaged = __fn_ModifyScoreKill;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Killer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ScoreKill;
    public unsafe virtual void ScoreKill(BmSDK.Engine.Controller Killer, BmSDK.Engine.Controller Other)
    {
        if (__name_ScoreKill.Index == 0) __name_ScoreKill = new("ScoreKill");
        var funcManaged = this.FindFunction(__name_ScoreKill, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Killer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CheckScore;
    /// <summary>
    /// see if this score means the game ends
    /// </summary>
    public unsafe virtual bool CheckScore(BmSDK.Engine.PlayerReplicationInfo Scorer)
    {
        if (__name_CheckScore.Index == 0) __name_CheckScore = new("CheckScore");
        var funcManaged = this.FindFunction(__name_CheckScore, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Scorer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_RatePlayerStart;
    /// <summary>
    /// Return a score representing how desireable a playerstart is.
    /// </summary>
    /// <param name="P">
    /// is the playerstart being rated
    /// </param>
    /// <param name="Team">
    /// is the team of the player choosing the playerstart
    /// </param>
    /// <param name="Player">
    /// is the controller choosing the playerstart
    /// </param>
    /// <returns>
    /// playerstart score
    /// </returns>
    public unsafe virtual float RatePlayerStart(BmSDK.Engine.PlayerStart P, byte Team, BmSDK.Engine.Controller Player)
    {
        if (__name_RatePlayerStart.Index == 0) __name_RatePlayerStart = new("RatePlayerStart");
        var funcManaged = this.FindFunction(__name_RatePlayerStart, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(P, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Team, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Player, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_ChoosePlayerStart;
    /// <summary>
    /// Return the 'best' player start for this player to start from. PlayerStarts are rated by RatePlayerStart().
    /// </summary>
    /// <param name="Player">
    /// is the controller for whom we are choosing a playerstart
    /// </param>
    /// <param name="InTeam">
    /// specifies the Player's team (if the player hasn't joined a team yet)
    /// </param>
    /// <returns>
    /// NavigationPoint chosen as player start (usually a PlayerStart)
    /// </returns>
    public unsafe virtual BmSDK.Engine.PlayerStart ChoosePlayerStart(BmSDK.Engine.Controller Player, byte InTeam = default)
    {
        if (__fn_ChoosePlayerStart?.IsValid != true) __fn_ChoosePlayerStart = this.FindFunction("ChoosePlayerStart", true);
        var funcManaged = __fn_ChoosePlayerStart;
        byte* paramsPtr = stackalloc byte[29];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Player, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InTeam, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerStart>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_FindPlayerStart;
    /// <summary>
    /// Return the 'best' player start for this player to start from. PlayerStarts are rated by RatePlayerStart().
    /// </summary>
    /// <param name="Player">
    /// is the controller for whom we are choosing a playerstart
    /// </param>
    /// <param name="InTeam">
    /// specifies the Player's team (if the player hasn't joined a team yet)
    /// </param>
    /// <param name="IncomingName">
    /// specifies the tag of a teleporter to use as the Playerstart
    /// </param>
    /// <returns>
    /// NavigationPoint chosen as player start (usually a PlayerStart)
    /// </returns>
    public unsafe virtual BmSDK.Engine.NavigationPoint FindPlayerStart(BmSDK.Engine.Controller Player, byte InTeam = default, BmSDK.FString IncomingName = default)
    {
        if (__fn_FindPlayerStart?.IsValid != true) __fn_FindPlayerStart = this.FindFunction("FindPlayerStart", true);
        var funcManaged = __fn_FindPlayerStart;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Player, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InTeam, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(IncomingName, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.NavigationPoint>(paramsPtr + 20);
    }

    private static BmSDK.FName __name_ShouldSpawnAtStartSpot;
    /// <summary>
    /// returns whether the given Controller StartSpot property should be used as the spawn location for its Pawn
    /// </summary>
    public unsafe virtual bool ShouldSpawnAtStartSpot(BmSDK.Engine.Controller Player)
    {
        if (__name_ShouldSpawnAtStartSpot.Index == 0) __name_ShouldSpawnAtStartSpot = new("ShouldSpawnAtStartSpot");
        var funcManaged = this.FindFunction(__name_ShouldSpawnAtStartSpot, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Player, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_EndLogging;
    /// <summary>
    /// Stub function
    /// </summary>
    public unsafe virtual void EndLogging(BmSDK.FString Reason)
    {
        if (__name_EndLogging.Index == 0) __name_EndLogging = new("EndLogging");
        var funcManaged = this.FindFunction(__name_EndLogging, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Reason, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GameEventsPoll;
    /// <summary>
    /// Entry point of the stats code for custom game logging at a regular interval
    /// </summary>
    public unsafe virtual void GameEventsPoll()
    {
        if (__name_GameEventsPoll.Index == 0) __name_GameEventsPoll = new("GameEventsPoll");
        var funcManaged = this.FindFunction(__name_GameEventsPoll, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndOnlineGame;
    /// <summary>
    /// Tells the online system to end the game and tells all clients to do the same
    /// </summary>
    public unsafe virtual void EndOnlineGame()
    {
        if (__fn_EndOnlineGame?.IsValid != true) __fn_EndOnlineGame = this.FindFunction("EndOnlineGame", true);
        var funcManaged = __fn_EndOnlineGame;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PerformEndGameHandling;
    /// <summary>
    /// Does end of game handling for the online layer
    /// </summary>
    public unsafe virtual void PerformEndGameHandling()
    {
        if (__fn_PerformEndGameHandling?.IsValid != true) __fn_PerformEndGameHandling = this.FindFunction("PerformEndGameHandling", true);
        var funcManaged = __fn_PerformEndGameHandling;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EndGame;
    /// <summary>
    /// End of game.
    /// </summary>
    public unsafe virtual void EndGame(BmSDK.Engine.PlayerReplicationInfo Winner, BmSDK.FString Reason)
    {
        if (__name_EndGame.Index == 0) __name_EndGame = new("EndGame");
        var funcManaged = this.FindFunction(__name_EndGame, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Winner, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Reason, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_WriteOnlinePlayerScores;
    /// <summary>
    /// If the match is arbitrated, tells all clients to write out their copies of the player scores. If not arbitrated, it only has the first local player write the scores.
    /// </summary>
    public unsafe virtual void WriteOnlinePlayerScores()
    {
        if (__fn_WriteOnlinePlayerScores?.IsValid != true) __fn_WriteOnlinePlayerScores = this.FindFunction("WriteOnlinePlayerScores", true);
        var funcManaged = __fn_WriteOnlinePlayerScores;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_WriteOnlineStats;
    /// <summary>
    /// Tells all clients to write stats and then handles writing local stats
    /// </summary>
    public unsafe virtual void WriteOnlineStats()
    {
        if (__name_WriteOnlineStats.Index == 0) __name_WriteOnlineStats = new("WriteOnlineStats");
        var funcManaged = this.FindFunction(__name_WriteOnlineStats, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckEndGame;
    public unsafe virtual bool CheckEndGame(BmSDK.Engine.PlayerReplicationInfo Winner, BmSDK.FString Reason)
    {
        if (__fn_CheckEndGame?.IsValid != true) __fn_CheckEndGame = this.FindFunction("CheckEndGame", true);
        var funcManaged = __fn_CheckEndGame;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Winner, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Reason, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_CheckModifiedEndGame;
    public unsafe virtual bool CheckModifiedEndGame(BmSDK.Engine.PlayerReplicationInfo Winner, BmSDK.FString Reason)
    {
        if (__fn_CheckModifiedEndGame?.IsValid != true) __fn_CheckModifiedEndGame = this.FindFunction("CheckModifiedEndGame", true);
        var funcManaged = __fn_CheckModifiedEndGame;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Winner, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Reason, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_RestartGame;
    /// <summary>
    /// Restart the game.
    /// </summary>
    public unsafe virtual void RestartGame()
    {
        if (__fn_RestartGame?.IsValid != true) __fn_RestartGame = this.FindFunction("RestartGame", true);
        var funcManaged = __fn_RestartGame;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetTravelType;
    /// <summary>
    /// Returns true if we want to travel_absolute
    /// </summary>
    public unsafe virtual bool GetTravelType()
    {
        if (__fn_GetTravelType?.IsValid != true) __fn_GetTravelType = this.FindFunction("GetTravelType", true);
        var funcManaged = __fn_GetTravelType;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetNextMap;
    /// <returns>
    /// the map we should travel to for the next game
    /// </returns>
    public unsafe virtual BmSDK.FString GetNextMap()
    {
        if (__name_GetNextMap.Index == 0) __name_GetNextMap = new("GetNextMap");
        var funcManaged = this.FindFunction(__name_GetNextMap, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_PickTeam;
    /// <summary>
    /// Return a picked team number if none was specified
    /// </summary>
    public unsafe virtual byte PickTeam(byte Current, BmSDK.Engine.Controller C)
    {
        if (__fn_PickTeam?.IsValid != true) __fn_PickTeam = this.FindFunction("PickTeam", true);
        var funcManaged = __fn_PickTeam;
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Current, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<byte>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_ChangeTeam;
    /// <summary>
    /// Return whether a team change is allowed.
    /// </summary>
    public unsafe virtual bool ChangeTeam(BmSDK.Engine.Controller Other, int N, bool bNewTeam)
    {
        if (__fn_ChangeTeam?.IsValid != true) __fn_ChangeTeam = this.FindFunction("ChangeTeam", true);
        var funcManaged = __fn_ChangeTeam;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(N, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewTeam, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_ChangeName;
    /// <summary>
    /// Try to change a player's name.
    /// </summary>
    public unsafe virtual void ChangeName(BmSDK.Engine.Controller Other, BmSDK.FString S, bool bNameChange)
    {
        if (__fn_ChangeName?.IsValid != true) __fn_ChangeName = this.FindFunction("ChangeName", true);
        var funcManaged = __fn_ChangeName;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(S, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNameChange, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DiscardInventory;
    /// <summary>
    /// Discard a player's inventory after he dies.
    /// </summary>
    public unsafe virtual void DiscardInventory(BmSDK.Engine.Pawn Other, BmSDK.Engine.Controller Killer = default)
    {
        if (__fn_DiscardInventory?.IsValid != true) __fn_DiscardInventory = this.FindFunction("DiscardInventory", true);
        var funcManaged = __fn_DiscardInventory;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Killer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PickupQuery;
    /// <summary>
    /// Called when pawn has a chance to pick Item up (i.e. when the pawn touches a weapon pickup). Should return true if he wants to pick it up, false if he does not want it.
    /// </summary>
    /// <param name="Other">
    /// the Pawn that wants the item
    /// </param>
    /// <param name="ItemClass">
    /// the Inventory class the Pawn can pick up
    /// </param>
    /// <param name="Pickup">
    /// the Actor containing that item (this may be a PickupFactory or it may be a DroppedPickup)
    /// </param>
    /// <returns>
    /// whether or not the Pickup actor should give its item to Other
    /// </returns>
    public unsafe virtual bool PickupQuery(BmSDK.Engine.Pawn Other, BmSDK.Class ItemClass, BmSDK.Engine.Actor Pickup)
    {
        if (__fn_PickupQuery?.IsValid != true) __fn_PickupQuery = this.FindFunction("PickupQuery", true);
        var funcManaged = __fn_PickupQuery;
        byte* paramsPtr = stackalloc byte[17];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ItemClass, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pickup, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_ShouldRespawn;
    /// <summary>
    /// Return whether an item should respawn. Default implementation allows item respawning in multiplayer games.
    /// </summary>
    public unsafe virtual bool ShouldRespawn(BmSDK.Engine.PickupFactory Other)
    {
        if (__fn_ShouldRespawn?.IsValid != true) __fn_ShouldRespawn = this.FindFunction("ShouldRespawn", true);
        var funcManaged = __fn_ShouldRespawn;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CheckRelevance;
    /// <summary>
    /// returns true if actor is relevant to this game and should not be destroyed. Called in Actor.PreBeginPlay(), intended to allow mutators to remove or replace actors being spawned
    /// </summary>
    public unsafe virtual bool CheckRelevance(BmSDK.Engine.Actor Other)
    {
        if (__fn_CheckRelevance?.IsValid != true) __fn_CheckRelevance = this.FindFunction("CheckRelevance", true);
        var funcManaged = __fn_CheckRelevance;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_ReduceDamage;
    /// <summary>
    /// Use reduce damage for teamplay modifications, etc.
    /// </summary>
    public unsafe virtual void ReduceDamage(out int Damage, BmSDK.Engine.Pawn injured, BmSDK.Engine.Controller InstigatedBy, System.Numerics.Vector3 HitLocation, out System.Numerics.Vector3 Momentum, BmSDK.Class DamageType, BmSDK.Engine.Actor DamageCauser)
    {
        if (__name_ReduceDamage.Index == 0) __name_ReduceDamage = new("ReduceDamage");
        var funcManaged = this.FindFunction(__name_ReduceDamage, false);
        byte* paramsPtr = stackalloc byte[48];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Damage);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Damage, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(injured, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InstigatedBy, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 12);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out Momentum);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Momentum, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageCauser, paramsPtr + 40);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Damage = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        Momentum = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 24);
        return;
    }

    private static BmSDK.Function __fn_CanSpectate;
    /// <summary>
    /// Return whether Viewer is allowed to spectate from the point of view of ViewTarget.
    /// </summary>
    public unsafe virtual bool CanSpectate(BmSDK.Engine.PlayerController Viewer, BmSDK.Engine.PlayerReplicationInfo ViewTarget)
    {
        if (__fn_CanSpectate?.IsValid != true) __fn_CanSpectate = this.FindFunction("CanSpectate", true);
        var funcManaged = __fn_CanSpectate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Viewer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ViewTarget, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_KickBan;
    public unsafe virtual void KickBan(BmSDK.FString S)
    {
        if (__fn_KickBan?.IsValid != true) __fn_KickBan = this.FindFunction("KickBan", true);
        var funcManaged = __fn_KickBan;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(S, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Kick;
    public unsafe virtual void Kick(BmSDK.FString S)
    {
        if (__fn_Kick?.IsValid != true) __fn_Kick = this.FindFunction("Kick", true);
        var funcManaged = __fn_Kick;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(S, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PreventDeath;
    public unsafe virtual bool PreventDeath(BmSDK.Engine.Pawn KilledPawn, BmSDK.Engine.Controller Killer, BmSDK.Class DamageType, System.Numerics.Vector3 HitLocation)
    {
        if (__fn_PreventDeath?.IsValid != true) __fn_PreventDeath = this.FindFunction("PreventDeath", true);
        var funcManaged = __fn_PreventDeath;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KilledPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Killer, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.FName __name_Killed;
    public unsafe virtual void Killed(BmSDK.Engine.Controller Killer, BmSDK.Engine.Controller KilledPlayer, BmSDK.Engine.Pawn KilledPawn, BmSDK.Class DamageType)
    {
        if (__name_Killed.Index == 0) __name_Killed = new("Killed");
        var funcManaged = this.FindFunction(__name_Killed, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Killer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KilledPlayer, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KilledPawn, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyKilled;
    public unsafe virtual void NotifyKilled(BmSDK.Engine.Controller Killer, BmSDK.Engine.Controller Killed, BmSDK.Engine.Pawn KilledPawn, BmSDK.Class DamageType)
    {
        if (__fn_NotifyKilled?.IsValid != true) __fn_NotifyKilled = this.FindFunction("NotifyKilled", true);
        var funcManaged = __fn_NotifyKilled;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Killer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Killed, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KilledPawn, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPlayerDefaults;
    /// <summary>
    /// first make sure pawn properties are back to default, then give mutators an opportunity to modify them
    /// </summary>
    public unsafe virtual void SetPlayerDefaults(BmSDK.Engine.Pawn PlayerPawn)
    {
        if (__fn_SetPlayerDefaults?.IsValid != true) __fn_SetPlayerDefaults = this.FindFunction("SetPlayerDefaults", true);
        var funcManaged = __fn_SetPlayerDefaults;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Mutate;
    /// <summary>
    /// Pass an input string to the mutator list. Used by PlayerController.Mutate(), intended to allow mutators to have input exec functions (by binding mutate xxx to keys)
    /// </summary>
    public unsafe virtual void Mutate(BmSDK.FString MutateString, BmSDK.Engine.PlayerController Sender)
    {
        if (__fn_Mutate?.IsValid != true) __fn_Mutate = this.FindFunction("Mutate", true);
        var funcManaged = __fn_Mutate;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MutateString, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Sender, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddDefaultInventory;
    /// <summary>
    /// Spawn any default inventory for the player.
    /// </summary>
    public unsafe virtual void AddDefaultInventory(BmSDK.Engine.Pawn P)
    {
        if (__fn_AddDefaultInventory?.IsValid != true) __fn_AddDefaultInventory = this.FindFunction("AddDefaultInventory", true);
        var funcManaged = __fn_AddDefaultInventory;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(P, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UnregisterPlayer;
    /// <summary>
    /// Removes the player from the named session when they leave
    /// </summary>
    /// <param name="PC">
    /// the player controller that just left
    /// </param>
    public unsafe virtual void UnregisterPlayer(BmSDK.Engine.PlayerController PC)
    {
        if (__fn_UnregisterPlayer?.IsValid != true) __fn_UnregisterPlayer = this.FindFunction("UnregisterPlayer", true);
        var funcManaged = __fn_UnregisterPlayer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Logout;
    /// <summary>
    /// Player exits.
    /// </summary>
    public unsafe virtual void Logout(BmSDK.Engine.Controller Exiting)
    {
        if (__fn_Logout?.IsValid != true) __fn_Logout = this.FindFunction("Logout", true);
        var funcManaged = __fn_Logout;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Exiting, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreExit;
    /// <summary>
    /// Engine is shutting down.
    /// </summary>
    public unsafe virtual void PreExit()
    {
        if (__name_PreExit.Index == 0) __name_PreExit = new("PreExit");
        var funcManaged = this.FindFunction(__name_PreExit, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateNetSpeeds;
    public unsafe virtual void UpdateNetSpeeds()
    {
        if (__name_UpdateNetSpeeds.Index == 0) __name_UpdateNetSpeeds = new("UpdateNetSpeeds");
        var funcManaged = this.FindFunction(__name_UpdateNetSpeeds, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostLogin;
    /// <summary>
    /// Called after a successful login. This is the first place it is safe to call replicated functions on the PlayerController.
    /// </summary>
    public unsafe virtual void PostLogin(BmSDK.Engine.PlayerController NewPlayer)
    {
        if (__name_PostLogin.Index == 0) __name_PostLogin = new("PostLogin");
        var funcManaged = this.FindFunction(__name_PostLogin, false);
        byte* paramsPtr = stackalloc byte[52];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GenericPlayerInitialization;
    /// <summary>
    /// handles all player initialization that is shared between the travel methods (i.e. called from both PostLogin() and HandleSeamlessTravelPlayer())
    /// </summary>
    public unsafe virtual void GenericPlayerInitialization(BmSDK.Engine.Controller C)
    {
        if (__fn_GenericPlayerInitialization?.IsValid != true) __fn_GenericPlayerInitialization = this.FindFunction("GenericPlayerInitialization", true);
        var funcManaged = __fn_GenericPlayerInitialization;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetDefaultPlayerClass;
    /// <summary>
    /// Returns the default pawn class for the specified controller,
    /// </summary>
    /// <param name="C">
    /// controller to figure out pawn class for
    /// </param>
    /// <returns>
    /// default pawn class
    /// </returns>
    public unsafe virtual BmSDK.Class GetDefaultPlayerClass(BmSDK.Engine.Controller C)
    {
        if (__name_GetDefaultPlayerClass.Index == 0) __name_GetDefaultPlayerClass = new("GetDefaultPlayerClass");
        var funcManaged = this.FindFunction(__name_GetDefaultPlayerClass, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_SpawnDefaultPawnFor;
    /// <summary>
    /// Returns a pawn of the default pawn class
    /// </summary>
    /// <param name="NewPlayer">
    /// Controller for whom this pawn is spawned
    /// </param>
    /// <param name="StartSpot">
    /// PlayerStart at which to spawn pawn
    /// </param>
    /// <returns>
    /// pawn
    /// </returns>
    public unsafe virtual BmSDK.Engine.Pawn SpawnDefaultPawnFor(BmSDK.Engine.Controller NewPlayer, BmSDK.Engine.NavigationPoint StartSpot)
    {
        if (__name_SpawnDefaultPawnFor.Index == 0) __name_SpawnDefaultPawnFor = new("SpawnDefaultPawnFor");
        var funcManaged = this.FindFunction(__name_SpawnDefaultPawnFor, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPlayer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartSpot, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Pawn>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_RestartPlayer;
    /// <summary>
    /// Restart a player.
    /// </summary>
    public unsafe virtual void RestartPlayer(BmSDK.Engine.Controller NewPlayer)
    {
        if (__name_RestartPlayer.Index == 0) __name_RestartPlayer = new("RestartPlayer");
        var funcManaged = this.FindFunction(__name_RestartPlayer, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartBots;
    public unsafe virtual void StartBots()
    {
        if (__fn_StartBots?.IsValid != true) __fn_StartBots = this.FindFunction("StartBots", true);
        var funcManaged = __fn_StartBots;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartHumans;
    public unsafe virtual void StartHumans()
    {
        if (__fn_StartHumans?.IsValid != true) __fn_StartHumans = this.FindFunction("StartHumans", true);
        var funcManaged = __fn_StartHumans;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnStartOnlineGameComplete;
    /// <summary>
    /// Callback when the start completes
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if it worked, false otherwise
    /// </param>
    public unsafe virtual void OnStartOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__fn_OnStartOnlineGameComplete?.IsValid != true) __fn_OnStartOnlineGameComplete = this.FindFunction("OnStartOnlineGameComplete", true);
        var funcManaged = __fn_OnStartOnlineGameComplete;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartOnlineGame;
    /// <summary>
    /// Tells the online system to start the game and waits for the callback. Tells each connected client to mark their session as in progress
    /// </summary>
    public unsafe virtual void StartOnlineGame()
    {
        if (__fn_StartOnlineGame?.IsValid != true) __fn_StartOnlineGame = this.FindFunction("StartOnlineGame", true);
        var funcManaged = __fn_StartOnlineGame;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartMatch;
    /// <summary>
    /// Start the game - inform all actors that the match is starting, and spawn player pawns
    /// </summary>
    public unsafe virtual void StartMatch()
    {
        if (__name_StartMatch.Index == 0) __name_StartMatch = new("StartMatch");
        var funcManaged = this.FindFunction(__name_StartMatch, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Login;
    /// <summary>
    /// Log a player in.
    /// <br/>Fails login if you set the Error string.
    /// <br/>PreLogin is called before Login, but significant game time may pass before Login is called, especially if content is downloaded.
    /// <br/>NOTE: If the AccessControl utilizes PauseLogin, UniqueID should be fully authenticated here
    /// </summary>
    public unsafe virtual BmSDK.Engine.PlayerController Login(BmSDK.FString Portal, BmSDK.FString Options, BmSDK.Engine.OnlineSubsystem.FUniqueNetId UniqueId, out BmSDK.FString ErrorMessage)
    {
        if (__fn_Login?.IsValid != true) __fn_Login = this.FindFunction("Login", true);
        var funcManaged = __fn_Login;
        byte* paramsPtr = stackalloc byte[120];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Portal, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Options, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(UniqueId, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ErrorMessage = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 32);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerController>(paramsPtr + 44);
    }

    private static BmSDK.Function __fn_SpawnPlayerController;
    /// <summary>
    /// spawns a PlayerController at the specified location; split out from Login()/HandleSeamlessTravelPlayer() for easier overriding
    /// </summary>
    public unsafe virtual BmSDK.Engine.PlayerController SpawnPlayerController(System.Numerics.Vector3 SpawnLocation, BmSDK.Rotator SpawnRotation)
    {
        if (__fn_SpawnPlayerController?.IsValid != true) __fn_SpawnPlayerController = this.FindFunction("SpawnPlayerController", true);
        var funcManaged = __fn_SpawnPlayerController;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpawnLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpawnRotation, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerController>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_GetNextPlayerID;
    /// <returns>
    /// A new unique player ID
    /// </returns>
    public unsafe virtual int GetNextPlayerID()
    {
        if (__fn_GetNextPlayerID?.IsValid != true) __fn_GetNextPlayerID = this.FindFunction("GetNextPlayerID", true);
        var funcManaged = __fn_GetNextPlayerID;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_AtCapacity;
    /// <summary>
    /// Is the server currently at capacity?
    /// </summary>
    /// <param name="bSpectator">
    /// Whether we should check against player or spectator limits
    /// </param>
    /// <returns>
    /// TRUE if the server is full, FALSE otherwise
    /// </returns>
    public unsafe virtual bool AtCapacity(bool bSpectator)
    {
        if (__fn_AtCapacity?.IsValid != true) __fn_AtCapacity = this.FindFunction("AtCapacity", true);
        var funcManaged = __fn_AtCapacity;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSpectator, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ProcessClientTravel;
    /// <summary>
    /// Notifies all clients to travel to the specified URL.
    /// </summary>
    /// <param name="URL">
    /// a string containing the mapname (or IP address) to travel to, along with option key/value pairs
    /// </param>
    /// <param name="NextMapGuid">
    /// the GUID of the server's version of the next map
    /// </param>
    /// <param name="bSeamless">
    /// indicates whether the travel should use seamless travel or not.
    /// </param>
    /// <param name="bAbsolute">
    /// indicates which type of travel the server will perform (i.e. TRAVEL_Relative or TRAVEL_Absolute)
    /// </param>
    public unsafe virtual BmSDK.Engine.PlayerController ProcessClientTravel(out BmSDK.FString URL, BmSDK.GameObject.FGuid NextMapGuid, bool bSeamless, bool bAbsolute)
    {
        if (__fn_ProcessClientTravel?.IsValid != true) __fn_ProcessClientTravel = this.FindFunction("ProcessClientTravel", true);
        var funcManaged = __fn_ProcessClientTravel;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NextMapGuid, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSeamless, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAbsolute, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        URL = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PlayerController>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_ProcessServerTravel;
    /// <summary>
    /// Optional handling of ServerTravel for network games.
    /// </summary>
    public unsafe virtual void ProcessServerTravel(BmSDK.FString URL, bool bAbsolute = default)
    {
        if (__fn_ProcessServerTravel?.IsValid != true) __fn_ProcessServerTravel = this.FindFunction("ProcessServerTravel", true);
        var funcManaged = __fn_ProcessServerTravel;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(URL, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bAbsolute, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveMutator;
    /// <summary>
    /// Remove a mutator from the mutator list
    /// </summary>
    public unsafe virtual void RemoveMutator(BmSDK.Engine.Mutator MutatorToRemove)
    {
        if (__fn_RemoveMutator?.IsValid != true) __fn_RemoveMutator = this.FindFunction("RemoveMutator", true);
        var funcManaged = __fn_RemoveMutator;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MutatorToRemove, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyPendingConnectionLost;
    /// <summary>
    /// Called when a connection closes before getting to PostLogin()
    /// </summary>
    public unsafe virtual void NotifyPendingConnectionLost()
    {
        if (__name_NotifyPendingConnectionLost.Index == 0) __name_NotifyPendingConnectionLost = new("NotifyPendingConnectionLost");
        var funcManaged = this.FindFunction(__name_NotifyPendingConnectionLost, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitGame;
    /// <summary>
    /// Initialize the game.
    /// <br/>The GameInfo's InitGame() function is called before any other scripts (including PreBeginPlay() ), and is used by the GameInfo to initialize parameters and spawn its helper classes.
    /// <br/>Warning: this is called before actors' PreBeginPlay.
    /// </summary>
    public unsafe virtual void InitGame(BmSDK.FString Options, out BmSDK.FString ErrorMessage)
    {
        if (__fn_InitGame?.IsValid != true) __fn_InitGame = this.FindFunction("InitGame", true);
        var funcManaged = __fn_InitGame;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Options, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ErrorMessage = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 12);
        return;
    }

    private static BmSDK.Function __fn_SetGameType;
    /// <returns>
    /// the class of GameInfo to spawn for the game on the specified map and the specified options this function should include any fallbacks in case the desired class can't be found
    /// </returns>
    public unsafe static BmSDK.Class SetGameType(BmSDK.FString MapName, BmSDK.FString Options, BmSDK.FString Portal)
    {
        if (__fn_SetGameType?.IsValid != true) __fn_SetGameType = StaticClass().DefaultObject.FindFunction("SetGameType", true);
        var funcManaged = __fn_SetGameType;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MapName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Options, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Portal, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 36);
    }

    private static BmSDK.Function __fn_GetDefaultGameClassPath;
    /// <returns>
    /// the full path to the optimal GameInfo class to use for the specified map and options this is used for preloading cooked packages, etc. and therefore doesn't need to include any fallbacks as SetGameType() will be called later to actually find/load the desired class
    /// </returns>
    public unsafe static BmSDK.FString GetDefaultGameClassPath(BmSDK.FString MapName, BmSDK.FString Options, BmSDK.FString Portal)
    {
        if (__fn_GetDefaultGameClassPath?.IsValid != true) __fn_GetDefaultGameClassPath = StaticClass().DefaultObject.FindFunction("GetDefaultGameClassPath", true);
        var funcManaged = __fn_GetDefaultGameClassPath;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MapName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Options, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Portal, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 36);
    }

    private static BmSDK.Function __fn_GetIntOption;
    public unsafe static int GetIntOption(BmSDK.FString Options, BmSDK.FString ParseString, int CurrentValue)
    {
        if (__fn_GetIntOption?.IsValid != true) __fn_GetIntOption = StaticClass().DefaultObject.FindFunction("GetIntOption", true);
        var funcManaged = __fn_GetIntOption;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Options, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ParseString, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentValue, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_HasOption;
    /// <summary>
    /// return true if the option is specified on the command line.
    /// </summary>
    public unsafe static bool HasOption(BmSDK.FString Options, BmSDK.FString InKey)
    {
        if (__fn_HasOption?.IsValid != true) __fn_HasOption = StaticClass().DefaultObject.FindFunction("HasOption", true);
        var funcManaged = __fn_HasOption;
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Options, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InKey, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_ParseOption;
    /// <summary>
    /// Find an option in the options string and return it.
    /// </summary>
    public unsafe static BmSDK.FString ParseOption(BmSDK.FString Options, BmSDK.FString InKey)
    {
        if (__fn_ParseOption?.IsValid != true) __fn_ParseOption = StaticClass().DefaultObject.FindFunction("ParseOption", true);
        var funcManaged = __fn_ParseOption;
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Options, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InKey, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_GetKeyValue;
    /// <summary>
    /// Break up a key=value pair into its key and value.
    /// </summary>
    public unsafe static void GetKeyValue(BmSDK.FString Pair, out BmSDK.FString Key, out BmSDK.FString Value)
    {
        if (__fn_GetKeyValue?.IsValid != true) __fn_GetKeyValue = StaticClass().DefaultObject.FindFunction("GetKeyValue", true);
        var funcManaged = __fn_GetKeyValue;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Pair, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Key = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 12);
        Value = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 24);
        return;
    }

    private static BmSDK.Function __fn_GrabOption;
    /// <summary>
    /// Grab the next option from a string.
    /// </summary>
    public unsafe static bool GrabOption(out BmSDK.FString Options, out BmSDK.FString Result)
    {
        if (__fn_GrabOption?.IsValid != true) __fn_GrabOption = StaticClass().DefaultObject.FindFunction("GrabOption", true);
        var funcManaged = __fn_GrabOption;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Options = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
        Result = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.Function __fn_SetGameSpeedWithSFX;
    public unsafe virtual void SetGameSpeedWithSFX(float T)
    {
        if (__fn_SetGameSpeedWithSFX?.IsValid != true) __fn_SetGameSpeedWithSFX = this.FindFunction("SetGameSpeedWithSFX", true);
        var funcManaged = __fn_SetGameSpeedWithSFX;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(T, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetGameSpeed;
    /// <summary>
    /// Set gameplay speed.
    /// </summary>
    public unsafe virtual void SetGameSpeed(float T)
    {
        if (__name_SetGameSpeed.Index == 0) __name_SetGameSpeed = new("SetGameSpeed");
        var funcManaged = this.FindFunction(__name_SetGameSpeed, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(T, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DebugPause;
    /// <summary>
    /// Dumps the pause delegate list to track down who has the game paused
    /// </summary>
    public unsafe virtual void DebugPause()
    {
        if (__fn_DebugPause?.IsValid != true) __fn_DebugPause = this.FindFunction("DebugPause", true);
        var funcManaged = __fn_DebugPause;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceClearUnpauseDelegates;
    /// <summary>
    /// Forcibly removes an object's CanUnpause delegates from the list of pausers. If any of the object's CanUnpause delegate handlers were in the list, triggers a call to ClearPause().
    /// <para/>
    /// Called when the player controller is being destroyed to prevent the game from being stuck in a paused state when a PC that paused the game is destroyed before the game is unpaused.
    /// </summary>
    public unsafe virtual void ForceClearUnpauseDelegates(BmSDK.Engine.Actor PauseActor)
    {
        if (__fn_ForceClearUnpauseDelegates?.IsValid != true) __fn_ForceClearUnpauseDelegates = this.FindFunction("ForceClearUnpauseDelegates", true);
        var funcManaged = __fn_ForceClearUnpauseDelegates;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PauseActor, paramsPtr + 0);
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

    private static BmSDK.Function __fn_ClearPause;
    /// <summary>
    /// Checks the list of delegates to determine if the pausing can be cleared. If the delegate says it's ok to unpause, that delegate is removed from the list and the rest are checked. The game is considered unpaused when the list is empty.
    /// </summary>
    public unsafe virtual void ClearPause()
    {
        if (__fn_ClearPause?.IsValid != true) __fn_ClearPause = this.FindFunction("ClearPause", true);
        var funcManaged = __fn_ClearPause;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetPause;
    /// <summary>
    /// Adds the delegate to the list if the player controller has the right to pause the game. The delegate is called to see if it is ok to unpause the game, e.g. the reason the game was paused has been cleared.
    /// </summary>
    /// <param name="PC">
    /// the player controller to check for admin privs
    /// </param>
    /// <param name="CanUnpauseDelegate">
    /// the delegate to query when checking for unpause
    /// </param>
    public unsafe virtual bool SetPause(BmSDK.Engine.PlayerController PC, System.IntPtr CanUnpauseDelegate = default)
    {
        if (__fn_SetPause?.IsValid != true) __fn_SetPause = this.FindFunction("SetPause", true);
        var funcManaged = __fn_SetPause;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CanUnpauseDelegate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_CanUnpause;
    /// <summary>
    /// Default delegate that provides an implementation for those that don't have special needs other than a toggle
    /// </summary>
    public unsafe virtual bool CanUnpause()
    {
        if (__fn_CanUnpause?.IsValid != true) __fn_CanUnpause = this.FindFunction("CanUnpause", true);
        var funcManaged = __fn_CanUnpause;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetNumPlayers;
    public unsafe virtual int GetNumPlayers()
    {
        if (__fn_GetNumPlayers?.IsValid != true) __fn_GetNumPlayers = this.FindFunction("GetNumPlayers", true);
        var funcManaged = __fn_GetNumPlayers;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_InitGameReplicationInfo;
    public unsafe virtual void InitGameReplicationInfo()
    {
        if (__fn_InitGameReplicationInfo?.IsValid != true) __fn_InitGameReplicationInfo = this.FindFunction("InitGameReplicationInfo", true);
        var funcManaged = __fn_InitGameReplicationInfo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceKickPlayer;
    /// <summary>
    /// This will kick any player, even if they are an admin.
    /// </summary>
    public unsafe virtual void ForceKickPlayer(BmSDK.Engine.PlayerController PC, BmSDK.FString KickReason)
    {
        if (__fn_ForceKickPlayer?.IsValid != true) __fn_ForceKickPlayer = this.FindFunction("ForceKickPlayer", true);
        var funcManaged = __fn_ForceKickPlayer;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(KickReason, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_KickIdler;
    /// <summary>
    /// KickIdler() called if
    /// <br/>if ( (Pawn != None) || (PlayerReplicationInfo.bOnlySpectator &amp;&amp; (ViewTarget != self))
    /// <br/>|| (WorldInfo.Pauser != None) || WorldInfo.Game.bWaitingToStartMatch || WorldInfo.Game.bGameEnded )
    /// <br/>{
    /// <br/>LastActiveTime = WorldInfo.TimeSeconds;
    /// <br/>}
    /// <br/>else if ( (WorldInfo.Game.MaxIdleTime &gt; 0) &amp;&amp; (WorldInfo.TimeSeconds - LastActiveTime &gt; WorldInfo.Game.MaxIdleTime) )
    /// <br/>KickIdler(self);
    /// </summary>
    public unsafe virtual void KickIdler(BmSDK.Engine.PlayerController PC)
    {
        if (__fn_KickIdler?.IsValid != true) __fn_KickIdler = this.FindFunction("KickIdler", true);
        var funcManaged = __fn_KickIdler;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GameEnding;
    /// <summary>
    /// Called when game shutsdown.
    /// </summary>
    public unsafe virtual void GameEnding()
    {
        if (__fn_GameEnding?.IsValid != true) __fn_GameEnding = this.FindFunction("GameEnding", true);
        var funcManaged = __fn_GameEnding;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyNavigationChanged;
    /// <summary>
    /// notification when a NavigationPoint becomes blocked or unblocked
    /// </summary>
    public unsafe virtual void NotifyNavigationChanged(BmSDK.Engine.NavigationPoint N)
    {
        if (__name_NotifyNavigationChanged.Index == 0) __name_NotifyNavigationChanged = new("NotifyNavigationChanged");
        var funcManaged = this.FindFunction(__name_NotifyNavigationChanged, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(N, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoNavFearCostFallOff;
    /// <summary>
    /// Update navigation point fear cost fall off.
    /// </summary>
    public unsafe virtual void DoNavFearCostFallOff()
    {
        if (__fn_DoNavFearCostFallOff?.IsValid != true) __fn_DoNavFearCostFallOff = this.FindFunction("DoNavFearCostFallOff", true);
        var funcManaged = __fn_DoNavFearCostFallOff;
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

    private static BmSDK.Function __fn_ResetLevel;
    /// <summary>
    /// Resets level by calling Reset() on all actors
    /// </summary>
    public unsafe virtual void ResetLevel()
    {
        if (__fn_ResetLevel?.IsValid != true) __fn_ResetLevel = this.FindFunction("ResetLevel", true);
        var funcManaged = __fn_ResetLevel;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldReset;
    /// <returns>
    /// true if ActorToReset should have Reset() called on it while restarting the game, false if the GameInfo will manually reset it or if the actor does not need to be reset
    /// </returns>
    public unsafe virtual bool ShouldReset(BmSDK.Engine.Actor ActorToReset)
    {
        if (__fn_ShouldReset?.IsValid != true) __fn_ShouldReset = this.FindFunction("ShouldReset", true);
        var funcManaged = __fn_ShouldReset;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ActorToReset, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_Reset;
    /// <summary>
    /// Reset() - reset actor to initial state - used when restarting level without reloading.
    /// <br/>Note: GameInfo::Reset() called after all other actors have been reset
    /// </summary>
    public unsafe override void Reset()
    {
        if (__name_Reset.Index == 0) __name_Reset = new("Reset");
        var funcManaged = this.FindFunction(__name_Reset, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DisplayDebug;
    /// <summary>
    /// Use 'ShowGameDebug' console command to show this debug info
    /// <br/>Useful to show general debug info not tied to a particular actor physically in the level.
    /// </summary>
    public unsafe override void DisplayDebug(BmSDK.Engine.HUD HUD, out float out_YL, out float out_YPos)
    {
        if (__name_DisplayDebug.Index == 0) __name_DisplayDebug = new("DisplayDebug");
        var funcManaged = this.FindFunction(__name_DisplayDebug, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HUD, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_YL);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_YL, paramsPtr + 4);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_YPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_YPos, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_YL = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
        out_YPos = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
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

    private static BmSDK.FName __name_PreBeginPlay;
    public unsafe override void PreBeginPlay()
    {
        if (__name_PreBeginPlay.Index == 0) __name_PreBeginPlay = new("PreBeginPlay");
        var funcManaged = this.FindFunction(__name_PreBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// GameTypePrefix helper structure.
    /// <br/>Used to find valid gametypes for a map via its prefix.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 52)]
    public partial record struct FGameTypePrefix
    {
        /// <summary>
        /// map prefix, e.g. "DM"
        /// </summary>
        public unsafe BmSDK.FString Prefix
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// if TRUE, generate a common package for the gametype
        /// </summary>
        public unsafe bool bUsesCommonPackage
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 12); }; }
        }

        /// <summary>
        /// gametype used if none specified on the URL
        /// </summary>
        public unsafe BmSDK.FString GameType
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 16); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 16); }; }
        }

        /// <summary>
        /// additional gametypes supported by this map prefix via the URL (used for cooking)
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.FString> AdditionalGameTypes
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 28); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 28); }; }
        }

        /// <summary>
        /// forced objects (and classes) that should go into the common package to avoid cooking into every map
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.FString> ForcedObjects
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 40); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 40); }; }
        }

        public readonly bool Equals(FGameTypePrefix other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    public partial record struct FGameClassShortName
    {
        public unsafe BmSDK.FString ShortName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.FString GameClassName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FGameClassShortName other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Describes which standby detection event occured so the game can take appropriate action
    /// </summary>
    public enum EStandbyType : byte
    {
        STDBY_Rx = 0,
        STDBY_Tx = 1,
        STDBY_BadPing = 2,
        STDBY_MAX = 3,
    }

    /// <summary>
    /// Level should be restarted when player dies
    /// </summary>
    public unsafe bool bRestartLevel
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Whether the game is pauseable.
    /// </summary>
    public unsafe bool bPauseable
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// This is a team game.
    /// </summary>
    public unsafe bool bTeamGame
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// set when game ends
    /// </summary>
    public unsafe bool bGameEnded
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    public unsafe bool bOverTime
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    public unsafe bool bDelayedStart
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    public unsafe bool bWaitingToStartMatch
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    public unsafe bool bChangeLevels
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    public unsafe bool bAlreadyChanged
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    public unsafe bool bAdminCanPause
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    public unsafe bool bGameRestarted
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// level transition in progress
    /// </summary>
    public unsafe bool bLevelChange
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// if true, even playercontrollers with pawns can be kicked for idling
    /// </summary>
    public unsafe bool bKickLiveIdlers
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Whether this match is going to use arbitration or not
    /// </summary>
    public unsafe bool bUsingArbitration
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Whether the arbitrated handshaking has occurred or not.
    /// <br/>NOTE: The code will reject new connections once handshaking has started
    /// </summary>
    public unsafe bool bHasArbitratedHandshakeBegun
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Whether the arbitrated handshaking has occurred or not.
    /// </summary>
    public unsafe bool bNeedsEndGameHandshake
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Whether the arbitrated handshaking has completed or not.
    /// </summary>
    public unsafe bool bIsEndGameHandshakeComplete
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Used to indicate when an arbitrated match has started its end sequence
    /// </summary>
    public unsafe bool bHasEndGameHandshakeBegun
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Whether the game expects a fixed player start for profiling.
    /// </summary>
    public unsafe bool bFixedPlayerStart
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// If true, FearCost will fall off over time in NavigationPoints. Reset to false once all reach FearCosts reach 0.
    /// </summary>
    public unsafe bool bDoFearCostFallOff
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// perform map travels using SeamlessTravel() which loads in the background and doesn't disconnect clients
    /// <br/>See: WorldInfo::SeamlessTravel()
    /// </summary>
    public unsafe bool bUseSeamlessTravel
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Tracks whether the server can travel due to a critical network error or not
    /// </summary>
    public unsafe bool bHasNetworkError
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 2097152) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 2097152) : (currentMask & ~2097152); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Whether this game type requires voice to be push to talk or not
    /// </summary>
    public unsafe bool bRequiresPushToTalk
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 4194304) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 4194304) : (currentMask & ~4194304); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Used to determine if checking for standby cheats should occur
    /// </summary>
    public unsafe bool bIsStandbyCheckingEnabled
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 8388608) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 8388608) : (currentMask & ~8388608); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Tracks standby checking status
    /// </summary>
    public unsafe bool bIsStandbyCheckingOn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 16777216) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 16777216) : (currentMask & ~16777216); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// Used to determine whether we've already caught a cheat or not
    /// </summary>
    public unsafe bool bHasStandbyCheatTriggered
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428) & 33554432) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 428); var newMask = value ? (currentMask | 33554432) : (currentMask & ~33554432); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 428); }
    }

    /// <summary>
    /// The causeevent= string that the game passed in This is separate from automatedPerfTesting which is going to probably spawn bots / effects
    /// </summary>
    public unsafe BmSDK.FString CauseEventCommand
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 432); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 432); }
    }

    /// <summary>
    /// Currently stores the location string form
    /// </summary>
    public unsafe BmSDK.FString BugLocString
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 444); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 444); }
    }

    /// <summary>
    /// Currently stores the rotation in string form
    /// </summary>
    public unsafe BmSDK.FString BugRotString
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 456); }
    }

    /// <summary>
    /// List of player controllers we're awaiting handshakes with
    /// <para/>
    /// NOTE: Any PC in this list that does not complete the handshake within ArbitrationHandshakeTimeout will be kicked from the match
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.PlayerController> PendingArbitrationPCs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.PlayerController>>(Ptr + 468); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 468); }
    }

    /// <summary>
    /// Holds the list of players that passed handshaking and require finalization of arbitration data written to the online subsystem
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.PlayerController> ArbitrationPCs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.PlayerController>>(Ptr + 480); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 480); }
    }

    /// <summary>
    /// Amount of time a client can take for arbitration handshaking before being kicked
    /// </summary>
    public unsafe float ArbitrationHandshakeTimeout
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }

    public unsafe float GameDifficulty
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 496); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 496); }
    }

    /// <summary>
    /// 0=Normal, increasing values=less gore
    /// </summary>
    public unsafe int GoreLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 500); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 500); }
    }

    /// <summary>
    /// Scale applied to game rate.
    /// </summary>
    public unsafe float GameSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 504); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 504); }
    }

    public unsafe BmSDK.Class DefaultPawnClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// HUD class this game uses.
    /// </summary>
    public unsafe BmSDK.Class HUDType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    /// <summary>
    /// Maximum number of spectators allowed by this server.
    /// </summary>
    public unsafe int MaxSpectators
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    /// <summary>
    /// Maximum number of spectators ever allowed (MaxSpectators is clamped to this in initgame()
    /// </summary>
    public unsafe int MaxSpectatorsAllowed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// Current number of spectators.
    /// </summary>
    public unsafe int NumSpectators
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }

    /// <summary>
    /// Maximum number of players allowed by this server.
    /// </summary>
    public unsafe int MaxPlayers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    /// <summary>
    /// Maximum number of players ever allowed (MaxPlayers is clamped to this in initgame()
    /// </summary>
    public unsafe int MaxPlayersAllowed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// number of human players
    /// </summary>
    public unsafe int NumPlayers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 536); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 536); }
    }

    /// <summary>
    /// number of non-human players (AI controlled but participating as a player)
    /// </summary>
    public unsafe int NumBots
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 540); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 540); }
    }

    /// <summary>
    /// number of players that are still travelling from a previous map
    /// </summary>
    public unsafe int NumTravellingPlayers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 544); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 544); }
    }

    /// <summary>
    /// used to assign unique PlayerIDs to each PlayerReplicationInfo
    /// </summary>
    public unsafe int CurrentID
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 548); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 548); }
    }

    public unsafe BmSDK.FString DefaultPlayerName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 552); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 552); }
    }

    public unsafe BmSDK.FString GameName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 564); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 564); }
    }

    /// <summary>
    /// how fast the FearCost in NavigationPoints falls off
    /// </summary>
    public unsafe float FearCostFallOff
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 576); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 576); }
    }

    /// <summary>
    /// what score is needed to end the match
    /// </summary>
    public unsafe int GoalScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 580); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 580); }
    }

    /// <summary>
    /// max number of lives for match, unless overruled by level's GameDetails
    /// </summary>
    public unsafe int MaxLives
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 584); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 584); }
    }

    /// <summary>
    /// time limit in minutes
    /// </summary>
    public unsafe int TimeLimit
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 588); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 588); }
    }

    public unsafe BmSDK.Class DeathMessageClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 592); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 592); }
    }

    public unsafe BmSDK.Class GameMessageClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 596); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 596); }
    }

    /// <summary>
    /// linked list of Mutators (for modifying actors as they enter the game)
    /// </summary>
    public unsafe BmSDK.Engine.Mutator BaseMutator
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Mutator>(Ptr + 600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 600); }
    }

    public unsafe BmSDK.Class AccessControlClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 604); }
    }

    /// <summary>
    /// AccessControl controls whether players can enter and/or become admins
    /// </summary>
    public unsafe BmSDK.Engine.AccessControl AccessControl
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AccessControl>(Ptr + 608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 608); }
    }

    /// <summary>
    /// type of player controller to spawn for players logging in
    /// </summary>
    public unsafe BmSDK.Class PlayerControllerClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 612); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 612); }
    }

    public unsafe BmSDK.Class PlayerReplicationInfoClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 616); }
    }

    public unsafe BmSDK.Class GameReplicationInfoClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 620); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 620); }
    }

    public unsafe BmSDK.Engine.GameReplicationInfo GameReplicationInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.GameReplicationInfo>(Ptr + 624); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 624); }
    }

    /// <summary>
    /// maximum time players are allowed to idle before being kicked
    /// </summary>
    public unsafe float MaxIdleTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 628); }
    }

    /// <summary>
    /// Max interval that client clock is allowed to get ahead of server clock before triggering speed hack detection
    /// </summary>
    public unsafe float MaxTimeMargin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 632); }
    }

    /// <summary>
    /// How fast we allow client clock to drift from server clock over time without ever triggering speed hack detection
    /// </summary>
    public unsafe float TimeMarginSlack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 636); }
    }

    /// <summary>
    /// Clamps how far behind server clock we let time margin get. Used to prevent speedhacks where client slows their clock down for a while then speeds it up.
    /// </summary>
    public unsafe float MinTimeMargin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 640); }
    }

    /// <summary>
    /// PRIs of players who have left game (saved in case they reconnect)
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.PlayerReplicationInfo> InactivePRIArray
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.PlayerReplicationInfo>>(Ptr + 644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 644); }
    }

    /// <summary>
    /// The list of delegates to check before unpausing a game
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> Pausers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 656); }
    }

    /// <summary>
    /// Cached online subsystem variable
    /// </summary>
    public unsafe BmSDK.Engine.OnlineSubsystem OnlineSub
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineSubsystem>(Ptr + 668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 668); }
    }

    /// <summary>
    /// Cached online game interface variable
    /// </summary>
    public unsafe BmSDK.Engine.OnlineGameInterface GameInterface
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameInterface>(Ptr + 672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 672); }
    }

    /// <summary>
    /// Class sent to clients to use to create and hold their stats
    /// </summary>
    public unsafe BmSDK.Class OnlineStatsWriteClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 680); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 680); }
    }

    /// <summary>
    /// The leaderboard to write the stats to for skill/scoring
    /// </summary>
    public unsafe int LeaderboardId
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 684); }
    }

    /// <summary>
    /// The arbitrated leaderboard to write the stats to for skill/scoring
    /// </summary>
    public unsafe int ArbitratedLeaderboardId
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 688); }
    }

    /// <summary>
    /// The class to use when registering dedicated servers with the online service
    /// </summary>
    public unsafe BmSDK.Class OnlineGameSettingsClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 692); }
    }

    /// <summary>
    /// The options to apply for dedicated server when it starts to register
    /// </summary>
    public unsafe BmSDK.FString ServerOptions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 696); }
    }

    /// <summary>
    /// Current adjusted net speed - Used for dynamically managing netspeed for listen servers
    /// </summary>
    public unsafe int AdjustedNetSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 708); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 708); }
    }

    /// <summary>
    /// Last time netspeed was updated for server (by client entering or leaving)
    /// </summary>
    public unsafe float LastNetSpeedUpdateTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 712); }
    }

    /// <summary>
    /// Total available bandwidth for listen server, split dynamically across net connections
    /// </summary>
    public unsafe int TotalNetBandwidth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 716); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 716); }
    }

    /// <summary>
    /// Minimum bandwidth dynamically set per connection
    /// </summary>
    public unsafe int MinDynamicBandwidth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 720); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 720); }
    }

    /// <summary>
    /// Maximum bandwidth dynamically set per connection
    /// </summary>
    public unsafe int MaxDynamicBandwidth
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 724); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 724); }
    }

    /// <summary>
    /// The amount of time without packets before triggering the cheat code
    /// </summary>
    public unsafe float StandbyRxCheatTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 728); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 728); }
    }

    /// <summary>
    /// The amount of time without packets before triggering the cheat code
    /// </summary>
    public unsafe float StandbyTxCheatTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 732); }
    }

    /// <summary>
    /// The point we determine the server is either delaying packets or has bad upstream
    /// </summary>
    public unsafe int BadPingThreshold
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 736); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 736); }
    }

    /// <summary>
    /// The percentage of clients missing RX data before triggering the standby code
    /// </summary>
    public unsafe float PercentMissingForRxStandby
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 740); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 740); }
    }

    /// <summary>
    /// The percentage of clients missing TX data before triggering the standby code
    /// </summary>
    public unsafe float PercentMissingForTxStandby
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 744); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 744); }
    }

    /// <summary>
    /// The percentage of clients with bad ping before triggering the standby code
    /// </summary>
    public unsafe float PercentForBadPing
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 748); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 748); }
    }

    /// <summary>
    /// The amount of time to wait before checking a connection for standby issues
    /// </summary>
    public unsafe float JoinInProgressStandbyWaitTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 752); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 752); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.GameInfo.FGameClassShortName> GameInfoClassAliases
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.GameInfo.FGameClassShortName>>(Ptr + 756); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 756); }
    }

    /// <summary>
    /// The default game type to use on a map
    /// </summary>
    public unsafe BmSDK.FString DefaultGameType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 768); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 768); }
    }

    /// <summary>
    /// Used for loading appropriate game type if non-specified in URL
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.GameInfo.FGameTypePrefix> DefaultMapPrefixes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.GameInfo.FGameTypePrefix>>(Ptr + 780); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 780); }
    }

    /// <summary>
    /// Used for loading appropriate game type if non-specified in URL
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.GameInfo.FGameTypePrefix> CustomMapPrefixes
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.GameInfo.FGameTypePrefix>>(Ptr + 792); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 792); }
    }

    public unsafe System.IntPtr __CanUnpause__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 804); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 804); }
    }
}
