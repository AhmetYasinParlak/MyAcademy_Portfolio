using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;
using MyAcademy_Portfolio.Entities;

namespace MyAcademy_Portfolio.ViewComponents.DefaultViewComponents
{
    public class _DefaultHeroSectionComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;

        public _DefaultHeroSectionComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var value = _context.HeroSections.FirstOrDefault() ?? new HeroSection();

            ViewBag.Socials = _context.SocialMedias
                .Where(x => x.IsActive)
                .OrderBy(x => x.SocialMediaId)
                .ToList();
            ViewBag.Email = _context.Abouts.Select(x => x.Email).FirstOrDefault();

            return View(value);
        }
    }
}