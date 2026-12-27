namespace BmSDK.BmGame;

public partial interface RBatarangableInterface : BmSDK.Interface
{
    public unsafe float GetBatarangSpeedBoost();

    public unsafe bool ForceHitAtEndOfFlight();

    public unsafe float GetBatarangPriority();

    public unsafe bool IsBatarangable();

    public unsafe System.Numerics.Vector3 GetBatarangTargetPosition(System.Numerics.Vector3 AimLocation, System.Numerics.Vector3 AimDirection, bool bDuringTargetPhase = default);
}
