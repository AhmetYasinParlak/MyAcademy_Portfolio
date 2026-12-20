using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EducationController : Controller
    {
        private readonly PortfolioContext _context;

        public EducationController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult EducationList()
        {
            var values = _context.Educations.OrderByDescending(x => x.EducationId).ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateEducation()
        {
            return View(new Education());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEducation(Education education)
        {
            if (!ModelState.IsValid)
            {
                return View(education);
            }
            _context.Educations.Add(education);
            _context.SaveChanges();
            TempData["Success"] = "Eğitim bilgisi başarıyla eklendi.";
            return RedirectToAction("EducationList");
        }

        [HttpGet]
        public IActionResult UpdateEducation(int id)
        {
            var values = _context.Educations.Find(id);
            if (values == null)
            {
                return NotFound();
            }
            return View(values);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateEducation(Education education)
        {
            if (!ModelState.IsValid)
            {
                return View(education);
            }

            var existing = _context.Educations.Find(education.EducationId);
            if (existing == null)
            {
                return NotFound();
            }
            existing.Title = education.Title;
            existing.SubTitle = education.SubTitle;
            existing.Description = education.Description;
            existing.Duration = education.Duration;
            existing.IsActive = education.IsActive;

            _context.SaveChanges();
            TempData["Success"] = "Eğitim bilgisi başarıyla güncellendi.";
            return RedirectToAction("EducationList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEducation(int id)
        {
            var value = _context.Educations.Find(id);
            if (value == null)
            {
                return NotFound();
            }
            _context.Educations.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Eğitim bilgisi başarıyla silindi.";
            return RedirectToAction("EducationList");
        }
    }
}