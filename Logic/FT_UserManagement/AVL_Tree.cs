using System.Xml;

public class AVL_Tree
{
    public AVL_Node Root { get; private set; }
    public AVL_Tree(int value, string key ="")
    {
        Root = new AVL_Node(value, key);
    }

    private int getHeight(AVL_Node node)
    {
        if (node == null) return 0;

        return node.Height;
    }
    private int getBalance(AVL_Node node)
    {
        if (node == null) return 0;

        return getHeight(node.LeftChild) - getHeight(node.RightChild);
    }
    private AVL_Node rightRotate(AVL_Node y) {
        AVL_Node x = y.LeftChild;
        AVL_Node temp = x.RightChild;

        x.RightChild = y;
        y.LeftChild = temp;

        y.Height = 1 + Math.Max(getHeight(y.LeftChild), getHeight(y.RightChild));
        x.Height = 1 + Math.Max(getHeight(x.LeftChild), getHeight(x.RightChild));

        return x;
    }

    private AVL_Node leftRotate(AVL_Node x) {
        AVL_Node y = x.RightChild;
        AVL_Node temp = y.LeftChild;

        y.LeftChild = x;
        x.RightChild = temp;

        x.Height = 1 + Math.Max(getHeight(x.LeftChild), getHeight(x.RightChild));
        y.Height = 1 + Math.Max(getHeight(y.LeftChild), getHeight(y.RightChild));

        return y;
    }
    public AVL_Node FindNode(int value, string key = "")
    {
        AVL_Node temp = Root;
        if (temp == null)
        {
            return new AVL_Node(value, key);
        }

        if (value < temp.Value)
        {
            temp = InsertNode(temp.LeftChild, value, key);
        }
        else if (value > temp.Value)
        {
            temp.RightChild = InsertNode(temp.RightChild, value, key);
        }
        
        return new AVL_Node(value, key);
    }
    public void Insert(int value, string key = "")
    {
        Root = InsertNode(Root, value, key);
    }
    private AVL_Node InsertNode(AVL_Node node, int value, string key="") // originally just value (12/8/26, 5:40)
    {
        if (node == null)
        {
            return new AVL_Node(value, key);
        }

        if (value < node.Value)
        {
            node.LeftChild = InsertNode(node.LeftChild, value, key);
        }
        else if (value > node.Value)
        {
            node.RightChild = InsertNode(node.RightChild, value, key);
        }

        node.Height = 1 + Math.Max(getHeight(node.LeftChild), getHeight(node.RightChild));

        node = Balance(node, value);

        return node;
    }
    private AVL_Node minValueNode(AVL_Node node)
    {
        AVL_Node current = node;

        while (current.LeftChild != null)
            current = current.LeftChild;

        return current;
    }
    public void Remove(int value)
    {
        Root = RemoveNode(Root, value);
    }
    private AVL_Node RemoveNode(AVL_Node node, int value)
    {
        if(node == null)
        {
            return new AVL_Node();
        }

        if (value < node.Value)
            node.LeftChild = RemoveNode(node.LeftChild, value);
        else if (value > node.Value)
            node.RightChild = RemoveNode(node.RightChild, value);
        else
        {
            if (node.LeftChild == null || node.RightChild == null)
            {
                AVL_Node temp = node.LeftChild != null ? node.LeftChild : node.RightChild;

                if (temp == null)
                    return null;

                node = temp;
            }
            else
            {
                AVL_Node temp = minValueNode(node.RightChild);

                node.UpdateValue(temp.Value);

                node.RightChild = RemoveNode(node.RightChild, temp.Value);
            }
        }

        node.Height = 1 + Math.Max(getHeight(node.LeftChild), getHeight(node.RightChild));

        node = Balance(node, value);

        return node;
    }
    public string PrintPreOrder(AVL_Node node)
    {
        if (node == null)
        {
            return "Empty";
        }

        string treeDisplay = node.Value.ToString();
        if (node.LeftChild != null)
        {
            treeDisplay += ", " + PrintPreOrder(node.LeftChild);
        }
        if (node.RightChild != null)
        {
            treeDisplay += ", " + PrintPreOrder(node.RightChild);
        }

        return treeDisplay;
    }
    private AVL_Node Balance(AVL_Node node, int value)
    {
        int balance = getBalance(node);

        if (balance > 1 && value < node.LeftChild.Value)
            return rightRotate(node);

        if (balance < -1 && value > node.RightChild.Value)
            return leftRotate(node);

        if (balance > 1 && value > node.LeftChild.Value) 
        {
            node.LeftChild = leftRotate(node.LeftChild);
            return rightRotate(node);
        }

        if (balance < -1 && value < node.RightChild.Value) 
        {
            node.RightChild = rightRotate(node.RightChild);
            return leftRotate(node);
        }

        return node;
    }


}
