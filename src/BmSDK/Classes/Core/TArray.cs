using System.Collections;
using BmSDK.Framework;

#pragma warning disable CS0169
#pragma warning disable CS0649

namespace BmSDK;

internal unsafe interface IArray
{
    /// <summary>
    /// Writes the array's pointer and size to a native TArray, which then shares its elements.
    /// </summary>
    void CopyHeader(void* destination);
}

/// <summary>
/// A resizable array of objects. Similar to <see cref="List{T}"/>, but can be used directly by the game.
/// </summary>
/// <remarks>
/// Arrays read from a struct can't be resized. Assign a new array instead: <c>s.Array = [.. s.Array, item]</c>.
/// They also don't notice when the game resizes the struct's array, so read them again instead of keeping them,
/// and don't pass them to native functions that resize them.
/// </remarks>
/// <typeparam name="TManaged">The type of elements in the array.
/// Should be either a managed primitive or a managed type.</typeparam>
public unsafe class TArray<TManaged> : IArray, IList<TManaged>, IDisposable
{
    /// <summary>
    /// The native TArray as it is laid out in the game.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct NativeData
    {
        /// <summary>
        /// Pointer to the elements on the game's heap.
        /// </summary>
        public IntPtr AllocatorInstance;

        /// <summary>
        /// Amount of elements.
        /// </summary>
        public int Num;

        /// <summary>
        /// Slots reserved for this collection. May be greater than Num.
        /// </summary>
        public int Max;
    }

    private ref NativeData Data => ref (_ptr is null ? ref _ownData : ref *_ptr);

    // The game's array, or null if its data is in _ownData
    private readonly NativeData* _ptr;
    private NativeData _ownData;

    // Whether _ownData was copied from a struct, so a new size or address wouldn't reach the struct
    private readonly bool _isFromStruct;

    public int Count => Data.Num;

    /// <summary>
    /// Slots reserved for this collection. May be greater than <see cref="Count"/>.
    /// Adding once the capacity is reached makes the collection allocate a new array.
    /// </summary>
    public int Capacity => Data.Max;

    /// <summary>
    /// The size in bytes of each element in the array.
    /// </summary>
    public int Stride { get; } = MarshalUtil.GetSizeUnmanaged<TManaged>();

    public bool IsReadOnly => false;

    /// <summary>
    /// Creates a new TArray with C#-owned memory.
    /// </summary>
    public TArray(int capacity = 4)
    {
        Guard.Require(capacity >= 0, "Capacity cannot be negative");

        Data.Num = 0;
        Data.Max = capacity;
        Data.AllocatorInstance =
            capacity > 0
                ? GameFunctions.AppRealloc(IntPtr.Zero, capacity * Stride, 8)
                : IntPtr.Zero;
    }

    /// <summary>
    /// Creates a managed wrapper around an existing native TArray.
    /// </summary>
    internal TArray(IntPtr ptr)
    {
        _ptr = (NativeData*)ptr;
    }

    private TArray(NativeData data, bool isFromStruct)
    {
        _ownData = data;
        _isFromStruct = isFromStruct;
    }

    /// <summary>
    /// Takes over an array that a function call left in its parameter buffer, which is gone once the
    /// binding returns. The engine copies arrays on assignment, so nothing else uses the elements.
    /// </summary>
    internal static TArray<TManaged> TakeResult(void* data) => new(*(NativeData*)data, false);

    /// <summary>
    /// Reads an array that is a member of a struct. It shares the struct's elements, but can't be resized.
    /// </summary>
    internal static TArray<TManaged> FromStruct(IntPtr data) => new(*(NativeData*)data, true);

    /// <summary>
    /// Lets <c>fixed (void* ptr = array)</c> get the address of the native TArray, e.g. to pass it to a
    /// native function. Only use the pointer inside the <c>fixed</c> block.
    /// </summary>
    public ref readonly NativeData GetPinnableReference() => ref Data;

    void IArray.CopyHeader(void* destination) => *(NativeData*)destination = Data;

    public TManaged this[int idx]
    {
        get =>
            MarshalUtil.ToManaged<TManaged>(
                Data.AllocatorInstance + (Guard.Bounds(idx, Count) * Stride)
            );
        set =>
            MarshalUtil.ToUnmanaged(
                value,
                Data.AllocatorInstance + (Guard.Bounds(idx, Count) * Stride)
            );
    }

    /// <summary>
    /// Removes the specified number of items from the end of the array.
    /// </summary>
    public void Pop(int numItems = 1)
    {
        if (numItems == 0)
        {
            return;
        }

        // Don't allow removing more items than actually exist.
        Guard.Require(numItems > 0, "Cannot pop a negative number of items");
        var newCount = Math.Max(Data.Num - numItems, 0);
        Resize(newCount);
    }

    /// <summary>
    /// Adds the given items to the end of the array.
    /// </summary>
    public void Push(params TManaged[] items)
    {
        // Resize array to fit new items.
        var oldCount = Count;
        var newCount = oldCount + items.Length;
        Resize(newCount);

        // Assign new items to array.
        for (var i = 0; i < items.Length; i++)
        {
            var idx = oldCount + i;
            MarshalUtil.ToUnmanaged(items[i], Data.AllocatorInstance + (idx * Stride));
        }
    }

    /// <summary>
    /// Resizes the array to the specified count, reallocating if necessary and filling empty values with zeroes.
    /// </summary>
    private void Resize(int newNum)
    {
        RequireResizable();

        // Nothing to resize
        if (newNum == Data.Num)
        {
            return;
        }

        // Shrink array: simple reduce count
        if (newNum < Data.Num)
        {
            Data.Num = newNum;
            return;
        }

        // Grow array (within capacity): simple increase count
        if (newNum > Data.Num && newNum <= Data.Max)
        {
            Data.Num = newNum;
            return;
        }

        // Grow array (beyond capacity): reallocate array
        if (newNum > Data.Num)
        {
            // Calculate new capacity (next multiple of current capacity, or initial capacity of 4)
            var baseMax = Data.Max == 0 ? 4 : Data.Max;
            var newMax = ((newNum / baseMax) + 1) * baseMax;

            Data.AllocatorInstance = GameFunctions.AppRealloc(
                Data.AllocatorInstance,
                newMax * Stride,
                8
            );
            Data.Num = newNum;
            Data.Max = newMax;
        }
    }

    private void RequireResizable() =>
        Guard.Require(
            !_isFromStruct,
            "Can't resize an array that was read from a struct. "
                + "Assign a new one instead, e.g. s.Array = [.. s.Array, item]"
        );

    /// <summary>
    /// Frees the elements of an array that was created in C# or returned by a function. Does nothing for
    /// arrays that belong to a game object or were read from a struct.
    /// </summary>
    /// <remarks>
    /// Don't call this after assigning the array to a game object or returning it from a redirect,
    /// because the game then uses the same elements.
    /// </remarks>
    public void Dispose()
    {
        if (!_isFromStruct && _ownData.AllocatorInstance != IntPtr.Zero)
        {
            GameFunctions.AppFree(_ownData.AllocatorInstance);
            _ownData = default;
        }
    }

    public IEnumerator<TManaged> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
        {
            yield return this[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Clear() => Resize(0);

    public bool Contains(TManaged item)
    {
        for (var i = 0; i < Count; i++)
        {
            if (this[i]?.Equals(item) ?? false)
            {
                return true;
            }
        }

        return false;
    }

    public void Add(TManaged item) => Push(item);

    public int IndexOf(TManaged item)
    {
        for (var i = 0; i < Count; i++)
        {
            if (this[i]?.Equals(item) ?? false)
            {
                return i;
            }
        }

        return -1;
    }

    public void Insert(int index, TManaged item)
    {
        if (index < 0 || index > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        if (index == Count)
        {
            Add(item);
            return;
        }

        var oldCount = Count;
        Resize(oldCount + 1);

        for (var i = oldCount; i > index; i--)
        {
            this[i] = this[i - 1];
        }

        this[index] = item;
    }

    public bool Remove(TManaged item)
    {
        var index = IndexOf(item);
        if (index >= 0)
        {
            RemoveAt(index);
            return true;
        }

        return false;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        RequireResizable();

        for (var i = index; i < Count - 1; i++)
        {
            this[i] = this[i + 1];
        }

        Resize(Count - 1);
    }

    public void CopyTo(TManaged[] array, int arrayIndex)
    {
        ArgumentNullException.ThrowIfNull(array);

        ArgumentOutOfRangeException.ThrowIfNegative(arrayIndex);

        if (array.Length - arrayIndex < Count)
        {
            throw new ArgumentException(
                "Destination array is not long enough to copy all the items in the collection. Check array index and length."
            );
        }

        for (var i = 0; i < Count; i++)
        {
            array[arrayIndex + i] = this[i];
        }
    }
}

public static unsafe class TArrayExtensions
{
    /// <summary>
    /// Creates a new Span over the array's native elements.
    /// </summary>
    public static Span<T> AsSpan<T>(this TArray<T> array)
        where T : unmanaged
    {
        Guard.Require(array.Stride == sizeof(T), "Managed and unmanaged element sizes disagree");
        return new Span<T>((void*)array.GetPinnableReference().AllocatorInstance, array.Count);
    }
}
