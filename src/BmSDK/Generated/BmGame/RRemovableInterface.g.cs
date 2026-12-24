namespace BmSDK.BmGame;

public partial interface RRemovableInterface : BmSDK.Interface
{
    public unsafe bool SuperEasy();

    public unsafe BmSDK.Engine.AkEvent GetBatClawImpactSound();

    public unsafe System.Numerics.Vector3 GetHarpoonTargetLocation();

    public unsafe bool IsHarpoonable(BmSDK.BmGame.RHarpoonGun HarpoonGun);

    public unsafe void StartRemoveAttempt(BmSDK.Engine.Pawn AttemptingPawn, System.Numerics.Vector3 HitLocation);

    public unsafe void FailedToRemove(BmSDK.Engine.Pawn AttemptingPawn);

    public unsafe void Remove(BmSDK.Engine.Pawn AttemptingPawn);
}
