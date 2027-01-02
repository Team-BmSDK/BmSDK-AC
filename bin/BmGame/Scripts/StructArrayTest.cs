using BmSDK;
using BmSDK.BmGame;

/// <summary>
/// Press F10 in a loaded save to test arrays that are members of structs. Logs PASS or FAIL for each.
/// </summary>
[Script]
public class StructArrayTest : Script
{
    public override void OnKeyDown(Keys key)
    {
        if (key != Keys.F10)
        {
            return;
        }

        if (Game.GetPlayerPawn() is null)
        {
            Debug.LogWarning("Load a save first.");
            return;
        }

        Log("struct array lifetime", TestLifetime());
        Log("struct array resize", TestResize());
        Log("struct array in object", TestInObject());
        Log("struct array in array", TestInArray());
    }

    static void Log(string name, string? failure) =>
        Debug.Log(failure is null ? $"PASS {name}" : $"FAIL {name}: {failure}");

    // Overwriting the struct has the same effect as the GC moving it, but is reliable
    static string? TestLifetime()
    {
        var value = new RCapeConfig.FCapeIntArrayType { IntArray = [1, 2, 3] };
        var array = value.IntArray;
        value = default;
        return Compare("1|2|3", array);
    }

    static string? TestResize()
    {
        var value = new RCapeConfig.FCapeIntArrayType { IntArray = [1, 2, 3] };
        var array = value.IntArray;
        Action[] changes =
        [
            () => array.Add(4),
            () => array.Insert(0, 4),
            () => array.RemoveAt(0),
            () => array.Pop(),
            () => array.Clear(),
        ];
        for (var i = 0; i < changes.Length; i++)
        {
            try
            {
                changes[i]();
                return $"change {i} didn't throw";
            }
            catch (ArgumentException) { }
        }

        // Must not free the elements, because the struct still uses them
        array.Dispose();
        return Compare("1|2|3", value.IntArray);
    }

    static string? TestInObject()
    {
        var notify = GameObject.ConstructObject<RAnimNotify_SimultaneousCounterHit>();
        ref var info = ref notify.SimultaneousCounterInfo;
        info.CounterOrder = [1, 2];
        info.CounterOrder = [.. info.CounterOrder, 3];
        info.CounterOrder[0] = 4;
        return Compare("4|2|3", notify.SimultaneousCounterInfo.CounterOrder);
    }

    static string? TestInArray()
    {
        var items = GameObject.ConstructObject<RCapeConfig>().SupportConstraintConnectionIndices;
        items.Clear();
        items.Add(new RCapeConfig.FCapeIntArrayType { IntArray = [1, 2] });

        var item = items[0];
        item.IntArray = [.. item.IntArray, 3];
        items[0] = item;
        return Compare("1|2|3", items[0].IntArray);
    }

    static string? Compare(string expected, TArray<int> array)
    {
        var actual = string.Join("|", array);
        return actual == expected ? null : $"expected {expected}, got {actual}";
    }
}
