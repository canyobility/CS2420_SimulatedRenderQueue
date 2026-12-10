public class UserManager_Table
{
    /*
    private class HashNode
    {
        public string Key;
        public int Value;
        public HashNode Next;
        public HashNode(string key, int value)
        {
            Key = key;
            Value = value;
        }
    }
    */
    //private readonly HashNode[] dataMap;

    /*
    private readonly AccountData[] dataMap;

    public UserManager_Table(int size = 7)
    {
        dataMap = new AccountData[size];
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
    public void Set(string username, AccountType type)
    {
        int index = Hash(username);
        AccountData temp = dataMap[index];
        temp.Bucket.FindNodeT(new AccountDataNode(username, type), out AVL_Node<AccountDataNode> newNode);
        if (newNode == null)
        {
            dataMap[index].InsertAccount(username);
            return;
        }
        while (true)
        {
            if (newNode.UserName.Equals(username))
            {
                temp.AccountType = type;
                return;
            }
            if (temp.Next == null)
                break;
            temp = temp.Next;
        }
        temp.Next = new AccountData(username);
    }
    
    private bool FindNode(string key, out AccountData accountData)
    {
        AccountData temp = dataMap[Hash(key)];
        while (temp != null)
        {
            if (temp.Key.Equals(key))
            {
                accountData = temp;
                return true;
            }
            temp = temp.Next;
        }
        accountData = new AccountData("", 0);
        return false;
    }
    public AccountType Get(string key)
    {
        bool isFound = FindNode(key, out AccountData accountData);
        if(isFound)
        {
            return accountData.AccountType;
        }
        return AccountType.StudioWorker;
    }
    public bool ContainsKey(string key)
    {
        if(FindNode(key, out AccountData accountData))
        {
            return true;
        }
        return false;
    }
    public bool Remove(string username)
    {
        int index = Hash(username);
        AccountData previous = null;
        AccountData temp = dataMap[index];
        while (temp != null)
        {
            if (temp.AccountType.Equals(username))
            {
                if (previous == null)
                    dataMap[index] = temp.Next;
                else
                    previous.Next = temp.Next;
                return true;
            }
            previous = temp;
            temp = temp.Next;
        }
        return false;
    }
    public List<string> Keys()
    {
        var allKeys = new List<string>();
        for (int i = 0; i < dataMap.Length; i++)
        {
            AccountData temp = dataMap[i];
            while (temp != null)
            {
                allKeys.Add(temp.Key);
                temp = temp.Next;
            }
        }
        return allKeys;
    }
    public string PrintTable()
    {
        string table = string.Empty;
        for (int i = 0; i < dataMap.Length; i++)
        {
            table += Convert.ToString(i + ": ");
            AccountData temp = dataMap[i];
            if (temp == null)
                table += "| null |";
            while (temp != null)
            {
                table += "[" + temp.Key + " = " + temp.Value + "] ";
                temp = temp.Next;
            }
            if(i != dataMap.Length-1) table += $"{Environment.NewLine}";
        }
        return table;
    }

    public int Get_DataMapLength()
    {
        return dataMap.Length;
    }
    */
}
