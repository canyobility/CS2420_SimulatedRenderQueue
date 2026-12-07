using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Enums;
using Logic.FT_RenderQueue.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.FT_RenderQueue.ProgramCore
{
    internal class TST_JobInService
    {
        [Fact]
        public static void EnqueueJobToRenderQueue()
        {
            ProjectManagementService ProjectManagementService = ProjectManagementService.Instance;
            JobInService JobInService = JobInService.Instance;

            RenderProject proj = ProjectManagementService.CreateProject("Project 1", 55.5d);
            JobInService.CreateRenderJob(proj, new FrameRange(0, 24), 5, out JobStatus status);
        }
    }
}
