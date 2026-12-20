using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SocialMediaController : Controller
    {
        private readonly PortfolioContext _context;

        public SocialMediaController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult SocialMediaList()
        {
            var values = _context.SocialMedias.OrderBy(x => x.SocialMediaId).ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateSocialMedia()
        {
            return View(new SocialMedia { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSocialMedia(SocialMedia socialMedia)
        {
            if (!ModelState.IsValid)
            {
                return View(socialMedia);
            }
            _context.SocialMedias.Add(socialMedia);
            _context.SaveChanges();
            TempData["Success"] = "Sosyal medya hesabı eklendi.";
            return RedirectToAction("SocialMediaList");
        }

        [HttpGet]
        public IActionResult UpdateSocialMedia(int id)
        {
            var value = _context.SocialMedias.Find(id);
            if (value == null)
            {
                return NotFound();
            }
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSocialMedia(SocialMedia socialMedia)
        {
            if (!ModelState.IsValid)
            {
                return View(socialMedia);
            }

            var existing = _context.SocialMedias.Find(socialMedia.SocialMediaId);
            if (existing == null)
            {
                return NotFound();
            }
            existing.PlatformName = socialMedia.PlatformName;
            existing.Url = socialMedia.Url;
            existing.IconClass = socialMedia.IconClass;
            existing.IsActive = socialMedia.IsActive;

            _context.SaveChanges();
            TempData["Success"] = "Sosyal medya hesabı güncellendi.";
            return RedirectToAction("SocialMediaList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSocialMedia(int id)
        {
            var value = _context.SocialMedias.Find(id);
            if (value == null)
            {
                return NotFound();
            }
            _context.SocialMedias.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Sosyal medya hesabı silindi.";
            return RedirectToAction("SocialMediaList");
        }
    }
}