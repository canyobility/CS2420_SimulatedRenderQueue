using Logic.FT_RenderQueue.Enums;
using Logic.FT_RenderQueue.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Classes
{
    public class FrameTask
    {
        public RenderJob ParentJob { get; init; }
        public RenderProject Project { get; private set; }
        public int Frame { get; }
        public FrameStatus Status { get; set; }

        public FrameTask(RenderJob parentJob, Guid ProjectID, int frame)
        {
            RenderProject proj;
            bool success = ProjectManagementService.Instance.FindProject(ProjectID, out proj);

            if (!success)
                throw new InvalidOperationException($"Failed to find Project of ID: `{ProjectID}`");

            Project = proj!;
            Status = FrameStatus.Pending;
        }
    }
}
