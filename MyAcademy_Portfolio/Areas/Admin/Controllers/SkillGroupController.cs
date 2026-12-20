using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SkillGroupController : Controller
    {
        private readonly PortfolioContext _context;

        public SkillGroupController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult SkillGroupList()
        {
            var values = _context.SkillGroups
                .Include(x => x.Skills)
                .OrderByDescending(x => x.SkillGroupId)
                .ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateSkillGroup()
        {
            return View(new SkillGroup { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSkillGroup(SkillGroup skillGroup)
        {
            if (!ModelState.IsValid)
            {
                return View(skillGroup);
            }
            _context.SkillGroups.Add(skillGroup);
            _context.SaveChanges();
            TempData["Success"] = "Yetenek grubu başarıyla eklendi.";
            return RedirectToAction("SkillGroupList");
        }

        [HttpGet]
        public IActionResult UpdateSkillGroup(int id)
        {
            var value = _context.SkillGroups.Find(id);
            if (value == null)
            {
                return NotFound();
            }
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSkillGroup(SkillGroup skillGroup)
        {
            if (!ModelState.IsValid)
            {
                return View(skillGroup);
            }

            var existing = _context.SkillGroups.Find(skillGroup.SkillGroupId);
            if (existing == null)
            {
                return NotFound();
            }
            existing.Title = skillGroup.Title;
            existing.Description = skillGroup.Description;
            existing.IconClass = skillGroup.IconClass;
            existing.ColorClass = skillGroup.ColorClass;
            existing.IsActive = skillGroup.IsActive;

            _context.SaveChanges();
            TempData["Success"] = "Yetenek grubu başarıyla güncellendi.";
            return RedirectToAction("SkillGroupList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSkillGroup(int id)
        {
            var value = _context.SkillGroups
                .Include(x => x.Skills)
                .FirstOrDefault(x => x.SkillGroupId == id);
            if (value == null)
            {
                return NotFound();
            }
            if (value.Skills.Any())
            {
                TempData["Error"] = "Bu grubun içinde yetenekler var. Önce yetenekleri silin veya başka gruba taşıyın.";
                return RedirectToAction("SkillGroupList");
            }
            _context.SkillGroups.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Yetenek grubu başarıyla silindi.";
            return RedirectToAction("SkillGroupList");
        }
    }
}