namespace BmSDK.Engine;

/// <summary>
/// This interface provides functions for reading game specific news and announcements
/// </summary>
public partial interface OnlineNewsInterface : BmSDK.Interface
{
    /// <summary>
    /// Returns the game specific news from the cache
    /// </summary>
    /// <param name="LocalUserNum">
    /// the local user the news is being read for
    /// </param>
    /// <param name="NewsType">
    /// the type of news to read
    /// </param>
    /// <returns>
    /// an empty string if no news was read, otherwise the contents of the read
    /// </returns>
    public unsafe BmSDK.FString GetNews(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineNewsType NewsType);

    /// <summary>
    /// Removes the specified delegate from the notification list
    /// </summary>
    /// <param name="ReadNewsDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearReadNewsCompletedDelegate(System.IntPtr ReadNewsDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that news reading has completed
    /// </summary>
    /// <param name="ReadNewsDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddReadNewsCompletedDelegate(System.IntPtr ReadNewsDelegate);

    /// <summary>
    /// Delegate used in notifying the UI/game that the news read operation completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the read completed ok, false otherwise
    /// </param>
    /// <param name="NewsType">
    /// the type of news this callback is for
    /// </param>
    public unsafe void OnReadNewsCompleted(bool bWasSuccessful, BmSDK.Engine.OnlineSubsystem.EOnlineNewsType NewsType);

    /// <summary>
    /// Reads the game specific news from the online subsystem
    /// </summary>
    /// <param name="LocalUserNum">
    /// the local user the news is being read for
    /// </param>
    /// <param name="NewsType">
    /// the type of news to read
    /// </param>
    /// <returns>
    /// true if the async task was successfully started, false otherwise
    /// </returns>
    public unsafe bool ReadNews(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineNewsType NewsType);
}
