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
        defaultAVL_Tree.Insert(new AVL_Node(), 65);
        defaultAVL_Tree.Insert(new AVL_Node(), 42);

        Assert.Equal("", defaultAVL_Tree.PrintPreOrder());
    }
}