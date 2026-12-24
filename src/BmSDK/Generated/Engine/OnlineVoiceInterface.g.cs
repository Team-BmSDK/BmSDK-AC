namespace BmSDK.Engine;

/// <summary>
/// This interface deals with voice over IP. It is responsible for registering,
/// unregistering, and filtering talkers. It also handles special voice effects.
/// This interface also provides hooks for accessing the raw data to perform
/// operations on it, such as speech recognition, lip sync, etc.
/// </summary>
public partial interface OnlineVoiceInterface : BmSDK.Interface
{
    /// <summary>
    /// Called when speech recognition for a given player has completed. The
    /// consumer of the notification can call GetRecognitionResults() to get the
    /// words that were recognized
    /// </summary>
    public unsafe void OnRecognitionComplete();

    /// <summary>
    /// Tells the voice layer to stop processing networked voice support for the
    /// specified player. This allows for push-to-talk style voice communication
    /// </summary>
    /// <param name="LocalUserNum">
    /// the local user to disallow network transimission for
    /// </param>
    public unsafe void StopNetworkedVoice(byte LocalUserNum);

    /// <summary>
    /// Tells the voice layer that networked processing of the voice data is allowed
    /// for the specified player. This allows for push-to-talk style voice communication
    /// </summary>
    /// <param name="LocalUserNum">
    /// the local user to allow network transimission for
    /// </param>
    public unsafe void StartNetworkedVoice(byte LocalUserNum);

    /// <summary>
    /// Called when a player is talking either locally or remote. This will be called
    /// once for each active talker each frame.
    /// </summary>
    /// <param name="Player">
    /// the player that is talking
    /// </param>
    /// <param name="bIsTalking">
    /// if true, the player is now talking, if false they are no longer talking
    /// </param>
    public unsafe void OnPlayerTalkingStateChange(BmSDK.Engine.OnlineSubsystem.FUniqueNetId Player, bool bIsTalking);
}
