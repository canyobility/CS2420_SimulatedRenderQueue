
using Logic.FT_UserManagement;
using Microsoft.VisualBasic;

public class HashBucket
{
    public AVL_Tree<UserAccount> Value { get; set; }
}

public class UserAccount : IComparable<UserAccount>
{
    public string UserName { get; set; }
    public AccountType AccountType { get; set; }
    public bool Activated => (_passwordHash is not null);
    internal int? _passwordHash;
    public UserAccount(string username, AccountType accountType = AccountType.StudioAdministrator)
    {
        UserName = username;
        AccountType = accountType;
    }
    public int CompareTo(UserAccount other)
    {
        if (other == null) return 1;

        return UserName.CompareTo(other.UserName);
    }


    public void AssignPassword(string password)
    {
        this._passwordHash = UserManagementService.Instance.hashTable.Hash(password);
    }
}