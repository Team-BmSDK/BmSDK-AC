namespace BmSDK.BmGame;

public partial interface RMagneticBlastInterface : BmSDK.Interface
{
    public unsafe System.Numerics.Vector3 GetMagTargetTangent();

    public unsafe bool IsSecondaryTarget();

    public unsafe bool IsMagActive();

    public unsafe BmSDK.Engine.Actor GetActor();

    public unsafe System.Numerics.Vector3 GetMagLocation();

    public unsafe float SetMagnetStrength(BmSDK.BmGame.RMagneticBlastReceiver REC, float MagStr, System.Numerics.Vector3 MagPos, float DeltaTime, bool bInitialImpulse = default, BmSDK.BmGame.RMagneticSurfaceSMBase Surface = default);
}
