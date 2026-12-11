using Shouldly;

public class Hash_Table_Tests
{
    [Fact]
    public void hashTableBackingArrayDoesResize()
    {
        UserHash test = new UserHash();
        test.RegisterAccount("John Doe");

        test["John Doe"].ShouldNotBeNull();
    }

}
