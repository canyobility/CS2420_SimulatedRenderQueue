/*
A circular buffer, or ring buffer, is a fixed-size collection that stores a limited number of 
entries. Once the buffer reaches capacity, adding another entry replaces the oldest entry rather 
than expanding the collection. The buffer treats its underlying array as circular, allowing it to 
reuse previously occupied positions.

Circular buffers have a read and write time complexity equal to that of O(1), as they work without
the need to shift old data. They do not act as a replacement for list structures, I find they work
best as a means to quickly track data overtime. This structure was built with data-tracking in 
mind.
 */
using System.Collections;

/// <summary>
/// Implimentation of a circular buffer data structure for storing previous frames. 
/// 
/// <para>
/// <b>UNCONVENTIONAL LOGIC NOTE: </b>
/// You can index negative values to access previous saved values in the order from newest-oldest.
/// This is an anti-pattern for standard collections, and violates the official .NET Framework 
/// conventions. Refer to <see cref="this[int]"/> index for more info.
/// </para>
/// </summary>
/// <typeparam name="T"></typeparam>
public class CircularBuffer<T> : IEnumerable<BufferListing<T>>
{
    #region Properties & Constructor
    private BufferListing<T>?[] _backingArray;
    private int _index;

    /// <summary>
    /// You can index negative values to access previous saved values in the order from newest-
    /// oldest.This decision was to make the process for accessing previous stored values easy, and 
    /// in an intuitive mannor for the use case of historical tracking, where that each value is 
    /// mapped to a snapshot taken at a point in time.
    /// 
    /// <b>IE: </b>
    /// <code>
    /// cbuffer = new CircularBuffer();
    /// cbuffer.Write(1)
    /// cbuffer.Write(2)
    /// cbuffer.Write(3)
    /// 
    /// Console.WriteLine(Cbuffer[0]); // Returns 3
    /// Console.WriteLine(Cbuffer[-1]); // Returns 2
    /// Console.WriteLine(Cbuffer[-2]); // Returns 1
    /// </code>
    /// 
    /// On the flip side, you cannot read into the future. 
    /// <code>
    /// cbuffer = new CircularBuffer();
    /// cbuffer.Write(1)
    /// cbuffer.Write(2)
    /// cbuffer.Write(3)
    /// 
    /// Console.WriteLine(Cbuffer[1]); // Throws IndexOutOfRange Exception.
    /// </code>
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    /// <exception cref="IndexOutOfRangeException"></exception>
    public BufferListing<T>? this[int index]
    {
        get 
        {
            if (index > 0)
                throw new IndexOutOfRangeException("Cannot read into the future.");

            return _backingArray[getPhysicalIndex(index)] ?? null;
        }
        protected set => _backingArray[getPhysicalIndex(index)] = value;
    }


    /// <summary>
    /// The value of the most recent write.
    /// </summary>
    public T? Head { get { return this[0].Value; } }


    /// <summary>
    /// The amount of non-null indexes the buffer has stored.
    /// </summary>
    public int Count { get; private set; }


    /// <summary>
    /// The maximum capacity which the buffer can hold.
    /// </summary>
    public int Capacity { get; private set;  }


    /// <summary>
    /// Fired when any new writes are made.
    /// </summary>
    public event Action<BufferListing<T>>? OnWrite;


    // Constructor
    
    /// <summary>
    /// Instanciates a new CircularBuffer instance with N capacity. 
    /// </summary>
    /// <param name="capacity">Amount of values the buffer could hold.</param>
    public CircularBuffer(int capacity = 5)
    {
        Resize(capacity);
    }
    #endregion

    #region IO Operations

    /// <summary>
    /// Writes a value to the current Head.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="System.NotImplementedException"></exception>
    public BufferListing<T> Write(T value)
    {
        BufferListing<T> newData = new BufferListing<T>(value);
        _backingArray[_index] = newData;

        Count += (Count < Capacity) ? 1 : 0;

        _index++;
        _index = wrapToIndex(_index);

        OnWrite?.Invoke(newData);
        return newData;
    }
    

    /// <summary>
    /// Fetches the most recent BufferListing being tracked in the backing array.
    /// </summary>
    /// <returns></returns>
    public BufferListing<T> GetLatest() => this[0];


    /// <summary>
    /// Fetches the oldest BufferListing being tracked in the backing array.
    /// </summary>
    /// <returns></returns>
    public BufferListing<T> GetOldest() => _backingArray[getPhysicalIndex(_index)] ?? null;

    #endregion
    #region QOL
    /// <summary>
    /// Expands the size of the backing array. Higher values will save more values before 
    /// overwriting them at the cost of more memory.
    ///
    /// <para>
    /// <b>IMPORTANT: </b> The Resize operation in this version will only work if the array is 
    /// empty. This is to preserve the index ordering. We cannot otherwise gaurantee items can be 
    /// safely
    /// relocated while preserving their logical ordering. Run Clear() before use. 
    /// </para>
    /// </summary>
    /// <param name="capacity">Number of indexes the new array should hold.</param>
    /// <exception cref="System.InvalidOperationException">Thrown when the array is not empty</exception>
    public void Resize(int capacity)
    {
        if (Count != 0)
            throw new InvalidOperationException();

        if (Capacity == capacity)
            return;

        this.Capacity = capacity;
        this._backingArray = new BufferListing<T>[capacity];
    }


    /// <summary>
    /// Converts the buffer to a built-in list datastructure from newest->oldest. Optionally can 
    /// convert the buffer directly, without any index wrapping. 
    /// <para>
    /// <b>HEAVY: Runs in O(n) time!</b>
    /// </para>
    /// </summary>
    /// <param name="raw">Should the buffer be converted directly,</param>
    /// <returns></returns>
    public List<BufferListing<T>> ToList(bool raw = false)
    {
        // TODO: Code duplication. Consolidate these two duplicate for loops. 

        // Returns the backing array as-is, without any corrections to the overall buffer-wrapping.
        List<BufferListing<T>> outputRaw()
        {
            List<BufferListing<T>> output = new List<BufferListing<T>>();
            foreach (BufferListing<T> listing in _backingArray)
                output.Add(listing);

            return output;
        }

        // Returns the backing array in the order of oldest -> newest.
        List<BufferListing<T>> output()
        {
            List<BufferListing<T>> output = new List<BufferListing<T>>();
            foreach (BufferListing<T> listing in this)
                output.Add(listing);

            return output;
        }

        return raw switch
        {
            true => outputRaw(),
            _ => output(),
        };
    }


    /// <summary>
    /// Resets the buffer to the default state. 
    /// </summary>
    public void Clear()
    {
        this.Count = 0;
        this._index = 0;

        for (int i = 0; i < _backingArray.Length; i++)
            _backingArray[i] = null;
    }


    public override string ToString()
    {
        string stringOut = string.Empty;

        string arrayRepresentation = string.Join(", ", this.Select(listing => listing.Value?.ToString() ?? string.Empty));
        arrayRepresentation = $"[{arrayRepresentation}]";

        stringOut += $"CircularBuffer<{typeof(T)}>" + " {\n";
        stringOut += $"  Oldest -> {arrayRepresentation} <- Newest" + ",\n";
        stringOut += $"  Capacity: {Capacity} | Count: {Count} | IsFull: {Capacity == Count}" + ",\n";

        stringOut += "}";

        return stringOut;
    }
    #endregion
    #region Utilities
    // TODO: Method is not implimented, and may be removed/depricated. Compare actual usage before
    //       comming to a conclusion. 

    /// <summary>
    /// Checks if the passed index on the buffer is null. 
    /// 
    /// <b>Note: index will never be null if Count == Capacity.</b>
    /// </summary>
    /// <param name="index"></param>
    /// <param name="physical"></param>
    /// <returns></returns>
    public bool indexExists(int index, bool physical)
    {
        if (Count == Capacity)
            return true;

        return (physical) ? _backingArray[getPhysicalIndex(index)] is null 
                          : _backingArray[wrapToIndex(index)] is null;
    }


    /// <summary>
    /// Wraps the passed index to ensure it remains in the bounds of the circular buffer. Should
    /// support negative numbers. 
    /// </summary>
    /// 
    /// <remarks>
    /// Implimentation sourced from StackOverflow.
    /// 
    /// https://stackoverflow.com/questions/4868049/how-to-efficiently-wrap-the-index-of-a-fixed-size-circular-buffer?
    /// </remarks>
    /// <param name="index">index: raw index value.</param>
    /// <returns>int: index wrapped.</returns>
    protected int wrapToIndex(int index) => ((index % Capacity) + Capacity) % Capacity;


    /// <summary>
    /// The physical index accounts for the buffer count, and ensures index wrapping will not hit 
    /// any empty index slots. 
    /// </summary>
    /// <param name="index">Index to wrap. </param>
    /// <returns>int: physical index. </returns>
    protected int getPhysicalIndex(int index) => wrapToIndex((_index - 1) + index);


    public IEnumerator<BufferListing<T>> GetEnumerator()
    {
        for (int i = 0; i > (-1) * Count; i--)
        {
            yield return this[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    #endregion
}


/// <summary>
/// Bucket data structure which keeps track of a value, and the time of instanciation.
/// </summary>
/// <typeparam name="T"></typeparam>
/// <param name="Value"></param>
public record BufferListing<T>(T Value)
{
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
