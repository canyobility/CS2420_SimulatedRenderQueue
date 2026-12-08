using Logic.FT_RenderQueue.Classes;
using Source.Assignments.HeapsAndPriorityQueues;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Services
{
    public class ProjectManagementService
    {
        private static readonly Lazy<ProjectManagementService> _instance = new Lazy<ProjectManagementService>(() => new ProjectManagementService());
        public static ProjectManagementService Instance => _instance.Value;

        public List<RenderProject> projectList { get; private set; }
        private ProjectManagementService()
        { 
            projectList = new List<RenderProject>();
        }


        public RenderProject RegisterProject(string name, string description)
        {
            RenderProject project = new RenderProject(name, description, 0);
            project.Name = name;
            project.Description = description;

            projectList.Add(project);

            return project;
        }


        /// <summary>
        /// Returns the project of matching name.
        /// </summary>
        /// <param name="projectName"></param>
        /// <param name="project"></param>
        /// <returns></returns>
        public bool FindProject(string projectName, out RenderProject? project)
        {
            foreach (RenderProject proj in ProjectManagementService.Instance.projectList)
            {
                project = proj;
                if (proj.Name == projectName)
                    return true;
            }

            project = null;
            return false;
        }



        /// <summary>
        /// Returns the project of matching ID.
        /// </summary>
        /// <param name="projectID"></param>
        /// <param name="project"></param>
        /// <returns></returns>
        public bool FindProject(Guid projectID, out RenderProject? project)
        {
            foreach (RenderProject proj in ProjectManagementService.Instance.projectList)
            {
                project = proj;
                if (proj.ProjectID == projectID)
                    return true;
            }

            project = null;
            return false;
        }
    }
}
