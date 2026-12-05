public class AVL_Node
{
    public int _value { get; init; }
    AVL_Node _left_child;
    AVL_Node _right_child;

    public AVL_Node(int value = -100)
    {
        _value = value;
        _left_child = new();
        _right_child = new();
    }
}