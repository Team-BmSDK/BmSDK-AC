namespace BmSDK.Engine;

/// <summary>
/// This interface deals with the online games. It creates, destroys, performs
/// searches for online games. This interface is overloaded to provide custom
/// matchmaking services
/// </summary>
public partial interface OnlineGameInterface : BmSDK.Interface
{
    /// <summary>
    /// Delegate fired when the joing process for a migrated online game has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnJoinMigratedOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Delegate fired when a create request has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnMigrateOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Delegate fired when a skill rating request has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnRecalculateSkillRatingComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Tells the online subsystem to accept the game invite that is currently pending
    /// </summary>
    /// <param name="LocalUserNum">
    /// the local user accepting the invite
    /// </param>
    /// <param name="SessionName">
    /// the name of the session this invite is to be known as
    /// </param>
    /// <returns>
    /// true if the game invite was able to be accepted, false otherwise
    /// </returns>
    public unsafe bool AcceptGameInvite(byte LocalUserNum, BmSDK.FName SessionName);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="GameInviteAcceptedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearGameInviteAcceptedDelegate(byte LocalUserNum, System.IntPtr GameInviteAcceptedDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code when a game invite has been accepted
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to request notification for
    /// </param>
    /// <param name="GameInviteAcceptedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddGameInviteAcceptedDelegate(byte LocalUserNum, System.IntPtr GameInviteAcceptedDelegate);

    /// <summary>
    /// Called when a user accepts a game invitation. Allows the gameplay code a chance
    /// to clean up any existing state before accepting the invite. The invite must be
    /// accepted by calling AcceptGameInvite() on the OnlineGameInterface after clean up
    /// has completed
    /// </summary>
    /// <param name="InviteResult">
    /// the search/settings for the game we're joining via invite
    /// </param>
    public unsafe void OnGameInviteAccepted(out BmSDK.Engine.OnlineGameSearch.FOnlineGameSearchResult InviteResult);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="ArbitrationRegistrationCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearArbitrationRegistrationCompleteDelegate(System.IntPtr ArbitrationRegistrationCompleteDelegate);

    /// <summary>
    /// Sets the notification callback to use when arbitration registration has completed
    /// </summary>
    /// <param name="ArbitrationRegistrationCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddArbitrationRegistrationCompleteDelegate(System.IntPtr ArbitrationRegistrationCompleteDelegate);

    /// <summary>
    /// Delegate fired when the online game has completed registration for arbitration
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the that had arbitration pending
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnArbitrationRegistrationComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Tells the game to register with the underlying arbitration server if available
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session to register for arbitration with
    /// </param>
    public unsafe bool RegisterForArbitration(BmSDK.FName SessionName);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="EndOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearEndOnlineGameCompleteDelegate(System.IntPtr EndOnlineGameCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game has
    /// transitioned to the ending state.
    /// </summary>
    /// <param name="EndOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddEndOnlineGameCompleteDelegate(System.IntPtr EndOnlineGameCompleteDelegate);

    /// <summary>
    /// Delegate fired when the online game has transitioned to the ending game state
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the that was ended
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnEndOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Marks an online game as having been ended
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the to end
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe bool EndOnlineGame(BmSDK.FName SessionName);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="StartOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearStartOnlineGameCompleteDelegate(System.IntPtr StartOnlineGameCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game has
    /// transitioned to the started state.
    /// </summary>
    /// <param name="StartOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddStartOnlineGameCompleteDelegate(System.IntPtr StartOnlineGameCompleteDelegate);

    /// <summary>
    /// Delegate fired when the online game has transitioned to the started state
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the that has transitioned to started
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnStartOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Marks an online game as in progress (as opposed to being in lobby or pending)
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session that is being started
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe bool StartOnlineGame(BmSDK.FName SessionName);

    /// <summary>
    /// Delegate fired when the unregistration process has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the player left
    /// </param>
    /// <param name="PlayerID">
    /// the player that was unregistered from the online service
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnUnregisterPlayerComplete(BmSDK.FName SessionName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID, bool bWasSuccessful);

    /// <summary>
    /// Unregisters a player with the online service as being part of the online game
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the player is leaving
    /// </param>
    /// <param name="PlayerID">
    /// the player to unregister with the online service
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe bool UnregisterPlayer(BmSDK.FName SessionName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID);

    /// <summary>
    /// Delegate fired when the registration process has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the player joined or not
    /// </param>
    /// <param name="PlayerID">
    /// the player that was unregistered from the online service
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnRegisterPlayerComplete(BmSDK.FName SessionName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID, bool bWasSuccessful);

    /// <summary>
    /// Registers a player with the online service as being part of the online game
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the player is joining
    /// </param>
    /// <param name="bWasInvited">
    /// whether the player was invited to the game or searched for it
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe bool RegisterPlayer(BmSDK.FName SessionName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID, bool bWasInvited);

    /// <summary>
    /// Returns the platform specific connection information for joining the match.
    /// Call this function from the delegate of join completion
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session to fetch the connection information for
    /// </param>
    /// <param name="ConnectInfo">
    /// the out var containing the platform specific connection information
    /// </param>
    /// <returns>
    /// true if the call was successful, false otherwise
    /// </returns>
    public unsafe bool GetResolvedConnectString(BmSDK.FName SessionName, out BmSDK.FString ConnectInfo);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="JoinOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearJoinOnlineGameCompleteDelegate(System.IntPtr JoinOnlineGameCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the join request they
    /// kicked off has completed
    /// </summary>
    /// <param name="JoinOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddJoinOnlineGameCompleteDelegate(System.IntPtr JoinOnlineGameCompleteDelegate);

    /// <summary>
    /// Delegate fired when the joing process for an online game has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnJoinOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Joins the game specified
    /// </summary>
    /// <param name="PlayerNum">
    /// the index of the player searching for a match
    /// </param>
    /// <param name="SessionName">
    /// the name of the session to join
    /// </param>
    /// <param name="DesiredGame">
    /// the desired game to join
    /// </param>
    /// <returns>
    /// true if the call completed successfully, false otherwise
    /// </returns>
    public unsafe bool JoinOnlineGame(byte PlayerNum, BmSDK.FName SessionName, out BmSDK.Engine.OnlineGameSearch.FOnlineGameSearchResult DesiredGame);

    /// <summary>
    /// Cleans up any platform specific allocated data contained in the search results
    /// </summary>
    /// <param name="Search">
    /// the object to free search results for
    /// </param>
    /// <returns>
    /// true if successful, false otherwise
    /// </returns>
    public unsafe bool FreeSearchResults(BmSDK.Engine.OnlineGameSearch Search = default);

    /// <summary>
    /// Returns the currently set game search object
    /// </summary>
    public unsafe BmSDK.Engine.OnlineGameSearch GetGameSearch();

    /// <summary>
    /// Delegate fired when QoS status has changed for a given search
    /// </summary>
    /// <param name="NumComplete">
    /// the number completed thus far
    /// </param>
    /// <param name="NumTotal">
    /// the number of QoS requests total
    /// </param>
    public unsafe void OnQosStatusChanged(int NumComplete, int NumTotal);

    /// <summary>
    /// Delegate fired when the cancellation of a search for an online game has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnCancelFindOnlineGamesComplete(bool bWasSuccessful);

    /// <summary>
    /// Adds the delegate used to notify the gameplay code that the search they
    /// kicked off has completed
    /// </summary>
    /// <param name="FindOnlineGamesCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddFindOnlineGamesCompleteDelegate(System.IntPtr FindOnlineGamesCompleteDelegate);

    /// <summary>
    /// Delegate fired when the search for an online game has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnFindOnlineGamesComplete(bool bWasSuccessful);

    /// <summary>
    /// Searches for games matching the settings specified
    /// </summary>
    /// <param name="SearchingPlayerNum">
    /// the index of the player searching for a match
    /// </param>
    /// <param name="SearchSettings">
    /// the desired settings that the returned sessions will have
    /// </param>
    /// <returns>
    /// true if successful searching for sessions, false otherwise
    /// </returns>
    public unsafe bool FindOnlineGames(byte SearchingPlayerNum, BmSDK.Engine.OnlineGameSearch SearchSettings);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="DestroyOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearDestroyOnlineGameCompleteDelegate(System.IntPtr DestroyOnlineGameCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game they
    /// destroyed has completed the destruction process
    /// </summary>
    /// <param name="DestroyOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddDestroyOnlineGameCompleteDelegate(System.IntPtr DestroyOnlineGameCompleteDelegate);

    /// <summary>
    /// Delegate fired when a destroying an online game has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnDestroyOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Destroys the current online game
    /// <br/>NOTE: online game de-registration is an async process and does not complete
    /// until the OnDestroyOnlineGameComplete delegate is called.
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session to delete
    /// </param>
    /// <returns>
    /// true if successful destroying the session, false otherwsie
    /// </returns>
    public unsafe bool DestroyOnlineGame(BmSDK.FName SessionName);

    /// <summary>
    /// Returns the game settings object for the session with a matching name
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session to return
    /// </param>
    /// <returns>
    /// the game settings for this session name
    /// </returns>
    public unsafe BmSDK.Engine.OnlineGameSettings GetGameSettings(BmSDK.FName SessionName);

    /// <summary>
    /// Delegate fired when a update request has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnUpdateOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Removes the delegate from the list of notifications
    /// </summary>
    /// <param name="CreateOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearCreateOnlineGameCompleteDelegate(System.IntPtr CreateOnlineGameCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game they
    /// created has completed the creation process
    /// </summary>
    /// <param name="CreateOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddCreateOnlineGameCompleteDelegate(System.IntPtr CreateOnlineGameCompleteDelegate);

    /// <summary>
    /// Delegate fired when a create request has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnCreateOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful);

    /// <summary>
    /// Creates an online game based upon the settings object specified.
    /// <br/>NOTE: online game registration is an async process and does not complete
    /// until the OnCreateOnlineGameComplete delegate is called.
    /// </summary>
    /// <param name="HostingPlayerNum">
    /// the index of the player hosting the match
    /// </param>
    /// <param name="SessionName">
    /// the name to use for this session so that multiple sessions can exist at the same time
    /// </param>
    /// <param name="NewGameSettings">
    /// the settings to use for the new game session
    /// </param>
    /// <returns>
    /// true if successful creating the session, false otherwise
    /// </returns>
    public unsafe bool CreateOnlineGame(byte HostingPlayerNum, BmSDK.FName SessionName, BmSDK.Engine.OnlineGameSettings NewGameSettings);
}
