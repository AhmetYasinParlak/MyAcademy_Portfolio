using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SettingController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _environment;

        public SettingController(PortfolioContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var value = _context.Settings.FirstOrDefault() ?? new Setting();
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Setting setting, IFormFile? cv)
        {
            // CV dosyadan geldiği için formdaki CvUrl alanını doğrulamadan çıkarıyoruz.
            ModelState.Remove(nameof(Setting.CvUrl));

            var existing = setting.SettingId == 0
                ? null
                : _context.Settings.Find(setting.SettingId);

            string? newCvPath = null;
            if (cv != null && cv.Length > 0)
            {
                var extension = Path.GetExtension(cv.FileName).ToLowerInvariant();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError("cv", "Sadece PDF dosyası yükleyebilirsiniz.");
                }
                else if (cv.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError("cv", "Dosya en fazla 10 MB olabilir.");
                }
                else
                {
                    // Dosya gerçekten PDF mi? PDF'ler "%PDF" ile başlar.
                    var header = new byte[4];
                    using (var check = cv.OpenReadStream())
                    {
                        var read = await check.ReadAsync(header, 0, 4);
                        if (read < 4 || header[0] != 0x25 || header[1] != 0x50 || header[2] != 0x44 || header[3] != 0x46)
                        {
                            ModelState.AddModelError("cv", "Dosya geçerli bir PDF değil.");
                        }
                    }

                    if (ModelState.IsValid)
                    {
                        var folder = Path.Combine(_environment.WebRootPath, "cv");
                        Directory.CreateDirectory(folder);

                        var fileName = Guid.NewGuid().ToString("N") + ".pdf";
                        var fullPath = Path.Combine(folder, fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await cv.CopyToAsync(stream);
                        }
                        newCvPath = "/cv/" + fileName;
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                setting.CvUrl = existing?.CvUrl;
                return View(setting);
            }

            if (existing == null)
            {
                setting.CvUrl = newCvPath;
                _context.Settings.Add(setting);
            }
            else
            {
                existing.SiteOwnerName = setting.SiteOwnerName;

                if (newCvPath != null)
                {
                    // Eski CV bizim yüklediğimiz bir dosyaysa diskten sil
                    if (!string.IsNullOrEmpty(existing.CvUrl) && existing.CvUrl.StartsWith("/cv/"))
                    {
                        var oldPath = Path.Combine(_environment.WebRootPath,
                            existing.CvUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }
                    existing.CvUrl = newCvPath;
                }
            }

            _context.SaveChanges();
            TempData["Success"] = "Ayarlar kaydedildi.";
            return RedirectToAction("Index");
        }
    }
}