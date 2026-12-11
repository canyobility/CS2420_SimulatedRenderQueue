using Shouldly;

public class Hash_Table_Tests
{
    [Fact]
    public void TestName()
    {
        New_Hash_Table<string> test = new New_Hash_Table<string>();
        test[5] = "teststr";
        test[10] = "shouldResize";

        test[5].ShouldBe("teststr");
        test[10].ShouldBe("shouldResize");
    }
}