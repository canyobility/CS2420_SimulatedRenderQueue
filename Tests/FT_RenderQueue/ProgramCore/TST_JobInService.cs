using Logic.FT_RenderQueue.Classes;
using Logic.FT_RenderQueue.Enums;
using Logic.FT_RenderQueue.Services;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.FT_RenderQueue.ProgramCore
{
    public class TST_JobInService
    {
        [Fact]
        public static void EnqueueJobToRenderQueue()
        {
            ProjectManagementService ProjectManagementService = ProjectManagementService.Instance;
            JobInService JobInService = JobInService.Instance;

            RenderProject proj = ProjectManagementService.RegisterProject("Project 1", "Description of project");
            Guid? Job1 = JobInService.RegisterJob(ref proj,
                                                  new FrameRange(0, 24),
                                                  50,
                                                  out JobStatus status
                         );

            status.ShouldNotBe(JobStatus.Failed, "Failed to instanciate");
            status.ShouldBe(JobStatus.Queued);
        }


        [Fact]
        public static void NodeSchedularPickUpJob()
        {
            ProjectManagementService ProjectManagementService = ProjectManagementService.Instance;
            JobInService JobInService = JobInService.Instance;

            RenderProject proj = ProjectManagementService.RegisterProject("Project 1", "Description of project");
            Guid? Job1 = JobInService.RegisterJob(ref proj,
                                                  new FrameRange(0, 24),
                                                  50,
                                                  out JobStatus status
                         );

            JobInService.StartFarm();
            JobInService.IsRunning.ShouldBe(true);
        }
    }
}
