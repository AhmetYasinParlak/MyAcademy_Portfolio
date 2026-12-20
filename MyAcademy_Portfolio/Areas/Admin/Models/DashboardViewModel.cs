using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Models
{
    public class DashboardViewModel
    {
        // İstatistik kartları
        public int TotalProjects { get; set; }
        public int ActiveProjects { get; set; }
        public int TotalMessages { get; set; }
        public int UnreadMessages { get; set; }
        public int ExperienceCount { get; set; }
        public int EducationCount { get; set; }
        public int SkillCount { get; set; }

        // Listeler
        public List<Message> LastMessages { get; set; } = new();
        public List<Project> LastProjects { get; set; } = new();
        public List<CategorySummary> CategorySummaries { get; set; } = new();
    }

    public class CategorySummary
    {
        public string CategoryName { get; set; } = null!;
        public int ProjectCount { get; set; }
    }
}