namespace BmSDK.Engine;

/// <summary>
/// A game viewport (FViewport) is a high-level abstract interface for the platform specific rendering, audio, and input subsystems. GameViewportClient is the engine's interface to a game viewport. Exactly one GameViewportClient is created for each instance of the game. The only case (so far) where you might have a single instance of Engine, but multiple instances of the game (and thus multiple GameViewportClients) is when you have more than one PIE window running.
/// <para/>
/// Responsibilities:
/// <br/>propagating input events to the global interactions list
/// </summary>
public partial class GameViewportClient : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.GameViewportClient", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as GameViewportClient.
    /// </summary>
    public static GameViewportClient DefaultObject => (GameViewportClient)StaticClass().DefaultObject;

    internal GameViewportClient() { }

    /// <summary>
    /// Constructs a new GameViewportClient
    /// </summary>
    public GameViewportClient(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, GameViewportClient Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected GameViewportClient(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameViewportClient>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameViewportClient>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameViewportClient>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameViewportClient>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameViewportClient>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameViewportClient>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameViewportClient>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameViewportClient>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_DebugSetUISystemEnabled;
    /// <summary>
    /// DEBUG: function to easily allow script to turn on / off the two UI systems for developing during the transition from the old UI to the new GFx UI
    /// </summary>
    public unsafe virtual void DebugSetUISystemEnabled(bool bOldUISystemActive, bool bGFxUISystemActive)
    {
        if (__fn_DebugSetUISystemEnabled?.IsValid != true) __fn_DebugSetUISystemEnabled = this.FindFunction("DebugSetUISystemEnabled", true);
        var funcManaged = __fn_DebugSetUISystemEnabled;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOldUISystemActive, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bGFxUISystemActive, paramsPtr + 4);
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

    private static BmSDK.Function __fn_SetDynamicShadows;
    public unsafe virtual void SetDynamicShadows(bool OnOrOff)
    {
        if (__fn_SetDynamicShadows?.IsValid != true) __fn_SetDynamicShadows = this.FindFunction("SetDynamicShadows", true);
        var funcManaged = __fn_SetDynamicShadows;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OnOrOff, paramsPtr + 0);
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

    private static BmSDK.Function __fn_ClearProgressMessages;
    public unsafe virtual void ClearProgressMessages()
    {
        if (__fn_ClearProgressMessages?.IsValid != true) __fn_ClearProgressMessages = this.FindFunction("ClearProgressMessages", true);
        var funcManaged = __fn_ClearProgressMessages;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetProgressTime;
    public unsafe virtual void SetProgressTime(float T)
    {
        if (__fn_SetProgressTime?.IsValid != true) __fn_SetProgressTime = this.FindFunction("SetProgressTime", true);
        var funcManaged = __fn_SetProgressTime;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(T, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyConnectionError;
    /// <summary>
    /// Notifies the player that an attempt to connect to a remote server failed, or an existing connection was dropped.
    /// </summary>
    /// <param name="Message">
    /// a description of why the connection was lost
    /// </param>
    /// <param name="Title">
    /// the title to use in the connection failure message.
    /// </param>
    public unsafe virtual void NotifyConnectionError(BmSDK.FString Message = default, BmSDK.FString Title = default)
    {
        if (__fn_NotifyConnectionError?.IsValid != true) __fn_NotifyConnectionError = this.FindFunction("NotifyConnectionError", true);
        var funcManaged = __fn_NotifyConnectionError;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Title, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetProgressMessage;
    /// <summary>
    /// handler for global state messages, generally network connection related (failures, download progress, etc)
    /// </summary>
    public unsafe virtual void SetProgressMessage(BmSDK.Engine.PlayerController.EProgressMessageType MessageType, BmSDK.FString Message, BmSDK.FString Title = default, bool bIgnoreFutureNetworkMessages = default)
    {
        if (__name_SetProgressMessage.Index == 0) __name_SetProgressMessage = new("SetProgressMessage");
        var funcManaged = this.FindFunction(__name_SetProgressMessage, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MessageType, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Title, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIgnoreFutureNetworkMessages, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveLocalPlayer;
    /// <summary>
    /// Removes a LocalPlayer from the local and global list of Players.
    /// </summary>
    /// <param name="ExistingPlayer">
    /// the player to remove
    /// </param>
    public unsafe int RemoveLocalPlayer(BmSDK.Engine.LocalPlayer ExistingPlayer)
    {
        if (__fn_RemoveLocalPlayer?.IsValid != true) __fn_RemoveLocalPlayer = StaticClass().DefaultObject.FindFunction("RemoveLocalPlayer", true);
        var funcManaged = __fn_RemoveLocalPlayer;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExistingPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_AddLocalPlayer;
    /// <summary>
    /// Adds a LocalPlayer to the local and global list of Players.
    /// </summary>
    /// <param name="NewPlayer">
    /// the player to add
    /// </param>
    public unsafe int AddLocalPlayer(BmSDK.Engine.LocalPlayer NewPlayer)
    {
        if (__fn_AddLocalPlayer?.IsValid != true) __fn_AddLocalPlayer = StaticClass().DefaultObject.FindFunction("AddLocalPlayer", true);
        var funcManaged = __fn_AddLocalPlayer;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_NotifyPlayerRemoved;
    /// <summary>
    /// Notifies all interactions that a new player has been added to the list of active players.
    /// </summary>
    /// <param name="PlayerIndex">
    /// the index [into the GamePlayers array] where the player was located
    /// </param>
    /// <param name="RemovedPlayer">
    /// the player that was removed
    /// </param>
    public unsafe virtual void NotifyPlayerRemoved(int PlayerIndex, BmSDK.Engine.LocalPlayer RemovedPlayer)
    {
        if (__fn_NotifyPlayerRemoved?.IsValid != true) __fn_NotifyPlayerRemoved = this.FindFunction("NotifyPlayerRemoved", true);
        var funcManaged = __fn_NotifyPlayerRemoved;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RemovedPlayer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyPlayerAdded;
    /// <summary>
    /// Notifies all interactions that a new player has been added to the list of active players.
    /// </summary>
    /// <param name="PlayerIndex">
    /// the index [into the GamePlayers array] where the player was inserted
    /// </param>
    /// <param name="AddedPlayer">
    /// the player that was added
    /// </param>
    public unsafe virtual void NotifyPlayerAdded(int PlayerIndex, BmSDK.Engine.LocalPlayer AddedPlayer)
    {
        if (__fn_NotifyPlayerAdded?.IsValid != true) __fn_NotifyPlayerAdded = this.FindFunction("NotifyPlayerAdded", true);
        var funcManaged = __fn_NotifyPlayerAdded;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AddedPlayer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawTransitionMessage;
    /// <summary>
    /// Print a centered transition message with a drop shadow.
    /// </summary>
    public unsafe virtual void DrawTransitionMessage(BmSDK.Engine.Canvas Canvas, BmSDK.FString Message)
    {
        if (__fn_DrawTransitionMessage?.IsValid != true) __fn_DrawTransitionMessage = this.FindFunction("DrawTransitionMessage", true);
        var funcManaged = __fn_DrawTransitionMessage;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Message, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawTransition;
    /// <summary>
    /// Displays the transition screen.
    /// </summary>
    /// <param name="Canvas">
    /// The canvas to use for rendering.
    /// </param>
    public unsafe virtual void DrawTransition(BmSDK.Engine.Canvas Canvas)
    {
        if (__name_DrawTransition.Index == 0) __name_DrawTransition = new("DrawTransition");
        var funcManaged = this.FindFunction(__name_DrawTransition, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PostRender;
    /// <summary>
    /// Called after rendering the player views and HUDs to render menus, the console, etc. This is the last rendering call in the render loop
    /// </summary>
    /// <param name="Canvas">
    /// The canvas to use for rendering.
    /// </param>
    public unsafe virtual void PostRender(BmSDK.Engine.Canvas Canvas)
    {
        if (__fn_PostRender?.IsValid != true) __fn_PostRender = this.FindFunction("PostRender", true);
        var funcManaged = __fn_PostRender;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawTitleSafeArea;
    /// <summary>
    /// Draw the safe area using the current TitleSafeZone settings
    /// </summary>
    public unsafe virtual void DrawTitleSafeArea(BmSDK.Engine.Canvas Canvas)
    {
        if (__fn_DrawTitleSafeArea?.IsValid != true) __fn_DrawTitleSafeArea = this.FindFunction("DrawTitleSafeArea", true);
        var funcManaged = __fn_DrawTitleSafeArea;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Tick;
    /// <summary>
    /// Called every frame to allow the game viewport to update time based state.
    /// </summary>
    /// <param name="DeltaTime">
    /// The time since the last call to Tick.
    /// </param>
    public unsafe virtual void Tick(float DeltaTime)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSubtitleRegion;
    /// <summary>
    /// called before rending subtitles to allow the game viewport to determine the size of the subtitle area
    /// </summary>
    public unsafe virtual void GetSubtitleRegion(out System.Numerics.Vector2 MinPos, out System.Numerics.Vector2 MaxPos)
    {
        if (__fn_GetSubtitleRegion?.IsValid != true) __fn_GetSubtitleRegion = this.FindFunction("GetSubtitleRegion", true);
        var funcManaged = __fn_GetSubtitleRegion;
        byte* paramsPtr = stackalloc byte[16];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MinPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinPos, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out MaxPos);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MaxPos, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        MinPos = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector2>(paramsPtr + 0);
        MaxPos = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector2>(paramsPtr + 8);
        return;
    }

    private static BmSDK.Function __fn_LayoutPlayers;
    /// <summary>
    /// Called before rendering to allow the game viewport to allocate subregions to players.
    /// </summary>
    public unsafe virtual void LayoutPlayers()
    {
        if (__fn_LayoutPlayers?.IsValid != true) __fn_LayoutPlayers = this.FindFunction("LayoutPlayers", true);
        var funcManaged = __fn_LayoutPlayers;
        byte* paramsPtr = stackalloc byte[5];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateActiveSplitscreenType;
    /// <summary>
    /// Sets the value of ActiveSplitscreenConfiguration based on the desired split-screen layout type, current number of players, and any other factors that might affect the way the screen should be layed out.
    /// </summary>
    public unsafe virtual void UpdateActiveSplitscreenType()
    {
        if (__fn_UpdateActiveSplitscreenType?.IsValid != true) __fn_UpdateActiveSplitscreenType = this.FindFunction("UpdateActiveSplitscreenType", true);
        var funcManaged = __fn_UpdateActiveSplitscreenType;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSplitscreenConfiguration;
    /// <returns>
    /// the actual splitscreen type being used, taking into account the number of players.
    /// </returns>
    public unsafe virtual BmSDK.Engine.GameViewportClient.ESplitScreenType GetSplitscreenConfiguration()
    {
        if (__fn_GetSplitscreenConfiguration?.IsValid != true) __fn_GetSplitscreenConfiguration = this.FindFunction("GetSplitscreenConfiguration", true);
        var funcManaged = __fn_GetSplitscreenConfiguration;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.GameViewportClient.ESplitScreenType>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetSplitscreenConfiguration;
    /// <summary>
    /// Sets the screen layout configuration that the player wishes to use when in split-screen mode.
    /// </summary>
    public unsafe virtual void SetSplitscreenConfiguration(BmSDK.Engine.GameViewportClient.ESplitScreenType SplitType)
    {
        if (__fn_SetSplitscreenConfiguration?.IsValid != true) __fn_SetSplitscreenConfiguration = this.FindFunction("SetSplitscreenConfiguration", true);
        var funcManaged = __fn_SetSplitscreenConfiguration;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SplitType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GameSessionEnded;
    /// <summary>
    /// Called when the current map is being unloaded. Cleans up any references which would prevent garbage collection.
    /// </summary>
    public unsafe virtual void GameSessionEnded()
    {
        if (__fn_GameSessionEnded?.IsValid != true) __fn_GameSessionEnded = this.FindFunction("GameSessionEnded", true);
        var funcManaged = __fn_GameSessionEnded;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InsertInteraction;
    /// <summary>
    /// Inserts an interaction into the GlobalInteractions array at the specified index
    /// </summary>
    /// <param name="NewInteraction">
    /// the interaction that should be inserted into the array
    /// </param>
    /// <returns>
    /// the position in the GlobalInteractions array where the element was placed, or -1 if the element wasn't added to the array for some reason
    /// </returns>
    public unsafe virtual int InsertInteraction(BmSDK.Engine.Interaction NewInteraction, int InIndex = default)
    {
        if (__fn_InsertInteraction?.IsValid != true) __fn_InsertInteraction = this.FindFunction("InsertInteraction", true);
        var funcManaged = __fn_InsertInteraction;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewInteraction, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_CreateInitialPlayer;
    /// <summary>
    /// Create the game's initial player at startup. First search for a player that is signed into the OnlineSubsystem; if none are found, create a player with a ControllerId of 0.
    /// </summary>
    /// <param name="OutError">
    /// receives the error string if an error occurs while creating the player.
    /// </param>
    /// <returns>
    /// TRUE if a player was successfully created.
    /// </returns>
    public unsafe virtual bool CreateInitialPlayer(out BmSDK.FString OutError)
    {
        if (__fn_CreateInitialPlayer?.IsValid != true) __fn_CreateInitialPlayer = this.FindFunction("CreateInitialPlayer", true);
        var funcManaged = __fn_CreateInitialPlayer;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        OutError = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_Init;
    /// <summary>
    /// Initialize the game viewport.
    /// </summary>
    /// <param name="OutError">
    /// If an error occurs, returns the error description.
    /// </param>
    /// <returns>
    /// False if an error occurred, true if the viewport was initialized successfully.
    /// </returns>
    public unsafe virtual bool Init(out BmSDK.FString OutError)
    {
        if (__name_Init.Index == 0) __name_Init = new("Init");
        var funcManaged = this.FindFunction(__name_Init, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        OutError = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_FindPlayerByControllerId;
    /// <summary>
    /// Finds a player by controller ID.
    /// </summary>
    /// <param name="ControllerId">
    /// The controller ID to search for.
    /// </param>
    /// <returns>
    /// None or the player with matching controller ID.
    /// </returns>
    public unsafe virtual BmSDK.Engine.LocalPlayer FindPlayerByControllerId(int ControllerId)
    {
        if (__fn_FindPlayerByControllerId?.IsValid != true) __fn_FindPlayerByControllerId = this.FindFunction("FindPlayerByControllerId", true);
        var funcManaged = __fn_FindPlayerByControllerId;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.LocalPlayer>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_RemovePlayer;
    /// <summary>
    /// Removes a player.
    /// </summary>
    /// <returns>
    /// whether the player was successfully removed. Removal is not allowed while connected to a server.
    /// </returns>
    public unsafe virtual bool RemovePlayer(BmSDK.Engine.LocalPlayer ExPlayer)
    {
        if (__fn_RemovePlayer?.IsValid != true) __fn_RemovePlayer = this.FindFunction("RemovePlayer", true);
        var funcManaged = __fn_RemovePlayer;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_CreatePlayer;
    /// <summary>
    /// Adds a new player.
    /// </summary>
    /// <param name="ControllerId">
    /// The controller ID the player should accept input from.
    /// </param>
    /// <param name="OutError">
    /// If no player is returned, OutError will contain a string describing the reason.
    /// </param>
    /// <returns>
    /// The player which was created.
    /// </returns>
    public unsafe virtual BmSDK.Engine.LocalPlayer CreatePlayer(int ControllerId, out BmSDK.FString OutError, bool bSpawnActor)
    {
        if (__fn_CreatePlayer?.IsValid != true) __fn_CreatePlayer = this.FindFunction("CreatePlayer", true);
        var funcManaged = __fn_CreatePlayer;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSpawnActor, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        OutError = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 4);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.LocalPlayer>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_SetCustomInteractionObject;
    /// <summary>
    /// Passing the custom interaction object back to native code to do with it as it likes
    /// </summary>
    public unsafe virtual void SetCustomInteractionObject(BmSDK.Engine.Interaction InInteraction)
    {
        if (__fn_SetCustomInteractionObject?.IsValid != true) __fn_SetCustomInteractionObject = this.FindFunction("SetCustomInteractionObject", true);
        var funcManaged = __fn_SetCustomInteractionObject;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InInteraction, paramsPtr + 0);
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

    private static BmSDK.Function __fn_GetCustomInteractionClass;
    /// <summary>
    /// Defining the above mentioned custom interactions
    /// </summary>
    public unsafe virtual BmSDK.Class GetCustomInteractionClass(int InIndex)
    {
        if (__fn_GetCustomInteractionClass?.IsValid != true) __fn_GetCustomInteractionClass = this.FindFunction("GetCustomInteractionClass", true);
        var funcManaged = __fn_GetCustomInteractionClass;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InIndex, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetNumCustomInteractions;
    /// <summary>
    /// Function that allow for custom numbers of interactions dictated in code
    /// </summary>
    public unsafe virtual int GetNumCustomInteractions()
    {
        if (__fn_GetNumCustomInteractions?.IsValid != true) __fn_GetNumCustomInteractions = this.FindFunction("GetNumCustomInteractions", true);
        var funcManaged = __fn_GetNumCustomInteractions;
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

    private static BmSDK.Function __fn_GetViewportSize;
    /// <summary>
    /// Retrieve the size of the main viewport.
    /// </summary>
    /// <param name="out_ViewportSize">
    /// out] will be filled in with the size of the main viewport
    /// </param>
    public unsafe virtual void GetViewportSize(out System.Numerics.Vector2 out_ViewportSize)
    {
        if (__fn_GetViewportSize?.IsValid != true) __fn_GetViewportSize = this.FindFunction("GetViewportSize", true);
        var funcManaged = __fn_GetViewportSize;
        byte* paramsPtr = stackalloc byte[8];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out out_ViewportSize);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(out_ViewportSize, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        out_ViewportSize = BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector2>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_ConsoleCommand;
    /// <summary>
    /// Executes a console command in the context of this viewport.
    /// </summary>
    /// <param name="Command">
    /// The command to execute.
    /// </param>
    /// <returns>
    /// The output of the command will be returned.
    /// </returns>
    public unsafe virtual BmSDK.FString ConsoleCommand(BmSDK.FString Command)
    {
        if (__fn_ConsoleCommand?.IsValid != true) __fn_ConsoleCommand = this.FindFunction("ConsoleCommand", true);
        var funcManaged = __fn_ConsoleCommand;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Command, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_HandleInputChar;
    /// <summary>
    /// Provides script-only child classes the opportunity to handle character input (typing) events received from the viewport. This delegate is called before the character event is passed to the interactions array for processing.
    /// </summary>
    /// <param name="ControllerId">
    /// the controller that generated this character input event
    /// </param>
    /// <param name="Unicode">
    /// the character that was typed
    /// </param>
    /// <returns>
    /// return TRUE to indicate that the input event was handled. if the return value is TRUE, this input event will not be passed to the interactions array.
    /// </returns>
    public unsafe virtual bool HandleInputChar(int ControllerId, BmSDK.FString Unicode)
    {
        if (__name_HandleInputChar.Index == 0) __name_HandleInputChar = new("HandleInputChar");
        var funcManaged = this.FindFunction(__name_HandleInputChar, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Unicode, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.FName __name_HandleInputAxis;
    /// <summary>
    /// Provides script-only child classes the opportunity to handle input axis events received from the viewport. This delegate is called before the input axis event is passed to the interactions array for processing.
    /// </summary>
    /// <param name="ControllerId">
    /// the controller that generated this input axis event
    /// </param>
    /// <param name="Key">
    /// the name of the axis that moved (KEY_MouseX, KEY_XboxTypeS_LeftX, etc.)
    /// </param>
    /// <param name="Delta">
    /// the movement delta for the axis
    /// </param>
    /// <param name="DeltaTime">
    /// the time (in seconds) since the last axis update.
    /// </param>
    /// <param name="bGamepad">
    /// input came from gamepad (ie xbox controller)
    /// </param>
    /// <returns>
    /// return TRUE to indicate that the input event was handled. if the return value is TRUE, this input event will not be passed to the interactions array.
    /// </returns>
    public unsafe virtual bool HandleInputAxis(int ControllerId, BmSDK.FName Key, float Delta, float DeltaTime, bool bGamepad)
    {
        if (__name_HandleInputAxis.Index == 0) __name_HandleInputAxis = new("HandleInputAxis");
        var funcManaged = this.FindFunction(__name_HandleInputAxis, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Key, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Delta, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bGamepad, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    private static BmSDK.FName __name_HandleInputKey;
    /// <summary>
    /// Provides script-only child classes the opportunity to handle input key events received from the viewport. This delegate is called before the input key event is passed to the interactions array for processing.
    /// </summary>
    /// <param name="ControllerId">
    /// the controller that generated this input key event
    /// </param>
    /// <param name="Key">
    /// the name of the key which an event occured for (KEY_Up, KEY_Down, etc.)
    /// </param>
    /// <param name="EventType">
    /// the type of event which occured (pressed, released, etc.)
    /// </param>
    /// <param name="AmountDepressed">
    /// for analog keys, the depression percent.
    /// </param>
    /// <param name="bGamepad">
    /// input came from gamepad (ie xbox controller)
    /// </param>
    /// <returns>
    /// return TRUE to indicate that the input event was handled. if the return value is TRUE, this input event will not be passed to the interactions array.
    /// </returns>
    public unsafe virtual bool HandleInputKey(int ControllerId, BmSDK.FName Key, BmSDK.GameObject.EInputEvent EventType, float AmountDepressed, bool bGamepad = default)
    {
        if (__name_HandleInputKey.Index == 0) __name_HandleInputKey = new("HandleInputKey");
        var funcManaged = this.FindFunction(__name_HandleInputKey, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Key, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventType, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AmountDepressed, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bGamepad, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    /// <summary>
    /// debug property display functionality
    /// <br/>to interact with this, use "display", "displayall", "displayclear"
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FDebugDisplayProperty
    {
        /// <summary>
        /// the object whose property to display. If this is a class, all objects of that class are drawn.
        /// </summary>
        public unsafe BmSDK.GameObject Obj
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.GameObject>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// name of the property to display
        /// </summary>
        public unsafe BmSDK.FName PropertyName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        /// <summary>
        /// whether PropertyName is a "special" value not directly mapping to a real property (e.g. state name)
        /// </summary>
        public unsafe bool bSpecialProperty
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 12); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 12); }; }
        }

        public readonly bool Equals(FDebugDisplayProperty other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Structure containing all the player splitscreen datas per splitscreen configuration.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public partial record struct FSplitscreenData
    {
        public unsafe BmSDK.TArray<BmSDK.Engine.GameViewportClient.FPerPlayerSplitscreenData> PlayerData
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.GameViewportClient.FPerPlayerSplitscreenData>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public readonly bool Equals(FSplitscreenData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Structure to store splitscreen data.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FPerPlayerSplitscreenData
    {
        public unsafe float SizeX
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe float SizeY
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe float OriginX
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public unsafe float OriginY
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FPerPlayerSplitscreenData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// The 4 different kinds of safezones
    /// </summary>
    public enum ESafeZoneType : byte
    {
        eSZ_TOP = 0,
        eSZ_BOTTOM = 1,
        eSZ_LEFT = 2,
        eSZ_RIGHT = 3,
        eSZ_MAX = 4,
    }

    /// <summary>
    /// Enum of the different splitscreen types
    /// </summary>
    public enum ESplitScreenType : byte
    {
        /// <summary>
        /// No split
        /// </summary>
        eSST_NONE = 0,
        /// <summary>
        /// 2 player horizontal split
        /// </summary>
        eSST_2P_HORIZONTAL = 1,
        /// <summary>
        /// 2 player vertical split
        /// </summary>
        eSST_2P_VERTICAL = 2,
        /// <summary>
        /// 3 Player split with 1 player on top and 2 on bottom
        /// </summary>
        eSST_3P_FAVOR_TOP = 3,
        /// <summary>
        /// 3 Player split with 1 player on bottom and 2 on top
        /// </summary>
        eSST_3P_FAVOR_BOTTOM = 4,
        /// <summary>
        /// 4 Player split
        /// </summary>
        eSST_4P = 5,
        eSST_MAX = 6,
    }

    /// <summary>
    /// Max/Recommended screen viewable extents as a percentage
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FTitleSafeZoneArea
    {
        public unsafe float MaxPercentX
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe float MaxPercentY
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public unsafe float RecommendedPercentX
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public unsafe float RecommendedPercentY
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FTitleSafeZoneArea other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public unsafe System.IntPtr VfTable_FViewportClient
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }

    public unsafe System.IntPtr VfTable_FExec
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 48); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }
    }

    /// <summary>
    /// The platform-specific viewport which this viewport client is attached to.
    /// </summary>
    public unsafe System.IntPtr Viewport
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 52); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 52); }
    }

    /// <summary>
    /// The platform-specific viewport frame which this viewport is contained by.
    /// </summary>
    public unsafe System.IntPtr ViewportFrame
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 56); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }
    }

    /// <summary>
    /// A list of interactions which have a chance at all input before the player's interactions.
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.Interaction> GlobalInteractions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Interaction>>(Ptr + 60); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }
    }

    /// <summary>
    /// The class for the UI controller
    /// </summary>
    public unsafe BmSDK.Class UIControllerClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    /// <summary>
    /// The viewport's UI controller
    /// </summary>
    public unsafe BmSDK.Engine.UIInteraction UIController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIInteraction>(Ptr + 76); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 76); }
    }

    /// <summary>
    /// The viewport's console. Might be null on consoles
    /// </summary>
    public unsafe BmSDK.Engine._Console ViewportConsole
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine._Console>(Ptr + 80); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 80); }
    }

    /// <summary>
    /// The show flags used by the viewport's players.
    /// </summary>
    public unsafe ulong ShowFlags
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<ulong>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    public unsafe BmSDK.FString LoadingMessage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 92); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 92); }
    }

    public unsafe BmSDK.FString SavingMessage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 104); }
    }

    public unsafe BmSDK.FString ConnectingMessage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 116); }
    }

    public unsafe BmSDK.FString PausedMessage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 128); }
    }

    public unsafe BmSDK.FString PrecachingMessage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 140); }
    }

    /// <summary>
    /// if TRUE then the title safe border is drawn
    /// </summary>
    public unsafe bool bShowTitleSafeZone
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    public unsafe bool bDisplayingUIMouseCursor
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    public unsafe bool bUIMouseCaptureOverride
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    public unsafe bool bOverrideDiffuseAndSpecular
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    /// <summary>
    /// If TRUE, this viewport is a play in editor viewport
    /// </summary>
    public unsafe bool bIsPlayInEditorViewport
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    /// <summary>
    /// If TRUE, we will show the OS mouse cursor at all times (only applies to PIE viewports)
    /// </summary>
    public unsafe bool bShowSystemMouseCursor
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    public unsafe bool bCollisionLight
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    /// <summary>
    /// Set to disable world rendering
    /// </summary>
    public unsafe bool bDisableWorldRendering
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    /// <summary>
    /// DEBUG: If TRUE, the GFx UI will NOT be rendered at runtime. Note that to REMOVE GFx functionality permanently, you should compile with WITH_GFx set to 0. This bool is for debugging only.
    /// </summary>
    public unsafe bool bDebugNoGFxUI
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    public unsafe bool bUseHardwareCursorWhenWindowed
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 152); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 152); }
    }

    /// <summary>
    /// border of safe area
    /// </summary>
    public unsafe ref BmSDK.Engine.GameViewportClient.FTitleSafeZoneArea TitleSafeZone
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.GameViewportClient.FTitleSafeZoneArea>(Ptr + 156);

    public unsafe ulong CollisionLightSavedShowFlags
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<ulong>(Ptr + 172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 172); }
    }

    /// <summary>
    /// Array of the screen data needed for all the different splitscreen configurations
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.GameViewportClient.FSplitscreenData> SplitscreenInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.GameViewportClient.FSplitscreenData>>(Ptr + 180); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 180); }
    }

    /// <summary>
    /// The splitscreen layout type that the player wishes to use; this value usually comes from places like the player's profile
    /// </summary>
    public unsafe BmSDK.Engine.GameViewportClient.ESplitScreenType DesiredSplitscreenType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.GameViewportClient.ESplitScreenType>(Ptr + 192); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 192); }
    }

    /// <summary>
    /// The splitscreen type that is actually being used; takes into account the number of players and other factors (such as cinematic mode) that could affect the splitscreen mode that is actually used.
    /// </summary>
    public unsafe BmSDK.Engine.GameViewportClient.ESplitScreenType ActiveSplitscreenType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.GameViewportClient.ESplitScreenType>(Ptr + 193); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 193); }
    }

    /// <summary>
    /// Defaults for intances where there are multiple configs for a certain number of players
    /// </summary>
    public unsafe BmSDK.Engine.GameViewportClient.ESplitScreenType Default2PSplitType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.GameViewportClient.ESplitScreenType>(Ptr + 194); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 194); }
    }

    public unsafe BmSDK.Engine.GameViewportClient.ESplitScreenType Default3PSplitType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.GameViewportClient.ESplitScreenType>(Ptr + 195); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 195); }
    }

    public InlineArray<BmSDK.FString> ProgressMessage => new(2, Ptr + 196, 12, this);

    public unsafe BmSDK.FString ProgressMessage_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 196); }
    }
    public unsafe BmSDK.FString ProgressMessage_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 208); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 208); }
    }

    public unsafe float ProgressTimeOut
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 220); }
    }

    public unsafe float ProgressFadeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.GameViewportClient.FDebugDisplayProperty> DebugProperties
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.GameViewportClient.FDebugDisplayProperty>>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }

    /// <summary>
    /// Stores the pointer to any data needed for scaleform (if defined)
    /// </summary>
    public unsafe System.IntPtr ScaleformInteraction
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }

    public unsafe System.IntPtr __HandleInputKey__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 244); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 244); }
    }

    public unsafe System.IntPtr __HandleInputAxis__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 256); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 256); }
    }

    public unsafe System.IntPtr __HandleInputChar__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 268); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 268); }
    }
}
