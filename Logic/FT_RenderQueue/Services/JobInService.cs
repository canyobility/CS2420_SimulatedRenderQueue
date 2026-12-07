using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Enums;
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
        public bool IsRunning { get; private set; }

        public PriQueue<RenderJob> RenderQueue { get; private set; }
        private JobInService() 
        {
            RenderQueue = new PriQueue<RenderJob>(new MinHeap<RenderJob>());
        }


        public Guid? RegisterJob(ref RenderProject proj, FrameRange range, int priority, out JobStatus status)
        {
            status = JobStatus.Pending;

            try
            {
                RenderJob job = new RenderJob(proj.ProjectID,
                                          proj.Name + DateTime.Now,
                                          range,
                                          priority
                );

                RenderQueue.Enqueue(job, priority);
                status = JobStatus.Queued;
                return job.JobID;
            }
            catch ( Exception ex )
            {
                status = JobStatus.Failed;
                return null;
            }
        }
    }
}
