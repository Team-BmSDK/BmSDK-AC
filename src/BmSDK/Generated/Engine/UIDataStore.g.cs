namespace BmSDK.Engine;

/// <summary>
/// Base for classes which provide data to the UI subsystem.
/// A data store is how the UI references data in the game. Data stores allow the UI to reference game data in a safe
/// manner, since they encapsulate lifetime management. A data store can be either persistent, in which case it is
/// attached directly to the UIInteraction object and is available to all widgets, or it can be temporary, in which case
/// it is attached to the current scene and is only accessible to the widgets contained by that scene.
/// <para/>
/// Persistent data stores might track information such as UI data for all gametypes or characters. Temporary data
/// stores might track stuff like the name that was entered into some UI value widget. Data stores can provide static
/// information, such as the names of all gametypes, or dynamic information, such as the name of the current gametype.
/// </summary>
public partial class UIDataStore : BmSDK.Engine.UIDataProvider, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UIDataStore", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UIDataStore.
    /// </summary>
    public static UIDataStore DefaultObject => (UIDataStore)StaticClass().DefaultObject;

    internal UIDataStore() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UIDataStore(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_RefreshSubscribers;
    /// <summary>
    /// Loops through the subscriber notify list and calls the delegate letting the subscriber know to refresh their value.
    /// </summary>
    /// <param name="PropertyTag">
    /// the tag associated with the data field that was updated.
    /// </param>
    /// <param name="SourceProvider">
    /// for data stores which contain nested providers, the provider that contains the data which changed.
    /// </param>
    /// <param name="ArrayIndex">
    /// for collection fields, indicates which element was changed. value of INDEX_NONE indicates not an array
    /// or that the entire array was updated.
    /// </param>
    public unsafe virtual void RefreshSubscribers(BmSDK.FName PropertyTag = default, bool bInvalidateValues = default, BmSDK.Engine.UIDataProvider SourceProvider = default, int ArrayIndex = default)
    {
        if (__fn_RefreshSubscribers?.IsValid != true) __fn_RefreshSubscribers = this.FindFunction("RefreshSubscribers", true);
        var funcManaged = __fn_RefreshSubscribers;
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PropertyTag, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInvalidateValues, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SourceProvider, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArrayIndex, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyGameSessionEnded;
    /// <summary>
    /// Called when the current map is being unloaded. Cleans up any references which would prevent garbage collection.
    /// </summary>
    /// <returns>
    /// TRUE indicates that this data store should be automatically unregistered when this game session ends.
    /// </returns>
    public unsafe virtual bool NotifyGameSessionEnded()
    {
        if (__name_NotifyGameSessionEnded.Index == 0) __name_NotifyGameSessionEnded = new("NotifyGameSessionEnded");
        var funcManaged = this.FindFunction(__name_NotifyGameSessionEnded, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SubscriberDetached;
    /// <summary>
    /// Notification that a subscriber is no longer using any values from this data store. Removes the subscriber's RefreshSubscriberValue method
    /// from this data store's list of refresh notifies so that the subscriber no longer refreshes its value when the data store's value changes.
    /// </summary>
    /// <param name="Subscriber">
    /// the subscriber that detached from the data store.
    /// </param>
    public unsafe virtual void SubscriberDetached(BmSDK.Engine.UIDataStoreSubscriber Subscriber)
    {
        if (__fn_SubscriberDetached?.IsValid != true) __fn_SubscriberDetached = this.FindFunction("SubscriberDetached", true);
        var funcManaged = __fn_SubscriberDetached;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Subscriber, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SubscriberAttached;
    /// <summary>
    /// Notification that a subscriber is using a value from this data store. Adds the subscriber's RefreshSubscriberValue method
    /// to this data store's list of refresh notifies so that the subscriber can refresh its value when the data store's value changes.
    /// </summary>
    /// <param name="Subscriber">
    /// the subscriber that attached to the data store.
    /// </param>
    public unsafe virtual void SubscriberAttached(BmSDK.Engine.UIDataStoreSubscriber Subscriber)
    {
        if (__fn_SubscriberAttached?.IsValid != true) __fn_SubscriberAttached = this.FindFunction("SubscriberAttached", true);
        var funcManaged = __fn_SubscriberAttached;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Subscriber, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Unregistered;
    /// <summary>
    /// Called when this data store is removed from the data store manager's list of active data stores.
    /// </summary>
    /// <param name="PlayerOwner">
    /// the player that will be associated with this DataStore. Only relevant if this data store is
    /// associated with a particular player; NULL if this is a global data store.
    /// </param>
    public unsafe virtual void Unregistered(BmSDK.Engine.LocalPlayer PlayerOwner)
    {
        if (__name_Unregistered.Index == 0) __name_Unregistered = new("Unregistered");
        var funcManaged = this.FindFunction(__name_Unregistered, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerOwner, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Registered;
    /// <summary>
    /// Called when this data store is added to the data store manager's list of active data stores.
    /// </summary>
    /// <param name="PlayerOwner">
    /// the player that will be associated with this DataStore. Only relevant if this data store is
    /// associated with a particular player; NULL if this is a global data store.
    /// </param>
    public unsafe virtual void Registered(BmSDK.Engine.LocalPlayer PlayerOwner)
    {
        if (__name_Registered.Index == 0) __name_Registered = new("Registered");
        var funcManaged = this.FindFunction(__name_Registered, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerOwner, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnDataStoreValueUpdated;
    /// <summary>
    /// This delegate is called whenever the values exposed by this data store have been updated. Provides data stores with a way to
    /// notify subscribers when they should refresh their values from this data store.
    /// </summary>
    /// <param name="SourceDataStore">
    /// the data store that generated the refresh notification
    /// </param>
    /// <param name="bValuesInvalidated">
    /// TRUE if the data values were completely invalidated; suggest a full refresh rather than an update (i.e. in lists)
    /// </param>
    /// <param name="PropertyTag">
    /// the tag associated with the data field that was updated.
    /// </param>
    /// <param name="SourceProvider">
    /// for data stores which contain nested providers, the provider that contains the data which changed.
    /// </param>
    /// <param name="ArrayIndex">
    /// for collection fields, indicates which element was changed. value of INDEX_NONE indicates not an array
    /// or that the entire array was updated.
    /// </param>
    public unsafe virtual void OnDataStoreValueUpdated(BmSDK.Engine.UIDataStore SourceDataStore, bool bValuesInvalidated, BmSDK.FName PropertyTag, BmSDK.Engine.UIDataProvider SourceProvider, int ArrayIndex)
    {
        if (__name_OnDataStoreValueUpdated.Index == 0) __name_OnDataStoreValueUpdated = new("OnDataStoreValueUpdated");
        var funcManaged = this.FindFunction(__name_OnDataStoreValueUpdated, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SourceDataStore, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bValuesInvalidated, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PropertyTag, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SourceProvider, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArrayIndex, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// The name used to access this datastore
    /// </summary>
    public unsafe BmSDK.FName Tag
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 76); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 76); }
    }

    /// <summary>
    /// the list of delegates to call when data exposed by this data store has been updated
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> RefreshSubscriberNotifies
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    public unsafe System.IntPtr __OnDataStoreValueUpdated__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 96); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }
    }
}
