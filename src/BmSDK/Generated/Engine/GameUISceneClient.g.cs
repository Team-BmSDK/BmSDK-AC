namespace BmSDK.Engine;

/// <summary>
/// UISceneClient used when playing a game.
/// </summary>
public partial class GameUISceneClient : BmSDK.Engine.UISceneClient, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.GameUISceneClient", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as GameUISceneClient.
    /// </summary>
    public static GameUISceneClient DefaultObject => (GameUISceneClient)StaticClass().DefaultObject;

    internal GameUISceneClient() { }

    /// <summary>
    /// Constructs a new GameUISceneClient
    /// </summary>
    public GameUISceneClient(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, GameUISceneClient Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected GameUISceneClient(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameUISceneClient>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameUISceneClient>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameUISceneClient>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameUISceneClient>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameUISceneClient>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameUISceneClient>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<GameUISceneClient>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<GameUISceneClient>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_NotifyPlayerRemoved;
    /// <summary>
    /// Called when a player has been removed from the list of active players (i.e. split-screen players)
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
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RemovedPlayer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyPlayerAdded;
    /// <summary>
    /// Called when a new player has been added to the list of active players (i.e. split-screen join)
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
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AddedPlayer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyGameSessionEnded;
    /// <summary>
    /// Called when the current map is being unloaded. Cleans up any references which would prevent garbage collection.
    /// </summary>
    public unsafe virtual void NotifyGameSessionEnded()
    {
        if (__name_NotifyGameSessionEnded.Index == 0) __name_NotifyGameSessionEnded = new("NotifyGameSessionEnded");
        var funcManaged = this.FindFunction(__name_NotifyGameSessionEnded, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyClientTravel;
    /// <summary>
    /// Called when the local player is about to travel to a new URL. This callback should be used to perform any preparation
    /// tasks, such as updating status text and such. All cleanup should be done from NotifyGameSessionEnded, as that function
    /// will be called in some cases where NotifyClientTravel is not.
    /// </summary>
    /// <param name="TravellingPlayer">
    /// the player that received the call to ClientTravel
    /// </param>
    /// <param name="TravelURL">
    /// a string containing the mapname (or IP address) to travel to, along with option key/value pairs
    /// </param>
    /// <param name="TravelType">
    /// indicates whether the player will clear previously added URL options or not.
    /// </param>
    /// <param name="bIsSeamlessTravel">
    /// indicates whether seamless travelling will be used.
    /// </param>
    public unsafe virtual void NotifyClientTravel(BmSDK.Engine.PlayerController TravellingPlayer, BmSDK.FString TravelURL, BmSDK.Engine.Actor.ETravelType TravelType, bool bIsSeamlessTravel)
    {
        if (__name_NotifyClientTravel.Index == 0) __name_NotifyClientTravel = new("NotifyClientTravel");
        var funcManaged = this.FindFunction(__name_NotifyClientTravel, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TravellingPlayer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TravelURL, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TravelType, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bIsSeamlessTravel, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PauseGame;
    /// <summary>
    /// Wrapper for pausing the game.
    /// </summary>
    /// <param name="bDesiredPauseState">
    /// TRUE indicates that the game should be paused.
    /// </param>
    /// <param name="PlayerIndex">
    /// the index [into Engine GamePlayers array] for the player that should be used for pausing the game; can
    /// affect whether the game is actually paused or not (i.e. if the player is an admin in a multi-player match,
    /// for example).
    /// </param>
    public unsafe virtual void PauseGame(bool bDesiredPauseState, int PlayerIndex = default)
    {
        if (__fn_PauseGame?.IsValid != true) __fn_PauseGame = this.FindFunction("PauseGame", true);
        var funcManaged = __fn_PauseGame;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDesiredPauseState, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CanUnpauseInternalUI;
    /// <summary>
    /// Callback which allows the UI to prevent unpausing if scenes which require pausing are still active.
    /// <br/>See: PlayerController.SetPause
    /// </summary>
    public unsafe virtual bool CanUnpauseInternalUI()
    {
        if (__fn_CanUnpauseInternalUI?.IsValid != true) __fn_CanUnpauseInternalUI = this.FindFunction("CanUnpauseInternalUI", true);
        var funcManaged = __fn_CanUnpauseInternalUI;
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

    private static BmSDK.Function __fn_RequestInputProcessingUpdate;
    /// <summary>
    /// Triggers a call to UpdateInputProcessingStatus on the next Tick().
    /// </summary>
    public unsafe virtual void RequestInputProcessingUpdate()
    {
        if (__fn_RequestInputProcessingUpdate?.IsValid != true) __fn_RequestInputProcessingUpdate = this.FindFunction("RequestInputProcessingUpdate", true);
        var funcManaged = __fn_RequestInputProcessingUpdate;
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

    /// <summary>
    /// Cached DeltaTime value from the last Tick() call
    /// </summary>
    public unsafe float LatestDeltaTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 216); }
    }

    /// <summary>
    /// The time (in seconds) that the last "key down" event was recieved from a key that can trigger double-click events
    /// </summary>
    public unsafe double DoubleClickStartTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<double>(Ptr + 220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 220); }
    }

    /// <summary>
    /// The location of the mouse the last time a key press was received. Used to determine when to simulate a double-click
    /// event.
    /// </summary>
    public unsafe ref BmSDK.GameObject.FIntPoint DoubleClickStartPosition
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FIntPoint>(Ptr + 228);

    /// <summary>
    /// map of controllerID to list of keys which were pressed when the UI began processing input
    /// used to ignore the initial "release" key event from keys which were already pressed when the UI began processing input.
    /// </summary>
    public unsafe ref BmSDK.GameObject.FMap_Mirror InitialPressedKeys
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FMap_Mirror>(Ptr + 236);

    /// <summary>
    /// Indicates that the input processing status of the UI has potentially changed; causes UpdateInputProcessingStatus to be called
    /// in the next Tick().
    /// </summary>
    public unsafe bool bUpdateInputProcessingStatus
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 296); }
    }

    /// <summary>
    /// Indicates that the viewport size being used by one or more scenes is out of date; triggers a call to NotifyViewportResized during the
    /// next tick.
    /// </summary>
    public unsafe bool bUpdateSceneViewportSizes
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 296); }
    }

    /// <summary>
    /// Controls whether debug input commands are accepted
    /// </summary>
    public unsafe bool bEnableDebugInput
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 296); }
    }

    /// <summary>
    /// Controls whether debug information about the scene is rendered
    /// </summary>
    public unsafe bool bRenderDebugInfo
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 296); }
    }

    /// <summary>
    /// Controls whether the UI system should prevent the game from recieving input whenever it's active. For games with
    /// interactive menus that remain on-screen during gameplay, you'll want to change this value to FALSE.
    /// </summary>
    public unsafe bool bCaptureUnprocessedInput
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 296); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 296); }
    }

    /// <summary>
    /// The list of navigation aliases to check input support for
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> NavAliases
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 300); }
    }

    /// <summary>
    /// The list of axis input keys to check input support for
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> AxisInputKeys
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 312); }
    }
}
