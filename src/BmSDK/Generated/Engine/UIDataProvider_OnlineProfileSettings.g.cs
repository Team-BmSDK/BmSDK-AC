namespace BmSDK.Engine;

/// <summary>
/// This class is responsible for mapping properties in an OnlineGameSettings
/// object to something that the UI system can consume.
/// </summary>
public partial class UIDataProvider_OnlineProfileSettings : BmSDK.Engine.UIDataProvider_OnlinePlayerStorage, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UIDataProvider_OnlineProfileSettings", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UIDataProvider_OnlineProfileSettings.
    /// </summary>
    public static UIDataProvider_OnlineProfileSettings DefaultObject => (UIDataProvider_OnlineProfileSettings)StaticClass().DefaultObject;

    internal UIDataProvider_OnlineProfileSettings() { }

    /// <summary>
    /// Constructs a new UIDataProvider_OnlineProfileSettings
    /// </summary>
    public UIDataProvider_OnlineProfileSettings(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, UIDataProvider_OnlineProfileSettings Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UIDataProvider_OnlineProfileSettings(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlineProfileSettings>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlineProfileSettings>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlineProfileSettings>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlineProfileSettings>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlineProfileSettings>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlineProfileSettings>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlineProfileSettings>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIDataProvider_OnlineProfileSettings>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_RefreshStorageData;
    /// <summary>
    /// Reads this user's storage data from the online subsystem.
    /// </summary>
    public unsafe override void RefreshStorageData()
    {
        if (__name_RefreshStorageData.Index == 0) __name_RefreshStorageData = new("RefreshStorageData");
        var funcManaged = this.FindFunction(__name_RefreshStorageData, false);
        byte* paramsPtr = stackalloc byte[12];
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
    public unsafe override void ClearReadCompleteDelegate(BmSDK.Engine.OnlinePlayerInterface PlayerInterface, byte LocalUserNum)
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
    public unsafe override void AddReadCompleteDelegate(BmSDK.Engine.OnlinePlayerInterface PlayerInterface, byte LocalUserNum)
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
    public unsafe override bool GetData(BmSDK.Engine.OnlinePlayerInterface PlayerInterface, byte LocalUserNum, BmSDK.Engine.OnlinePlayerStorage PlayerStorage)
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
    public unsafe override bool ReadData(BmSDK.Engine.OnlinePlayerInterface PlayerInterface, byte LocalUserNum, int DeviceID, BmSDK.Engine.OnlinePlayerStorage PlayerStorage)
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
}
