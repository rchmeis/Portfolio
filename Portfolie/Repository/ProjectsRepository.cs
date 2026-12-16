using Portfolie.Models;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace Portfolie.Repository
{
    public class ProjectsRepository : IProjectsRepository
    {
        private List<Project> _projects = new List<Project>();
        //private readonly string _filePath = @"../Data/Projects.json";
        //Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Projects.json");
        private readonly string _filePath;

        public ProjectsRepository(IWebHostEnvironment env)            
        {
            _filePath = Path.Combine(env.ContentRootPath, "Data", "Projects.json");

            LoadFile();

            if (_projects.Count < 1)
            {
                AddProjects();
            }

        }

        public void LoadFile()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);                    
                    _projects = JsonSerializer.Deserialize<List<Project>>(json) ?? new List<Project>(); // Prevent null assignment if the JSON file is empty
                }
                //string json = File.ReadAllText(_filePath);
                //_projects = JsonSerializer.Deserialize<List<Project>>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }

        }

        public void SaveFile()
        {
            try
            {
                // Ensure the Data directory exists in the output location before writing
                string? directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonSerializer.Serialize(_projects, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing file: {ex.Message}");
            }       

        }

        public void AddProjects()
        {
            Project p1 = new Project("Gasolin", "2026, 1.sem", "En hjemmeside der i tema, skrift og farvevalg afspejler Danmarks ikoniske rockband Gasolin","http://www.gasolin.rachmei.dk", "~/images/gasolin.png", "Razor pages. Bootstrap");
            Project p2 = new Project("Cirkus Luna", "2026, 1.sem", "En farverig familevenlig sjov hjemmeside med cirkus-tema. Ukomplet produkt lavet med henblik på at vise relevante kodeblokke", "www.github.com", "~/images/gasolin.png", "Razor pages. 3-Tier-Architecture");
            _projects.Add(p1);
            _projects.Add(p2);
            SaveFile();
        }

        public List<Project> GetAll()
        {
            LoadFile();
            return new List<Project>(_projects);
        }



    }
}
