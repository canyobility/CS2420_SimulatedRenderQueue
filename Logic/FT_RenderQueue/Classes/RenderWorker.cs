using Logic.FT_RenderQueue.Enums;
using Logic.FT_RenderQueue.Services;
using Source.Assignments.HeapsAndPriorityQueues;
using System;
using System.Collections.Generic;
using System.Text;


namespace Logic.FT_RenderQueue.Classes
{
    public class RenderWorker
    {
        public static List<FrameTask> currentTasks { get; private set;  }
        public CancellationToken CancellationToken { get; private set; }
        private CancellationTokenSource cancellation;
        private Task? loopTask;
        public WorkerStatus Status { get; set;  }
        public Guid ID { get; init; }
        private FrameTask? assignment;

        public RenderWorker()
        {
            currentTasks = new List<FrameTask>();
            Status = WorkerStatus.Offline;
            ID = Guid.NewGuid();
            assignment = null;
        }


        public void Start()
        {
            cancellation = new CancellationTokenSource();
            CancellationToken = cancellation.Token;

            loopTask = Task.Run(RunLoopAsync);
            Status = WorkerStatus.Idle;
        }


        public async Task ProcessTaskAsync(FrameTask task, RenderProject proj)
        {
            if (Status != WorkerStatus.Idle)
                throw new InvalidOperationException($"Unable to pick up job. Not Idle.");

            currentTasks.Add(task);
            Status = WorkerStatus.Processing;
            task.Status = FrameStatus.Processing;

            await Task.Delay((int)proj.AverageRenderTime);

            currentTasks.Remove(task);
            Status = WorkerStatus.Idle;
            task.Status = FrameStatus.Completed;

            // Send results to JobOutService once it is completed.
        }

        public void Stop() => throw new NotImplementedException();

        private async Task RunLoopAsync()
        {
            while (!CancellationToken.IsCancellationRequested)
            {
                await Task.Delay(500, CancellationToken);
                if (assignment == null)
                    continue;
                else
                    await ProcessTaskAsync(assignment, assignment.Project);

            }
        }
    }
}
