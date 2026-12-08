using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Enums;
using Logic.FT_RenderQueue.Services;
using Source.Assignments.HeapsAndPriorityQueues;
using System;
using System.Collections.Generic;
using System.Text;



namespace CLI.Commands.SystemCommands
{
    public static class RenderQueueCommands
    {
        static JobInService JobInService = JobInService.Instance;
        static ProjectManagementService ProjectManagementService = ProjectManagementService.Instance;
        
        public static void GetProjects()
        {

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
            Console.WriteLine($"Farm Status: Farm: {JobInService.IsRunning}" +
                              $"             Node Schedular: {JobInService.Instance.schedular.IsRunning}");
        }


        public static void SubmitJob()
        {
            bool success = CLIHelpers.RequestProject("Project Name: ", out RenderProject project);
            if (!success)
                return;

            int startFrame = CLIHelpers.RequestInt("Start Frame:"); 
            int endFrame = CLIHelpers.RequestInt("End Frame:");
            int priority = CLIHelpers.RequestInt("Job Priority");
            
            JobInService.RegisterJob(ref project!, new FrameRange(startFrame, endFrame), priority, out _);
            Console.WriteLine("Job submitted.");
        }


        public static void GetJobsQueued()
        {
            PriQueue<RenderJob> queue = JobInService.Instance.RenderQueue;
            Console.WriteLine("Jobs Enqueud:");

            if (queue.Count == 0)
            {
                Console.WriteLine("No jobs sitting in queue.");
                return;
            }    

            foreach (HeapBucket<RenderJob> item in queue.TotalItems)
            {

                Console.WriteLine($"     - N:{item.Value.Name} " +
                                  $" ID: {item.Value.JobID}" +
                                  $" Pri: {item.Priority}" +
                                  $" R: ({item.Value.FrameRange.StartFrame}-{item.Value.FrameRange.EndFrame})" +
                                  $" D: {item.Value.TimeCreated}" +
                                  $" S: {item.Value.Status}");
            }
        }

        public static void GetJobsProcessing()
        {
            List<RenderWorker> workers = JobInService.Instance.schedular.Workers;
            if (workers.Count == 1)
            {
                Console.WriteLine("No jobs processing.");
                return;
            }    


            if (JobInService.IsRunning == false)
            {
                Console.WriteLine("Farm is deactivated.");
            }


            foreach (RenderWorker worker in workers)
            {
                if (worker.Status != WorkerStatus.Processing)
                    continue;

                FrameTask item = worker.CurrentFrame;

                Console.WriteLine($"     - N:{item.Frame}" +
                                  $" S: {item.Status}" +
                                  $" Proj ID: {item.Project.ProjectID}" +
                                  $" PJob{item.ParentJob.JobID}");

            }
        }

        public static void GetWorkers()
        {
            Console.WriteLine($"WORKERS (${JobInService.schedular.Workers.Count})");

            foreach (RenderWorker worker in JobInService.schedular.Workers)
            {
                Console.WriteLine($"    - ID: {worker.ID} S: {worker.Status}" + "\n");
            }
        }



    }
}
