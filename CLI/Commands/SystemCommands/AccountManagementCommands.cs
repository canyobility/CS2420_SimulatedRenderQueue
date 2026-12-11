using Logic.FT_UserManagement;
using System;
using System.Collections.Generic;
using System.Text;

namespace CLI.Commands.SystemCommands
{
    public class AccountManagementCommands
    {
        public static UserManagementService UserManagementService = UserManagementService.Instance;

        public static void Login()
        {
            if (UserManagementService.currentSession is not null)
                UserManagementService.Logout();

            string username;

            while (true)
            {
                username = CLIHelpers.RequestInformation("Please enter a username");
                
                if (UserManagementService.hashTable.UserExists(username))
                    break;

                CLIHelpers.Warn("Username not found. Try again.");
            }

            int password;
            while (true)
            {
                string pass = CLIHelpers.RequestInformation("Please enter account password");

                try
                {
                    UserManagementService.Login(username, pass);
                    break;
                }
                catch
                {
                    CLIHelpers.Warn("Invalid Password.");
                }
            }
        }


        public static void Logout() => UserManagementService.Logout();
        
        
        public static void Whoami()
        {
            if (UserManagementService.currentSession is null)
            {
                CLIHelpers.Warn("Undefined. ");
                return;
            }

            Console.WriteLine($"{UserManagementService.currentSession.UserName}, Administrator: {UserManagementService.currentSession.AccountType is AccountType.StudioAdministrator}");
        }


        public static void ADMResetPass()
        {
            string username;
            while (true)
            {
                username = CLIHelpers.RequestInformation("Please enter the account username:");
                bool userExists = UserManagementService.hashTable.UserExists(username);

                if (userExists)
                    break;

                CLIHelpers.Warn("User was not found. Try again.");
            }

            UserAccount account = UserManagementService.hashTable[username];
            if (account is null)
                throw new ArgumentNullException();

            string newPass = CLIHelpers.RequestInformation("Please assign a password: ");
            account.AssignPassword(newPass);
            Console.WriteLine("Password Set successfully.");
        }



        public static void ADMMakeAccount()
        {
            if (UserManagementService.currentSession.AccountType != AccountType.StudioAdministrator)
            {
                CLIHelpers.Warn("Current session lacking permissions to execute this command. ");
            }
            string username = CLIHelpers.RequestInformation("Please enter your username: ");
            string password = CLIHelpers.RequestInformation("Please enter a password");

            bool isAdmin = CLIHelpers.RequestBool("Is admin account? ");

            if (isAdmin)
            {
                UserManagementService.hashTable.RegisterUser(username, AccountType.StudioAdministrator, out _);
                return;
            }
            UserManagementService.hashTable.RegisterUser(username, AccountType.StudioWorker, out _);

            Console.WriteLine("Made account. Password Unset.");
        }

        public static void InitADM()
        {
            bool success = UserManagementService.hashTable.RegisterUser("super", AccountType.StudioAdministrator, out UserAccount? account);
        
            if (!success)
            {
                CLIHelpers.Warn("Failed to init startup account");
                account = null;
            }

            UserManagementService.currentSession = account;
            Console.WriteLine($"Instanciated global administration account ({UserManagementService.currentSession.UserName}). Needs password. ");
            ADMResetPass();
        }
    }
}
