using Logic.FT_RenderQueue.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_UserManagement
{
    public class UserManagementService
    {
        private static readonly Lazy<UserManagementService> _instance = new Lazy<UserManagementService>(() => new UserManagementService());
        public static UserManagementService Instance => _instance.Value;

        public UserHash hashTable;
        public UserAccount? currentSession;


        public UserManagementService()
        {
            hashTable = new UserHash();
        }

        public void Login(string username, string password)
        {
            bool accountExists = hashTable.UserExists(username);

            if (!accountExists)
                return; // Do nothing.

            if (hashTable[username].Activated == false)
                return;

            int passwordHash = hashTable.Hash(password);

            if (passwordHash != hashTable[username]._passwordHash)
                throw new InvalidOperationException();

            currentSession = new UserAccount(username);
        }


        public void Logout()
        {
            currentSession = null;
        }
    }

}
