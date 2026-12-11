
public class AccountData
{
    public AVL_Tree<AccountDataNode> Bucket { get; set; }
    public void InsertAccount(string username, AccountType accountType = AccountType.StudioAdministrator)
    {
        Bucket.Insert(new AccountDataNode(username, accountType));
    }
}

public class AccountDataNode : IComparable<AccountDataNode>
{
    public string UserName { get; set; }
    public AccountType AccountType { get; set; }
    public AccountDataNode(string username, AccountType accountType = AccountType.StudioAdministrator)
    {
        UserName = username;
        AccountType = accountType;
    }
    public int CompareTo(AccountDataNode other)
    {
        if (other == null) return 1;

        return UserName.CompareTo(other.UserName);
    }
}