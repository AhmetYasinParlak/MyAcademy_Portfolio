using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.Controllers
{
    public class DefaultController : Controller
    {
        private readonly PortfolioContext _context;

        public DefaultController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendMessage(
            [Bind("NameSurname,Email,Subject,MessageDetail")] Message message)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .Distinct();
                TempData["ContactError"] = string.Join(" ", errors);
                return RedirectToAction("Index", "Default", null, "contact");
            }

            // Bu alanları kullanıcı değil sunucu belirler.
            message.SendDate = DateTime.Now;
            message.IsRead = false;

            _context.Messages.Add(message);
            _context.SaveChanges();

            TempData["ContactSuccess"] = "Mesajınız başarıyla iletildi! Teşekkür ederiz.";
            return RedirectToAction("Index", "Default", null, "contact");
        }

        [HttpGet]
        public IActionResult DownloadCv([FromServices] IWebHostEnvironment environment)
        {
            var setting = _context.Settings.AsNoTracking().FirstOrDefault();
            var cvUrl = setting?.CvUrl;

            if (string.IsNullOrEmpty(cvUrl) || !cvUrl.StartsWith("/cv/") || !cvUrl.EndsWith(".pdf"))
            {
                return NotFound();
            }

            // Sadece dosya adını al, böylece yol manipülasyonu yapılamaz.
            var fileName = Path.GetFileName(cvUrl);
            var fullPath = Path.Combine(environment.WebRootPath, "cv", fileName);
            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound();
            }

            // İndirilen dosyanın adı: "Ad-Soyad-CV.pdf"
            var owner = string.IsNullOrWhiteSpace(setting!.SiteOwnerName) ? "Portfolyo" : setting.SiteOwnerName;
            foreach (var c in Path.GetInvalidFileNameChars())
            {
                owner = owner.Replace(c.ToString(), "");
            }
            var downloadName = owner.Trim().Replace(' ', '-') + "-CV.pdf";

            return PhysicalFile(fullPath, "application/pdf", downloadName);
        }
    }
}