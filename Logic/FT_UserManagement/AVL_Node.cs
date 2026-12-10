public class AVL_Node<T> where T : IComparable<T>
{
    public T? Value { get; private set; }
    public AVL_Node<T> LeftChild { get; set; }
    public AVL_Node<T> RightChild { get; set; }
    public int Height { get; set; }

    public AVL_Node(T value)
    {
        Height = 1;
        Value = value;
    }

    public void UpdateValue(T newValue)
    {
        Value = newValue;
    }
}