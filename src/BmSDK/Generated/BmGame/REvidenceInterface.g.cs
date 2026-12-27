namespace BmSDK.BmGame;

public partial interface REvidenceInterface : BmSDK.Interface
{
    public unsafe int GetEvidenceIndex();

    public unsafe void SetMovieScanned();

    public unsafe BmSDK.GameObject GetSelf();

    public unsafe BmSDK.BmGame.REvidence GetEvidenceInfo();

    public unsafe bool CanBeScanned();

    public unsafe System.Numerics.Vector3 GetLocation();

    public unsafe void show(float _show, int ShowMode = default);
}
