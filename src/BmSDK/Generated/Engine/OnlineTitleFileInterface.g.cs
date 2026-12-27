namespace BmSDK.Engine;

/// <summary>
/// This interface provides accessors to the platform specific tile file downloading
/// </summary>
public partial interface OnlineTitleFileInterface : BmSDK.Interface
{
    /// <summary>
    /// Copies the file data into the specified buffer for the specified file
    /// </summary>
    /// <param name="Filename">
    /// the name of the file to read
    /// </param>
    /// <param name="FileContents">
    /// the out buffer to copy the data into
    /// </param>
    /// <returns>
    /// true if the data was copied, false otherwise
    /// </returns>
    public unsafe bool GetTitleFileContents(BmSDK.FString Filename, out BmSDK.TArray<byte> FileContents);

    /// <summary>
    /// Adds the delegate to the list to be notified when a requested file has been read
    /// </summary>
    /// <param name="ReadTitleFileCompleteDelegate">
    /// the delegate to add
    /// </param>
    public unsafe void AddReadTitleFileCompleteDelegate(System.IntPtr ReadTitleFileCompleteDelegate);

    /// <summary>
    /// Delegate fired when a file read from the network platform's title specific storage is complete
    /// </summary>
    /// <param name="bWasSuccessful">
    /// whether the file read was successful or not
    /// </param>
    /// <param name="Filename">
    /// the name of the file this was for
    /// </param>
    public unsafe void OnReadTitleFileComplete(bool bWasSuccessful, BmSDK.FString Filename);
}
