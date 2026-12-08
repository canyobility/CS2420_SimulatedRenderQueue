using Logic.FT_RenderQueue.Services;
using Source.Assignments.HeapsAndPriorityQueues;
using System;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Logic.FT_RenderQueue.Classes
{
    public class NodeSchedular
    {
        private List<RenderWorker> workers;
        public List<RenderWorker> Workers { get => workers; }
        private Queue<Guid> workersIdle { get; set; }
        public bool IsRunning { get; private set; }

        public CancellationToken CancellationToken { get; private set; }
        private CancellationTokenSource cancellation;
        private Task? loopTask;


        public NodeSchedular()
        {
            workers = new List<RenderWorker>();

            // Hard code 4 render workers. 
            workers.Add(new RenderWorker());
            workers.Add(new RenderWorker());
            workers.Add(new RenderWorker());
            workers.Add(new RenderWorker());
        }


        public void Start()
        {
            cancellation = new CancellationTokenSource();
            CancellationToken = cancellation.Token;

            loopTask = Task.Run(RunLoopAsync);
            IsRunning = true;

            foreach (RenderWorker worker in Workers)
            {
                worker.Status = Enums.WorkerStatus.Idle;
            }
        }

        public void Stop() => throw new NotImplementedException();

        private async Task RunLoopAsync()
        {
            while (!CancellationToken.IsCancellationRequested)
            {
                await Task.Delay(500, CancellationToken);

                HeapBucket<RenderJob>? head = JobInService.Instance.RenderQueue.Peek();
            }
        }
    }
}
