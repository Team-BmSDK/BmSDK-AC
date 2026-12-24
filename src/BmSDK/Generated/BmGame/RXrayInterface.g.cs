namespace BmSDK.BmGame;

public partial interface RXrayInterface : BmSDK.Interface
{
    public unsafe void SetInXrayMode(bool On, bool bForceOff);
}
