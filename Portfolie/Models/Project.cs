namespace Portfolie.Models
{
    public class Project
    {
        public string Name { get; set; }
        public string Year { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
        public string Image { get; set; }

        public Project() { }
        public Project(string name, string year, string description, string link, string image)
        {
            Name = name;
            Year = year;
            Description = description;
            Link = link;
            Image = image;
        }

        public override string ToString()
        {
            return $"{Name}, {Year}, {Description}";
        }
    }
}
