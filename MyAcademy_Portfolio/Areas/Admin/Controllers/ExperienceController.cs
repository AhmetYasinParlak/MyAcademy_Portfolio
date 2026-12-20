using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExperienceController : Controller
    {
        private readonly PortfolioContext _context;

        public ExperienceController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult ExperienceList()
        {
            var values = _context.Experiences
                .OrderByDescending(x => x.ExperienceId)
                .ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateExperience()
        {
            return View(new Experience());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateExperience(Experience experience)
        {
            if (!ModelState.IsValid)
                return View(experience);

            _context.Experiences.Add(experience);
            _context.SaveChanges();

            TempData["Success"] = "Deneyim başarıyla eklendi.";
            return RedirectToAction("ExperienceList");
        }

        [HttpGet]
        public IActionResult UpdateExperience(int id)
        {
            var value = _context.Experiences.Find(id);
            if (value == null)
                return NotFound();

            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateExperience(Experience experience)
        {
            if (!ModelState.IsValid)
                return View(experience);

            _context.Experiences.Update(experience);
            _context.SaveChanges();

            TempData["Success"] = "Deneyim güncellendi.";
            return RedirectToAction("ExperienceList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteExperience(int id)
        {
            var value = _context.Experiences.Find(id);
            if (value == null)
            {
                TempData["Error"] = "Deneyim bulunamadı.";
                return RedirectToAction("ExperienceList");
            }

            _context.Experiences.Remove(value);
            _context.SaveChanges();

            TempData["Success"] = "Deneyim silindi.";
            return RedirectToAction("ExperienceList");
        }
    }
}