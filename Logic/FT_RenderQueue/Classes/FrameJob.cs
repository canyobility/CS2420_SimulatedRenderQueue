using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Classes
{
    public class FrameTask
    {
        public Guid ParentJobId { get; init; }
        public Guid UserID { get; init;  }
        public int Frame { get; }
        public int Priority { get; set; }
        public JobStatus Status { get; private set; }
    }


    public enum JobStatus
    { }
}
