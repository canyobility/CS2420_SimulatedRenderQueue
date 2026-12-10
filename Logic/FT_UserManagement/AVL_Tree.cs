using System.Linq.Expressions;
using System.Xml;
using Logic.FT_RenderQueue.Classes;
using Microsoft.VisualBasic;

public class AVL_Tree<T> where T : IComparable<T>
{
    public AVL_Node<T> Root { get; private set; }
    public AVL_Tree(T value)
    {
        Root = new AVL_Node<T>(value);
    }

    private int getHeight(AVL_Node<T> node)
    {
        if (node == null) return 0;

        return node.Height;
    }
    private int getBalance(AVL_Node<T> node)
    {
        if (node == null) return 0;

        return getHeight(node.LeftChild) - getHeight(node.RightChild);
    }
    private AVL_Node<T> rightRotate(AVL_Node<T> y)
    {
        AVL_Node<T> x = y.LeftChild;
        AVL_Node<T> temp = x.RightChild;

        x.RightChild = y;
        y.LeftChild = temp;

        y.Height = 1 + Math.Max(getHeight(y.LeftChild), getHeight(y.RightChild));
        x.Height = 1 + Math.Max(getHeight(x.LeftChild), getHeight(x.RightChild));

        return x;
    }

    private AVL_Node<T> leftRotate(AVL_Node<T> x)
    {
        AVL_Node<T> y = x.RightChild;
        AVL_Node<T> temp = y.LeftChild;

        y.LeftChild = x;
        x.RightChild = temp;

        x.Height = 1 + Math.Max(getHeight(x.LeftChild), getHeight(x.RightChild));
        y.Height = 1 + Math.Max(getHeight(y.LeftChild), getHeight(y.RightChild));

        return y;
    }

    public void Insert(T value)
    {
        Root = InsertNode(Root, value);
    }

    private AVL_Node<T> InsertNode(AVL_Node<T> root, T value)
    {
        if (root == null)
        {
            return new AVL_Node<T>(value);
        }

        if (value.CompareTo(root.Value) < 0)
        {
            root.LeftChild = InsertNode(root.LeftChild, value);
        }
        else if (value.CompareTo(root.Value) > 0)
        {
            root.RightChild = InsertNode(root.RightChild, value);
        }

        root.Height = 1 + Math.Max(getHeight(root.LeftChild), getHeight(root.RightChild));

        root = Balance(root, value);

        return root;
    }
    private AVL_Node<T> minValueNode(AVL_Node<T> node)
    {
        AVL_Node<T> current = node;

        while (current.LeftChild != null)
            current = current.LeftChild;

        return current;
    }
    public bool FindNodeT(T value)
    {
        AVL_Node<T> aVL_Node = FindAVLNode(Root, value);
        if (aVL_Node != null)
        {
            return true;
            if (aVL_Node.Value.CompareTo(value) == 0)
            {
                return true;
            }
        }
        return false;
    }
    private AVL_Node<T> FindAVLNode(AVL_Node<T> root, T value)
    {
        if(root == null)
        {
            return new AVL_Node<T>(value);
        }
        
        if (value.CompareTo(root.Value) == 0)
            return root;
        if (value.CompareTo(root.Value) < 0)
            root.LeftChild = FindAVLNode(root.LeftChild, value);
        else if (value.CompareTo(root.Value) > 0)
            root.RightChild = FindAVLNode(root.RightChild, value);

        return root;
    }
    public void Remove(T value)
    {
        Root = RemoveNode(Root, value);
    }
    private AVL_Node<T> RemoveNode(AVL_Node<T> node, T value)
    {
        if (node == null)
        {
            return new AVL_Node<T>(value);
        }

        if (value.CompareTo(node.Value) < 0)
            node.LeftChild = RemoveNode(node.LeftChild, value);
        else if (value.CompareTo(node.Value) > 0)
            node.RightChild = RemoveNode(node.RightChild, value);
        else
        {
            if (node.LeftChild == null || node.RightChild == null)
            {
                AVL_Node<T> temp = node.LeftChild != null ? node.LeftChild : node.RightChild;

                if (temp == null)
                    return null;

                node = temp;
            }
            else
            {
                AVL_Node<T> temp = minValueNode(node.RightChild);

                node.UpdateValue(temp.Value);

                node.RightChild = RemoveNode(node.RightChild, temp.Value);
            }
        }

        node.Height = 1 + Math.Max(getHeight(node.LeftChild), getHeight(node.RightChild));

        node = Balance(node, value);

        return node;
    }
    public string PrintPreOrder(AVL_Node<T> node)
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

    // public override string ToString()
    // {
    //     try
    //     {
    //         string? result = PrintPreOrder(this.Root);
    //         return result;
    //     }
    //     catch
    //     {
    //         return string.Empty;
    //     }
    // }
    private AVL_Node<T> Balance(AVL_Node<T> node, T value)
    {
        int balance = getBalance(node);

        if (balance > 1 && node.LeftChild is not null && value.CompareTo(node.LeftChild.Value) < 0)
            return rightRotate(node);

        if (balance < -1 && node.RightChild is not null && value.CompareTo(node.RightChild.Value) > 0)
            return leftRotate(node);

        if (balance > 1 && node.LeftChild is not null && value.CompareTo(node.LeftChild.Value) > 0)
        {
            node.LeftChild = leftRotate(node.LeftChild);
            return rightRotate(node);
        }

        if (balance < -1 && node.RightChild is not null && value.CompareTo(node.RightChild.Value) < 0)
        {
            node.RightChild = rightRotate(node.RightChild);
            return leftRotate(node);
        }

        return node;
    }


}
