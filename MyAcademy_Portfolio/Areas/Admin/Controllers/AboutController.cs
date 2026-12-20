using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutController : Controller
    {
        private readonly PortfolioContext _context;

        public AboutController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult AboutList()
        {
            var value = _context.Abouts.FirstOrDefault() ?? new About();
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AboutList(About about)
        {
            if (!ModelState.IsValid)
            {
                return View(about);
            }

            if (about.AboutId == 0)
            {
                _context.Abouts.Add(about);
            }
            else
            {
                var existing = _context.Abouts.Find(about.AboutId);
                if (existing == null)
                {
                    return NotFound();
                }
                existing.NameSurname = about.NameSurname;
                existing.JobTitle = about.JobTitle;
                existing.Location = about.Location;
                existing.Expert = about.Expert;
                existing.Email = about.Email;
                existing.Description = about.Description;
                existing.OpenToWork = about.OpenToWork;
            }

            _context.SaveChanges();
            TempData["Success"] = "Hakkımda bilgileri kaydedildi.";
            return RedirectToAction("AboutList");
        }
    }
}