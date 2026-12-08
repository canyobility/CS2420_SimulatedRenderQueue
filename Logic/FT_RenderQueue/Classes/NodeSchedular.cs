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
        private Queue<Guid> workersIdle { get; set; }
        public bool IsRunning { get; private set; }

        public CancellationToken CancellationToken { get; private set; }
        private CancellationTokenSource cancellation;
        private Task? loopTask;


        public void Start()
        {
            cancellation = new CancellationTokenSource();
            CancellationToken = cancellation.Token;

            loopTask = Task.Run(RunLoopAsync);
            IsRunning = true;
        }

        public void Stop() => throw new NotImplementedException();

        private async Task RunLoopAsync()
        {
            while (!CancellationToken.IsCancellationRequested)
            {
                await Task.Delay(500, CancellationToken);

                HeapBucket<RenderJob>? head = JobInService.Instance.RenderQueue.Peek();

                if (head != null)
                {
                    Console.WriteLine($"Job Found: ({head}).");
                }
            }
        }
    }
}
