using BmSDK.Framework;

namespace BmSDK;

[StructLayout(LayoutKind.Explicit)]
internal unsafe record struct FFrame
{
    [FieldOffset(0x8)]
    public IntPtr Node;

    [FieldOffset(0xC)]
    public IntPtr Object;

    [FieldOffset(0x10)]
    public IntPtr Code;

    [FieldOffset(0x14)]
    public IntPtr Locals;

    [FieldOffset(0x18)]
    public IntPtr PreviousFrame;

    [FieldOffset(0x1C)]
    public IntPtr OutParms;

    public readonly Function GetFunction()
    {
        var nodePtr = Node;
        return MarshalUtil.ToManaged<Function>(&nodePtr);
    }

    /// <summary>
    /// Gets each parameter with the address of its value. That is the caller's variable for an out
    /// parameter, whose slot in <see cref="Locals"/> is unused.
    /// </summary>
    public readonly List<(Property Param, IntPtr Address)> GetParams()
    {
        var result = new List<(Property, IntPtr)>();
        var outParm = (FOutParmRec*)OutParms;
        foreach (var param in GetFunction().EnumerateParams())
        {
            if (param.IsOut)
            {
                result.Add((param, outParm->PropAddr));
                // Uninitialized in the last record, so don't loop until it's null.
                outParm = outParm->NextOutParm;
            }
            else
            {
                result.Add((param, Locals + param.Offset));
            }
        }

        return result;
    }
}

/// <summary>
/// Links an out parameter to the caller's variable. There is one for each out parameter, in order.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct FOutParmRec
{
    public IntPtr Property;
    public IntPtr PropAddr;
    public FOutParmRec* NextOutParm;
}
