namespace BmSDK.Engine;

/// <summary>
/// This class is responsible for mapping properties in an OnlineGameSettings object to something that the UI system can consume.
/// </summary>
public partial class UIDataProvider_OnlinePlayerStorage : BmSDK.Engine.UIDataProvider_OnlinePlayerDataBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UIDataProvider_OnlinePlayerStorage", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UIDataProvider_OnlinePlayerStorage.
    /// </summary>
    public static UIDataProvider_OnlinePlayerStorage DefaultObject => (UIDataProvider_OnlinePlayerStorage)StaticClass().DefaultObject;

    internal UIDataProvider_OnlinePlayerStorage() { }

    /// <summary>
    /// Constructs a new UIDataProvider_OnlinePlayerStorage
    /// </summary>
    public UIDataProvider_OnlinePlayerStorage(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, UIDataProvider_OnlinePlayerStorage Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UIDataProvider_OnlinePlayerStorage(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlinePlayerStorage>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlinePlayerStorage>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlinePlayerStorage>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlinePlayerStorage>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlinePlayerStorage>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlinePlayerStorage>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlinePlayerStorage>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlinePlayerStorage>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_OnStorageDeviceChange;
    /// <summary>
    /// Verifies that the device for all of the installed DLC is still valid and reboots the game if not
    /// </summary>
    public unsafe virtual void OnStorageDeviceChange()
    {
        if (__fn_OnStorageDeviceChange?.IsValid != true) __fn_OnStorageDeviceChange = this.FindFunction("OnStorageDeviceChange", true);
        var funcManaged = __fn_OnStorageDeviceChange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnDeviceSelectionComplete;
    /// <summary>
    /// Called once the user has selected their device
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnDeviceSelectionComplete(bool bWasSuccessful)
    {
        if (__fn_OnDeviceSelectionComplete?.IsValid != true) __fn_OnDeviceSelectionComplete = this.FindFunction("OnDeviceSelectionComplete", true);
        var funcManaged = __fn_OnDeviceSelectionComplete;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RefreshStorageData;
    /// <summary>
    /// Reads this user's storage data from the online subsystem.
    /// </summary>
    public unsafe virtual void RefreshStorageData()
    {
        if (__name_RefreshStorageData.Index == 0) __name_RefreshStorageData = new("RefreshStorageData");
        var funcManaged = this.FindFunction(__name_RefreshStorageData, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoginChange;
    /// <summary>
    /// Executes a refetching of the storage data when the login for this player changes
    /// </summary>
    /// <param name="LocalUserNum">
    /// the player that logged in/out
    /// </param>
    public unsafe virtual void OnLoginChange(byte LocalUserNum)
    {
        if (__fn_OnLoginChange?.IsValid != true) __fn_OnLoginChange = this.FindFunction("OnLoginChange", true);
        var funcManaged = __fn_OnLoginChange;
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnReadStorageComplete;
    /// <summary>
    /// Handles the notification that the async read of the storage data is done
    /// </summary>
    /// <param name="bWasSuccessful">
    /// whether the call succeeded or not
    /// </param>
    public unsafe virtual void OnReadStorageComplete(byte LocalUserNum, bool bWasSuccessful)
    {
        if (__fn_OnReadStorageComplete?.IsValid != true) __fn_OnReadStorageComplete = this.FindFunction("OnReadStorageComplete", true);
        var funcManaged = __fn_OnReadStorageComplete;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnUnregister;
    /// <summary>
    /// Clears our delegate for getting login change notifications
    /// </summary>
    public unsafe override void OnUnregister()
    {
        if (__name_OnUnregister.Index == 0) __name_OnUnregister = new("OnUnregister");
        var funcManaged = this.FindFunction(__name_OnUnregister, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnRegister;
    /// <summary>
    /// Binds the player to this provider. Starts the async friends list gathering
    /// </summary>
    /// <param name="InPlayer">
    /// the player that we are retrieving friends for
    /// </param>
    public unsafe override void OnRegister(BmSDK.Engine.LocalPlayer InPlayer)
    {
        if (__name_OnRegister.Index == 0) __name_OnRegister = new("OnRegister");
        var funcManaged = this.FindFunction(__name_OnRegister, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ClearReadCompleteDelegate;
    /// <summary>
    /// Clears the delegate used to notify the gameplay code that the last read request has completed
    /// </summary>
    /// <param name="PlayerInterface">
    /// is the OnlinePlayerInterface used
    /// </param>
    /// <param name="LocalUserNum">
    /// which user to stop watching for read complete notifications
    /// </param>
    public unsafe virtual void ClearReadCompleteDelegate(BmSDK.Engine.OnlinePlayerInterface PlayerInterface, byte LocalUserNum)
    {
        if (__name_ClearReadCompleteDelegate.Index == 0) __name_ClearReadCompleteDelegate = new("ClearReadCompleteDelegate");
        var funcManaged = this.FindFunction(__name_ClearReadCompleteDelegate, false);
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerInterface, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddReadCompleteDelegate;
    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the last read request has completed
    /// </summary>
    /// <param name="PlayerInterface">
    /// is the OnlinePlayerInterface used
    /// </param>
    /// <param name="LocalUserNum">
    /// which user to watch for read complete notifications
    /// </param>
    public unsafe virtual void AddReadCompleteDelegate(BmSDK.Engine.OnlinePlayerInterface PlayerInterface, byte LocalUserNum)
    {
        if (__name_AddReadCompleteDelegate.Index == 0) __name_AddReadCompleteDelegate = new("AddReadCompleteDelegate");
        var funcManaged = this.FindFunction(__name_AddReadCompleteDelegate, false);
        byte* paramsPtr = stackalloc byte[9];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerInterface, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetData;
    /// <summary>
    /// Fetches the requested object from the online layer's cache
    /// </summary>
    /// <param name="PlayerInterface">
    /// is the OnlinePlayerInterface used
    /// </param>
    /// <param name="LocalUserNum">
    /// the user that we are writing the data for
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe virtual bool GetData(BmSDK.Engine.OnlinePlayerInterface PlayerInterface, byte LocalUserNum, BmSDK.Engine.OnlinePlayerStorage PlayerStorage)
    {
        if (__name_GetData.Index == 0) __name_GetData = new("GetData");
        var funcManaged = this.FindFunction(__name_GetData, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerInterface, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerStorage, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.FName __name_ReadData;
    /// <summary>
    /// Reads the data
    /// </summary>
    /// <param name="PlayerInterface">
    /// is the OnlinePlayerInterface used
    /// </param>
    /// <param name="LocalUserNum">
    /// the user that we are reading the data for
    /// </param>
    /// <param name="DeviceID">
    /// device for local read of player data (-1 for no device)
    /// </param>
    /// <param name="PlayerStorage">
    /// the object to copy the results to and contains the list of items to read
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe virtual bool ReadData(BmSDK.Engine.OnlinePlayerInterface PlayerInterface, byte LocalUserNum, int DeviceID, BmSDK.Engine.OnlinePlayerStorage PlayerStorage)
    {
        if (__name_ReadData.Index == 0) __name_ReadData = new("ReadData");
        var funcManaged = this.FindFunction(__name_ReadData, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerInterface, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeviceID, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerStorage, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    /// <summary>
    /// Keeps a list of providers for each storage settings id
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FPlayerStorageArrayProvider
    {
        /// <summary>
        /// The storage settings id that this provider is for
        /// </summary>
        public unsafe int PlayerStorageId
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        public unsafe BmSDK.FName PlayerStorageName
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 4); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4); }; }
        }

        /// <summary>
        /// The provider object to expose the data with
        /// </summary>
        public unsafe BmSDK.Engine.UIDataProvider_OnlinePlayerStorageArray Provider
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataProvider_OnlinePlayerStorageArray>(Ptr + 12); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 12); }; }
        }

        public readonly bool Equals(FPlayerStorageArrayProvider other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// The storage settings that are used to load/save with the online subsystem
    /// </summary>
    public unsafe BmSDK.Engine.OnlinePlayerStorage Profile
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlinePlayerStorage>(Ptr + 80); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 80); }
    }

    /// <summary>
    /// For displaying in the provider tree
    /// </summary>
    public unsafe BmSDK.FName ProviderName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    /// <summary>
    /// If there was an error, it was possible the read was already in progress. This indicates to re-read upon a good completion
    /// </summary>
    public unsafe bool bWasErrorLastRead
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 92) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 92); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 92); }
    }

    /// <summary>
    /// The list of mappings from settings id to their provider
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.UIDataProvider_OnlinePlayerStorage.FPlayerStorageArrayProvider> PlayerStorageArrayProviders
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.UIDataProvider_OnlinePlayerStorage.FPlayerStorageArrayProvider>>(Ptr + 96); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }
    }

    /// <summary>
    /// The amount of storage needed for this game
    /// </summary>
    public unsafe int DeviceStorageSizeNeeded
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 108); }
    }
}
