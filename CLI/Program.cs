using CLI.Commands;
using CLI.Commands.SystemCommands;
using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Services;

public class CLIHelpers
{
    public static string dividor = new string('-', Console.WindowWidth);
    public static string RequestInformation(string question)
    {
        Console.WriteLine(question);
        return (Console.ReadLine() ?? string.Empty).Trim().ToLower();
    }


    public static int RequestInt(string question)
    {
        int output = 0;

        while (true)
        {
            try
            {
                Console.WriteLine(question);
                bool success = int.TryParse(Console.ReadLine(), out output);
                
                if (success)
                    return output;
            }
            catch
            {
                Warn($"Could not evalulate `{output}` to int.");
            }
        }
    }


    public static bool RequestBool(string question)
    {
        while (true)
        {
            string input = RequestInformation($"[y/n]: {question}");

            if (input == "y")
                return true;
            else if (input == "n")
                return false;

            Warn("Input unexpected. Expect y/n.");
        }
    }

    public static bool RequestProject(string question, out RenderProject? project)
    {
        while (true)
        {
            if (ProjectManagementService.Instance.projectList.Count == 0)
            {
                Warn("No projects exist! Aborting.");
                project = null;
                return false;
            }
            
            Console.WriteLine($"[PROJECT NAME]: {question}");
            RenderQueueCommands.GetProjects();
            
            string projectName = Console.ReadLine() ?? string.Empty;
            bool projectExists = ProjectManagementService.Instance.FindProject(projectName, out RenderProject? proj);

            if (!projectExists)
            {
                Warn($"Project of name `{projectName}` was not found.");
                bool escapeKey = RequestBool("Terminate? ");
                if (escapeKey == true)
                {
                    project = null;
                    return false;
                }

                continue;
            }

            project = proj;
            return true;
        }
    }

    public static void Warn(string warning, ConsoleColor warnColor = ConsoleColor.Red)
    {
        Console.ForegroundColor = warnColor;
        Console.WriteLine(warning);
        Console.ResetColor();
    }
}

public class Program
{
    // Marked STATThread for windows form api.
    [STAThread]
    public static void Main()
    {
        Console.WriteLine("INIT Simulated Render Queue.");
        Console.WriteLine(CLIHelpers.dividor);

        AccountManagementCommands.InitADM();

        bool running = true;
        
        CommandRegistry.commands.Add(
            "esc", 
            new Command("escape", "Terminate the current session", () => running = false)
        );
        while (running)
        {
            if (JobInService.Instance.IsRunning)
                Console.WriteLine("[ RUNNING ]");
            string input = CLIHelpers.RequestInformation("CLI: ");

            if (!CommandRegistry.commands.ContainsKey(input))
            {
                CLIHelpers.Warn("Notice: Unreconized command. Try `help` for a list.");
                continue;
            }

            Command cmd = CommandRegistry.commands[input];

            cmd.Execute();
            Console.WriteLine(CLIHelpers.dividor);
        }
        Console.WriteLine("Terminated Successfully.");
    }
}