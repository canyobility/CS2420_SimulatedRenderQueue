public class New_Hash_Table<T>
{
    private readonly FixedArray<T> dataMap;

    public T? this[int index]
    {
        get => dataMap[index];
        set => dataMap[index] = value ?? throw new ArgumentNullException();
    }

    public New_Hash_Table()
    {
        dataMap = new FixedArray<T>();
    }


}
