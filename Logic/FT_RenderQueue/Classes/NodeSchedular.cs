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
        private Queue<RenderWorker> workersIdle { get; set; }
        public bool IsRunning { get; private set; }

        public CancellationToken CancellationToken { get; private set; }
        private CancellationTokenSource cancellation;
        private Task? loopTask;


        public NodeSchedular()
        {
            workers = new List<RenderWorker>();
            workersIdle = new Queue<RenderWorker>();

            // Hard code 4 render workers. 
            workers.Add(new RenderWorker(workersIdle));
            workers.Add(new RenderWorker(workersIdle));
            workers.Add(new RenderWorker(workersIdle));
            workers.Add(new RenderWorker(workersIdle));

            foreach (RenderWorker worker in Workers)
            {
                workersIdle.Enqueue(worker);
                worker.Start();
            }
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

                if (workersIdle.Count() != 0 && JobInService.Instance.RenderQueue.Count != 0)
                {
                    RenderJob job = JobInService.Instance.RenderQueue.Dequeue();
                    RenderWorker worker = workersIdle.Dequeue();
                    worker.Assign(job);
                }
            }
        }
    }
}
