using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;

namespace MyAcademy_Portfolio.ViewComponents.DefaultViewComponents
{
    public class _DefaultExperienceComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;

        public _DefaultExperienceComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            // Sadece aktif olanlar, yeniden eskiye
            var values = _context.Experiences
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.ExperienceId)
                .ToList();

            return View(values);
        }
    }
}