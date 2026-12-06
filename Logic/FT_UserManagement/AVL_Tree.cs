using System.Xml;

public class AVL_Tree
{
    private AVL_Node root;
    public AVL_Tree(int value)
    {
        root = new AVL_Node(value);
    }

    private int getHeight(AVL_Node node)
    {
        if (node == null) return 0;

        return node.Height;
    }
    private int getBalance(AVL_Node node)
    {
        if (node == null) return 0;

        return node.LeftChild.Height - node.RightChild.Height;
    }
    public AVL_Node Insert(AVL_Node node, int value)
    {
        if (node == null)
        {
            return new AVL_Node(value);
        }

        if (value > node.Value)
        {
            node.RightChild = Insert(node.RightChild, value);
        }
        else if (value < node.Value)
        {
            node.LeftChild = Insert(node.LeftChild, value);
        }
        else
        {
            return node;
        }

        return node;
    }
    public void Remove(int value)
    {

    }
    public string PrintPreOrder()
    {
        if(root == null)
        {
            return "Empty";
        }
        
        
        return "";
    }
    private void Balance()
    {

    }


}
