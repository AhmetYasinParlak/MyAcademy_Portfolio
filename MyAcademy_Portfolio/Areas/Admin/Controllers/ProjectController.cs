using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController : Controller
    {
        private readonly PortfolioContext _context;

        public ProjectController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult ProjectList()
        {
            var values = _context.Projects
                .Include(x => x.Category)
                .OrderByDescending(x => x.ProjectId)
                .ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateProject()
        {
            LoadCategories();
            return View(new Project());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateProject(Project project)
        {
            ValidateExtra(project);

            if (!ModelState.IsValid)
            {
                LoadCategories(project.CategoryId);
                return View(project);
            }

            project.Title = project.Title.Trim();
            project.Description = project.Description.Trim();
            project.GithubUrl = project.GithubUrl.Trim();
            project.CoverImageUrl = project.CoverImageUrl!.Trim();

            _context.Projects.Add(project);
            _context.SaveChanges();

            TempData["Success"] = "Proje başarıyla eklendi.";
            return RedirectToAction("ProjectList");
        }

        [HttpGet]
        public IActionResult UpdateProject(int id)
        {
            var project = _context.Projects.Find(id);
            if (project == null)
                return NotFound();

            LoadCategories(project.CategoryId);
            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProject(Project project)
        {
            var existing = _context.Projects.Find(project.ProjectId);
            if (existing == null)
                return NotFound();

            ValidateExtra(project);

            if (!ModelState.IsValid)
            {
                LoadCategories(project.CategoryId);
                return View(project);
            }

            existing.Title = project.Title.Trim();
            existing.Description = project.Description.Trim();
            existing.GithubUrl = project.GithubUrl.Trim();
            existing.CoverImageUrl = project.CoverImageUrl!.Trim();
            existing.CategoryId = project.CategoryId;
            existing.IsActive = project.IsActive;

            _context.SaveChanges();

            TempData["Success"] = "Proje güncellendi.";
            return RedirectToAction("ProjectList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteProject(int id)
        {
            var project = _context.Projects.Find(id);
            if (project == null)
            {
                TempData["Error"] = "Proje bulunamadı.";
                return RedirectToAction("ProjectList");
            }

            _context.Projects.Remove(project);
            _context.SaveChanges();

            TempData["Success"] = "Proje silindi.";
            return RedirectToAction("ProjectList");
        }

        // ---------- Yardımcı metotlar ----------

        private void LoadCategories(int? selectedId = null)
        {
            ViewBag.Categories = new SelectList(
                _context.Categories.OrderBy(x => x.CategoryName).ToList(),
                "CategoryId", "CategoryName", selectedId);
        }

        // Görsel zorunlu + kategori gerçekten var mı?
        private void ValidateExtra(Project project)
        {
            if (string.IsNullOrWhiteSpace(project.CoverImageUrl))
                ModelState.AddModelError(nameof(project.CoverImageUrl), "Görsel bağlantısı zorunludur.");

            if (project.CategoryId > 0 && !_context.Categories.Any(x => x.CategoryId == project.CategoryId))
                ModelState.AddModelError(nameof(project.CategoryId), "Lütfen geçerli bir kategori seçiniz.");
        }
    }
}