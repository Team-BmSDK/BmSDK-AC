using System.Reflection;
using MoreLinq;

namespace BmSDK.Framework.Redirection;

/// <summary>
/// A class managing the registered detours of all mods.
/// It stores the registered <see cref="GlobalRedirectManager"/> and <see cref="LocalRedirectManager"/>.
/// </summary>
internal static class RedirectManager
{
    public static readonly GlobalRedirectManager Global = new(GenericRedirSearchFlags);
    public static readonly LocalRedirectManager Local = new(GenericRedirSearchFlags);

    private const BindingFlags GenericRedirSearchFlags =
        BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic;

    /// <summary>
    /// A unique set of all function paths that have been redirected.
    /// This is used to set up UFunction objects for redirection.
    /// </summary>
    private static readonly HashSet<string> s_redirectFuncs = [];

    /// <summary>
    /// Stack storing the currently running redirect targets.
    /// Used to avoid infinite recursion and allow multiple redirects.
    /// </summary>
    private static readonly Stack<RedirectCall> s_redirectCalls = [];

    /// <summary>
    /// Checks a redirect's signature against the generated binding of its target method and logs an error
    /// if they differ, because the mismatch would otherwise only show once the game calls the function.
    /// Objects may be declared as a base or derived type, enums as their underlying type, and out parameters
    /// by value if the redirect only reads them. The self parameter must accept every instance of the target type.
    /// </summary>
    /// <returns>False, if the redirect must not be registered</returns>
    public static bool CheckSignature(MethodInfo redirect, Type targetType, string targetMethod)
    {
        // Methods that only exist in a state have no binding to compare with.
        var target = StaticInit.FindBinding(targetType, targetMethod);
        if (target is null)
        {
            return true;
        }

        var actual = redirect.GetParameters().Select(p => p.ParameterType).ToList();
        var expected = target.GetParameters().Select(p => p.ParameterType).ToList();

        // Global redirects take the instance as their first parameter.
        var takesSelf = redirect.IsStatic && !target.IsStatic;
        if (takesSelf)
        {
            expected.Insert(0, targetType);
        }

        if (
            actual.Count == expected.Count
            && (!takesSelf || actual[0].IsAssignableFrom(targetType))
            && actual.Zip(expected).All(pair => AreTypesCompatible(pair.First, pair.Second))
            && AreTypesCompatible(redirect.ReturnType, target.ReturnType)
        )
        {
            return true;
        }

        Debug.LogError(
            $"Dropped redirect {redirect.DeclaringType!.Name}.{redirect.Name}: to redirect "
                + $"{targetType.Name}.{targetMethod}, it must take ({string.Join(", ", expected.Select(t => t.Name))}) "
                + $"and return {target.ReturnType.Name}."
        );
        return false;
    }

    private static bool AreTypesCompatible(Type actual, Type expected)
    {
        if (actual.IsByRef && !expected.IsByRef)
        {
            return false;
        }

        actual = GetValueType(actual);
        expected = GetValueType(expected);

        if (actual.IsAssignableTo(typeof(GameObject)) && expected.IsAssignableTo(typeof(GameObject)))
        {
            return actual.IsAssignableFrom(expected) || expected.IsAssignableFrom(actual);
        }

        return GetUnderlyingType(actual) == GetUnderlyingType(expected);

        static Type GetUnderlyingType(Type type) => type.IsEnum ? type.GetEnumUnderlyingType() : type;
    }

    /// <summary>
    /// Queues a function path to be configured for redirections after
    /// the UFunction object is created. This should be run during mod initialization.
    /// </summary>
    public static void QueueConfigureFunction(string funcPath) => s_redirectFuncs.Add(funcPath);

    /// <summary>
    /// Configures the given UFunction object for redirects if it has been queued.
    /// This should be run after UFunction serialization.
    /// </summary>
    /// <returns>True, if the function had been registered for redirection;
    /// false, otherwise</returns>
    public static bool TryConfigureFunction(Function func)
    {
        if (s_redirectFuncs.Contains(func.GetPathName()))
        {
            ConfigureFunction(func);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Configures any given UFunction for redirects. Should only be run, when sure that
    /// the function is actually redirected and after the function has been serialized.
    /// Native functions are dequeued with a warning, because they never reach UObject::ProcessInternal().
    /// </summary>
    public static void ConfigureFunction(Function func)
    {
        if (func.FunctionFlags.HasFlag(Function.EFunctionFlags.FUNC_Native))
        {
            var funcPath = func.GetPathName();
            s_redirectFuncs.Remove(funcPath);
            Debug.LogWarning($"{funcPath} is native, so its redirects will never run.");
            return;
        }

        func.FunctionFlags |= Function.EFunctionFlags.FUNC_Defined;
    }

    /// <summary>
    /// Configures every registered UFunction object for redirection.
    /// This should be called after all redirects have been registered on mod reload.
    /// </summary>
    public static void ConfigureAllRedirectedFunctions()
    {
        Global.ResolveLoadedStateRedirectors();
        s_redirectFuncs
            .Select(Game.FindObject<Function>)
            .OfType<Function>()
            .ToList()
            .ForEach(ConfigureFunction);
    }

    /// <summary>
    /// Executes the redirects from the UObject::ProcessInternal() context: local redirects first, then global ones.
    /// </summary>
    /// <remarks>
    /// While a redirect runs, calling the same function on the same object continues to the next redirect and
    /// finally to the original, no matter how often it's called or how deep the call is nested.
    /// While the original runs, such a call is a new one that goes through all redirects again.
    /// So a redirect never restarts itself, but recursion of the original function is still redirected.
    /// </remarks>
    /// <returns>True, if any redirector was found and executed; false if not.
    /// As a consequence, the original should be called if false is returned.</returns>
    /// <see cref="Loader.ProcessInternalDetour(nint, nint, nint)"/>
    public static unsafe bool ExecuteRedirector(
        GameObject selfObj,
        Function funcObj,
        string funcPath,
        FFrame* stackPtr,
        IntPtr Result,
        GameFunctions.ProcessInternalDelegate original
    )
    {
        if (FindRunningCall(selfObj, funcObj) is { } runningCall)
        {
            runningCall.RunNext(funcObj, stackPtr, Result, original);
            return true;
        }

        // Get redirects applicable to current function
        var redirs = AcquireRedirects(selfObj, funcPath).ToArray();
        if (redirs.Length == 0)
        {
            return false;
        }

        // Push this func to mark it as being actively redirected during this invocation
        var newCall = new RedirectCall(selfObj, funcObj, redirs);
        s_redirectCalls.Push(newCall);

        try
        {
            newCall.RunNext(funcObj, stackPtr, Result, original);
        }
        finally
        {
            // Pop the function off the stack when the invocation is over
            s_redirectCalls.Pop();
        }

        return true;
    }

    /// <summary>
    /// Gets the innermost call of the function on the object, if one of its redirects is running.
    /// </summary>
    private static RedirectCall? FindRunningCall(GameObject selfObj, Function funcObj)
    {
        var isInnermost = true;
        foreach (var call in s_redirectCalls)
        {
            if (call.TargetObj == selfObj)
            {
                if (call.TargetFunc == funcObj)
                {
                    return call.IsOriginalRunning ? null : call;
                }

                // A redirect that calls its target by name gets the override, if there is one.
                if (
                    isInnermost
                    && !call.IsOriginalRunning
                    && funcObj.EnumerateSupersAndSelf().Contains(call.TargetFunc)
                )
                {
                    return call;
                }
            }

            isInnermost = false;
        }

        return null;
    }

    /// <summary>
    /// Calls a redirect method with the arguments of the redirected call,
    /// then writes the out parameters it changed back to the caller.
    /// <paramref name="self"/> is passed as the first argument, unless it's null.
    /// </summary>
    public static unsafe object? InvokeRedirect(
        MethodInvoker invoker,
        IScriptComponent? component,
        GameObject? self,
        Type[] paramTypes,
        FFrame* stackPtr
    )
    {
        var parameters = stackPtr->GetParams();
        var values = parameters
            .Select((p, i) => MarshalUtil.ToManaged(p.Address, GetValueType(paramTypes[i])))
            .ToArray();

        object?[] args = self is null ? [.. values] : [self, .. values];
        var result = invoker.Invoke(component, args);

        var firstParam = args.Length - values.Length;
        for (var i = 0; i < values.Length; i++)
        {
            // Skip unchanged values: the redirect may have changed the caller's variable by other means.
            var newValue = args[firstParam + i];
            if (paramTypes[i].IsByRef && !Equals(newValue, values[i]))
            {
                MarshalUtil.ToUnmanaged(newValue, parameters[i].Address, GetValueType(paramTypes[i]));
            }
        }

        return result;
    }

    private static Type GetValueType(Type type) => type.IsByRef ? type.GetElementType()! : type;

    /// <summary>
    /// Creates a collection of all redirects that apply to a specific object and method.
    /// </summary>
    private static IEnumerable<IGenericRedirect> AcquireRedirects(
        GameObject selfObj,
        string funcPath
    ) =>
        Local
            .GetRedirectors(selfObj, funcPath)
            .Cast<IGenericRedirect>()
            .Concat(Global.GetRedirectors(selfObj, funcPath));

    /// <summary>
    /// Clears the backing redirector dictionaries, therefore, uninstalling all redirects.
    /// </summary>
    public static void UnregisterAll()
    {
        Global.UnregisterAll();
        Local.UnregisterAll();
        s_redirectFuncs.Clear();
    }
}
