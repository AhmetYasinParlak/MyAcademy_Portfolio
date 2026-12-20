using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_Portfolio.Context;

namespace MyAcademy_Portfolio.ViewComponents.DefaultViewComponents
{
    public class _DefaultSkillsComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;

        public _DefaultSkillsComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            // Aktif gruplar + sadece aktif yetenekleri; yeteneği olmayan grup gösterilmez
            var values = _context.SkillGroups
                .Where(g => g.IsActive)
                .Include(g => g.Skills.Where(s => s.IsActive).OrderBy(s => s.SkillId))
                .OrderBy(g => g.SkillGroupId)
                .ToList()
                .Where(g => g.Skills.Any())
                .ToList();

            return View(values);
        }
    }
}