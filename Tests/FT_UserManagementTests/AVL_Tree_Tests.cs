public class AVL_Tree_Tests
{
    private AVL_Tree defaultAVL_Tree;
    public AVL_Tree_Tests()
    {
        defaultAVL_Tree = new AVL_Tree(50);
    }

    [Fact]
    public void PrintWorks()
    {
        defaultAVL_Tree.Insert(65);
        defaultAVL_Tree.Insert(42);

        Assert.Equal("50, 42, 65", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }

    [Fact]
    public void LeftLeftCase()
    {
        defaultAVL_Tree.Insert(42);
        defaultAVL_Tree.Insert(32);

        Assert.Equal("42, 32, 50", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }
    [Fact]
    public void RightRightCase()
    {
        defaultAVL_Tree.Insert(60);
        defaultAVL_Tree.Insert(70);

        Assert.Equal("60, 50, 70", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }
    [Fact]
    public void LeftRightCase()
    {
        defaultAVL_Tree.Insert(40);
        defaultAVL_Tree.Insert(45);

        Assert.Equal("45, 40, 50", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }
    [Fact]
    public void RightLeftCase()
    {
        defaultAVL_Tree.Insert(70);
        defaultAVL_Tree.Insert(65);

        Assert.Equal("65, 50, 70", defaultAVL_Tree.PrintPreOrder(defaultAVL_Tree.Root));
    }
}