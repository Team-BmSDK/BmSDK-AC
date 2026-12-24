namespace BmSDK.Engine;

/// <summary>
/// This interface provides accessors to platform-supplied UIs
/// </summary>
public partial interface OnlineSuppliedUIInterface : BmSDK.Interface
{
    /// <summary>
    /// Shows the platform supplied matchmaking UI. This will eventually either the JoinOnlineGameComplete
    /// or CreateOnlineGameComplete delegates, depending on if it's server or client
    /// </summary>
    /// <param name="SearchingPlayerNum">
    /// the index of the player searching for a match
    /// </param>
    /// <param name="SearchSettings">
    /// settings used to search for
    /// </param>
    /// <param name="GameSettings">
    /// the game settings to use if this player becomes the server
    /// </param>
    /// <returns>
    /// TRUE if the call is successful, FALSE otherwise
    /// </returns>
    public unsafe bool ShowMatchmakingUI(byte SearchingPlayerNum, BmSDK.Engine.OnlineGameSearch SearchSettings, BmSDK.Engine.OnlineGameSettings GameSettings);

    /// <summary>
    /// Removes the delegate from the notify list
    /// </summary>
    /// <param name="ShowOnlineStatsUICompleteDelegate">
    /// the delegate to remove
    /// </param>
    public unsafe void ClearShowOnlineStatsUICompleteDelegate(System.IntPtr ShowOnlineStatsUICompleteDelegate);

    /// <summary>
    /// Adds the delegate to the list to be notified when stats UI is closed
    /// </summary>
    /// <param name="ShowOnlineStatsUICompleteDelegate">
    /// the delegate to add
    /// </param>
    public unsafe void AddShowOnlineStatsUICompleteDelegate(System.IntPtr ShowOnlineStatsUICompleteDelegate);

    /// <summary>
    /// Shows the platform supplied leaderboard UI
    /// </summary>
    /// <param name="Players">
    /// the array of unique ids to show stats for
    /// </param>
    /// <param name="StatsRead">
    /// holds the definitions of the tables to show the data for
    /// (note that no results will be filled out)
    /// </param>
    /// <returns>
    /// TRUE if the call is successful, FALSE otherwise
    /// </returns>
    public unsafe bool ShowOnlineStatsUI(out BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FUniqueNetId> Players, BmSDK.Engine.OnlineStatsRead StatsRead);

    /// <summary>
    /// Delegate fired when the supplied stats UI is closed
    /// </summary>
    public unsafe void OnShowOnlineStatsUIComplete();
}
