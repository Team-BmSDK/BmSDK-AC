namespace BmSDK.Engine;

/// <summary>
/// Tracks all data about the current game state, such as players, objectives, time remaining, current scores, etc. Game data stores
/// can be nested, in that a GameState data store can contain references to other game state data stores. This is useful for
/// isolating the weapon data store associated with a particular player, for example.
/// Game data stores are further divided into two components:
/// &lt;p&gt;
/// Game state data providers: Provides state and static data about a particular instance of a data source, such as a player, weapon,
/// pickup, or game objective. Data providers can generally not be referenced directly by the UI. Instead,
/// they are normally accessed through a game state data store, such as the game state data store associated
/// with the owning player, or the current game info instance.
/// Game state data stores: Acts as the first layer between the game and the UI. Each data store contains a collection of game state
/// data providers, which provide the data for instances of a game object
/// </summary>
public partial class UIDataStore_GameState : BmSDK.Engine.UIDataStore, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UIDataStore_GameState", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UIDataStore_GameState.
    /// </summary>
    public static UIDataStore_GameState DefaultObject => (UIDataStore_GameState)StaticClass().DefaultObject;

    internal UIDataStore_GameState() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UIDataStore_GameState(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore_GameState>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_GameState>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore_GameState>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_GameState>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_GameState>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_GameState>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore_GameState>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_GameState>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_NotifyGameSessionEnded;
    /// <summary>
    /// Called when the current map is being unloaded. Cleans up any references which would prevent garbage collection.
    /// </summary>
    /// <returns>
    /// TRUE indicates that this data store should be automatically unregistered when this game session ends.
    /// </returns>
    public unsafe override bool NotifyGameSessionEnded()
    {
        if (__name_NotifyGameSessionEnded.Index == 0) __name_NotifyGameSessionEnded = new("NotifyGameSessionEnded");
        var funcManaged = this.FindFunction(__name_NotifyGameSessionEnded, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    public unsafe System.IntPtr __OnRefreshDataFieldValue__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 108); }
    }

    private static BmSDK.FName __name_OnRefreshDataFieldValue;
    public unsafe virtual void OnRefreshDataFieldValue()
    {
        if (__name_OnRefreshDataFieldValue.Index == 0) __name_OnRefreshDataFieldValue = new("OnRefreshDataFieldValue");
        var funcManaged = this.FindFunction(__name_OnRefreshDataFieldValue, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }
}
