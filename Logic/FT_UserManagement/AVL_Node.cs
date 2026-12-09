public class AVL_Node
{
    public int Value { get; private set; }
    public AVL_Node LeftChild { get; set; }
    public AVL_Node RightChild { get; set; }
    public int Height { get; set; }

    //test, 12/8/26, 5:29 PM
    public string Key { get; set; }

    public AVL_Node(int value = 0, string key = "")
    {
        Value = value;
        Height = 1;
        Key = key;
    }

    public void UpdateValue(int newValue)
    {
        Value = newValue;
    }
}