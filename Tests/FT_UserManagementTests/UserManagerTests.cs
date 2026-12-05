using Shouldly;

public class UserManagerTests
{
    [Fact]
    public static void TestMethod()
    {
        Console.WriteLine("Execution Pass.");
        int test = 5;
        test.ShouldBe(5);
        test.ShouldBe(20);
    }
}