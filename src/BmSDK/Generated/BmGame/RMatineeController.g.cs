namespace BmSDK.BmGame;

public partial interface RMatineeController : BmSDK.Interface
{
    public unsafe void ClearMatinee();

    public unsafe void SetMatinee(BmSDK.Engine.SeqAct_Interp M);
}
