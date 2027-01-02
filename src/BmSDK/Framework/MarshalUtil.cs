using System.Reflection;

namespace BmSDK.Framework;

/// <summary>
/// Provides utility methods for converting data between unmanaged and managed
/// representations.
/// </summary>
public static unsafe class MarshalUtil
{
    [StructLayout(LayoutKind.Sequential)]
    private struct FScriptInterface
    {
        public IntPtr ObjectPointer;
        public IntPtr InterfacePointer;
    }

    private static readonly Dictionary<IntPtr, GameObject> s_managedObjects = [];

    /// <summary>
    /// Marshals unmanaged data to managed, then returns it.
    /// </summary>
    public static TManaged ToManaged<TManaged>(void* data)
    {
        // Try to copy memory directly (for struct, primitive types)
        if (typeof(TManaged).IsValueType)
        {
            return MemUtil.Blit<TManaged>(data);
        }
        else if (
            typeof(TManaged).IsGenericType
            && typeof(TManaged).GetGenericTypeDefinition() == typeof(TArray<>)
        )
        {
            // Create new TArray wrapper every time - duplicates will still refer to the same native object.
            var instance = Guard.NotNull(
                Activator.CreateInstance(
                    typeof(TManaged),
                    BindingFlags.Instance | BindingFlags.NonPublic,
                    null,
                    [(IntPtr)data],
                    null
                ),
                $"Couldn't create an instance of array 0x{new IntPtr(data):X}"
            );

            return (TManaged)instance;
        }
        else if (
            typeof(TManaged).IsAssignableTo(typeof(GameObject))
            || typeof(TManaged).IsAssignableTo(typeof(Interface))
        )
        {
            var objPtr = MemUtil.Blit<IntPtr>(data);

            // Handle null object pointers.
            if (objPtr == IntPtr.Zero)
            {
                return (TManaged)(object)null!;
            }

            // Get or create a managed wrapper for the UObject
            return (TManaged)(object)Guard.NotNull(GetOrCreateWrapper(objPtr));
        }

        throw new NotImplementedException(
            $"Marshaling not (fully) implemented for type {typeof(TManaged).Name}"
        );
    }

    public static TManaged ToManaged<TManaged>(IntPtr data) =>
        ToManaged<TManaged>(data.ToPointer());

    // Temp-ish hack. Let's see about refactoring this later.
    public static object? ToManaged(IntPtr data, Type managedType)
    {
        var method = Guard.NotNull(
            typeof(MarshalUtil).GetMethod(
                nameof(ToManaged),
                BindingFlags.Public | BindingFlags.Static,
                [typeof(IntPtr)]
            )
        );

        var genericMethod = Guard.NotNull(method.MakeGenericMethod(managedType));
        return genericMethod.Invoke(null, [data]);
    }

    /// <summary>
    /// Marshals a managed object to native, then copies it into an existing buffer.
    /// </summary>
    public static void ToUnmanaged<TManaged>(TManaged value, void* data)
    {
        // Try to copy memory directly (for struct, primitive types)
        if (typeof(TManaged).IsValueType)
        {
            MemUtil.Blit(value, data);
            return;
        }
        else if (
            typeof(TManaged).IsGenericType
            && typeof(TManaged).GetGenericTypeDefinition() == typeof(TArray<>)
        )
        {
            var dataSize = sizeof(TArray<TManaged>.NativeData);

            if (value is null || data == null)
            {
                // Clear native struct memory
                NativeMemory.Clear(data, (nuint)dataSize);
                return;
            }

            ((IArray)value).CopyHeader(data);
            return;
        }
        else if (typeof(TManaged).IsAssignableTo(typeof(GameObject)))
        {
            // Handle null object references.
            if (value is null)
            {
                ToUnmanaged(IntPtr.Zero, data);
                return;
            }

            // We already have a pointer to this object's native instance, so just assign it.
            ToUnmanaged(((GameObject)(object)value!).Ptr, data);
            return;
        }

        throw new NotImplementedException(
            $"Marshaling not (fully) implemented for type {typeof(TManaged).Name}"
        );
    }

    public static void ToUnmanaged<TManaged>(TManaged value, IntPtr data) =>
        ToUnmanaged(value, data.ToPointer());

    // Temp-ish hack. Let's see about refactoring this later.
    public static void ToUnmanaged(object? value, IntPtr data, Type managedType)
    {
        var method = Guard.NotNull(
            typeof(MarshalUtil)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(m => m.Name == nameof(ToUnmanaged) && m.IsGenericMethodDefinition)
                .FirstOrDefault(m => m.GetParameters()[1].ParameterType == typeof(IntPtr))
        );

        var genericMethod = Guard.NotNull(method.MakeGenericMethod(managedType));
        genericMethod.Invoke(null, [value, data]);
    }

    /// <summary>
    /// Gets the managed wrapper instance corresponding to the given unmanaged pointer.
    /// </summary>
    /// <remarks>
    /// This function is useful when working with native redirects. It allows one to
    /// easily convert this-pointers to the actual instances in BmSDK.
    /// </remarks>
    /// <param name="objPtr">Pointer to unmanaged object</param>
    /// <returns>Managed wrapper of unmanaged pointer</returns>
    internal static GameObject GetOrCreateWrapper(IntPtr objPtr)
    {
        // Get cached object wrapepr
        if (s_managedObjects.TryGetValue(objPtr, out var existingObj))
        {
            return existingObj;
        }

        // Calculate memory address of the object's class
        var classPtr = *(IntPtr*)(objPtr + GameDefine.MemberOffsets.Object__Class).ToPointer();
        var classFlagsPtr = classPtr + GameDefine.MemberOffsets.Class__ClassFlags;

        // Get managed representation of the object's class
        var classFlags = *(Class.EClassFlags*)classFlagsPtr.ToPointer();

        // Get the managed type through the class object
        var managedType = !classFlags.HasFlag(Class.EClassFlags.CLASS_Interface)
            ? GetManagedTypeForClassPtr(classPtr)
            : typeof(GameObject); // Wrap CDOs of interfaces as GameObject

        // Wrap this object in a managed instance
        return CreateManagedWrapper(objPtr, managedType);
    }

    /// <summary>
    /// Gets the managed type for the given unmanaged class. Classes that didn't exist at generation
    /// time fall back to the closest known type in their super chain.
    /// </summary>
    internal static Type GetManagedTypeForClassPtr(IntPtr classPtr)
    {
        var classPath = GetClassPath(classPtr);

        if (StaticInit.TryGetManagedTypeForClassPath(classPath, out var managedType))
        {
            return managedType;
        }

        // Class didn't exist at generation time, so walk up the super chain until we find one that did.
        for (
            var superPtr = GetSuperStruct(classPtr);
            superPtr != IntPtr.Zero;
            superPtr = GetSuperStruct(superPtr)
        )
        {
            if (StaticInit.TryGetManagedTypeForClassPath(GetClassPath(superPtr), out var superType))
            {
                Debug.LogWarning(
                    $"Couldn't find managed type for class '{classPath}', falling back to {superType.FullName}"
                );
                return superType;
            }
        }

        Debug.LogWarning($"Couldn't find managed type for class '{classPath}'");
        return typeof(GameObject);
    }

    private static IntPtr GetSuperStruct(IntPtr structPtr) =>
        *(IntPtr*)(structPtr + GameDefine.MemberOffsets.Struct__SuperStruct).ToPointer();

    /// <summary>
    /// Creates an object for a wrapper being constructed with <c>new</c>, and makes that wrapper the object's
    /// only one, so it is the one invalidated when the object is destroyed.
    /// </summary>
    internal static void InitNewWrapper(GameObject wrapper, Func<IntPtr> create)
    {
        var outer = s_newWrapper;
        s_newWrapper = wrapper;
        IntPtr objPtr;
        try
        {
            objPtr = create();
        }
        finally
        {
            s_newWrapper = outer;
        }
        Guard.Require(
            wrapper.Ptr == objPtr,
            $"{wrapper.GetType().Name} wasn't registered for its new object"
        );
    }

    // The wrapper InitNewWrapper is creating an object for, until the AddObject detour wraps that object.
    [ThreadStatic]
    private static GameObject? s_newWrapper;

    private static GameObject CreateManagedWrapper(IntPtr objPtr, Type managedType)
    {
        // Take the wrapper `new` is constructing, if this is its object: the first one allocated of its type
        GameObject? newObj = null;
        if (s_newWrapper is not null && managedType.IsInstanceOfType(s_newWrapper))
        {
            newObj = s_newWrapper;
            s_newWrapper = null;
        }

        // Create a new managed object
        newObj = s_managedObjects[objPtr] =
            newObj
            ?? Guard.NotNull(
                (GameObject?)Activator.CreateInstance(managedType, true),
                $"Couldn't create an instance of managed type {managedType.Name}"
            );
        newObj.Ptr = objPtr;
        FindObjectsCache.Register(newObj);
        return newObj;
    }

    private static string GetClassPath(IntPtr classPtr)
    {
        // At startup, objects can be created before their class is registered (e.g. the Core package).
        // Until then, its index is -1 and its name and outer are the wchar_t* names of the class and package.
        if (
            *(int*)(classPtr + GameDefine.MemberOffsets.Object__ObjectInternalInteger).ToPointer()
            == -1
        )
        {
            var rawName = *(IntPtr*)(classPtr + GameDefine.MemberOffsets.Object__Name).ToPointer();
            var rawOuter = *(IntPtr*)
                (classPtr + GameDefine.MemberOffsets.Object__Outer).ToPointer();
            return $"{Marshal.PtrToStringUni(rawOuter)}.{Marshal.PtrToStringUni(rawName)}";
        }

        // Fetch class name.
        var className = *(FName*)(classPtr + GameDefine.MemberOffsets.Object__Name).ToPointer();

        // Fetch outer name.
        var classOuterPtr = *(IntPtr*)
            (classPtr + GameDefine.MemberOffsets.Object__Outer).ToPointer();
        var classOuterName = *(FName*)
            (classOuterPtr + GameDefine.MemberOffsets.Object__Name).ToPointer();

        return $"{classOuterName}.{className}";
    }

    /// <summary>
    /// Returns a ref to unmanaged data at the specified address.
    /// </summary>
    internal static ref T AsRef<T>(IntPtr data)
        where T : unmanaged => ref *(T*)data.ToPointer();

    /// <summary>
    /// Compares two generated structs byte by byte. Strings and arrays in them are only equal if they
    /// share the same memory.
    /// </summary>
    internal static bool StructEquals<T>(in T left, in T right)
        where T : unmanaged => GetBytes(in left).SequenceEqual(GetBytes(in right));

    /// <summary>
    /// Gets a hash code that matches <see cref="StructEquals{T}"/>.
    /// </summary>
    internal static int GetStructHashCode<T>(in T value)
        where T : unmanaged
    {
        var hash = new HashCode();
        hash.AddBytes(GetBytes(in value));
        return hash.ToHashCode();
    }

    private static ReadOnlySpan<byte> GetBytes<T>(in T value)
        where T : unmanaged => MemoryMarshal.AsBytes(new ReadOnlySpan<T>(in value));

    internal static int GetSizeUnmanaged<TManaged>()
    {
        // Try to use managed size directly (for struct, primitive types)
        if (typeof(TManaged).IsValueType)
        {
            return Marshal.SizeOf<TManaged>();
        }
        // Return UE3 internal interface wrapper size
        else if (typeof(TManaged).IsInterface)
        {
            return sizeof(FScriptInterface);
        }
        // Return size of UObject pointer
        else if (typeof(TManaged).IsAssignableTo(typeof(GameObject)))
        {
            return sizeof(IntPtr);
        }

        throw new NotImplementedException(
            $"Marshaling not (fully) implemented for type {typeof(TManaged).Name}"
        );
    }

    internal static void DestroyManagedWrapper(IntPtr objPtr)
    {
        if (s_managedObjects.TryGetValue(objPtr, out var obj))
        {
            FindObjectsCache.Unregister(obj);

            // Detach all script components
            if (obj.ScriptComponents.Count > 0)
            {
                obj.DetachAllScriptComponents();
            }

            // Mark managed wrapper as invalid
            obj.Ptr = IntPtr.Zero;

            // Remove managed wrapper from storage
            s_managedObjects.Remove(objPtr);
        }
    }
}
