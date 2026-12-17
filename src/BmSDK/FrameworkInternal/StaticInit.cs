using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace BmSDK.Framework;

internal static partial class StaticInit
{
    private const BindingFlags FuncSearchFlags =
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

    public static bool TryGetManagedTypeForClassPath(
        string classPath,
        [NotNullWhen(true)] out Type? managedType
    ) => _classPathToManagedTypeMap.TryGetValue(classPath, out managedType);

    public static string GetClassPathForManagedType(Type type)
    {
        _managedTypeToClassPathMap.TryGetValue(type, out var res);
        return Guard.NotNull(
            res,
            $"{type.FullName} is not a managed type for any in-game unmanaged type."
        );
    }

    /// <summary>
    /// Returns an enumerable collection of the specified type and all its base types, starting from the given type and
    /// traversing up the inheritance hierarchy.
    /// </summary>
    /// <param name="type">The type from which to begin enumeration. Must not be null.</param>
    /// <returns>An enumerable sequence of <see cref="Type"/> objects, beginning with <paramref name="type"/> and followed by
    /// each of its base types up to the root.</returns>
    public static IEnumerable<Type> EnumerateSelfAndSupers(Type type)
    {
        for (var cur = type; cur != null; cur = cur.BaseType)
        {
            yield return cur;
        }
    }

    /// <summary>
    /// Finds the binding of an engine function by name, or null if there is none.
    /// </summary>
    public static MethodInfo? FindBinding(Type type, string methodName) =>
        type.GetMember(methodName, MemberTypes.Method, FuncSearchFlags)
            .Cast<MethodInfo>()
            // Handwritten overloads, e.g. of RBMPawnAI.InitCharacter, aren't virtual.
            .OrderByDescending(m => m.IsVirtual)
            .FirstOrDefault();

    /// <summary>
    /// This function enumerates all supers until it finds the first class that declares the requested method.
    /// This is necessary so a method of a non-declaring subclass can be redirected.
    /// </summary>
    /// <param name="type">The type at the bottom of the hierarchy to go up from</param>
    /// <param name="methodName">The name of the method to seach for</param>
    /// <returns>The declaring type</returns>
    /// <exception cref="ArgumentException">If the method couldn't be found.</exception>
    public static Type GetDeclaringTypeForMethod(Type type, string methodName) =>
        Guard.NotNull(
            FindBinding(type, methodName)?.DeclaringType,
            $"{type} and its supers have no declaration of the method '{methodName}'."
        );

    /// <summary>
    /// Gets the fully qualified path of the method definition for the given type in the UE3 format.
    /// </summary>
    /// <remarks>If the specified method is inherited, the path will refer to the base type where the method
    /// is originally declared.</remarks>
    /// <param name="type">The type to search for the method declaration. This can be a derived type; the method's actual declaring type
    /// will be resolved.</param>
    /// <param name="methodName">The name of the method whose defining type path is to be retrieved.</param>
    /// <returns>A string representing the path to the method definition: "Namespace.Type:MethodName".</returns>
    public static string GetDeclaringFuncPath(Type type, string methodName)
    {
        var declaringType = GetDeclaringTypeForMethod(type, methodName);
        var declaringTypePath = GetClassPathForManagedType(declaringType);
        return $"{declaringTypePath}:{methodName}";
    }

    /// <summary>
    /// Finds the UFunction that an instance of <paramref name="cls"/> runs for <paramref name="methodName"/>
    /// while in the state <paramref name="stateName"/>, as UStateObject::FindFunction() does:
    /// the state is looked up from the most derived class, then the method in the state and its super states.
    /// </summary>
    /// <exception cref="ArgumentException">If the state or its method couldn't be found.</exception>
    public static Function GetStateFunc(Class cls, string stateName, string methodName)
    {
        var state = Guard.NotNull(
            cls.EnumerateSupersAndSelf()
                .SelectMany(c => c.EnumerateFields().OfType<State>())
                .FirstOrDefault(s => NameEquals(s.Name, stateName)),
            $"{cls.GetPathName()} and its supers have no state '{stateName}'."
        );

        return Guard.NotNull(
            state
                .EnumerateSupersAndSelf()
                .SelectMany(s => s.EnumerateFields().OfType<Function>())
                .FirstOrDefault(f => NameEquals(f.Name, methodName)),
            $"State '{stateName}' of {cls.GetPathName()} and its super states have no declaration of the method '{methodName}'."
        );
    }

    // FNames compare case-insensitively.
    private static bool NameEquals(FName name, string str) =>
        string.Equals(name.ToString(), str, StringComparison.OrdinalIgnoreCase);
}
