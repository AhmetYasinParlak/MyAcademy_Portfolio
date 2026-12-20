using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly PortfolioContext _context;

        public CategoryController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult CategoryList()
        {
            var values = _context.Categories
                .Include(x => x.Projects)
                .OrderBy(x => x.CategoryName)
                .ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View(new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateCategory(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            var name = category.CategoryName.Trim();
            if (_context.Categories.Any(x => x.CategoryName == name))
            {
                ModelState.AddModelError(nameof(category.CategoryName), "Bu isimde bir kategori zaten var.");
                return View(category);
            }

            category.CategoryName = name;
            _context.Categories.Add(category);
            _context.SaveChanges();
            TempData["Success"] = "Kategori başarıyla eklendi.";
            return RedirectToAction("CategoryList");
        }

        [HttpGet]
        public IActionResult UpdateCategory(int id)
        {
            var values = _context.Categories.Find(id);
            if (values == null)
            {
                return NotFound();
            }
            return View(values);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCategory(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            var existing = _context.Categories.Find(category.CategoryId);
            if (existing == null)
            {
                return NotFound();
            }

            var name = category.CategoryName.Trim();
            if (_context.Categories.Any(x => x.CategoryName == name && x.CategoryId != category.CategoryId))
            {
                ModelState.AddModelError(nameof(category.CategoryName), "Bu isimde bir kategori zaten var.");
                return View(category);
            }

            existing.CategoryName = name;
            _context.SaveChanges();
            TempData["Success"] = "Kategori başarıyla güncellendi.";
            return RedirectToAction("CategoryList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCategory(int id)
        {
            var hasProjects = _context.Projects.Any(p => p.CategoryId == id);
            if (hasProjects)
            {
                TempData["Error"] = "Bu kategoriye ait projeler bulunmaktadır. Kategori silinemez.";
                return RedirectToAction("CategoryList");
            }

            var values = _context.Categories.Find(id);
            if (values == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(values);
            _context.SaveChanges();
            TempData["Success"] = "Kategori silindi.";
            return RedirectToAction("CategoryList");
        }
    }
}