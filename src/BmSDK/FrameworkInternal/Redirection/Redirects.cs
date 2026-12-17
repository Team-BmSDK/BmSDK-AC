using System.Reflection;

namespace BmSDK.Framework.Redirection;

/// <summary>
/// Defines the API contract for any kind of redirect no matter the backing implementation.
/// This is used to generalize global and local redirects when queuing them in
/// <see cref="RedirectManager.AcquireRedirects(GameObject, string)"/>.
/// </summary>
internal interface IGenericRedirect
{
    /// <summary>
    /// Invoker to the actual custom implementation of the redirected function.
    /// </summary>
    MethodInvoker Invoker { get; }

    /// <summary>
    /// Function called from within the UObject::ProcessInternal() context to execute the redirect.
    /// </summary>
    unsafe void Run(GameObject selfObj, Function funcObj, FFrame* stackPtr, IntPtr Result);
}

/// <summary>
/// Record storing data of a currently registered global redirect necessary to execute it.
/// </summary>
/// <param name="TargetType">Type that the redirect applies to</param>
/// <param name="AllowSubtypes">Whether child classes of <paramref name="TargetType"/>
/// should be redirected too</param>
/// <param name="RedirectMethod">Method to call on redirect</param>
/// <param name="SourceAssembly">Mod which registered this redirect</param>
internal sealed record GlobalRedirectorInfo(
    Type TargetType,
    bool AllowSubtypes,
    MethodInfo RedirectMethod,
    Assembly SourceAssembly
) : IGenericRedirect
{
    public MethodInvoker Invoker { get; } = MethodInvoker.Create(RedirectMethod);

    private Type[]? _paramTypes;

    public Type[] GetParamTypes(Function func)
    {
        _paramTypes ??= RedirectMethod
            .GetParameters()
            .Select(param => param.ParameterType)
            .Skip(func.IsStatic ? 0 : 1)
            .ToArray();

        return _paramTypes;
    }

    public unsafe void Run(GameObject selfObj, Function funcObj, FFrame* stackPtr, nint Result) =>
        RedirectManager.Global.ExecuteRedirector(this, selfObj, funcObj, stackPtr, Result);
}

/// <summary>
/// Record storing data of a currently registered local redirect necessary to execute it.
/// </summary>
/// <param name="Component">The ScriptComponent that declares the redirect</param>
/// <param name="RedirectMethod">Method to call on redirect</param>
/// <param name="Invoker">The cached invoker of the redirect method</param>
internal sealed record LocalRedirectorInfo(
    IScriptComponent Component,
    MethodInfo RedirectMethod,
    MethodInvoker Invoker
) : IGenericRedirect
{
    /// <summary>
    /// Gathers managed parameter types using the redirector
    /// </summary>
    public Type[] ParamTypes { get; } =
        RedirectMethod.GetParameters().Select(param => param.ParameterType).ToArray();

    public unsafe void Run(GameObject selfObj, Function funcObj, FFrame* stackPtr, nint Result) =>
        RedirectManager.Local.ExecuteRedirector(this, selfObj, funcObj, stackPtr, Result);
}

/// <summary>
/// Record storing data necessary to register local redirects when a ScriptComponent is attached.
/// This is used to avoid unnecessary repeated reflection.
/// </summary>
/// <param name="TargetType">Type that the redirect applies to</param>
/// <param name="FuncPath">The UE3 declaration path of the method to redirect.
/// If the method is not defined in <see cref="TargetType"/>, path could lead to super.
/// For a state redirect, the method's name instead: its path is only known once the class is loaded.</param>
/// <param name="RedirectMethod">Method to call on redirect</param>
/// <param name="State">The state to redirect the method in, or null for the class-level method</param>
internal readonly record struct CachedLocalRedirector(
    Type TargetType,
    string FuncPath,
    MethodInfo RedirectMethod,
    string? State = null
)
{
    public MethodInvoker Invoker { get; } = MethodInvoker.Create(RedirectMethod);
}

/// <summary>
/// Record storing the data necessary to call multiple redirectors recursively.
/// Used in <see cref="RedirectManager.ExecuteRedirector(GameObject, Function, string, FFrame*, nint, GameFunctions.ProcessInternalDelegate)"/>.
/// </summary>
/// <param name="TargetObj">Object the method is run on</param>
/// <param name="TargetFunc">Method being redirected</param>
/// <param name="Redirs">Each redirect that applies to the
/// particular call of <paramref name="TargetFunc"/></param>
internal sealed record RedirectCall(
    GameObject TargetObj,
    Function TargetFunc,
    IGenericRedirect[] Redirs
)
{
    private int _nextIndex = 0;

    public bool IsOriginalRunning { get; private set; }

    /// <summary>
    /// Runs the redirect after the one that is currently running, or the original after the last one.
    /// <paramref name="funcObj"/> is the called function: <see cref="TargetFunc"/> or an override of it.
    /// </summary>
    public unsafe void RunNext(
        Function funcObj,
        FFrame* stackPtr,
        IntPtr result,
        GameFunctions.ProcessInternalDelegate original
    )
    {
        if (_nextIndex < Redirs.Length)
        {
            var redir = Redirs[_nextIndex++];
            try
            {
                redir.Run(TargetObj, funcObj, stackPtr, result);
            }
            finally
            {
                _nextIndex--;
            }
        }
        else if (funcObj != TargetFunc)
        {
            // Comes back here with TargetFunc itself
            RunOriginal(stackPtr, result);
        }
        else
        {
            IsOriginalRunning = true;
            try
            {
                original(TargetObj.Ptr, (IntPtr)stackPtr, result);
            }
            finally
            {
                IsOriginalRunning = false;
            }
        }
    }

    private unsafe void RunOriginal(FFrame* stackPtr, IntPtr result)
    {
        // Copy over args to new buffer for call to original function
        var argsPtr = stackalloc byte[TargetFunc.PropertiesSize];
        var parameters = stackPtr->GetParams();
        foreach (var (param, address) in parameters)
        {
            var size = param.ElementSize * param.ArrayDim;
            Buffer.MemoryCopy(address.ToPointer(), argsPtr + param.Offset, size, size);
        }

        // Call the actual target function and not an override
        GameFunctions.ProcessEvent(
            TargetObj.Ptr,
            TargetFunc.Ptr,
            (IntPtr)argsPtr,
            IntPtr.Zero
        );

        // Pass out parameters back to the caller
        foreach (var (param, address) in parameters.Where(p => p.Param.IsOut))
        {
            var size = param.ElementSize * param.ArrayDim;
            Buffer.MemoryCopy(argsPtr + param.Offset, address.ToPointer(), size, size);
        }

        // If there is a return value, pass it through
        var returnField = TargetFunc.GetReturnParam();
        if (returnField is not null)
        {
            Buffer.MemoryCopy(
                argsPtr + returnField.Offset,
                result.ToPointer(),
                returnField.ElementSize,
                returnField.ElementSize
            );
        }
    }
}
