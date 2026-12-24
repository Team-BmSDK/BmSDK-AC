namespace BmSDK.Engine;

/// <summary>
/// This interface provides accessors to the platform specific system methods,
/// features that do not pertain to a single user but to the game as a whole.
/// </summary>
public partial interface OnlineSystemInterface : BmSDK.Interface
{
    /// <summary>
    /// Removes the delegate from the notify list
    /// </summary>
    /// <param name="StorageDeviceChangeDelegate">
    /// the delegate to remove
    /// </param>
    public unsafe void ClearStorageDeviceChangeDelegate(System.IntPtr StorageDeviceChangeDelegate);

    /// <summary>
    /// Adds the delegate to the list to be notified when a storage device changes
    /// </summary>
    /// <param name="StorageDeviceChangeDelegate">
    /// the delegate to add
    /// </param>
    public unsafe void AddStorageDeviceChangeDelegate(System.IntPtr StorageDeviceChangeDelegate);

    /// <summary>
    /// Delegate fired when a storage device change is detected
    /// </summary>
    public unsafe void OnStorageDeviceChange();

    /// <summary>
    /// Removes the delegate from the notify list
    /// </summary>
    /// <param name="ConnectionStatusDelegate">
    /// the delegate to remove
    /// </param>
    public unsafe void ClearConnectionStatusChangeDelegate(System.IntPtr ConnectionStatusDelegate);

    /// <summary>
    /// Adds the delegate to the list to be notified when the connection status changes
    /// </summary>
    /// <param name="ConnectionStatusDelegate">
    /// the delegate to add
    /// </param>
    public unsafe void AddConnectionStatusChangeDelegate(System.IntPtr ConnectionStatusDelegate);

    /// <summary>
    /// Delegate fire when the online server connection state changes
    /// </summary>
    /// <param name="ConnectionStatus">
    /// the new connection status
    /// </param>
    public unsafe void OnConnectionStatusChange(BmSDK.Engine.OnlineSubsystem.EOnlineServerConnectionStatus ConnectionStatus);

    /// <summary>
    /// Determines if the specified controller is connected or not
    /// </summary>
    /// <param name="ControllerId">
    /// the controller to query
    /// </param>
    /// <returns>
    /// true if connected, false otherwise
    /// </returns>
    public unsafe bool IsControllerConnected(int ControllerId);

    /// <summary>
    /// Removes the delegate used to notify the gameplay code that the controller state changed
    /// </summary>
    /// <param name="ControllerChangeDelegate">
    /// the delegate to remove
    /// </param>
    public unsafe void ClearControllerChangeDelegate(System.IntPtr ControllerChangeDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the controller state changed
    /// </summary>
    /// <param name="ControllerChangeDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddControllerChangeDelegate(System.IntPtr ControllerChangeDelegate);

    /// <summary>
    /// Delegate fired when the controller becomes dis/connected
    /// </summary>
    /// <param name="ControllerId">
    /// the id of the controller that changed connection state
    /// </param>
    /// <param name="bIsConnected">
    /// whether the controller connected (true) or disconnected (false)
    /// </param>
    public unsafe void OnControllerChange(int ControllerId, bool bIsConnected);

    /// <summary>
    /// Removes the delegate from the notification list
    /// </summary>
    /// <param name="ExternalUIDelegate">
    /// the delegate to remove
    /// </param>
    public unsafe void ClearExternalUIChangeDelegate(System.IntPtr ExternalUIDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that external UI state
    /// changed (opened/closed)
    /// </summary>
    /// <param name="ExternalUIDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddExternalUIChangeDelegate(System.IntPtr ExternalUIDelegate);

    /// <summary>
    /// Delegate fired when an external UI display state changes (opening/closing)
    /// </summary>
    /// <param name="bIsOpening">
    /// whether the external UI is opening or closing
    /// </param>
    public unsafe void OnExternalUIChange(bool bIsOpening);

    /// <summary>
    /// Adds the delegate used to notify the gameplay code that link status changed
    /// </summary>
    /// <param name="LinkStatusDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddLinkStatusChangeDelegate(System.IntPtr LinkStatusDelegate);

    /// <summary>
    /// Delegate fired when the network link status changes
    /// </summary>
    /// <param name="bIsConnected">
    /// whether the link is currently connected or not
    /// </param>
    public unsafe void OnLinkStatusChange(bool bIsConnected);
}
