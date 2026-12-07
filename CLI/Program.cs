using CLI.Commands;

public class CLIHelpers
{
    public static string dividor = new string('-', Console.WindowWidth);
    public static string RequestInformation(string question)
    {
        Console.WriteLine(question);
        return (Console.ReadLine() ?? string.Empty).Trim().ToLower();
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
    public static void Main()
    {
        Console.WriteLine("INIT Simulated Render Queue.");
        Console.WriteLine(CLIHelpers.dividor);

        bool running = true;
        
        CommandRegistry.commands.Add(
            "esc", 
            new Command("escape", "Terminate the current session", () => running = false)
        );
        while (running)
        {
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