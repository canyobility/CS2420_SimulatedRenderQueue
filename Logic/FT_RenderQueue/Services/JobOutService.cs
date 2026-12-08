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


        public void RenderFrame(FrameTask task, string outputLocation)
        {
            Console.WriteLine($"Location: {outputLocation}");

            string fileOut = $"{task.Project.Name}.png";
            string fullPath = Path.Combine(outputLocation, fileOut);

            File.WriteAllText(fullPath+ fileOut, string.Empty);
            Console.WriteLine($"{task.ID}");
        }


        public bool GetOutputDirectory(RenderProject proj, out string path)
        {
            string outputDir = proj.OutputDirectory ?? "";
            try
            {
                string folderName = $"R_{proj.Name}_" + DateTime.Now.ToString("HH_mm_ss");
                string targetPath = Path.Combine(proj.OutputDirectory, folderName);
                Directory.CreateDirectory(targetPath);
                path = targetPath;
                return true;
            }
            catch
            {
                path = string.Empty;
                return false;
            }
        }

    }
}
