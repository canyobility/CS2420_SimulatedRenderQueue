using Logic.FT_RenderQueue.Enums;
using Logic.FT_RenderQueue.Services;
using Source.Assignments.HeapsAndPriorityQueues;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;


namespace Logic.FT_RenderQueue.Classes
{
    public class RenderWorker
    {
        public static List<FrameTask> currentTasks { get; private set;  }
        public CancellationToken CancellationToken { get; private set; }
        public FrameTask? CurrentFrame { get; private set; }
        private CancellationTokenSource cancellation;
        
        private Task? loopTask;
        public WorkerStatus Status { get; set;  }
        public Guid ID { get; init; }
        public RenderJob? assignedJob { get; private set; }
        private Queue<RenderWorker> _returnQueue;
        public RenderWorker(Queue<RenderWorker> returnQueue)
        {
            currentTasks = new List<FrameTask>();
            Status = WorkerStatus.Offline;
            _returnQueue = returnQueue;
            ID = Guid.NewGuid();
        }


        public void Start()
        {
            cancellation = new CancellationTokenSource();
            CancellationToken = cancellation.Token;

            loopTask = Task.Run(RunLoopAsync);
            Status = WorkerStatus.Idle;
        }


        public async Task ProcessTaskAsync(RenderProject proj)
        {
            if (Status != WorkerStatus.Idle)
                throw new InvalidOperationException($"Unable to pick up job. Not Idle.");

            bool getDirectorySuccess = JobOutService.Instance.GetOutputDirectory(proj, out string outputLocation);
            if (!getDirectorySuccess)
            {
                foreach (FrameTask task in assignedJob.TotalFrames)
                    task.Status = FrameStatus.Failed;

                assignedJob.Status = JobStatus.Failed;
                Status = WorkerStatus.Idle;
                CurrentFrame = null;
            }

            Process.Start("explorer.exe", outputLocation); // https://stackoverflow.com/questions/1746079/how-can-i-open-windows-explorer-to-a-certain-directory-from-within-a-wpf-app
            foreach (FrameTask task in assignedJob.TotalFrames)
            {
                currentTasks.Add(task);
                CurrentFrame = task;
                Status = WorkerStatus.Processing;
                
                if (task is null)
                {
                    break;
                }

                task.Status = FrameStatus.Processing;

                await Task.Delay((int)proj.AverageRenderTime);
                JobOutService.Instance.RenderFrame(task, outputLocation);

                task.Status = FrameStatus.Completed;
                task.ParentJob.CompletedFrames++;
                currentTasks.Remove(task);
                CurrentFrame = null;
            }

            // Send results to JobOutService once it is completed.
            // NOTE: This is terrible design. 
            Status = WorkerStatus.Idle;
            _returnQueue.Enqueue(this);
        }

        public void Assign(RenderJob job)
        {
            assignedJob = job;
        }

        public void Stop() => throw new NotImplementedException();

        private async Task RunLoopAsync()
        {
            while (!CancellationToken.IsCancellationRequested)
            {
                await Task.Delay(500, CancellationToken);

                if (assignedJob == null)
                { 
                    continue;
                }
                else
                {
                    bool foundJob = ProjectManagementService.Instance.FindProject(assignedJob.ProjectID, out RenderProject? proj);
                    await ProcessTaskAsync(proj!);
                    assignedJob = null;
                }

            }
        }
    }
}
