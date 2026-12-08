using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Enums;
using Source.Assignments.HeapsAndPriorityQueues;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Services
{
    public sealed class JobOutService
    {
        // Singleton enforcement.
        private static readonly Lazy<JobOutService> _instance = new Lazy<JobOutService>(() => new JobOutService());
        public static JobOutService Instance => _instance.Value;
        public static CircularBuffer<string> lastRendered;

        public string OutputLocation { get; set; }
        public JobOutService()
        {
            lastRendered = new CircularBuffer<string>(50); // Store the last 50 frames.
        }


        public void RenderFrame(FrameTask task)
        {

        }


    }
}
