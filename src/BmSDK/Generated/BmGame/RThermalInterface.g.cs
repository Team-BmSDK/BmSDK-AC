namespace BmSDK.BmGame;

public partial interface RThermalInterface : BmSDK.Interface
{
    public unsafe void SetInThermalMode(bool On, bool bForceOff);
}
