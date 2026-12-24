namespace BmSDK.Engine;

/// <summary>
/// Class that manages the UI for the game
/// Replaces UISceneClient
/// </summary>
public partial class UIManager : BmSDK.GameObject, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UIManager", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UIManager.
    /// </summary>
    public static UIManager DefaultObject => (UIManager)StaticClass().DefaultObject;

    internal UIManager() { }

    /// <summary>
    /// Constructs a new UIManager
    /// </summary>
    public UIManager(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, UIManager Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UIManager(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIManager>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIManager>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIManager>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIManager>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIManager>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIManager>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIManager>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIManager>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_NotifyPlayerRemoved;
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
        if (__name_NotifyPlayerRemoved.Index == 0) __name_NotifyPlayerRemoved = new("NotifyPlayerRemoved");
        var funcManaged = this.FindFunction(__name_NotifyPlayerRemoved, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RemovedPlayer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyPlayerAdded;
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
        if (__name_NotifyPlayerAdded.Index == 0) __name_NotifyPlayerAdded = new("NotifyPlayerAdded");
        var funcManaged = this.FindFunction(__name_NotifyPlayerAdded, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AddedPlayer, paramsPtr + 4);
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
        byte* paramsPtr = stackalloc byte[16];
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
}
