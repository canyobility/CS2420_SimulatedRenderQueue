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

        internal int priority;
        private string FramesDirectory;


        internal RenderProject(string name, string description, int defaultPriority)
        {
            ProjectID = Guid.NewGuid();
            StartDate = DateTimeOffset.Now;

            Name = name;
            Description = description;
            priority = defaultPriority;

            AverageRenderTime = 300;
        }


        public void SetAverageRenderTime(double averageRenderTime) 
            => AverageRenderTime = averageRenderTime;
    }
}
