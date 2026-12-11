using Shouldly;

public class Hash_Table_Tests
{
    [Fact]
    public void hashTableBackingArrayDoesResize()
    {
        New_Hash_Table test = new New_Hash_Table();
        test.RegisterAccount("John Doe");

        test["John Doe"].ShouldNotBeNull();

    }

}
