using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portfolie.Models;
using Portfolie.Repository;

namespace Portfolie.Pages
{
    public class ProjectsModel : PageModel
    {
        private readonly IProjectsRepository _repo;
        public List<Project> _projects = new List<Project>();
        public ProjectsModel(IProjectsRepository projectRepository)
        {
            _repo = projectRepository;
        }
        public void OnGet()
        {
            _projects = _repo.GetAll();
        }
    }
}
