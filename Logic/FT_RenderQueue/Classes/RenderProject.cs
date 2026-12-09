using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Classes
{
    public class RenderProject
    {
        public string Name { get; internal set;  }
        public string Description { get; internal set; }

        public Guid ProjectID { get; init;  }
        public DateTimeOffset StartDate { get; init; }
        public double AverageRenderTime { get; internal set; }
        public string OutputDirectory { get; set; }
        internal int priority;


        internal RenderProject(string name, string description, int defaultPriority)
        {
            ProjectID = Guid.NewGuid();
            StartDate = DateTimeOffset.Now;

            Name = name;
            Description = description;
            priority = defaultPriority;

            AverageRenderTime = 60 * (100); // 8 Seconds per-frame.
        }


        public void SetAverageRenderTime(double averageRenderTime) 
            => AverageRenderTime = averageRenderTime;
    }
}
