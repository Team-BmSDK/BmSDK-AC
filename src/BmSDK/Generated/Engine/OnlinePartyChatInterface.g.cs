namespace BmSDK.Engine;

/// <summary>
/// This interface provides extended player functionality not supported by
/// all platforms. The OnlineSubsystem will return NULL when requesting this
/// interface on a platform where it is not supporeted.
/// </summary>
public partial interface OnlinePartyChatInterface : BmSDK.Interface
{
    /// <summary>
    /// Clears the delegate used to notify the gameplay code that async task has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to listening for party chat notifications
    /// </param>
    /// <param name="PartyMembersInfoChangedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearPartyMembersInfoChangedDelegate(byte LocalUserNum, System.IntPtr PartyMembersInfoChangedDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that async task has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to listening for party chat notifications
    /// </param>
    /// <param name="PartyMembersInfoChangedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddPartyMembersInfoChangedDelegate(byte LocalUserNum, System.IntPtr PartyMembersInfoChangedDelegate);

    /// <summary>
    /// Called when a player has joined or left your party chat
    /// </summary>
    /// <param name="PlayerName">
    /// the name of the player that was affected
    /// </param>
    /// <param name="PlayerID">
    /// the net id of the player that had data change
    /// </param>
    /// <param name="CustomData1">
    /// the first 4 bytes of the custom data
    /// </param>
    /// <param name="CustomData2">
    /// the second 4 bytes of the custom data
    /// </param>
    /// <param name="CustomData3">
    /// the third 4 bytes of the custom data
    /// </param>
    /// <param name="CustomData4">
    /// the fourth 4 bytes of the custom data
    /// </param>
    public unsafe void OnPartyMembersInfoChanged(BmSDK.FString PlayerName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID, int CustomData1, int CustomData2, int CustomData3, int CustomData4);

    /// <summary>
    /// Clears the delegate used to notify the gameplay code that async task has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to listening for party chat notifications
    /// </param>
    /// <param name="PartyMemberListChangedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearPartyMemberListChangedDelegate(byte LocalUserNum, System.IntPtr PartyMemberListChangedDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that async task has completed
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to listening for party chat notifications
    /// </param>
    /// <param name="PartyMemberListChangedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddPartyMemberListChangedDelegate(byte LocalUserNum, System.IntPtr PartyMemberListChangedDelegate);

    /// <summary>
    /// Called when a player has joined or left your party chat
    /// </summary>
    /// <param name="bJoinedOrLeft">
    /// true if the player joined, false if they left
    /// </param>
    /// <param name="PlayerName">
    /// the name of the player that was affected
    /// </param>
    /// <param name="PlayerID">
    /// the net id of the player that left
    /// </param>
    public unsafe void OnPartyMemberListChanged(bool bJoinedOrLeft, BmSDK.FString PlayerName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID);

    /// <summary>
    /// Called when the async invite send has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe void OnSendPartyGameInvitesComplete(bool bWasSuccessful);
}
