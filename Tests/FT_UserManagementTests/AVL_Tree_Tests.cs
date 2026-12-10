public class AVL_Tree_Tests
{
    public AVL_Tree<int> defaultAVL_Tree;
    public AVL_Tree_Tests()
    {
        defaultAVL_Tree = new AVL_Tree<int>(50);
    }
    [Fact]
    public void PrintWorks()
    {
        defaultAVL_Tree.Insert(65);
        defaultAVL_Tree.Insert(42);

        Assert.Equal("50, 42, 65", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }

    [Fact]
    public void InsertLeftLeftCase()
    {
        defaultAVL_Tree.Insert(42);
        defaultAVL_Tree.Insert(32);

        Assert.Equal("42, 32, 50", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }
    [Fact]
    public void InsertRightRightCase()
    {
        defaultAVL_Tree.Insert(60);
        defaultAVL_Tree.Insert(70);

        Assert.Equal("60, 50, 70", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }
    [Fact]
    public void InsertLeftRightCase()
    {
        defaultAVL_Tree.Insert(40);
        defaultAVL_Tree.Insert(45);

        Assert.Equal("45, 40, 50", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }
    [Fact]
    public void InsertRightLeftCase()
    {
        defaultAVL_Tree.Insert(70);
        defaultAVL_Tree.Insert(65);

        Assert.Equal("65, 50, 70", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }

    [Fact]
    public void RemoveLeftChild()
    {
        defaultAVL_Tree.Insert(42);
        defaultAVL_Tree.Remove(42);

        Assert.Equal("50", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }

    [Fact]
    public void RemoveRightChild()
    {
        defaultAVL_Tree.Insert(55);
        defaultAVL_Tree.Remove(55);

        Assert.Equal("50", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }

    [Fact]
    public void RemoveRoot()
    {
        defaultAVL_Tree.Insert(42);
        defaultAVL_Tree.Insert(55);
        defaultAVL_Tree.Remove(50);

        Assert.Equal("55, 42", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }

    [Fact]
    public void RemoveWTwoChildren()
    {
        defaultAVL_Tree.Insert(40);
        defaultAVL_Tree.Insert(60);
        defaultAVL_Tree.Insert(30);
        defaultAVL_Tree.Insert(45);
        defaultAVL_Tree.Insert(55);
        defaultAVL_Tree.Insert(65);
        defaultAVL_Tree.Remove(40);

        Assert.Equal("50, 45, 30, 60, 55, 65", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }

    [Fact]
    public void FindAVLNodeWorks()
    {
        defaultAVL_Tree.Insert(45);
        
        Assert.True(defaultAVL_Tree.FindNodeT(45, out AVL_Node<int> avlNode));
        Assert.False(defaultAVL_Tree.FindNodeT(44, out AVL_Node<int> avlNode2));
    }
}