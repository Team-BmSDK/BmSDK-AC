using BmSDK.BmGame;

public static class GlobalRedirects
{
    // Global redirect which works no matter the script components attached
    [Redirect(typeof(RPawnPlayer), nameof(RPawnPlayer.ExperienceAwarded))]
    static void ExperienceAwardedRedirect(RPawnPlayer self, int xp, int teethXp)
    {
        Debug.Log($"Global: [xp={xp}, teethXp={teethXp}]");
        self.ExperienceAwarded(xp, teethXp);
    }

    // State redirect: only applies while in WalkingMode, which inherits CanEvade from BatmanWalkingBase
    [Redirect(typeof(RPlayerController), nameof(RPlayerController.CanEvade), State = "WalkingMode")]
    static bool CanEvadeRedirect(RPlayerController self)
    {
        // Runs WalkingMode's (BatmanWalkingBase's) CanEvade, not the class-level one
        var canEvade = self.CanEvade();
        Debug.Log($"WalkingMode: [canEvade={canEvade}]");
        return canEvade;
    }
}

[ScriptComponent]
public sealed class RegenReductionComponent : ScriptComponent<RPawnPlayer>
{
    // Local redirect which only applies to actors with the script component attached
    // Overrides the global redirect
    [ComponentRedirect(nameof(RPawnPlayer.ExperienceAwarded))]
    void ExperienceAwardedRedirect(int xp, int teethXp)
    {
        Debug.Log($"Local : [xp={xp}, teethXp={teethXp}]");
        Owner.ExperienceAwarded(xp / 10, teethXp / 10);
    }
}

[Script]
public class RedirectTestScript : Script
{
    public override void OnKeyDown(Keys key)
    {
        if (key != Keys.N)
        {
            return;
        }

        var rpp = Game.GetPlayerPawn();
        // You may only attach one ScriptComponent instance of a given type
        // Therefore, we can check if the SC is attached using generics
        if (!rpp.HasScriptComponent<RegenReductionComponent>())
        {
            rpp.AttachScriptComponent<RegenReductionComponent>();
        }
        else
        {
            rpp.DetachScriptComponents<RegenReductionComponent>();
        }
    }
}
