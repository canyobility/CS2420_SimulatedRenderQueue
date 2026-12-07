using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace CLI.Commands.SystemCommands
{
    public static class RenderQueueCommands
    {
        public static void GetProjects()
        {
            ProjectManagementService ProjectManagementService = ProjectManagementService.Instance;

            Console.WriteLine("PROJECTS: ");
            foreach (RenderProject project in ProjectManagementService.projectList)
            {
                Console.WriteLine($"    N:{project.Name} ID:{project.ProjectID} D: {project.StartDate}");
            }
        }


        public static void MakeProject()
        {
            ProjectManagementService ProjectManagementService = ProjectManagementService.Instance;
            string name = CLIHelpers.RequestInformation("Enter a project name: ");
            string desc = CLIHelpers.RequestInformation("Enter a project description: ");
            
            ProjectManagementService.RegisterProject(name, desc);
            Console.WriteLine("Success");
            GetProjects();
        }


        public static void StartFarm()
        {
            JobInService JobInService = JobInService.Instance;
            Console.WriteLine("Starting");
            JobInService.StartFarm();
            Console.WriteLine("Startup completed.");
        }


        public static void FarmStatus()
        {
            JobInService JobInService = JobInService.Instance;
            Console.WriteLine($"Farm Status: R: {JobInService.IsRunning}");
        }
    }
}
