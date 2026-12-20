using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;

namespace MyAcademy_Portfolio.ViewComponents.DefaultViewComponents
{
    public class _DefaultEducationComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;

        public _DefaultEducationComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            // Sadece aktif olanlar, yeniden eskiye
            var values = _context.Educations
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.EducationId)
                .ToList();

            return View(values);
        }
    }
}