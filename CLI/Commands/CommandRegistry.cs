using CLI.Commands.SystemCommands;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace CLI.Commands
{
    public static class CommandRegistry
    {
        // TODO: Replace with HashTable class once it is completed. 
        public static Dictionary<string, Command> commands = new Dictionary<string, Command>()
        {
            {
                "help", // Prefix
                new Command("help", "displays a list of commands", Command_Help)
            },

            {
                "getproj",
                new Command("Get Projects", "displays a list of all avalable projects", RenderQueueCommands.GetProjects)
            },

            {
                "mkproj",
                new Command("Make Project", "Register a new project.", RenderQueueCommands.MakeProject)
            },

            {
                "farm s",
                new Command("Start Farm", "Starts the render farm", RenderQueueCommands.StartFarm)
            },

            {
                "farm stat",
                new Command("Farm Status", "Preview current farm status.", RenderQueueCommands.FarmStatus)
            },


            {
                "mkjob",
                new Command("Register Job", "Register a new render job to the render queue.", RenderQueueCommands.SubmitJob)
            },

            {
                "getjob enq",
                new Command("Get Jobs Enqued", "Preview a list of all active jobs in the queue", RenderQueueCommands.GetJobsQueued)
            },

            {
                "getwkr",
                new Command("Get Workers", "Gets all avalabile workers", RenderQueueCommands.GetWorkers)
            },


            {
                "getjob pro",
                new Command("Get Jobs Processing", "Preview a list of the active jobs (& their frames) currently being rendered.", RenderQueueCommands.GetJobsProcessing)
            },


            {
                "set out",
                new Command("Set Output Location", "Set the output path of a specified project..", RenderQueueCommands.SetOutputLocation)
            },

            {
                "get out",
                new Command("Get Output location", "Preview the path attached to a specified project..", RenderQueueCommands.GetOutputLocation)
            },

            {
                "lastf view",
                new Command("Frame View.", "Open the last rendered frame in the default file viewer.", RenderQueueCommands.OpenRecent)
            },


            {
                "lastf get",
                new Command("Last Frames Get", "Return a list of all the saved frames", RenderQueueCommands.GetRecent)
            },


            {
                "wkr r",
                new Command("Register Worker", "Regiesters a new render worker, to work on remaining frames.", RenderQueueCommands.RegisterWorker)
            },

            {
                "whoami",
                new Command("Who am I. ", "Returns info for the current user session.", AccountManagementCommands.Whoami)
            },


            {
                "login",
                new Command("Login", "Log into a new account.", AccountManagementCommands.Login)
            },

            {
                "logout",
                new Command("Logout. ", "Logs out of your current session.", AccountManagementCommands.Logout)
            },


            {
                "mkacc",
                new Command("Make Account. ", "Creates a new account.", AccountManagementCommands.ADMMakeAccount)
            },

            {
                "adm setpass",
                new Command("Admin SetPassword. ", "Resets a user password.", AccountManagementCommands.ADMResetPass)
            },

            {
                "adm assignProj",
                new Command("Admin Assign Project. ", "Assigns a user account to work on a new project.", AccountManagementCommands.ADMAssignProj)
            }



        };


        // Example Command 1. 
        private static void Command_Help()
        {
            string outp = "HELP: (prefix) -> (name), (description) \n";
            foreach (string key in commands.Keys)
            {
                outp += $"  * ({key}) -> {commands[key].Name}.\n" +
                        $"       - {commands[key].Description} \n";
            }

            Console.WriteLine(outp);
        }
    }
}
