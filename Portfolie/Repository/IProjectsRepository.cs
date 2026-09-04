using Portfolie.Models;

namespace Portfolie.Repository
{
    public interface IProjectsRepository
    {
        public void AddProjects();
        public void LoadFile();
        public void SaveFile();
        public List<Project> GetAll();
    }
}