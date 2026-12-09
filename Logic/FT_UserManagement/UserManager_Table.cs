public class UserManager_Table
{
    /*
    private class HashNode
    {
        public string Key;
        public int Value;
        public HashNode Next { get; set; }
        public HashNode(string key, int value)
        {
            Key = key;
            Value = value;
            /*
            // this breaks things
            if (Next == null)
            {
                Next = new HashNode("", 0);
            }
            */
        }
    }
    */
    //private readonly HashNode[] dataMap;
    private readonly List<AVL_Tree> dataTreeMap;


    public UserManager_Table(int size = 7)
    {
        dataTreeMap = new List<AVL_Tree>(size);
    }

    private int Hash(string key)
    {
        int hash = 0;
        foreach (char c in key)
        {
            int asciiValue = c;
            hash = (hash + asciiValue * 23) % dataTreeMap.Count;
        }
        return hash;
    }
    public void Set(string key, int value)
    {
        int index = Hash(key);
        AVL_Tree temp = dataTreeMap[index];
        //AVL_Tree tempTree = trees[index];
        if (temp == null)
        {
            dataTreeMap[index] = new AVL_Tree(value, key);
            return;
        }
        dataTreeMap[index].Insert(value);
        /*
        if (tempTree == null)
        {
            trees[index] = new AVL_Tree(value);
            return;
        }

        while (true)
        {
            if (temp.Key.Equals(key))
            {
                temp.Value = value;
                return;
            }
            if (temp.Next == null)
                break;
            temp = temp.Next;
        }
        temp.Next = new HashNode(key, value);
        */


    }

    private bool FindNode(string key, out AVL_Node avlNode, int value = 0) // 'out HashNode hashNode'
    {
        /*
        HashNode temp = dataMap[Hash(key)];
        while (temp != null)
        {
            if (temp.Key.Equals(key))
            {
                hashNode = temp;
                return true;
            }
            temp = temp.Next;
        }
        hashNode = new HashNode("", 0);
        return false;
        */

        avlNode = dataTreeMap[Hash(key)].FindNode(value, key);
        if(avlNode != null) return true;

        return false;

    }
    public int Get(string key)
    {
        /*
        bool isFound = FindNode(key, out HashNode hashNode);
        if (isFound)
        {
            return hashNode.Value;
        }
        return 0;
        */
        return 0; // temporary 12/8/26
    }
    public bool ContainsKey(string key)
    {
        /*
        if (FindNode(key, out HashNode hashNode))
        {
            return true;
        }
        */
        return false;
    }
    public bool Remove(string key)
    {
        /*
        int index = Hash(key);
        HashNode previous = null;
        HashNode temp = dataMap[index];
        while (temp != null)
        {
            if (temp.Key.Equals(key))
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
        */
        return false;
    }
    public List<string> Keys()
    {
        /*
        var allKeys = new List<string>();
        for (int i = 0; i < dataMap.Length; i++)
        {
            HashNode temp = dataMap[i];
            while (temp != null)
            {
                allKeys.Add(temp.Key);
                temp = temp.Next;
            }
        }
        return allKeys;
        */
        return new List<string>(); // temporary 12/8/26
    }
    public string PrintTable()
    {
        /*
        string table = string.Empty;
        for (int i = 0; i < dataMap.Length; i++)
        {
            table += Convert.ToString(i + ": ");
            HashNode temp = dataMap[i];
            if (temp == null)
                table += "| null |";
            while (temp != null)
            {
                table += "[" + temp.Key + " = " + temp.Value + "] ";
                temp = temp.Next;
            }
            if (i != dataMap.Length - 1) table += $"{Environment.NewLine}";
        }
        return table;
        */
        return ""; // temporary 12/8/26
    }

    public int Get_DataMapLength()
    {
        //return dataMap.Length;
        return 0; // temporary 12/8/26
    }
}
