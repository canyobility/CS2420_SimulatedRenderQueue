using Logic.FT_UserManagement;

public class UserHash
{
    private readonly FixedArray<UserAccount> dataMap;

    public int Count { get; private set; }  

    public UserAccount? this[string key]
    {
        get => dataMap[Hash(key)];
        set => dataMap[Hash(key)] = value ?? throw new ArgumentNullException();
    }


    public UserHash()
    {
        dataMap = new FixedArray<UserAccount>();
    }
    

    /// <summary>
    /// Return a hash index given a string username.
    /// </summary>
    /// <param name="key">String to hash.</param>
    /// <returns>int: Found index.</returns>
    public int Hash(string key)
    {
        int hash = 0;
        foreach (char c in key)
        {
            int asciiValue = c;
            hash = (hash + asciiValue * 23) % UserManagementService.Instance.hashTable.dataMap.Length;
        }
        return hash;
    }


    /// <summary>
    /// Registers a new user account to the hash-table. 
    /// </summary>
    /// <param name="username">.</param>
    /// <param name="type"></param>
    /// <param name="account">The generated account type.</param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public bool RegisterUser(string username, AccountType type, out UserAccount account)
    {
        int index = Hash(username);

        // Collisions not accounted for in this quick-hack.
        if (this.UserExists(username))
            throw new NotImplementedException();

        UserAccount newAccount = new UserAccount(username, type);
        dataMap[index] = newAccount;
        account = newAccount;

        Count++;

        return true;
    }


    /// <summary>
    /// Checks if a collision will occur in the hash table. 
    /// </summary>
    /// <param name="username"></param>
    /// <returns></returns>
    public bool UserExists(string username) => dataMap[Hash(username)] is not null;
    
    
    /// <summary>
    /// Removes a uesr account.
    /// </summary>
    /// <param name="username"></param>
    /// <returns></returns>
    public bool RemoveUser(string username)
    {
        int index = Hash(username);

        if (dataMap[index] is null)
            return false;

        dataMap[index] = null;
        Count--;
        
        return true;
    }
}