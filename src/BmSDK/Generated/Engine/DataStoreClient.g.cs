namespace BmSDK.Engine;

/// <summary>
/// Creates and manages all globally accessible persistent data stores.
/// </summary>
public partial class DataStoreClient : BmSDK.Engine.UIRoot, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.DataStoreClient", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as DataStoreClient.
    /// </summary>
    public static DataStoreClient DefaultObject => (DataStoreClient)StaticClass().DefaultObject;

    internal DataStoreClient() { }

    /// <summary>
    /// Constructs a new DataStoreClient
    /// </summary>
    public DataStoreClient(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, DataStoreClient Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected DataStoreClient(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DataStoreClient>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DataStoreClient>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DataStoreClient>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DataStoreClient>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DataStoreClient>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DataStoreClient>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<DataStoreClient>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<DataStoreClient>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_NotifyGameSessionEnded;
    /// <summary>
    /// Called when the current map is being unloaded. Cleans up any references which would prevent garbage collection.
    /// </summary>
    public unsafe virtual void NotifyGameSessionEnded()
    {
        if (__fn_NotifyGameSessionEnded?.IsValid != true) __fn_NotifyGameSessionEnded = this.FindFunction("NotifyGameSessionEnded", true);
        var funcManaged = __fn_NotifyGameSessionEnded;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindDataStoreClass;
    /// <summary>
    /// Searches the data store client's data store class arrays for a child of the specified meta class.
    /// </summary>
    /// <param name="RequiredMetaClass">
    /// the data store base class to search for.
    /// </param>
    /// <returns>
    /// a pointer to a child class of RequiredMetaClass that was specified in the ini.
    /// </returns>
    public unsafe virtual BmSDK.Class FindDataStoreClass(BmSDK.Class RequiredMetaClass)
    {
        if (__fn_FindDataStoreClass?.IsValid != true) __fn_FindDataStoreClass = this.FindFunction("FindDataStoreClass", true);
        var funcManaged = __fn_FindDataStoreClass;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RequiredMetaClass, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetPlayerDataStoreClasses;
    /// <summary>
    /// Accessor for grabbing the list of player data store classes.
    /// </summary>
    public unsafe virtual void GetPlayerDataStoreClasses(out BmSDK.TArray<BmSDK.Class> out_DataStoreClasses)
    {
        if (__fn_GetPlayerDataStoreClasses?.IsValid != true) __fn_GetPlayerDataStoreClasses = this.FindFunction("GetPlayerDataStoreClasses", true);
        var funcManaged = __fn_GetPlayerDataStoreClasses;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        out_DataStoreClasses = BmSDK.TArray<BmSDK.Class>.TakeResult(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_UnregisterDataStore;
    /// <summary>
    /// Removes a data store from the GlobalDataStores array.
    /// </summary>
    /// <param name="DataStore">
    /// the data store to remove
    /// </param>
    /// <returns>
    /// TRUE if the data store was successfully removed, or if the data store wasn't in the list.
    /// </returns>
    public unsafe virtual bool UnregisterDataStore(BmSDK.Engine.UIDataStore DataStore)
    {
        if (__fn_UnregisterDataStore?.IsValid != true) __fn_UnregisterDataStore = this.FindFunction("UnregisterDataStore", true);
        var funcManaged = __fn_UnregisterDataStore;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DataStore, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_RegisterDataStore;
    /// <summary>
    /// Adds a new data store to the GlobalDataStores array.
    /// </summary>
    /// <param name="DataStore">
    /// the data store to add
    /// </param>
    /// <param name="PlayerOwner">
    /// if specified, the data store will be added to the list of PlayerDataStores, rather than the list of global data stores
    /// </param>
    /// <returns>
    /// TRUE if the data store was successfully added, or if the data store was already in the list.
    /// </returns>
    public unsafe virtual bool RegisterDataStore(BmSDK.Engine.UIDataStore DataStore, BmSDK.Engine.LocalPlayer PlayerOwner = default)
    {
        if (__fn_RegisterDataStore?.IsValid != true) __fn_RegisterDataStore = this.FindFunction("RegisterDataStore", true);
        var funcManaged = __fn_RegisterDataStore;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DataStore, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerOwner, paramsPtr + 4);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_CreateDataStore;
    /// <summary>
    /// Creates and initializes an instance of the data store class specified.
    /// </summary>
    /// <param name="DataStoreClass">
    /// the data store class to create an instance of. DataStoreClass should be a child class of UUIDataStore
    /// </param>
    /// <returns>
    /// a pointer to an instance of the data store class specified.
    /// </returns>
    public unsafe virtual BmSDK.Engine.UIDataStore CreateDataStore(BmSDK.Class DataStoreClass)
    {
        if (__fn_CreateDataStore?.IsValid != true) __fn_CreateDataStore = this.FindFunction("CreateDataStore", true);
        var funcManaged = __fn_CreateDataStore;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DataStoreClass, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataStore>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_FindDataStore;
    /// <summary>
    /// Finds the data store indicated by DataStoreTag and returns a pointer to it.
    /// </summary>
    /// <param name="DataStoreTag">
    /// A name corresponding to the 'Tag' property of a data store
    /// </param>
    /// <param name="PlayerOwner">
    /// used for resolving the correct data stores in split-screen games.
    /// </param>
    /// <returns>
    /// a pointer to the data store that has a Tag corresponding to DataStoreTag, or NULL if no data were found with that tag.
    /// </returns>
    public unsafe virtual BmSDK.Engine.UIDataStore FindDataStore(BmSDK.FName DataStoreTag, BmSDK.Engine.LocalPlayer PlayerOwner = default)
    {
        if (__fn_FindDataStore?.IsValid != true) __fn_FindDataStore = this.FindFunction("FindDataStore", true);
        var funcManaged = __fn_FindDataStore;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DataStoreTag, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerOwner, paramsPtr + 8);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataStore>(paramsPtr + 12);
    }

    /// <summary>
    /// List of global data store class names to create when the data store client is created.
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> GlobalDataStoreClasses
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 48); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }
    }

    /// <summary>
    /// The list of global persistent data stores.
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.UIDataStore> GlobalDataStores
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.UIDataStore>>(Ptr + 60); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }
    }

    /// <summary>
    /// List of data store class names that should be loaded at initialization time, but not created. Instances of these data stores will be created as they are needed (i.e. PlayerOwner, etc.)
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FString> PlayerDataStoreClassNames
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FString>>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    /// <summary>
    /// Stores the list of dynamic player data store classes that were loaded from PlayerDataStoreClassNames.
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Class> PlayerDataStoreClasses
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Class>>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    /// <summary>
    /// the list of dynamic data stores that are created per-player.
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.DataStoreClient.FPlayerDataStoreGroup> PlayerDataStores
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.DataStoreClient.FPlayerDataStoreGroup>>(Ptr + 96); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }
    }

    /// <summary>
    /// Represents a collection of data stores that are linked to a specific player.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FPlayerDataStoreGroup
    {
        /// <summary>
        /// the player that this group is associated with.
        /// </summary>
        public unsafe BmSDK.Engine.LocalPlayer PlayerOwner
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.LocalPlayer>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// the list of data stores registered for this player.
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.Engine.UIDataStore> DataStores
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.UIDataStore>>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        public readonly bool Equals(FPlayerDataStoreGroup other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }
}
