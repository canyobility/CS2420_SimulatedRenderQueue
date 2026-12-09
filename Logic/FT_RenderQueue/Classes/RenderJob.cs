using Logic.FT_RenderQueue.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Classes
{
    public class RenderJob
    {
        public FrameTask[] TotalFrames { get; init; }

        public Guid JobID { get; init; }
        public Guid ProjectID { get; init; }
        public DateTimeOffset TimeCreated { get; init;  }
        public string Name { get; set; }
        public int Priority { get; set; }
        public FrameRange FrameRange { get; private set; }
        public JobStatus Status { get; set;  }
        public int CompletedFrames { get; internal set; }


        public RenderJob(Guid ProejctId, string name, FrameRange frameRange, int priority)
        {
            TimeCreated = DateTimeOffset.Now;
            FrameRange = frameRange;
            JobID = Guid.NewGuid();
            ProjectID = ProejctId;
            Name = name;

            int ArraySize = (FrameRange.GetSum());
            TotalFrames = new FrameTask[ArraySize];

            for (int i = FrameRange.StartFrame; i < FrameRange.EndFrame; i++)
                TotalFrames[(i - FrameRange.StartFrame)] = new FrameTask(this, ProjectID, i);
        }
    }


    public record FrameRange(int StartFrame, int EndFrame)
    {
        public int GetSum() => Math.Abs(EndFrame - StartFrame) + 1;
    }
}
