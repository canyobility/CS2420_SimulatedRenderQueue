public class FixedArray<T>
{
    private T?[] _backingArray;
    public int Length => _backingArray.Length;

    public T this[int index]
    {
        get => _backingArray[index];
        set
        {
            while (Length <= index)
            {
                Resize();
            }


            _backingArray[index] = value;
        }
    }

    public FixedArray(int capacity = 50)
    {
        _backingArray = new T?[capacity];
    }

    private void Resize()
    {
        T?[] temp = new T[Length * 2];

        for (int i = 0; i < Length; i++)
        {
            temp[i] = _backingArray[i];
        }

        _backingArray = temp;
    }
}