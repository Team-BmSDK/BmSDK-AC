namespace BmSDK.BmGame;

public partial interface RJammerInterface : BmSDK.Interface
{
    public unsafe BmSDK.Engine.AkParameterName GetParameterInterference();

    public unsafe BmSDK.Engine.AkParameterName GetParameterAngle();
}
