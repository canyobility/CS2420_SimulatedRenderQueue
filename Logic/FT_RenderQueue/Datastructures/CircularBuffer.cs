using System.Collections;

public class CircularBuffer<T> : IEnumerable
{
    private BufferListing<T>[] _backingArray;
    private int _index;

    public T Head { get { return _backingArray[_index].Value; } }
    public int Count { get; private set; }
    public int Capacity { get; private set;  }
    public BufferListing<T> this[int index]
    {
        get => _backingArray[index];
        protected set => _backingArray[index] = value;
    }

    public event Action<BufferListing<T>>? OnWrite;

    public CircularBuffer(int capacity)
    {
        Resize(capacity);
    }


    /// <summary>
    /// Writes a value to the current Head.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="System.NotImplementedException"></exception>
    public BufferListing<T> Write(T value)
    {
        BufferListing<T> newData = new BufferListing<T>(value);
        this[_index] = newData;

        Count++;
        OnWrite?.Invoke(newData);

        _index = wrapToIndex(_index++);
        return newData;
    }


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

        this.Capacity = capacity;
        this._backingArray = new BufferListing<T>[capacity];
    }


    public void Clear() => throw new System.NotImplementedException();


    public void GetLatest() => throw new System.NotImplementedException();


    public void GetOldest() => throw new System.NotImplementedException();


    public void ToList() => throw new System.NotImplementedException();

    private bool indexExists(int index) => throw new System.NotImplementedException();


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

    public IEnumerator<T> GetEnumerator()
    {
        throw new NotImplementedException();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}


public record BufferListing<T>(T Value)
{
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
