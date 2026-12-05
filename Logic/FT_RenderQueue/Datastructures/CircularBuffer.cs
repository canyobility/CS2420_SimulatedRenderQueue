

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

    public event Action<int, int>? OnWrite;

    public CircularBuffer(int capacity)
    {   }

    public void Write(T value) => throw new System.NotImplementedException();
    public void Resize(int scale) => throw new System.NotImplementedException();
    public void Clear() => throw new System.NotImplementedException();
    public void GetLatest() => throw new System.NotImplementedException();
    public void GetOldest() => throw new System.NotImplementedException();
    public void ToList() => throw new System.NotImplementedException();

    private bool indexExists(int index) => throw new System.NotImplementedException();
    private int wrapToIndex(int index) => throw new NotImplementedException(); 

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
