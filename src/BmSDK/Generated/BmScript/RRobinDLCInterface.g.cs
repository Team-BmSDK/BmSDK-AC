namespace BmSDK.BmScript;

public partial interface RRobinDLCInterface : BmSDK.Interface
{
    public unsafe bool IsShieldActive();

    public unsafe void SetShieldBlocking(bool bBlock);

    public unsafe bool CanBlockShotsFrom(System.Numerics.Vector3 Location, bool bCheck2DOnly = default);

    public unsafe bool BlockedTurret(BmSDK.Engine.Actor Turret);

    public unsafe bool BlockedSteamVent(BmSDK.Engine.Actor Vent);
}
