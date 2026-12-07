public class AVL_Node
{
    public int Value { get; private set; }
    public AVL_Node LeftChild { get; set; }
    public AVL_Node RightChild { get; set; }
    public int Height { get; set; }

    public AVL_Node(int value = 0)
    {
        Value = value;
        Height = 1;
    }

    public void UpdateValue(int newValue)
    {
        Value = newValue;
    }
}