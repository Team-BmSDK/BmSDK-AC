namespace BmSDK.Engine;

/// <summary>
/// This interface provides accessors to the platform specific content
/// system (ie downloadable content, etc)
/// </summary>
public partial interface OnlineContentInterface : BmSDK.Interface
{
    /// <summary>
    /// Delegate used when the content write request has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    /// <param name="LocalUserNum">
    /// the user that was initiating the data write
    /// </param>
    /// <param name="DeviceID">
    /// the device to write the same game to
    /// </param>
    /// <param name="FriendlyName">
    /// the friendly name of the save game
    /// </param>
    /// <param name="Filename">
    /// the file to write to inside of the content package
    /// </param>
    public unsafe void OnWriteSaveGameDataComplete(bool bWasSuccessful, byte LocalUserNum, int DeviceID, BmSDK.FString FriendlyName, BmSDK.FString Filename, BmSDK.FString SaveFileName);

    /// <summary>
    /// Delegate used when the content read request has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    /// <param name="LocalUserNum">
    /// the user that was initiating the data read
    /// </param>
    /// <param name="DeviceID">
    /// the device that the read was on
    /// </param>
    /// <param name="FriendlyName">
    /// the friendly name of the save game that was returned by enumeration
    /// </param>
    /// <param name="Filename">
    /// the file to read from inside of the content package
    /// </param>
    /// <param name="SaveFileName">
    /// the file name of the save game inside the content package
    /// </param>
    public unsafe void OnReadSaveGameDataComplete(bool bWasSuccessful, byte LocalUserNum, int DeviceID, BmSDK.FString FriendlyName, BmSDK.FString Filename, BmSDK.FString SaveFileName);

    /// <summary>
    /// Returns the number of new and total downloads available for the user
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to check the content download availability for
    /// </param>
    /// <param name="NewDownloads">
    /// out value of the number of new downloads available
    /// </param>
    /// <param name="TotalDownloads">
    /// out value of the number of total downloads available
    /// </param>
    public unsafe void GetAvailableDownloadCounts(byte LocalUserNum, out int NewDownloads, out int TotalDownloads);

    /// <summary>
    /// Called once the download query completes
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnQueryAvailableDownloadsComplete(bool bWasSuccessful);

    /// <summary>
    /// Retrieve the list of content the given user has downloaded or otherwise retrieved
    /// to the local console.
    /// </summary>
    /// <param name="LocalUserNum">
    /// The user to read the content list of
    /// </param>
    /// <param name="ContentType">
    /// the type of content being read
    /// </param>
    /// <param name="ContentList">
    /// The out array that receives the list of all content
    /// </param>
    /// <returns>
    /// OERS_Done if the read has completed, otherwise one of the other states
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.EOnlineEnumerationReadState GetContentList(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineContentType ContentType, out BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineContent> ContentList);

    /// <summary>
    /// Starts an async task that frees any downloaded content resources for that player
    /// </summary>
    /// <param name="LocalUserNum">
    /// The user to clear the content list for
    /// </param>
    /// <param name="ContentType">
    /// the type of content being read
    /// </param>
    public unsafe void ClearContentList(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineContentType ContentType);

    /// <summary>
    /// Starts an async task that retrieves the list of downloaded/savegame content for the player.
    /// </summary>
    /// <param name="LocalUserNum">
    /// The user to read the content list of
    /// </param>
    /// <param name="ContentType">
    /// the type of content being read
    /// </param>
    /// <param name="DeviceID">
    /// optional value to restrict the enumeration to a particular device
    /// </param>
    /// <returns>
    /// true if the read request was issued successfully, false otherwise
    /// </returns>
    public unsafe bool ReadContentList(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineContentType ContentType, int DeviceID = default);

    /// <summary>
    /// Clears the delegate used to notify the gameplay code that the content read request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// The user to read the content list of
    /// </param>
    /// <param name="ContentType">
    /// the type of content being read
    /// </param>
    /// <param name="ReadContentCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearReadContentComplete(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineContentType ContentType, System.IntPtr ReadContentCompleteDelegate);

    /// <summary>
    /// Adds the delegate used to notify the gameplay code that the content read request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// The user to read the content list of
    /// </param>
    /// <param name="ContentType">
    /// the type of content being read
    /// </param>
    /// <param name="ReadContentCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddReadContentComplete(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineContentType ContentType, System.IntPtr ReadContentCompleteDelegate);

    /// <summary>
    /// Delegate used when the content read request has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnReadContentComplete(bool bWasSuccessful);

    /// <summary>
    /// Removes the delegate from the set of delegates that are notified
    /// </summary>
    /// <param name="LocalUserNum">
    /// whether to watch for changes on a specific slot or all slots
    /// </param>
    public unsafe void ClearContentChangeDelegate(System.IntPtr ContentDelegate, byte LocalUserNum = default);

    /// <summary>
    /// Adds the delegate used to notify the gameplay code that (downloaded) content changed
    /// </summary>
    /// <param name="LocalUserNum">
    /// whether to watch for changes on a specific slot or all slots
    /// </param>
    public unsafe void AddContentChangeDelegate(System.IntPtr ContentDelegate, byte LocalUserNum = default);

    /// <summary>
    /// Delegate used in content change (add or deletion) notifications
    /// for any user
    /// </summary>
    public unsafe void OnContentChange();
}
