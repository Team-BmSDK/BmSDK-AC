using BmSDK.Framework;

namespace BmSDK;

public partial class GameObject
{
    /// <summary>
    /// Returns a reference to the global objects array. Should not be used directly - see <see cref="FindObjectsSlow"/> instead.
    /// </summary>
    private static readonly TArray<IntPtr> GObjects = new(
        MemUtil.GetIntPointer(GameDefine.Current.GObjObjects)
    );

    /// <summary>
    /// Returns an enumerable containing all objects of the given type.
    /// </summary>
    [Obsolete("Use Game.FindObjects instead")]
    public static unsafe IEnumerable<T> FindObjectsSlow<T>()
        where T : GameObject =>
        GObjects
            .Where(ptr => ptr != 0)
            .Select(ptr => MarshalUtil.ToManaged<GameObject>(&ptr))
            .OfType<T>();

    /// <summary>
    /// Find or load an object by string name with optional outer and filename specifications.<br/>
    /// These are optional because the InName can contain all of the necessary information.
    /// </summary>
    /// <param name="Class">The to be found object's class</param>
    /// <param name="InOuter">The to be found object's outer</param>
    /// <param name="Name">The to be found object's class</param>
    /// <param name="ExactClass">Whether to require an exact match with the passed in class</param>
    /// <returns>Returns the found object or null if none could be found</returns>
    public static unsafe T StaticFindObjectChecked<T>(
        Class? Class,
        GameObject? InOuter,
        string Name,
        bool ExactClass
    )
        where T : GameObject
    {
        // Get TCHAR* from string
        fixed (char* namePtr = Name)
        {
            // Call native func
            var result = GameFunctions.StaticFindObject(
                Class?.Ptr ?? 0,
                InOuter?.Ptr ?? -1,
                (IntPtr)namePtr,
                ExactClass ? 1 : 0
            );

            return Guard.NotNull(
                (T?)(object?)MarshalUtil.ToManaged<GameObject>(&result),
                $"Failed to find object: {Name}"
            );
        }
    }

    /// <summary>
    /// Construct an object of a particular class.
    /// </summary>
    /// <param name="Class">The class of object to construct</param>
    /// <param name="Outer">The outer for the new object.  If not specified, object will be created in the transient package.</param>
    /// <param name="Name">The name for the new object.  If not specified, the object will be given a transient name via MakeUniqueObjectName</param>
    /// <param name="SetFlags">The object flags to apply to the new object</param>
    /// <param name="Template">The object to use for initializing the new object.  If not specified, the class's default object will be used</param>
    /// <returns>A reference to a new object of the specified class</returns>
    public static unsafe GameObject ConstructObject(
        Class Class,
        GameObject? Outer = null,
        string? Name = null,
        EObjectFlags SetFlags = 0,
        GameObject? Template = null
    )
    {
        var result = ConstructObjectInternal(Class, Outer, Name, SetFlags, Template);
        return MarshalUtil.ToManaged<GameObject>(&result);
    }

    /// <inheritdoc cref="ConstructObject"/>
    public static unsafe T ConstructObject<T>(
        GameObject? Outer = null,
        string? Name = null,
        EObjectFlags SetFlags = 0,
        GameObject? Template = null
    )
        where T : GameObject, IGameObject =>
        (T)ConstructObject(T.StaticClass(), Outer, Name, SetFlags, Template);

    internal static unsafe IntPtr ConstructObjectInternal(
        Class Class,
        GameObject? Outer,
        string? Name,
        EObjectFlags SetFlags,
        GameObject? Template
    )
    {
        // Default to transient package
        Outer ??= Package.GetTransientPackage();

        // Call native func
        var result = GameFunctions.StaticConstructObject(
            Class.Ptr,
            Outer.Ptr,
            Name is null ? FName.None : new FName(Name),
            SetFlags,
            Template?.Ptr ?? 0,
            MemUtil.GetIntPointer(GameDefine.Current.GError),
            0,
            0
        );

        Guard.Require(result != 0, "StaticConstructObject() returned null");
        return result;
    }

    /// <summary>
    /// Finds the function that a script call by name runs on this object: the one in the current state
    /// (or its super states) if it has one, else the class's. <paramref name="global"/> skips the state, like
    /// <c>global.Func()</c>. Used by the generated bindings.
    /// </summary>
    internal unsafe Function FindFunction(FName name, bool global)
    {
        // Native UObject::FindFunctionChecked(), which calls the virtual (state-aware) FindFunction()
        var result = GameFunctions.FindFunction(Ptr, name, global ? 1 : 0);
        return MarshalUtil.ToManaged<Function>(&result);
    }

    /// <summary>
    /// <see cref="FindFunction(FName, bool)"/> with the name created once in <paramref name="cachedName"/>, because
    /// creating an <see cref="FName"/> searches the name table. Names stay valid for the whole session.
    /// </summary>
    internal Function FindFunction(ref FName cachedName, string name, bool global)
    {
        // None (index 0) is never a function's name, so it marks a name that wasn't created yet.
        // shortcut: FName doesn't split a "_N" suffix, so a function named like Foo_2 would fail fatally; none exist in AC.
        if (cachedName.Index == 0)
        {
            cachedName = new FName(name);
        }

        return FindFunction(cachedName, global);
    }

    /// <inheritdoc cref="ICloneable.Clone"/>
    public GameObject Clone()
    {
        return ConstructObject(Class, Outer, Template: this);
    }
}
