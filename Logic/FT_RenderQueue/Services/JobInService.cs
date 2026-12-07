using Logic.FT_RenderQueue.Classes;
using Source.Assignments.HeapsAndPriorityQueues;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Services
{
    public sealed class JobInService
    {
        // Singleton enforcement.
        private static readonly Lazy<JobInService> _instance = new Lazy<JobInService>(() => new JobInService());
        public static JobInService Instance => _instance.Value;

        public PriQueue<RenderJob> RenderQueue { get; private set; }
        private JobInService() 
        {
            RenderQueue = new PriQueue<RenderJob>(new MinHeap<RenderJob>());
        }
    }
}
