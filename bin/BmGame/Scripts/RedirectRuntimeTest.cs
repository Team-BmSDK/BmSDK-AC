using BmSDK;
using BmSDK.BmGame;
using BmSDK.Engine;

/// <summary>
/// Press F10 in a loaded save to test redirects that need the real script VM. Logs PASS or FAIL for each.
/// </summary>
[Script]
public class RedirectRuntimeTest : Script
{
    public override void OnKeyDown(Keys key)
    {
        if (key != Keys.F10)
        {
            return;
        }

        if (Game.GetPlayerPawn() is not { } pawn)
        {
            Debug.LogWarning("Load a save first.");
            return;
        }

        Run("null return", () => TestNullReturn(pawn));
        Run("argument copy", TestArgumentCopy);
        Run("component detach", () => TestComponentDetach(pawn));
        Run("recursive original", TestRecursiveOriginal);
        Run("crossed redirects", TestCrossedRedirects);
        Run("out parameter", TestOutParameter);
        Run("out parameter order", TestOutParameterOrder);
        Run("signature check", TestSignatureCheck);
        Run("Core wrappers", TestCoreWrappers);
        Run("inherited Core event", TestInheritedCoreEvent);
    }

    static void Run(string name, Func<string?> test)
    {
        string? failure;
        try
        {
            failure = test();
        }
        catch (Exception e)
        {
            failure = e.ToString();
        }

        Debug.Log(failure is null ? $"PASS {name}" : $"FAIL {name}: {failure}");
    }

    // OnSetDamageInstigator runs "DamageInstigator = Action.GetController(...)"
    static string? TestNullReturn(RPawnPlayer pawn)
    {
        var controller = Game.GetPlayerController();
        var volume = pawn.PhysicsVolume;
        var action = GameObject.ConstructObject<SeqAct_SetDamageInstigator>();
        action.DamageInstigator = controller;

        var oldInstigator = volume.DamageInstigator;
        try
        {
            volume.OnSetDamageInstigator(action);
            if (volume.DamageInstigator != controller)
            {
                return "setup failed, the script didn't assign the controller";
            }

            RuntimeTestRedirects.ReturnNullFor = action;
            volume.OnSetDamageInstigator(action);
            return volume.DamageInstigator is null ? null : "the variable kept its old value";
        }
        finally
        {
            RuntimeTestRedirects.ReturnNullFor = null;
            volume.DamageInstigator = oldInstigator;
        }
    }

    // RPlayerControllerCombat overrides RegisterGameAction(byte enum, Actor, int) and calls super,
    // so the redirect of the base version calls the original with copied arguments.
    static string? TestArgumentCopy()
    {
        const int Amount = 123456;

        RuntimeTestRedirects.ReceivedAmount = null;
        RuntimeTestRedirects.BaseRedirectCalls = 0;
        RuntimeTestRedirects.IsCapturing = true;
        try
        {
            Game.GetPlayerController()
                .RegisterGameAction(RGameInfo.EGameAction.GA_BossClayfacePhaseOver, null!, Amount);
        }
        finally
        {
            RuntimeTestRedirects.IsCapturing = false;
        }

        if (RuntimeTestRedirects.BaseRedirectCalls != 1)
        {
            return $"setup failed, the base redirect ran {RuntimeTestRedirects.BaseRedirectCalls} times";
        }

        return RuntimeTestRedirects.ReceivedAmount == Amount
            ? null
            : $"sent {Amount}, the original passed on {RuntimeTestRedirects.ReceivedAmount?.ToString() ?? "nothing"}";
    }

    static string? TestComponentDetach(RPawnPlayer pawn)
    {
        DoubleRedirectComponent.FirstCalls = 0;
        DoubleRedirectComponent.SecondCalls = 0;

        pawn.AttachScriptComponent<DoubleRedirectComponent>();
        pawn.ExperienceAwarded(0, 0);
        pawn.DetachScriptComponents<DoubleRedirectComponent>();
        pawn.ExperienceAwarded(0, 0);

        if (pawn.HasScriptComponent<DoubleRedirectComponent>())
        {
            return "still attached";
        }

        return (DoubleRedirectComponent.FirstCalls, DoubleRedirectComponent.SecondCalls) == (1, 1)
            ? null
            : $"expected one call each, got {DoubleRedirectComponent.FirstCalls} and {DoubleRedirectComponent.SecondCalls}";
    }

    // Sequence.Reset calls Reset on each entry of SequenceObjects, so a sequence that contains itself recurses.
    // The stopper comes first and empties the list on its second call, which ends the recursion on any build.
    static string? TestRecursiveOriginal()
    {
        var sequence = GameObject.ConstructObject<Sequence>();
        var stopper = GameObject.ConstructObject<SeqAct_SetDamageInstigator>();
        sequence.SequenceObjects.Push(stopper, sequence);

        RuntimeTestRedirects.SequenceResets = 0;
        RuntimeTestRedirects.StopperResets = 0;
        RuntimeTestRedirects.RecursiveSequence = sequence;
        RuntimeTestRedirects.Stopper = stopper;
        try
        {
            sequence.Reset();
        }
        finally
        {
            RuntimeTestRedirects.RecursiveSequence = null;
            RuntimeTestRedirects.Stopper = null;
            sequence.SequenceObjects.Clear();
        }

        if (RuntimeTestRedirects.StopperResets != 2)
        {
            return $"setup failed, the original ran {RuntimeTestRedirects.StopperResets} times instead of 2";
        }

        return RuntimeTestRedirects.SequenceResets == 2
            ? null
            : $"the original ran 2 times, but its redirect {RuntimeTestRedirects.SequenceResets}";
    }

    // Each redirect calls the other's function, so KO -> takedown -> KO must end at the original KO check
    static string? TestCrossedRedirects()
    {
        bool result;
        RuntimeTestRedirects.KoCalls = 0;
        RuntimeTestRedirects.TakedownCalls = 0;
        RuntimeTestRedirects.IsCrossing = true;
        try
        {
            result = Game.GetGameInfo().IsCombatKOAction(RGameInfo.EGameAction.GA_KO);
        }
        finally
        {
            RuntimeTestRedirects.IsCrossing = false;
        }

        var actual = (RuntimeTestRedirects.KoCalls, RuntimeTestRedirects.TakedownCalls, result);
        return actual == (1, 1, true) ? null : $"expected (1, 1, True), got {actual}";
    }

    // RItemI passes its value to ItemI as an out parameter, then returns it
    static string? TestOutParameter()
    {
        const int Sent = 123;

        OutParameterComponent.Received = 0;
        var menu = RDynamicMenu.DefaultObject;
        int returned;
        menu.AttachScriptComponent<OutParameterComponent>();
        try
        {
            returned = menu.RItemI(default, Sent, 0, 0);
        }
        finally
        {
            menu.DetachScriptComponents<OutParameterComponent>();
        }

        var actual = (OutParameterComponent.Received, returned);
        var expected = (Sent, OutParameterComponent.Written);
        return actual == expected ? null : $"expected {expected}, got {actual}";
    }

    // CheckWhetherLevelupAllowed compares the first (or without the Catwoman DLC, the second) out parameter
    // of CountTotalNeededWayneTechPoints with the points earned so far. It never reads the third.
    static string? TestOutParameterOrder()
    {
        var controller = Game.GetPlayerController();
        (bool, bool) actual;
        try
        {
            RuntimeTestRedirects.WayneTechTotals = (int.MaxValue, int.MaxValue, 0);
            var isAllowedByRead = controller.CheckWhetherLevelupAllowed();
            RuntimeTestRedirects.WayneTechTotals = (0, 0, int.MaxValue);
            var isAllowedByUnread = controller.CheckWhetherLevelupAllowed();
            actual = (isAllowedByRead, isAllowedByUnread);
        }
        finally
        {
            RuntimeTestRedirects.WayneTechTotals = null;
        }

        return actual == (true, false) ? null : $"expected (True, False), got {actual}";
    }

    // Calls the check directly, because registering bad redirects would log errors on every load.
    // It still logs one "Dropped redirect" error for each signature that it rejects.
    static string? TestSignatureCheck()
    {
        static void SameSelf(SequenceOp self) { }
        static void BaseSelf(SequenceObject self) { }
        static void DerivedSelf(Sequence self) { }
        static void ExtraParameter(SequenceOp self, int extra) { }

        var check = typeof(Script)
            .Assembly.GetType("BmSDK.Framework.Redirection.RedirectManager", throwOnError: true)!
            .GetMethod("CheckSignature")!;

        bool IsAccepted(Delegate redirect) =>
            (bool)check.Invoke(null, [redirect.Method, typeof(SequenceOp), nameof(SequenceOp.Reset)])!;

        var actual = (
            IsAccepted(SameSelf),
            IsAccepted(BaseSelf),
            IsAccepted(DerivedSelf),
            IsAccepted(ExtraParameter)
        );
        return actual == (true, true, false, false)
            ? null
            : $"expected (True, True, False, False), got {actual}";
    }

    // The Core package and the first classes are created before the classes Package and Class are registered
    static string? TestCoreWrappers()
    {
        var classClass = Class.StaticClass();
        var packageClass = Package.StaticClass();
        var wrong = Game.FindObjects<GameObject>()
            .ToArray()
            .Where(o =>
                o is Class != (o.Class == classClass) || o is Package != (o.Class == packageClass)
            )
            .Select(o => $"{o.GetFullName()} is wrapped as {o.GetType().Name}")
            .ToArray();
        if (wrong.Length > 0)
        {
            return $"{wrong.Length} wrong wrappers, such as {string.Join(", ", wrong.Take(5))}";
        }

        var path = packageClass.GetPathName();
        return path == "Core.Package" ? null : $"expected the path Core.Package, got {path}";
    }

    // No sequence class overrides PausedState, so this runs the empty version declared in Core.StateObject
    static string? TestInheritedCoreEvent()
    {
        var target = GameObject.ConstructObject<SeqAct_SetDamageInstigator>();

        RuntimeTestRedirects.PausedStateCalls = 0;
        RuntimeTestRedirects.PausedStateTarget = target;
        try
        {
            target.PausedState();
        }
        finally
        {
            RuntimeTestRedirects.PausedStateTarget = null;
        }

        return RuntimeTestRedirects.PausedStateCalls == 1
            ? null
            : $"expected the redirect to run once, got {RuntimeTestRedirects.PausedStateCalls}";
    }
}

public static class RuntimeTestRedirects
{
    // Keeps crossed redirects from overflowing the stack if they never reach an original
    const int MaxCrossedCalls = 10;

    public static Sequence? RecursiveSequence;
    public static SequenceOp? Stopper;
    public static int SequenceResets;
    public static int StopperResets;
    public static bool IsCrossing;
    public static int KoCalls;
    public static int TakedownCalls;

    public static SequenceOp? ReturnNullFor;
    public static bool IsCapturing;
    public static int BaseRedirectCalls;
    public static int? ReceivedAmount;
    public static (int Total, int Batman, int Catwoman)? WayneTechTotals;
    public static SequenceOp? PausedStateTarget;
    public static int PausedStateCalls;

    [Redirect(typeof(SequenceOp), nameof(SequenceOp.GetController))]
    static Controller? GetControllerRedirect(SequenceOp self, Actor actor) =>
        self == ReturnNullFor ? null : self.GetController(actor);

    [Redirect(typeof(RPlayerController), nameof(RPlayerController.RegisterGameAction))]
    static void RegisterGameActionRedirect(
        RPlayerController self,
        RGameInfo.EGameAction action,
        Actor xpTarget,
        int xpAmount
    )
    {
        if (IsCapturing)
        {
            BaseRedirectCalls++;
        }

        self.RegisterGameAction(action, xpTarget, xpAmount);
    }

    [Redirect(typeof(Sequence), nameof(Sequence.Reset))]
    static void SequenceResetRedirect(Sequence self)
    {
        if (self == RecursiveSequence)
        {
            SequenceResets++;
        }

        self.Reset();
    }

    [Redirect(typeof(SequenceOp), nameof(SequenceOp.Reset))]
    static void SequenceOpResetRedirect(SequenceOp self)
    {
        if (self == Stopper && ++StopperResets == 2)
        {
            RecursiveSequence!.SequenceObjects.Clear();
        }

        self.Reset();
    }

    [Redirect(typeof(SequenceOp), nameof(SequenceOp.PausedState))]
    static void PausedStateRedirect(SequenceOp self)
    {
        if (self == PausedStateTarget)
        {
            PausedStateCalls++;
        }

        self.PausedState();
    }

    [Redirect(typeof(RGameInfo), nameof(RGameInfo.IsCombatKOAction))]
    static bool IsCombatKOActionRedirect(RGameInfo self, RGameInfo.EGameAction action)
    {
        if (!IsCrossing)
        {
            return self.IsCombatKOAction(action);
        }

        return ++KoCalls <= MaxCrossedCalls && self.IsTakedownAction(action);
    }

    [Redirect(typeof(RGameInfo), nameof(RGameInfo.IsTakedownAction))]
    static bool IsTakedownActionRedirect(RGameInfo self, RGameInfo.EGameAction action)
    {
        if (!IsCrossing)
        {
            return self.IsTakedownAction(action);
        }

        return ++TakedownCalls <= MaxCrossedCalls && self.IsCombatKOAction(action);
    }

    // Swallows the test's call, so it doesn't award XP
    [Redirect(typeof(RExperienceSystem), nameof(RExperienceSystem.RegisterRepeatedAction))]
    static void RegisterRepeatedActionRedirect(
        RExperienceSystem self,
        RGameInfo.EGameAction action,
        Actor xpTarget,
        int xpAmount
    )
    {
        if (IsCapturing)
        {
            ReceivedAmount = xpAmount;
            return;
        }

        self.RegisterRepeatedAction(action, xpTarget, xpAmount);
    }

    [Redirect(typeof(RPlayerController), nameof(RPlayerController.CountTotalNeededWayneTechPoints))]
    static void CountTotalNeededWayneTechPointsRedirect(
        RPlayerController self,
        out int total,
        out int totalBatman,
        out int totalCatwoman
    )
    {
        if (WayneTechTotals is { } totals)
        {
            (total, totalBatman, totalCatwoman) = totals;
            return;
        }

        self.CountTotalNeededWayneTechPoints(out total, out totalBatman, out totalCatwoman);
    }
}

[ScriptComponent]
public sealed class DoubleRedirectComponent : ScriptComponent<RPawnPlayer>
{
    public static int FirstCalls;
    public static int SecondCalls;

    [ComponentRedirect(nameof(RPawnPlayer.ExperienceAwarded))]
    void First(int xp, int teethXp)
    {
        FirstCalls++;
        Owner.ExperienceAwarded(xp, teethXp);
    }

    [ComponentRedirect(nameof(RPawnPlayer.ExperienceAwarded))]
    void Second(int xp, int teethXp)
    {
        SecondCalls++;
        Owner.ExperienceAwarded(xp, teethXp);
    }
}

[ScriptComponent]
public sealed class OutParameterComponent : ScriptComponent<RDynamicMenu>
{
    public const int Written = 456;

    public static int Received;

    [ComponentRedirect(nameof(RDynamicMenu.ItemI))]
    bool ItemI(FString label, ref int value, int minValue, int maxValue, int step)
    {
        Received = value;
        value = Written;
        return true;
    }
}
