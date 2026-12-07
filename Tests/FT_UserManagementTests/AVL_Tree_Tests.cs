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
    }
    [Fact]
    public void RightRightCase()
    {
    }
    [Fact]
    public void LeftRightCase()
    {
    }
    [Fact]
    public void RightLeftCase()
    {
    }
}