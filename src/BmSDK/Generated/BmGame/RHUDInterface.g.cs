namespace BmSDK.BmGame;

public partial interface RHUDInterface : BmSDK.Interface
{
    public unsafe bool BlockLevelName();

    public unsafe void DrawHUD(BmSDK.Engine.Canvas Canvas);
}
