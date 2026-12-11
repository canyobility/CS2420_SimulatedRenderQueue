public class HashKeyValuePair<TKey, TValue>
{
    public TKey Key { get; init; }
    public TValue Value { get; set; }

    public HashKeyValuePair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}