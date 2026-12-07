using BmSDK;
using BmSDK.BmGame;
using BmSDK.BmScript;

public static class StateRedirects
{
    // State declared in a BmScript class, which loads on demand: the redirect resolves when the class loads.
    // Test from a fresh game start (not a hot reload): aim the remote batarang and this should log.
    // Also covers RBatarang_ControllableTut, whose Priming inherits BeginState from this Priming.
    [Redirect(
        typeof(RBatarang_Controllable),
        nameof(RBatarang_Controllable.BeginState),
        State = "Priming"
    )]
    static void RemoteBatarangPrimingRedirect(RBatarang_Controllable self, FName previousStateName)
    {
        Debug.Log($"{self.Class.Name}.Priming.BeginState: [previous={previousStateName}]");
        self.BeginState(previousStateName);
    }

    // BatarangPrimed ignores CentreCamera. The redirect marks the ignores stub as defined,
    // so calling the original runs the stub's own bytecode, which must return without doing anything.
    [Redirect(
        typeof(RPlayerController),
        nameof(RPlayerController.CentreCamera),
        State = "BatarangPrimed"
    )]
    static void CentreCameraIgnoredRedirect(RPlayerController self)
    {
        Debug.Log("BatarangPrimed.CentreCamera (ignored): running stub");
        self.CentreCamera();
        Debug.Log("BatarangPrimed.CentreCamera (ignored): stub returned");
    }
}

[Script]
public class StateRedirectTestScript : Script
{
    public override void OnKeyDown(Keys key)
    {
        if (key != Keys.C)
        {
            return;
        }

        // While aiming a batarang this reaches the ignores stub, otherwise the class version
        var pc = Game.GetPlayerController();
        Debug.Log($"Calling CentreCamera in state {pc.GetStateName()}");
        pc.CentreCamera();
    }
}
