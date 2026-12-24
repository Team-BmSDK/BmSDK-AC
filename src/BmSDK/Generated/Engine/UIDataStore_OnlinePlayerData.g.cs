namespace BmSDK.Engine;

/// <summary>
/// This class is responsible for retrieving the friends list from the online
/// subsystem and populating the UI with that data.
/// </summary>
public partial class UIDataStore_OnlinePlayerData : BmSDK.Engine.UIDataStore_Remote, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UIDataStore_OnlinePlayerData", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UIDataStore_OnlinePlayerData.
    /// </summary>
    public static UIDataStore_OnlinePlayerData DefaultObject => (UIDataStore_OnlinePlayerData)StaticClass().DefaultObject;

    internal UIDataStore_OnlinePlayerData() { }

    /// <summary>
    /// Constructs a new UIDataStore_OnlinePlayerData
    /// </summary>
    public UIDataStore_OnlinePlayerData(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, UIDataStore_OnlinePlayerData Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UIDataStore_OnlinePlayerData(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore_OnlinePlayerData>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_OnlinePlayerData>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore_OnlinePlayerData>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_OnlinePlayerData>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_OnlinePlayerData>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_OnlinePlayerData>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataStore_OnlinePlayerData>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataStore_OnlinePlayerData>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_GetCachedPlayerStorage;
    /// <summary>
    /// Retrieves a player storage which has been cached by the online subsystem.
    /// </summary>
    /// <param name="ControllerId">
    /// the controller ID for the player to retrieve the profile for.
    /// </param>
    /// <returns>
    /// a player storage which was previously created and cached by the online subsystem for
    /// the specified controller id.
    /// </returns>
    public unsafe virtual BmSDK.Engine.OnlinePlayerStorage GetCachedPlayerStorage(int ControllerId)
    {
        if (__fn_GetCachedPlayerStorage?.IsValid != true) __fn_GetCachedPlayerStorage = this.FindFunction("GetCachedPlayerStorage", true);
        var funcManaged = __fn_GetCachedPlayerStorage;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlinePlayerStorage>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetCachedPlayerProfile;
    /// <summary>
    /// Retrieves a player profile which has been cached by the online subsystem.
    /// </summary>
    /// <param name="ControllerId">
    /// the controller ID for the player to retrieve the profile for.
    /// </param>
    /// <returns>
    /// a player profile which was previously created and cached by the online subsystem for
    /// the specified controller id.
    /// </returns>
    public unsafe virtual BmSDK.Engine.OnlineProfileSettings GetCachedPlayerProfile(int ControllerId)
    {
        if (__fn_GetCachedPlayerProfile?.IsValid != true) __fn_GetCachedPlayerProfile = this.FindFunction("GetCachedPlayerProfile", true);
        var funcManaged = __fn_GetCachedPlayerProfile;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineProfileSettings>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ClearDelegates;
    public unsafe virtual void ClearDelegates()
    {
        if (__fn_ClearDelegates?.IsValid != true) __fn_ClearDelegates = this.FindFunction("ClearDelegates", true);
        var funcManaged = __fn_ClearDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterDelegates;
    /// <summary>
    /// Registers the delegates with the providers so we can know when async data changes
    /// </summary>
    public unsafe virtual void RegisterDelegates()
    {
        if (__fn_RegisterDelegates?.IsValid != true) __fn_RegisterDelegates = this.FindFunction("RegisterDelegates", true);
        var funcManaged = __fn_RegisterDelegates;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnPlayerDataChange;
    /// <summary>
    /// Refetches the player's nick name from the online subsystem
    /// </summary>
    public unsafe virtual void OnPlayerDataChange()
    {
        if (__fn_OnPlayerDataChange?.IsValid != true) __fn_OnPlayerDataChange = this.FindFunction("OnPlayerDataChange", true);
        var funcManaged = __fn_OnPlayerDataChange;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnLoginChange;
    /// <summary>
    /// Refetches the player's nick name from the online subsystem
    /// </summary>
    /// <param name="LocalUserNum">
    /// the player that logged in/out
    /// </param>
    public unsafe virtual void OnLoginChange(byte LocalUserNum)
    {
        if (__fn_OnLoginChange?.IsValid != true) __fn_OnLoginChange = this.FindFunction("OnLoginChange", true);
        var funcManaged = __fn_OnLoginChange;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnUnregister;
    /// <summary>
    /// Clears our delegate for getting login change notifications
    /// </summary>
    public unsafe virtual void OnUnregister()
    {
        if (__fn_OnUnregister?.IsValid != true) __fn_OnUnregister = this.FindFunction("OnUnregister", true);
        var funcManaged = __fn_OnUnregister;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnRegister;
    /// <summary>
    /// Binds the player to this provider. Starts the async friends list gathering
    /// </summary>
    /// <param name="InPlayer">
    /// the player that we are retrieving friends for
    /// </param>
    public unsafe virtual void OnRegister(BmSDK.Engine.LocalPlayer InPlayer)
    {
        if (__fn_OnRegister?.IsValid != true) __fn_OnRegister = this.FindFunction("OnRegister", true);
        var funcManaged = __fn_OnRegister;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnSettingProviderChanged;
    public unsafe virtual void OnSettingProviderChanged(BmSDK.Engine.UIDataProvider SourceProvider, BmSDK.FName SettingsName = default)
    {
        if (__fn_OnSettingProviderChanged?.IsValid != true) __fn_OnSettingProviderChanged = this.FindFunction("OnSettingProviderChanged", true);
        var funcManaged = __fn_OnSettingProviderChanged;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SourceProvider, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SettingsName, paramsPtr + 4);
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
    /// Provides access to the player's online friends list
    /// </summary>
    public unsafe BmSDK.Engine.UIDataProvider_OnlineFriends FriendsProvider
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataProvider_OnlineFriends>(Ptr + 108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 108); }
    }

    /// <summary>
    /// Holds the player controller that this data store is associated with
    /// </summary>
    public unsafe int PlayerControllerId
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 112); }
    }

    /// <summary>
    /// The online nick name for the player
    /// </summary>
    public unsafe BmSDK.FString PlayerNick
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 116); }
    }

    /// <summary>
    /// The name of the OnlineProfileSettings class to use as the default
    /// </summary>
    public unsafe BmSDK.FString ProfileSettingsClassName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 128); }
    }

    /// <summary>
    /// The class that should be created when a player is bound to this data store
    /// </summary>
    public unsafe BmSDK.Class ProfileSettingsClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 140); }
    }

    /// <summary>
    /// Provides access to the player's profile data
    /// </summary>
    public unsafe BmSDK.Engine.UIDataProvider_OnlineProfileSettings ProfileProvider
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataProvider_OnlineProfileSettings>(Ptr + 144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 144); }
    }

    /// <summary>
    /// The name of the OnlinePlayerStorage class to use as the default
    /// </summary>
    public unsafe BmSDK.FString PlayerStorageClassName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 148); }
    }

    /// <summary>
    /// The class that should be created when a player is bound to this data store
    /// </summary>
    public unsafe BmSDK.Class PlayerStorageClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 160); }
    }

    /// <summary>
    /// Provides access to the player's storage data
    /// </summary>
    public unsafe BmSDK.Engine.UIDataProvider_OnlinePlayerStorage StorageProvider
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataProvider_OnlinePlayerStorage>(Ptr + 164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 164); }
    }

    /// <summary>
    /// Provides access to the list of achievements for this player
    /// </summary>
    public unsafe BmSDK.Engine.UIDataProvider_PlayerAchievements AchievementsProvider
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIDataProvider_PlayerAchievements>(Ptr + 168); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 168); }
    }

    /// <summary>
    /// The name of the data provider class to use as the default for friends
    /// </summary>
    public unsafe BmSDK.FString FriendsProviderClassName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 172); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 172); }
    }

    /// <summary>
    /// The class that should be created when a player is bound to this data store
    /// </summary>
    public unsafe BmSDK.Class FriendsProviderClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 184); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 184); }
    }

    /// <summary>
    /// The name of the data provider class to use as the default for enumerating achievements
    /// </summary>
    public unsafe BmSDK.FString AchievementsProviderClassName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(Ptr + 188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 188); }
    }

    /// <summary>
    /// The class that should be created when a player is bound to this data store for providing achievements data to the UI
    /// </summary>
    public unsafe BmSDK.Class AchievementsProviderClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 200); }
    }
}
