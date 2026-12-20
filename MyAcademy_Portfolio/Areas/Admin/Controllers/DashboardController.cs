using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Models;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly PortfolioContext _context;

        public DashboardController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                TotalProjects = _context.Projects.Count(),
                ActiveProjects = _context.Projects.Count(x => x.IsActive),
                TotalMessages = _context.Messages.Count(),
                UnreadMessages = _context.Messages.Count(x => !x.IsRead),
                ExperienceCount = _context.Experiences.Count(),
                EducationCount = _context.Educations.Count(),
                SkillCount = _context.Skills.Count(),

                // Son 5 mesaj
                LastMessages = _context.Messages
                    .OrderByDescending(x => x.SendDate)
                    .Take(5)
                    .ToList(),

                // Son 3 proje (kategorisiyle birlikte)
                LastProjects = _context.Projects
                    .Include(x => x.Category)
                    .OrderByDescending(x => x.ProjectId)
                    .Take(3)
                    .ToList(),

                // Kategori başına proje sayısı
                CategorySummaries = _context.Projects
                    .GroupBy(x => x.Category!.CategoryName)
                    .Select(g => new CategorySummary
                    {
                        CategoryName = g.Key,
                        ProjectCount = g.Count()
                    })
                    .OrderByDescending(x => x.ProjectCount)
                    .ToList()
            };

            return View(model);
        }
    }
}