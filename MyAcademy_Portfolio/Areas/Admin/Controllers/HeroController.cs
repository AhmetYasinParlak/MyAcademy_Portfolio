using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HeroController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _environment;

        public HeroController(PortfolioContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult HeroList()
        {
            var value = _context.HeroSections.FirstOrDefault() ?? new HeroSection();
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HeroList(HeroSection hero, IFormFile? image)
        {
            // Görsel dosyadan geldiği için formdaki ImageUrl alanını doğrulamadan çıkarıyoruz.
            ModelState.Remove(nameof(HeroSection.ImageUrl));

            var existing = hero.HeroSectionId == 0
                ? null
                : _context.HeroSections.Find(hero.HeroSectionId);

            string? newImagePath = null;
            if (image != null && image.Length > 0)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

                if (!allowed.Contains(extension))
                {
                    ModelState.AddModelError("image", "Sadece JPG, PNG veya WebP yükleyebilirsiniz.");
                }
                else if (image.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("image", "Dosya en fazla 5 MB olabilir.");
                }
                else if (ModelState.IsValid)
                {
                    var folder = Path.Combine(_environment.WebRootPath, "img", "hero");
                    Directory.CreateDirectory(folder);

                    var fileName = Guid.NewGuid().ToString("N") + extension;
                    var fullPath = Path.Combine(folder, fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }
                    newImagePath = "/img/hero/" + fileName;
                }
            }

            if (!ModelState.IsValid)
            {
                hero.ImageUrl = existing?.ImageUrl ?? "";
                return View(hero);
            }

            if (existing == null)
            {
                hero.ImageUrl = newImagePath ?? "";
                _context.HeroSections.Add(hero);
            }
            else
            {
                existing.Title = hero.Title;
                existing.SubTitle = hero.SubTitle;
                existing.Description = hero.Description;

                if (newImagePath != null)
                {
                    // Eski görsel bizim yüklediğimiz bir dosyaysa diskten sil
                    if (!string.IsNullOrEmpty(existing.ImageUrl) && existing.ImageUrl.StartsWith("/img/hero/"))
                    {
                        var oldPath = Path.Combine(_environment.WebRootPath,
                            existing.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }
                    existing.ImageUrl = newImagePath;
                }
            }

            _context.SaveChanges();
            TempData["Success"] = "Ana sayfa bilgileri kaydedildi.";
            return RedirectToAction("HeroList");
        }
    }
}