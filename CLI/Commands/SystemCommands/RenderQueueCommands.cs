using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Enums;
using Logic.FT_RenderQueue.Services;
using Logic.FT_UserManagement;
using Source.Assignments.HeapsAndPriorityQueues;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

// Using windows form. 
// I am not fully familier with this API, and may not be able to fully explain it. 
using System.Windows.Forms;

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
             
            if (UserManagementService.Instance.currentSession.AccountType != AccountType.StudioAdministrator)
            {
                CLIHelpers.Warn("Current session lacking permission. ");
            }

            string name = string.Empty;

            while (true)
            {
                name = CLIHelpers.RequestInformation("Enter a project name: ");
                bool duplicateExists = ProjectManagementService.FindProject(name, out _);

                if (duplicateExists)
                {
                    CLIHelpers.Warn($"Project with name `{name}` already exists. Please input a unique name.");
                }
                else
                {
                    break;
                }
            }

            string desc = CLIHelpers.RequestInformation("Enter a project description: ");

            ProjectManagementService.RegisterProject(name, desc);

            Console.WriteLine("Project Instanciation Success.");

            bool attachOutput = CLIHelpers.RequestBool("Specify Path? ");
            if (attachOutput)
                SetOutputLocation();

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
            Console.WriteLine($"Farm Status: Farm: {JobInService.IsRunning}\n" +
                              $"             Node Schedular: {JobInService.Instance.schedular.IsRunning}");

            Console.WriteLine($"             [WORKERS]({JobInService.schedular.Workers.Count}):");
            foreach (RenderWorker worker in JobInService.schedular.Workers)
            {
                Console.WriteLine($"                + {worker.ID} -> {worker.Status}");
            }    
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
                if (item?.Value == null)
                    continue;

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
            if (JobInService.IsRunning == false)
            {
                Console.WriteLine("Farm is deactivated.");
            }


            foreach (RenderWorker worker in workers)
            {
                if (worker.Status != WorkerStatus.Processing)
                    continue;

                FrameTask item = worker.CurrentFrame;
                int totalFrames = item.ParentJob.FrameRange.GetSum();

                double completionPercentage = (((double)item.ParentJob.CompletedFrames / totalFrames) * 100);
                Console.WriteLine($"     N:{item.Frame} (%{completionPercentage})" + "\n" +
                                  $"     S: {item.Status}" + "\n" +
                                  $"     Proj ID: {item.Project.ProjectID}" + "\n" +
                                  $"     PJob{item.ParentJob.JobID}");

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


        public static void SetOutputLocation()
        {
            if (ProjectManagementService.projectList.Count == 0)
            {
                CLIHelpers.Warn("No projects found. Aborting.");
                return;
            }

            bool success = CLIHelpers.RequestProject("Project Name: ", out RenderProject? proj);

            if (!success)
            {
                Console.WriteLine("Operation Fail.");
                return;
            }

            Console.WriteLine("Project output Directory");
            
            // https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.folderbrowserdialog?view=windowsdesktop-11.0
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select the project output directory",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true,   
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };


            string path = dialog.SelectedPath;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                proj.OutputDirectory = dialog.SelectedPath;
                Console.WriteLine($"Set proj");
                return;
            }
            else
            {
                CLIHelpers.Warn($"Unexpected error with path `{dialog.SelectedPath}`. See {dialog.ShowDialog()}");
                bool tryAgain = CLIHelpers.RequestBool("Try again?");

                if (tryAgain)
                    SetOutputLocation();
                else
                    Console.WriteLine("Operation Fail. Aborting.");
            }
        }


        public static void GetOutputLocation()
        {
            if (ProjectManagementService.projectList.Count == 0)
            {
                CLIHelpers.Warn("No projects found. Aborting.");
                return;
            }

            bool success = CLIHelpers.RequestProject("Project Name: ", out RenderProject? proj);
            if (!success)
            {
                Console.WriteLine("Operation Fail. Aborting.");
                return;
            }


            Console.WriteLine($"Project: ");
            Console.WriteLine($"     N: {proj.Name} ");
            
            if (proj.OutputDirectory == null)
            {
                CLIHelpers.Warn($"  O: `{proj.Name}` output unspecified.", ConsoleColor.Yellow);
                return;
            }

            Console.WriteLine($"     O: {proj.OutputDirectory} ");
        }


        public static void OpenRecent()
        {
            string lastFrame = JobOutService.Instance.lastRendered.Head!;
            if (JobOutService.Instance.lastRendered.Count == 0 || lastFrame is null)
            {
                CLIHelpers.Warn("No frames have been rendered.");
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = lastFrame,
                UseShellExecute = true
            });
        }


        public static void GetRecent()
        {
            string lastFrame = JobOutService.Instance.lastRendered.Head!;
            if (JobOutService.Instance.lastRendered.Count == 0 || lastFrame is null)
            {
                CLIHelpers.Warn("No frames have been rendered.");
            }

            Console.WriteLine("Saved Frames:");
            Console.WriteLine(JobOutService.Instance.lastRendered.ToString());
        }


        public static void RegisterWorker()
        {
            JobInService.Instance.schedular.RegisterWorker();


        }
    }
}
