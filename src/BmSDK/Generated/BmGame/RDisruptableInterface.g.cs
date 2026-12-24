namespace BmSDK.BmGame;

public partial interface RDisruptableInterface : BmSDK.Interface
{
    public unsafe bool DisallowLongRangeResonator();

    public unsafe int GetNumFakePasswordsToUse();

    public unsafe BmSDK.FString GetFakePassword(int Index);

    public unsafe BmSDK.FString GetPassword(int Index);

    public unsafe int GetFakePasswordArrayLength();

    public unsafe int GetPasswordArrayLength();

    public unsafe BmSDK.FString GetResonatorMinigameStringReference();

    public unsafe BmSDK.FString GetResonatorWinScreenStringReference();

    public unsafe int GetRawDifficulty();

    public unsafe BmSDK.BmGame.RDisruptableInterface.DisruptableObjectTargetType GetHackingTargetType();

    public unsafe BmSDK.BmGame.RDisruptableInterface.DisruptableObjectNetworkType GetHackingNetworkType();

    public unsafe BmSDK.FName GetActiveFlag();

    public unsafe BmSDK.Engine.RDialogueLine GetNoCodesFailedDialogueLine();

    public unsafe void StopAlarmSound();

    public unsafe void PlayAlarmSound();

    public unsafe bool IsAlarmed();

    public unsafe bool RequiresHighSecurityResonator();

    public unsafe int GetDifficultyLevel();

    public unsafe bool HasMultipleStages();

    public unsafe void StartResonatorMiniGame();

    public unsafe void FailedToDisrupt();

    public unsafe bool WillExplode();

    public unsafe bool StillDisruptable();

    public unsafe System.Numerics.Vector3 GetIconLocation();

    public unsafe void SuccessfullyDisrupted();

    public unsafe void GetDifficulty(out float Threshold, out float BuildUpTime, out float LeftMaxAngVelocity, out float RightMaxAngVelocity, int DifficultyMod = default);

    public enum DisruptableObjectTargetType : byte
    {
        DOTT_AccessDoor = 0,
        DOTT_ElevatorControlCall = 1,
        DOTT_ElevatorControlLower = 2,
        DOTT_ElevatorControlRaise = 3,
        DOTT_ElectrifiedFenceDeactivate = 4,
        DOTT_ElectrifiedFenceActivate = 5,
        DOTT_SecurityDoor = 6,
        DOTT_DisplayCabinet = 7,
        DOTT_ControlBox = 8,
        DOTT_TunnelAccess = 9,
        DOTT_TowerMaintenanceHatch = 10,
        DOTT_MaintenanceAccess = 11,
        DOTT_AccessBridge = 12,
        DOTT_DeadshotPda = 13,
        DOTT_RiddlerBarrier = 14,
        DOTT_RiddlerElectricFloor = 15,
        DOTT_MAX = 16,
    }

    public enum DisruptableObjectNetworkType : byte
    {
        DONT_GothamMunicipalNetwork = 0,
        DONT_TygerMcpMainframe = 1,
        DONT_RiddlerMatrix = 2,
        DONT_MobileElectronicDevice = 3,
        DONT_MAX = 4,
    }
}
