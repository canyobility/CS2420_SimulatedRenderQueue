namespace DataProcesses.Tests;

public class UserManager_TableTests
{
    public UserManager_Table basicHashTable;
    public UserManager_TableTests()
    {
        basicHashTable = new UserManager_Table(5);

        basicHashTable.Set("test1", 5);
        basicHashTable.Set("test2", 50);
        basicHashTable.Set("test3", 13);
    }
    
    [Fact]
    public void AdditionAndPrinting()
    {
        Assert.Equal(
    $"0: | null |{Environment.NewLine}" +
    $"1: [test1 = 5] {Environment.NewLine}" +
    $"2: [test3 = 13] {Environment.NewLine}" +
    $"3: | null |{Environment.NewLine}" +
    $"4: [test2 = 50] ",
    basicHashTable.PrintTable());
    }

    [Fact]
    public void RemoveWorks()
    {
        basicHashTable.Remove("test3");

        Assert.Equal(
        $"0: | null |{Environment.NewLine}" +
        $"1: [test1 = 5] {Environment.NewLine}" +
        $"2: | null |{Environment.NewLine}" +
        $"3: | null |{Environment.NewLine}" +
        $"4: [test2 = 50] ", basicHashTable.PrintTable());
    }

    [Fact]
    public void GetWorks()
    {
        Assert.Equal(5, basicHashTable.Get("test1"));
    }

    [Fact]
    public void KeysWorks()
    {
        Assert.Equal("test1", basicHashTable.Keys()[0]);
        Assert.Equal("test3", basicHashTable.Keys()[1]);
        Assert.Equal("test2", basicHashTable.Keys()[2]);
    }

    [Fact]
    public void ContainsKeyWorks()
    {
        Assert.True(basicHashTable.ContainsKey("test1"));
        Assert.False(basicHashTable.ContainsKey("test00"));
    }
}
