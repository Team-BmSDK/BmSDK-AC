namespace BmSDK.Engine;

/// <summary>
/// This interface provides extended player functionality not supported by
/// all platforms. The OnlineSubsystem will return NULL when requesting this
/// interface on a platform where it is not supporeted.
/// </summary>
public partial interface OnlinePlayerInterfaceEx : BmSDK.Interface
{
    public unsafe float GetTimeSinceGuideLastClosed();

    public unsafe void CreateInfocastSystem();

    public unsafe void ClearNewInfocastDelegate(System.IntPtr InfocastDelegate);

    public unsafe void AddNewInfocastDelegate(System.IntPtr InfocastDelegate);

    public unsafe void OnNewInfocast(BmSDK.FString Infocast);

    public unsafe bool ShowGuideUI();

    /// <summary>
    /// Clears the delegate used to notify the gameplay code that someone has changed their profile data externally
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user the delegate is interested in
    /// </param>
    /// <param name="ProfileDataChangedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearProfileDataChangedDelegate(byte LocalUserNum, System.IntPtr ProfileDataChangedDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that someone has changed their profile data externally
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user the delegate is interested in
    /// </param>
    /// <param name="ProfileDataChangedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddProfileDataChangedDelegate(byte LocalUserNum, System.IntPtr ProfileDataChangedDelegate);

    /// <summary>
    /// Called when an external change to player profile data has occured
    /// </summary>
    public unsafe void OnProfileDataChanged();

    /// <summary>
    /// Checks the device id to determine if it is still valid (could be removed) and/or
    /// if there is enough space on the specified device
    /// </summary>
    /// <param name="DeviceID">
    /// the device to check
    /// </param>
    /// <param name="SizeNeeded">
    /// the amount of space requested
    /// </param>
    /// <returns>
    /// true if valid, false otherwise
    /// </returns>
    public unsafe bool IsDeviceValid(int DeviceID, int SizeNeeded = default);

    /// <summary>
    /// Fetches the results of the device selection
    /// </summary>
    /// <param name="LocalUserNum">
    /// the player to check the results for
    /// </param>
    /// <param name="DeviceName">
    /// out param that gets a copy of the string
    /// </param>
    /// <returns>
    /// the ID of the device that was selected
    /// <br/>NOTE: Zero means the user hasn't selected one
    /// </returns>
    public unsafe int GetDeviceSelectionResults(byte LocalUserNum, out BmSDK.FString DeviceName);

    /// <summary>
    /// Removes the specified delegate from the list of callbacks
    /// </summary>
    /// <param name="DeviceDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearDeviceSelectionDoneDelegate(byte LocalUserNum, System.IntPtr DeviceDelegate);

    /// <summary>
    /// Adds the delegate used to notify the gameplay code that the user has completed
    /// their device selection
    /// </summary>
    /// <param name="DeviceDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddDeviceSelectionDoneDelegate(byte LocalUserNum, System.IntPtr DeviceDelegate);

    /// <summary>
    /// Delegate used when the device selection request has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnDeviceSelectionComplete(bool bWasSuccessful);

    /// <summary>
    /// Displays the UI that allows the user to choose which device to save content to
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="SizeNeeded">
    /// the size of the data to be saved in bytes
    /// </param>
    /// <param name="bManageStorage">
    /// whether to allow the user to manage their storage or not
    /// </param>
    /// <returns>
    /// TRUE if it was able to show the UI, FALSE if it failed
    /// </returns>
    public unsafe bool ShowDeviceSelectionUI(byte LocalUserNum, int SizeNeeded, bool bForceShowUI = default, bool bManageStorage = default);

    /// <summary>
    /// Displays the marketplace UI for content
    /// </summary>
    /// <param name="LocalUserNum">
    /// the local user viewing available content
    /// </param>
    /// <param name="CategoryMask">
    /// the bitmask to use to filter content by type
    /// </param>
    /// <param name="OfferId">
    /// a specific offer that you want shown
    /// </param>
    public unsafe bool ShowContentMarketplaceUI(byte LocalUserNum, int CategoryMask = default, int OfferId = default);

    /// <summary>
    /// Displays the gamer card UI for the specified player
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="PlayerID">
    /// the id of the player to show the gamer card of
    /// </param>
    /// <returns>
    /// TRUE if it was able to show the UI, FALSE if it failed
    /// </returns>
    public unsafe bool ShowGamerCardUI(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID);
}
