namespace BmSDK.Engine;

/// <summary>
/// This interface deals with uploading, finding, and downloading of in game
/// created binary data (screenshots, demo recordings, ghosts, etc.)
/// </summary>
public partial interface OnlineCommunityContentInterface : BmSDK.Interface
{
    /// <summary>
    /// Supplies a player defined rating for the specified content
    /// </summary>
    /// <param name="PlayerNum">
    /// the controller number associated with the player
    /// </param>
    /// <param name="FileToRate">
    /// the information for the file that is being rated
    /// </param>
    /// <param name="NewRating">
    /// the new rating the player has given for this content
    /// </param>
    public unsafe void RateContent(byte PlayerNum, out BmSDK.Engine.OnlineSubsystem.FCommunityContentFile FileToRate, int NewRating);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="GetContentPayloadCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearGetContentPayloadCompleteDelegate(System.IntPtr GetContentPayloadCompleteDelegate);

    /// <summary>
    /// Adds the delegate to the list that will be notified when the task completes
    /// </summary>
    /// <param name="GetContentPayloadCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddGetContentPayloadCompleteDelegate(System.IntPtr GetContentPayloadCompleteDelegate);

    /// <summary>
    /// Delegate fired when the async get content payload task has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    /// <param name="FileDownloaded">
    /// the information for the file that was downloaded
    /// </param>
    /// <param name="Payload">
    /// the out array that receives contents of the file/blob data that was downloaded
    /// </param>
    public unsafe void OnGetContentPayloadComplete(bool bWasSuccessful, BmSDK.Engine.OnlineSubsystem.FCommunityContentFile FileDownloaded, out BmSDK.TArray<byte> Payload);

    /// <summary>
    /// Copies the contents of the payload into the specified array for the specified file owned
    /// by the specified player
    /// </summary>
    /// <param name="PlayerNum">
    /// the controller number associated with the player
    /// </param>
    /// <param name="FileDownloaded">
    /// the information for the file that was downloaded
    /// </param>
    /// <returns>
    /// true if the async Download task started successfully, false otherwise
    /// </returns>
    public unsafe bool GetContentPayload(byte PlayerNum, out BmSDK.Engine.OnlineSubsystem.FCommunityContentFile FileDownloaded);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="DownloadContentCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearDownloadContentCompleteDelegate(System.IntPtr DownloadContentCompleteDelegate);

    /// <summary>
    /// Adds the delegate to the list that will be notified when the task completes
    /// </summary>
    /// <param name="DownloadContentCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddDownloadContentCompleteDelegate(System.IntPtr DownloadContentCompleteDelegate);

    /// <summary>
    /// Delegate fired when the async download task has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    /// <param name="FileDownloaded">
    /// the information for the file that was downloaded
    /// </param>
    public unsafe void OnDownloadContentComplete(bool bWasSuccessful, BmSDK.Engine.OnlineSubsystem.FCommunityContentFile FileDownloaded);

    /// <summary>
    /// Downloads the contents of the specified file
    /// </summary>
    /// <param name="PlayerNum">
    /// the controller number associated with the player
    /// </param>
    /// <param name="FileToDownload">
    /// the file information that tells the system what to download
    /// </param>
    /// <returns>
    /// true if the async Download task started successfully, false otherwise
    /// </returns>
    public unsafe bool DownloadContent(byte PlayerNum, out BmSDK.Engine.OnlineSubsystem.FCommunityContentFile FileToDownload);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="UploadContentCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearUploadContentCompleteDelegate(System.IntPtr UploadContentCompleteDelegate);

    /// <summary>
    /// Adds the delegate to the list that will be notified when the task completes
    /// </summary>
    /// <param name="UploadContentCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddUploadContentCompleteDelegate(System.IntPtr UploadContentCompleteDelegate);

    /// <summary>
    /// Delegate fired when the async upload task has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    /// <param name="UploadedFile">
    /// the corresponding meta data that was associated with the content
    /// </param>
    public unsafe void OnUploadContentComplete(bool bWasSuccessful, BmSDK.Engine.OnlineSubsystem.FCommunityContentFile UploadedFile);

    /// <summary>
    /// Uploads the contents of the blob to the content server(s)
    /// </summary>
    /// <param name="PlayerNum">
    /// the controller number associated with the player
    /// </param>
    /// <param name="Payload">
    /// the data that is being uploaded
    /// </param>
    /// <param name="MetaData">
    /// metadata describing the content
    /// </param>
    /// <returns>
    /// true if the async upload task started successfully, false otherwise
    /// </returns>
    public unsafe bool UploadContent(byte PlayerNum, out BmSDK.TArray<byte> Payload, out BmSDK.Engine.OnlineSubsystem.FCommunityContentMetadata MetaData);

    /// <summary>
    /// Copies the content file information for the specified player
    /// </summary>
    /// <param name="PlayerNum">
    /// the controller number associated with the player
    /// </param>
    /// <param name="Friend">
    /// the friend to copy the file list for
    /// </param>
    /// <param name="ContentFiles">
    /// out array that is populated with the file list
    /// </param>
    /// <returns>
    /// true if the copy succeeded, false otherwise (still in process, etc.)
    /// </returns>
    public unsafe bool GetFriendsContentList(byte PlayerNum, out BmSDK.Engine.OnlineSubsystem.FOnlineFriend Friend, out BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FCommunityContentFile> ContentFiles);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="ReadFriendsContentListCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearReadFriendsContentListCompleteDelegate(System.IntPtr ReadFriendsContentListCompleteDelegate);

    /// <summary>
    /// Adds the delegate to the list that will be notified when the task completes
    /// </summary>
    /// <param name="ReadFriendsContentListCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddReadFriendsContentListCompleteDelegate(System.IntPtr ReadFriendsContentListCompleteDelegate);

    /// <summary>
    /// Delegate fired when the async read task has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnReadFriendsContentListComplete(bool bWasSuccessful);

    /// <summary>
    /// Starts the async task that reads the list of content that this person can download. The resulting
    /// data includes the information for that file (meta data and rating/download information)
    /// </summary>
    /// <param name="PlayerNum">
    /// the controller number associated with the player
    /// </param>
    /// <param name="Friends">
    /// the set of friends to read the content files for
    /// </param>
    /// <param name="StartAt">
    /// used to read from a list starting a known offset
    /// </param>
    /// <param name="NumToRead">
    /// the number of items to retrieve (-1 means all)
    /// </param>
    /// <returns>
    /// true if the async task succeeded in starting up, false otherwise
    /// </returns>
    public unsafe bool ReadFriendsContentList(byte PlayerNum, out BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineFriend> Friends, int StartAt = default, int NumToRead = default);

    /// <summary>
    /// Copies the content file information for the specified player
    /// </summary>
    /// <param name="PlayerNum">
    /// the controller number associated with the player
    /// </param>
    /// <param name="ContentFiles">
    /// out array that is populated with the file list
    /// </param>
    /// <returns>
    /// true if the copy succeeded, false otherwise (still in process, etc.)
    /// </returns>
    public unsafe bool GetContentList(byte PlayerNum, out BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FCommunityContentFile> ContentFiles);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="ReadContentListCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearReadContentListCompleteDelegate(System.IntPtr ReadContentListCompleteDelegate);

    /// <summary>
    /// Adds the delegate to the list that will be notified when the task completes
    /// </summary>
    /// <param name="ReadContentListCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddReadContentListCompleteDelegate(System.IntPtr ReadContentListCompleteDelegate);

    /// <summary>
    /// Delegate fired when the async read task has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnReadContentListComplete(bool bWasSuccessful);

    /// <summary>
    /// Starts the async task that reads the list of content that this person can download. The resulting
    /// data includes the information for that file (meta data and rating/download information)
    /// </summary>
    /// <param name="PlayerNum">
    /// the controller number associated with the player
    /// </param>
    /// <param name="StartAt">
    /// used to read from a list starting a known offset
    /// </param>
    /// <param name="NumToRead">
    /// the number of items to retrieve (-1 means all)
    /// </param>
    /// <returns>
    /// true if the async task succeeded in starting up, false otherwise
    /// </returns>
    public unsafe bool ReadContentList(byte PlayerNum, int StartAt = default, int NumToRead = default);

    /// <summary>
    /// Shuts down the community content object
    /// </summary>
    public unsafe void Exit();

    /// <summary>
    /// Initializes the community content object
    /// </summary>
    /// <returns>
    /// true if the initialization succeeded, false otherwise
    /// </returns>
    public unsafe bool Init();
}
