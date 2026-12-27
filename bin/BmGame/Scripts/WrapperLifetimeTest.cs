using BmSDK;
using BmSDK.Engine;

/// <summary>
/// Press F7 in a loaded save to test that an object's wrapper is gone as soon as the GC condemns the object
/// (RF_BeginDestroyed), instead of when it is freed some frames later. Uses two objects that refer to each other,
/// and reads the other one in OnDetach. Logs PASS, FAIL or INCONCLUSIVE.
/// </summary>
[Script]
public class WrapperLifetimeTest : Script
{
    const int TimeoutTicks = 3600;

    static GcProbe[]? s_probes;
    static int s_ticks;
    static int s_condemnedFrames;
    static int s_validFrames;
    static int s_foundFrames;

    public override void OnKeyDown(Keys key)
    {
        if (key != Keys.F7 || s_probes is not null)
        {
            return;
        }

        // Nothing else in the engine references these objects, so the next GC condemns both.
        var first = GameObject.ConstructObject<SeqVar_Object>();
        var second = GameObject.ConstructObject<SeqVar_Object>();
        first.ObjValue = second;
        second.ObjValue = first;

        s_probes = [new GcProbe(first), new GcProbe(second)];
        s_ticks = s_condemnedFrames = s_validFrames = s_foundFrames = 0;
        LifetimeProbeComponent.CondemnedTicks = 0;
        LifetimeProbeComponent.DetachReads.Clear();
        first.AttachScriptComponent<LifetimeProbeComponent>();
        second.AttachScriptComponent<LifetimeProbeComponent>();

        Game.GetWorldInfo().ForceGarbageCollection(false);
        Debug.Log("Waiting for the GC...");
    }

    public override void OnTick()
    {
        if (s_probes is not { } probes)
        {
            return;
        }

        if (!probes.Any(probe => probe.IsAllocated))
        {
            LogResult();
            s_probes = null;
        }
        else if (probes.Any(probe => probe.IsCondemned))
        {
            s_condemnedFrames++;
            s_validFrames += probes.Any(probe => probe.Object.IsValid) ? 1 : 0;

            // Compares addresses, to also find a second wrapper created for a condemned object
            s_foundFrames += Game.FindObjects<SeqVar_Object>()
                .Any(obj => probes.Any(probe => probe.IsCondemned && probe.Ptr == obj.Ptr))
                ? 1
                : 0;
        }
        else if (++s_ticks > TimeoutTicks)
        {
            Debug.LogWarning("INCONCLUSIVE wrapper lifetime: the GC never condemned the objects");
            s_probes = null;
        }
    }

    static void LogResult()
    {
        // The first object to go can still read the second, which must then get null for the first
        var reads = LifetimeProbeComponent.DetachReads;
        var isDetachPass = reads.SequenceEqual(["valid", "null"]);
        Debug.Log(
            $"{(isDetachPass ? "PASS" : "FAIL")} read in OnDetach: expected valid, null and got "
                + string.Join(", ", reads)
        );

        if (s_condemnedFrames == 0)
        {
            Debug.LogWarning(
                "INCONCLUSIVE wrapper lifetime: condemned and freed within one frame, try again"
            );
            return;
        }

        var ticks = LifetimeProbeComponent.CondemnedTicks;
        var isPass = s_validFrames == 0 && s_foundFrames == 0 && ticks == 0;
        Debug.Log(
            $"{(isPass ? "PASS" : "FAIL")} wrapper lifetime: condemned for {s_condemnedFrames} frame(s) before "
                + $"being freed. During those, IsValid was true in {s_validFrames}, FindObjects returned one in "
                + $"{s_foundFrames} and components ticked {ticks} time(s)"
        );
    }
}

/// <summary>
/// Tracks an object by its address, so its state can be read without its wrapper.
/// </summary>
public unsafe class GcProbe(GameObject obj)
{
    const ulong BeginDestroyed = 0x800;

    readonly int _index = (int)obj.ObjectInternalInteger;

    public IntPtr Ptr { get; } = obj.Ptr;
    public GameObject Object { get; } = obj;

    /// <summary>
    /// The engine clears the object's slot in GObjObjects before it frees the memory.
    /// </summary>
    public bool IsAllocated =>
        (*(IntPtr**)MemUtil.GetPointer(GameDefine.Current.GObjObjects))[_index] == Ptr;

    public bool IsCondemned => IsAllocated && IsFlagSet(Ptr);

    public static bool IsFlagSet(IntPtr ptr) => (*(ulong*)(ptr + 8) & BeginDestroyed) != 0;
}

[ScriptComponent]
public class LifetimeProbeComponent : ScriptComponent<SeqVar_Object>
{
    public static int CondemnedTicks { get; set; }
    public static List<string> DetachReads { get; } = [];

    public override void OnTick()
    {
        if (GcProbe.IsFlagSet(Owner.Ptr))
        {
            CondemnedTicks++;
        }
    }

    public override void OnDetach() =>
        DetachReads.Add(
            Owner.ObjValue switch
            {
                null => "null",
                { IsValid: true } => "valid",
                _ => "invalid",
            }
        );
}
