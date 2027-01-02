using BmSDK;
using BmSDK.BmGame;
using BmSDK.Engine;

/// <summary>
/// Press F10 in a loaded save to test what functions get and give back through parameters. Logs PASS or FAIL for each.
/// </summary>
[Script]
public class OutParameterTest : Script
{
    static RBMSeqEvent_WanderPointActivated? s_weaponEvent;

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
        Log("out struct from redirect", TestStructFromRedirect(pawn));
        Log("out array lifetime", TestArrayLifetime(ParseNumbers));

        s_weaponEvent = GameObject.ConstructObject<RBMSeqEvent_WanderPointActivated>();
        Log("returned array lifetime", TestArrayLifetime(GetEmptySlots));
        s_weaponEvent = null;

        Log("optional string", TestOptionalString());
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

    // Actor.RootMotionExtracted is empty, so only the redirect changes the struct
    static string? TestStructFromRedirect(Actor actor)
    {
        var sent = new GameObject.FBoneAtom { Scale = 1 };
        var received = sent;
        actor.AttachScriptComponent<OutStructComponent>();
        try
        {
            actor.RootMotionExtracted(null!, out received);
        }
        finally
        {
            actor.DetachScriptComponents<OutStructComponent>();
        }

        if (received.Scale != OutStructComponent.Written)
        {
            return $"expected {OutStructComponent.Written}, got {received.Scale}";
        }

        return received != sent ? null : "two different structs compare equal";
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

    // The default delimiter is a comma
    static string? TestOptionalString()
    {
        for (var i = 0; i < 1000; i++)
        {
            using var pieces = GameObject.SplitString("a|b", "|");
            var actual = string.Join(" ", pieces);
            if (actual != "a b")
            {
                return $"expected a b, got {actual} in call {i}";
            }
        }

        return null;
    }

    static TArray<FString> ParseNumbers(int count)
    {
        var numbers = string.Join(",", Enumerable.Range(0, count));
        GameObject.ParseStringIntoArray(numbers, out var pieces, ",", true);
        return pieces;
    }

    // Returns the index of every slot that requires no weapon
    static TArray<int> GetEmptySlots(int count)
    {
        var slots = s_weaponEvent!.RequiredWeapon;
        slots.Clear();
        slots.Push(new Class[count]);
        return s_weaponEvent.GetOutputsForWeapon(null!);
    }

    // Both functions give an array of the numbers from 0 to count - 1
    static string? TestArrayLifetime<T>(Func<int, TArray<T>> create)
    {
        // The second call reuses the stack of the first
        var first = create(3);
        var second = create(1);
        var actual = (string.Join("|", first), string.Join("|", second));

        // Freeing memory that the game still uses would crash here sooner or later
        first.Dispose();
        second.Dispose();
        for (var i = 0; i < 1000; i++)
        {
            create(3).Dispose();
        }

        return actual == ("0|1|2", "0") ? null : $"expected (0|1|2, 0), got {actual}";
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

[ScriptComponent]
public sealed class OutStructComponent : ScriptComponent<Actor>
{
    public const float Written = 2;

    [ComponentRedirect(nameof(Actor.RootMotionExtracted))]
    void RootMotionExtracted(SkeletalMeshComponent component, ref GameObject.FBoneAtom delta) =>
        delta.Scale = Written;
}
