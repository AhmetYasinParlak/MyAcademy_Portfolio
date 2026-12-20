using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.ViewComponents.DefaultViewComponents
{
    public class _DefaultFooterComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;

        public _DefaultFooterComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var value = _context.Settings.FirstOrDefault() ?? new Setting();

            ViewBag.Socials = _context.SocialMedias
                .Where(x => x.IsActive)
                .OrderBy(x => x.SocialMediaId)
                .ToList();

            return View(value);
        }
    }
}