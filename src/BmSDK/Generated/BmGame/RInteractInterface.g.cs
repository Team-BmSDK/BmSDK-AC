namespace BmSDK.BmGame;

public partial interface RInteractInterface : BmSDK.Interface
{
    public unsafe BmSDK.FString GetUpperPrompt();

    public unsafe float OverridesRun(BmSDK.BmGame.RPlayerController PC);

    public unsafe bool UsesAttackButton();

    public unsafe bool CanReachItem(BmSDK.Engine.Pawn CheckingPawn);

    public unsafe System.Numerics.Vector3 GetLocationOffset();

    public unsafe bool CanUseInCinematicMode();

    public unsafe void Interact(BmSDK.BmGame.RPlayerController PC);

    public unsafe bool MustBeCrouched();

    public unsafe bool IsCounterButton();

    public unsafe bool EitherButtonAllowed();

    public unsafe bool IsButtonPrompt();

    public unsafe bool IsActive(BmSDK.BmGame.RPlayerController PC);

    public unsafe float GetPriority();

    public unsafe float GetFOVDegrees();

    public unsafe float GetHeightRange();

    public unsafe float GetRange();

    public unsafe BmSDK.FString GetPrompt(BmSDK.Engine.PlayerController PC);
}
