namespace BmSDK.BmGame;

public partial interface RSecretInterface : BmSDK.Interface
{
    public unsafe bool UseSecretLocation();

    public unsafe int GetSecretLocationY();

    public unsafe int GetSecretLocationX();

    public unsafe byte GetSecretZone();

    public unsafe int GetSecretPickupIndex();

    public unsafe BmSDK.FString GetSecretSubType();

    public unsafe BmSDK.FString GetSecretName();

    public unsafe bool IsValidSecret();
}
