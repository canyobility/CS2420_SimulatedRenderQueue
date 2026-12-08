using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Services;
using Source.Assignments.HeapsAndPriorityQueues;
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

            if (JobInService.IsRunning == true)
            {
                Console.WriteLine("Farm already running.");
                return;
            }

            Console.WriteLine("Starting");
            JobInService.StartFarm();
            Console.WriteLine("Startup completed.");
        }


        public static void FarmStatus()
        {
            JobInService JobInService = JobInService.Instance;
            Console.WriteLine($"Farm Status: Farm: {JobInService.IsRunning}" +
                              $"             Node Schedular: {JobInService.Instance.schedular.IsRunning}");
        }


        public static void SubmitJob()
        {
            JobInService JobInService = JobInService.Instance;
            bool success = CLIHelpers.RequestProject("Project Name: ", out RenderProject project);
            if (!success)
                return;

            int startFrame = CLIHelpers.RequestInt("Start Frame:"); 
            int endFrame = CLIHelpers.RequestInt("End Frame:");
            int priority = CLIHelpers.RequestInt("Job Priority");
            
            JobInService.RegisterJob(ref project!, new FrameRange(startFrame, endFrame), priority, out _);
            Console.WriteLine("Job submitted.");
        }


        public static void GetJobs()
        {
            PriQueue<RenderJob> queue = JobInService.Instance.RenderQueue;
            Console.WriteLine("Jobs Enqueud:");
            foreach (HeapBucket<RenderJob> item in queue.TotalItems)
            {

                Console.WriteLine($"     - N:{item.Value.Name} " +
                                  $" ID: {item.Value.JobID}" +
                                  $" Pri: {item.Priority}" +
                                  $" R: ({item.Value.Range.StartFrame}-{item.Value.Range.EndFrame})" +
                                  $" D: {item.Value.TimeCreated}" +
                                  $" S: {item.Value.Status}");
            }
        }
    }
}
