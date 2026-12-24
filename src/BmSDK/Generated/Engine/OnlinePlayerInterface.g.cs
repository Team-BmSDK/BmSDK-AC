namespace BmSDK.Engine;

/// <summary>
/// This interface provides accessors to the platform specific player methods.
/// <br/>NOTE: All players are referenced by their controller number, which is
/// zero on the PC.
/// </summary>
public partial interface OnlinePlayerInterface : BmSDK.Interface
{
    /// <summary>
    /// Copies the list of achievements for the specified player and title id
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the friends list of
    /// </param>
    /// <param name="Achievements">
    /// the out array that receives the copied data
    /// </param>
    /// <param name="TitleId">
    /// the title id of the game that these were read for
    /// </param>
    /// <returns>
    /// OERS_Done if the read has completed, otherwise one of the other states
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.EOnlineEnumerationReadState GetAchievements(byte LocalUserNum, out BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FAchievementDetails> Achievements, int TitleId = default);

    /// <summary>
    /// Clears the delegate used to notify the gameplay code that the achievements read request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the achievements list for
    /// </param>
    /// <param name="ReadAchievementsCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearReadAchievementsCompleteDelegate(byte LocalUserNum, System.IntPtr ReadAchievementsCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the achievements read request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the achievements list for
    /// </param>
    /// <param name="ReadAchievementsCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddReadAchievementsCompleteDelegate(byte LocalUserNum, System.IntPtr ReadAchievementsCompleteDelegate);

    /// <summary>
    /// Called when the async achievements read has completed
    /// </summary>
    /// <param name="TitleId">
    /// the title id that the read was for (0 means current title)
    /// </param>
    public unsafe void OnReadAchievementsComplete(int TitleId);

    /// <summary>
    /// Starts an async read for the achievement list
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="TitleId">
    /// the title id of the game the achievements are to be read for
    /// </param>
    /// <param name="bShouldReadText">
    /// whether to fetch the text strings or not
    /// </param>
    /// <param name="bShouldReadImages">
    /// whether to fetch the image data or not
    /// </param>
    /// <returns>
    /// TRUE if the task starts, FALSE if it failed
    /// </returns>
    public unsafe bool ReadAchievements(byte LocalUserNum, int TitleId = default, bool bShouldReadText = default, bool bShouldReadImages = default);

    /// <summary>
    /// Clears the delegate used to notify the gameplay code that the achievement unlocking has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// which user to watch for read complete notifications
    /// </param>
    /// <param name="UnlockAchievementCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearUnlockAchievementCompleteDelegate(byte LocalUserNum, System.IntPtr UnlockAchievementCompleteDelegate);

    /// <summary>
    /// Adds the delegate used to notify the gameplay code that the achievement unlocking has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// which user to watch for read complete notifications
    /// </param>
    /// <param name="UnlockAchievementCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddUnlockAchievementCompleteDelegate(byte LocalUserNum, System.IntPtr UnlockAchievementCompleteDelegate);

    /// <summary>
    /// Delegate used when the achievement unlocking has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnUnlockAchievementComplete(bool bWasSuccessful);

    /// <summary>
    /// Unlocks the specified achievement for the specified user
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="AchievementId">
    /// the id of the achievement to unlock
    /// </param>
    /// <returns>
    /// TRUE if the call worked, FALSE otherwise
    /// </returns>
    public unsafe bool UnlockAchievement(byte LocalUserNum, int AchievementId);

    /// <summary>
    /// Called when a friend invite arrives for a local player
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user that is receiving the message
    /// </param>
    /// <param name="SendingPlayer">
    /// the player sending the message
    /// </param>
    /// <param name="SendingNick">
    /// the nick of the player sending the message
    /// </param>
    /// <param name="Message">
    /// the message to display to the recipient
    /// </param>
    public unsafe void OnFriendMessageReceived(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.FUniqueNetId SendingPlayer, BmSDK.FString SendingNick, BmSDK.FString Message);

    /// <summary>
    /// Called once the join task has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// the session was found and is joinable, false otherwise
    /// </param>
    public unsafe void OnJoinFriendGameComplete(bool bWasSuccessful);

    /// <summary>
    /// Called when the online system receives a game invite that needs handling
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user that is receiving the invite
    /// </param>
    /// <param name="InviterName">
    /// the nick name of the person sending the invite
    /// </param>
    public unsafe void OnReceivedGameInvite(byte LocalUserNum, BmSDK.FString InviterName);

    /// <summary>
    /// Called when a friend invite arrives for a local player
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user that is receiving the invite
    /// </param>
    /// <param name="RequestingPlayer">
    /// the player sending the friend request
    /// </param>
    /// <param name="RequestingNick">
    /// the nick of the player sending the friend request
    /// </param>
    /// <param name="Message">
    /// the message to display to the recipient
    /// </param>
    public unsafe void OnFriendInviteReceived(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.FUniqueNetId RequestingPlayer, BmSDK.FString RequestingNick, BmSDK.FString Message);

    /// <summary>
    /// Called when a friend invite arrives for a local player
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if successfully added, false if not found or failed
    /// </param>
    public unsafe void OnAddFriendByNameComplete(bool bWasSuccessful);

    /// <summary>
    /// Fetches the results of the input
    /// </summary>
    /// <param name="bWasCanceled">
    /// whether the user cancelled the input or not
    /// </param>
    /// <returns>
    /// the string entered by the user. Note the string will be empty if it
    /// fails validation
    /// </returns>
    public unsafe BmSDK.FString GetKeyboardInputResults(out byte bWasCanceled);

    /// <summary>
    /// Clears the delegate used to notify the gameplay code that the user has completed
    /// their keyboard input
    /// </summary>
    /// <param name="InputDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearKeyboardInputDoneDelegate(System.IntPtr InputDelegate);

    /// <summary>
    /// Adds the delegate used to notify the gameplay code that the user has completed
    /// their keyboard input
    /// </summary>
    /// <param name="InputDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddKeyboardInputDoneDelegate(System.IntPtr InputDelegate);

    /// <summary>
    /// Delegate used when the keyboard input request has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnKeyboardInputComplete(bool bWasSuccessful);

    /// <summary>
    /// Displays the UI that shows the keyboard for inputing text
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="TitleText">
    /// the title to display to the user
    /// </param>
    /// <param name="DescriptionText">
    /// the text telling the user what to input
    /// </param>
    /// <param name="bIsPassword">
    /// whether the item being entered is a password or not
    /// </param>
    /// <param name="bShouldValidate">
    /// whether to apply the string validation API after input or not
    /// </param>
    /// <param name="DefaultText">
    /// the default string to display
    /// </param>
    /// <param name="MaxResultLength">
    /// the maximum length string expected to be filled in
    /// </param>
    /// <returns>
    /// TRUE if it was able to show the UI, FALSE if it failed
    /// </returns>
    public unsafe bool ShowKeyboardUI(byte LocalUserNum, BmSDK.FString TitleText, BmSDK.FString DescriptionText, bool bIsPassword = default, bool bShouldValidate = default, BmSDK.FString DefaultText = default, int MaxResultLength = default);

    /// <summary>
    /// Sets the online status information to use for the specified player. Used to
    /// tell other players what the player is doing (playing, menus, away, etc.)
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="StatusId">
    /// the status id to use (maps to strings where possible)
    /// </param>
    /// <param name="LocalizedStringSettings">
    /// the list of localized string settings to set
    /// </param>
    /// <param name="Properties">
    /// the list of properties to set
    /// </param>
    public unsafe void SetOnlineStatus(byte LocalUserNum, int StatusId, out BmSDK.TArray<BmSDK.Engine.Settings.FLocalizedStringSetting> LocalizedStringSettings, out BmSDK.TArray<BmSDK.Engine.Settings.FSettingsProperty> Properties);

    /// <summary>
    /// Copies the list of friends for the player previously retrieved from the online
    /// service. The list can be retrieved in whole or in part.
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the friends list of
    /// </param>
    /// <param name="Friends">
    /// the out array that receives the copied data
    /// </param>
    /// <param name="Count">
    /// the number of friends to read or zero for all
    /// </param>
    /// <param name="StartingAt">
    /// the index of the friends list to start at (for pulling partial lists)
    /// </param>
    /// <returns>
    /// OERS_Done if the read has completed, otherwise one of the other states
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.EOnlineEnumerationReadState GetFriendsList(byte LocalUserNum, out BmSDK.TArray<BmSDK.Engine.OnlineSubsystem.FOnlineFriend> Friends, int Count = default, int StartingAt = default);

    /// <summary>
    /// Clears the delegate used to notify the gameplay code that the friends read request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the friends list of
    /// </param>
    /// <param name="ReadFriendsCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearReadFriendsCompleteDelegate(byte LocalUserNum, System.IntPtr ReadFriendsCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the friends read request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the friends list of
    /// </param>
    /// <param name="ReadFriendsCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddReadFriendsCompleteDelegate(byte LocalUserNum, System.IntPtr ReadFriendsCompleteDelegate);

    /// <summary>
    /// Delegate used when the friends read request has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnReadFriendsComplete(bool bWasSuccessful);

    /// <summary>
    /// Starts an async task that retrieves the list of friends for the player from the
    /// online service. The list can be retrieved in whole or in part.
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the friends list of
    /// </param>
    /// <param name="Count">
    /// the number of friends to read or zero for all
    /// </param>
    /// <param name="StartingAt">
    /// the index of the friends list to start at (for pulling partial lists)
    /// </param>
    /// <returns>
    /// true if the read request was issued successfully, false otherwise
    /// </returns>
    public unsafe bool ReadFriendsList(byte LocalUserNum, int Count = default, int StartingAt = default);

    /// <summary>
    /// Delegate used when the last write online player storage request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller index of the player who's write just completed
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnWritePlayerStorageComplete(byte LocalUserNum, bool bWasSuccessful);

    /// <summary>
    /// Returns the online player storage for a given local user
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user that we are reading the data for
    /// </param>
    /// <returns>
    /// the player storage object
    /// </returns>
    public unsafe BmSDK.Engine.OnlinePlayerStorage GetPlayerStorage(byte LocalUserNum);

    /// <summary>
    /// Delegate used when the last read of online player storage data request has completed
    /// </summary>
    /// <param name="NetId">
    /// the net id for the user who's read just completed
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnReadPlayerStorageForNetIdComplete(BmSDK.Engine.OnlineSubsystem.FUniqueNetId NetId, bool bWasSuccessful);

    /// <summary>
    /// Searches the existing set of delegates for the one specified and removes it
    /// from the list
    /// </summary>
    /// <param name="LocalUserNum">
    /// which user to watch for read complete notifications
    /// </param>
    /// <param name="ReadPlayerStorageCompleteDelegate">
    /// the delegate to find and clear
    /// </param>
    public unsafe void ClearReadPlayerStorageCompleteDelegate(byte LocalUserNum, System.IntPtr ReadPlayerStorageCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the last read request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// which user to watch for read complete notifications
    /// </param>
    /// <param name="ReadPlayerStorageCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddReadPlayerStorageCompleteDelegate(byte LocalUserNum, System.IntPtr ReadPlayerStorageCompleteDelegate);

    /// <summary>
    /// Delegate used when the last read of online player storage data request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller index of the player who's read just completed
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnReadPlayerStorageComplete(byte LocalUserNum, bool bWasSuccessful);

    /// <summary>
    /// Reads the online player storage data for a given local user
    /// If a valid storage device ID is specified then data is also read from that device and the newer version is kept.
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user that we are reading the data for
    /// </param>
    /// <param name="PlayerStorage">
    /// the object to copy the results to and contains the list of items to read
    /// </param>
    /// <param name="DeviceID">
    /// optional ID for connected device to read from. -1 for no device
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe bool ReadPlayerStorage(byte LocalUserNum, BmSDK.Engine.OnlinePlayerStorage PlayerStorage, int DeviceID = default);

    /// <summary>
    /// Delegate used when the last write profile settings request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller index of the player who's write just completed
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnWriteProfileSettingsComplete(byte LocalUserNum, bool bWasSuccessful);

    /// <summary>
    /// Returns the online profile settings for a given user
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user that we are reading the data for
    /// </param>
    /// <returns>
    /// the profile settings object
    /// </returns>
    public unsafe BmSDK.Engine.OnlineProfileSettings GetProfileSettings(byte LocalUserNum);

    /// <summary>
    /// Searches the existing set of delegates for the one specified and removes it
    /// from the list
    /// </summary>
    /// <param name="LocalUserNum">
    /// which user to watch for read complete notifications
    /// </param>
    /// <param name="ReadProfileSettingsCompleteDelegate">
    /// the delegate to find and clear
    /// </param>
    public unsafe void ClearReadProfileSettingsCompleteDelegate(byte LocalUserNum, System.IntPtr ReadProfileSettingsCompleteDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the last read request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// which user to watch for read complete notifications
    /// </param>
    /// <param name="ReadProfileSettingsCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddReadProfileSettingsCompleteDelegate(byte LocalUserNum, System.IntPtr ReadProfileSettingsCompleteDelegate);

    /// <summary>
    /// Delegate used when the last read profile settings request has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller index of the player who's read just completed
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnReadProfileSettingsComplete(byte LocalUserNum, bool bWasSuccessful);

    /// <summary>
    /// Reads the online profile settings for a given user
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user that we are reading the data for
    /// </param>
    /// <param name="ProfileSettings">
    /// the object to copy the results to and contains the list of items to read
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe bool ReadProfileSettings(byte LocalUserNum, BmSDK.Engine.OnlineProfileSettings ProfileSettings);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that a friends list changed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the friends list of
    /// </param>
    /// <param name="FriendsDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearFriendsChangeDelegate(byte LocalUserNum, System.IntPtr FriendsDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that a friends list changed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to read the friends list of
    /// </param>
    /// <param name="FriendsDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddFriendsChangeDelegate(byte LocalUserNum, System.IntPtr FriendsDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that a muting list changed
    /// </summary>
    /// <param name="MutingDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddMutingChangeDelegate(System.IntPtr MutingDelegate);

    /// <summary>
    /// Removes the specified delegate from the notification list
    /// </summary>
    /// <param name="CancelledDelegate">
    /// the delegate to remove fromt he list
    /// </param>
    public unsafe void ClearLoginCancelledDelegate(System.IntPtr CancelledDelegate);

    /// <summary>
    /// Adds a delegate to the list of delegates that are fired when a login is cancelled
    /// </summary>
    /// <param name="CancelledDelegate">
    /// the delegate to add to the list
    /// </param>
    public unsafe void AddLoginCancelledDelegate(System.IntPtr CancelledDelegate);

    /// <summary>
    /// Delegate called when a player's status changes but doesn't change profiles
    /// </summary>
    /// <param name="NewStatus">
    /// the new login status for the user
    /// </param>
    /// <param name="NewId">
    /// the new id to associate with the user
    /// </param>
    public unsafe void OnLoginStatusChange(BmSDK.Engine.OnlineSubsystem.ELoginStatus NewStatus, BmSDK.Engine.OnlineSubsystem.FUniqueNetId NewId);

    /// <summary>
    /// Removes the specified delegate from the notification list
    /// </summary>
    /// <param name="LoginDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearLoginChangeDelegate(System.IntPtr LoginDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that a login changed
    /// </summary>
    /// <param name="LoginDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddLoginChangeDelegate(System.IntPtr LoginDelegate);

    /// <summary>
    /// Checks that a unique player id is part of the specified user's friends list
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="PlayerID">
    /// the id of the player being checked
    /// </param>
    /// <returns>
    /// TRUE if a member of their friends list, FALSE otherwise
    /// </returns>
    public unsafe bool IsFriend(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID);

    /// <summary>
    /// Determines whether the player is allowed to have their online presence
    /// information shown to remote clients
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <returns>
    /// the Privilege level that is enabled
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.EFeaturePrivilegeLevel CanShowPresenceInformation(byte LocalUserNum);

    /// <summary>
    /// Determines whether the player is allowed to view other people's player profile
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <returns>
    /// the Privilege level that is enabled
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.EFeaturePrivilegeLevel CanViewPlayerProfiles(byte LocalUserNum);

    /// <summary>
    /// Determines whether the player is allowed to buy content online
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <returns>
    /// the Privilege level that is enabled
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.EFeaturePrivilegeLevel CanPurchaseContent(byte LocalUserNum);

    /// <summary>
    /// Determines whether the player is allowed to download user created content
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <returns>
    /// the Privilege level that is enabled
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.EFeaturePrivilegeLevel CanDownloadUserContent(byte LocalUserNum);

    /// <summary>
    /// Determines whether the player is allowed to play online
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <returns>
    /// the Privilege level that is enabled
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.EFeaturePrivilegeLevel CanPlayOnline(byte LocalUserNum);

    public unsafe bool IsOnlineAccount(byte LocalUserNum);

    /// <summary>
    /// Determines whether the specified user is a guest login or not
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <returns>
    /// true if a guest, false otherwise
    /// </returns>
    public unsafe bool IsGuestLogin(byte LocalUserNum);

    /// <summary>
    /// Reads the player's nick name from the online service
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <returns>
    /// a string containing the players nick name
    /// </returns>
    public unsafe BmSDK.FString GetPlayerNickname(byte LocalUserNum);

    /// <summary>
    /// Gets the platform specific unique id for the specified player
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="PlayerID">
    /// the byte array that will receive the id
    /// </param>
    /// <returns>
    /// TRUE if the call succeeded, FALSE otherwise
    /// </returns>
    public unsafe bool GetUniquePlayerId(byte LocalUserNum, out BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID);

    /// <summary>
    /// Fetches the login status for a given player
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <returns>
    /// the enum value of their status
    /// </returns>
    public unsafe BmSDK.Engine.OnlineSubsystem.ELoginStatus GetLoginStatus(byte LocalUserNum);

    /// <summary>
    /// Delegate used in notifying the UI/game that the manual logout completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// whether the async call completed properly or not
    /// </param>
    public unsafe void OnLogoutCompleted(bool bWasSuccessful);

    /// <summary>
    /// Removes the specified delegate from the notification list
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="LoginDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearLoginFailedDelegate(byte LocalUserNum, System.IntPtr LoginDelegate);

    /// <summary>
    /// Delegate used in notifying the UI/game that the manual login failed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the controller number of the associated user
    /// </param>
    /// <param name="ErrorCode">
    /// the async error code that occurred
    /// </param>
    public unsafe void OnLoginFailed(byte LocalUserNum, BmSDK.Engine.OnlineSubsystem.EOnlineServerConnectionStatus ErrorCode);

    /// <summary>
    /// Displays the UI that prompts the user for their login credentials. Each
    /// platform handles the authentication of the user's data.
    /// </summary>
    /// <param name="bShowOnlineOnly">
    /// whether to only display online enabled profiles or not
    /// </param>
    /// <returns>
    /// TRUE if it was able to show the UI, FALSE if it failed
    /// </returns>
    public unsafe bool ShowLoginUI(bool bShowOnlineOnly = default);

    /// <summary>
    /// Delegate used in friends list change notifications
    /// </summary>
    public unsafe void OnFriendsChange();

    /// <summary>
    /// Delegate used in mute list change notifications
    /// </summary>
    public unsafe void OnMutingChange();

    /// <summary>
    /// Delegate used to notify when a login request was cancelled by the user
    /// </summary>
    public unsafe void OnLoginCancelled();

    /// <summary>
    /// Delegate called when a player logs in/out
    /// </summary>
    /// <param name="LocalUserNum">
    /// the player that logged in/out
    /// </param>
    public unsafe void OnLoginChange(byte LocalUserNum);
}
