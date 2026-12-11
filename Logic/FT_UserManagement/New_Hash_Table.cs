public class New_Hash_Table
{
    private readonly FixedArray<UserAccount> dataMap;

    public int Count { get; set; }  

    public UserAccount this[string key]
    {
        get => dataMap[Hash(key)];
        set => dataMap[Hash(key)] = value;
    }

    public New_Hash_Table()
    {
        dataMap = new FixedArray<UserAccount>();
    }

    public void RegisterAccount(string username)
    {
        UserAccount account = new UserAccount(username);
        int hash = Hash(account.UserName);

        if (dataMap[hash] is not null)
        {
            
        }
        else
        {
            //dataMap[hash] = new AVL_Tree<UserAccount>(account);
        }

        dataMap[hash] = account;
    }


    public void GetAccount(string username)
    {
        
    }


    private int Hash(string key)
    {
        int hash = 0;
        foreach (char c in key)
        {
            int asciiValue = c;
            hash = (hash + asciiValue * 23) % dataMap.Length;
        }
        return hash;
    }
}
