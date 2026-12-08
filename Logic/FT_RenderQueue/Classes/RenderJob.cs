using Logic.FT_RenderQueue.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Classes
{
    public class RenderJob
    {
        private FrameTask[] frames { get; init; }

        public Guid JobID { get; init; }
        public Guid ProjectID { get; init; }
        public DateTimeOffset TimeCreated { get; init;  }
        public string Name { get; set; }
        public int Priority { get; set; }
        public FrameRange Range { get; private set; }
        public JobStatus Status { get; private set;  }
            
    
        public RenderJob(Guid ProejctId, string name, FrameRange frameRange, int priority)
        {
            TimeCreated = DateTimeOffset.Now;
            JobID = Guid.NewGuid();
            Range = frameRange;
            Name = name;

            int ArraySize = (Range.GetSum());
            frames = new FrameTask[ArraySize];

            for (int i = Range.StartFrame; i < Range.EndFrame; i++)
                frames[(i - Range.StartFrame)] = new FrameTask(this, ProjectID, i);
        }
    }


    public record FrameRange(int StartFrame, int EndFrame)
    {
        public int GetSum() => Math.Abs(StartFrame) + Math.Abs(EndFrame);
    }
}
