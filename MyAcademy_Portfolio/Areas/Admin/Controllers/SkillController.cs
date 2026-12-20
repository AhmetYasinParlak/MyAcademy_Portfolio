using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SkillController : Controller
    {
        private readonly PortfolioContext _context;

        public SkillController(PortfolioContext context)
        {
            _context = context;
        }

        // Dropdown için grupları hazırlar
        private void LoadGroups()
        {
            ViewBag.Groups = new SelectList(
                _context.SkillGroups.OrderBy(x => x.Title),
                "SkillGroupId",
                "Title");
        }

        public IActionResult SkillList()
        {
            var values = _context.Skills
                .Include(x => x.SkillGroup)
                .OrderBy(x => x.SkillGroupId)
                .ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateSkill()
        {
            LoadGroups();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSkill(Skill skill)
        {
            if (!ModelState.IsValid)
            {
                LoadGroups();
                return View(skill);
            }

            _context.Skills.Add(skill);
            _context.SaveChanges();
            TempData["Success"] = "Yetenek başarıyla eklendi.";
            return RedirectToAction("SkillList");
        }

        [HttpGet]
        public IActionResult UpdateSkill(int id)
        {
            var value = _context.Skills.Find(id);
            if (value == null)
            {
                return NotFound();
            }
            LoadGroups();
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSkill(Skill skill)
        {
            if (!ModelState.IsValid)
            {
                LoadGroups();
                return View(skill);
            }

            _context.Skills.Update(skill);
            _context.SaveChanges();
            TempData["Success"] = "Yetenek başarıyla güncellendi.";
            return RedirectToAction("SkillList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSkill(int id)
        {
            var value = _context.Skills.Find(id);
            if (value == null)
            {
                TempData["Error"] = "Yetenek bulunamadı.";
                return RedirectToAction("SkillList");
            }

            _context.Skills.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Yetenek silindi.";
            return RedirectToAction("SkillList");
        }
    }
}