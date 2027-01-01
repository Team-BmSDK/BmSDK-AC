using BmSDK;
using BmSDK.Engine;

/// <summary>
/// Press F10 in a loaded save to test that functions get the values of their out parameters. Logs PASS or FAIL for each.
/// </summary>
[Script]
public class OutParameterTest : Script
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

        Log("out parameter input", TestInput(pawn));
        Log("const out array", TestConstArray(pawn));
    }

    static void Log(string name, string? failure) =>
        Debug.Log(failure is null ? $"PASS {name}" : $"FAIL {name}: {failure}");

    // Actor.CalcCamera never assigns its FOV parameter, so the value comes back unchanged
    static string? TestInput(Actor actor)
    {
        const float Sent = 90;

        var fov = Sent;
        actor.CalcCamera(0, out _, out _, out fov);
        return fov == Sent ? null : $"expected {Sent}, got {fov}";
    }

    static string? TestConstArray(Actor actor)
    {
        var sent = GameObject.ConstructObject<SeqEvent_LevelLoaded>();
        var events = new TArray<SequenceEvent> { sent };
        TArray<int> indices = null!;

        ConstOutComponent.Received = null;
        actor.AttachScriptComponent<ConstOutComponent>();
        try
        {
            actor.ActivateEventClass(
                SequenceEvent.StaticClass(),
                actor,
                out events,
                out indices,
                true,
                out _
            );
        }
        finally
        {
            actor.DetachScriptComponents<ConstOutComponent>();
        }

        if (ConstOutComponent.Received != sent)
        {
            return "the function didn't get the array";
        }

        var isKept = events.Count == 1 && events[0] == sent;
        events.Dispose();
        return isKept ? null : "the caller's array changed";
    }
}

[ScriptComponent]
public sealed class ConstOutComponent : ScriptComponent<Actor>
{
    public static SequenceEvent? Received;

    [ComponentRedirect(nameof(Actor.ActivateEventClass))]
    bool ActivateEventClass(
        Class eventClass,
        Actor instigator,
        TArray<SequenceEvent> events,
        TArray<int> indices,
        bool isTest,
        TArray<SequenceEvent> activated
    )
    {
        Received = events.Count == 1 ? events[0] : null;
        return false;
    }
}
