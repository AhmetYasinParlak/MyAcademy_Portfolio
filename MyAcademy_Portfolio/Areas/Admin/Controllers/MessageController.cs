using Microsoft.AspNetCore.Mvc;
using MyAcademy_Portfolio.Context;

namespace MyAcademy_Portfolio.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : Controller
    {
        private readonly PortfolioContext _context;

        public MessageController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult MessageList(string? search, string filter = "all", string sort = "newest")
        {
            var query = _context.Messages.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x =>
                    x.NameSurname.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.Subject.Contains(search) ||
                    x.MessageDetail.Contains(search));
            }

            if (filter == "unread")
            {
                query = query.Where(x => !x.IsRead);
            }
            else if (filter == "read")
            {
                query = query.Where(x => x.IsRead);
            }

            query = sort == "oldest"
                ? query.OrderBy(x => x.SendDate)
                : query.OrderByDescending(x => x.SendDate);

            ViewBag.UnreadCount = _context.Messages.Count(x => !x.IsRead);
            ViewBag.TotalCount = _context.Messages.Count();
            ViewBag.Search = search;
            ViewBag.Filter = filter;
            ViewBag.Sort = sort;

            return View(query.ToList());
        }

        // Modal açılınca sayfadan arka planda çağrılır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAsRead(int id)
        {
            var value = _context.Messages.Find(id);
            if (value == null)
            {
                return NotFound();
            }
            value.IsRead = true;
            _context.SaveChanges();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAsUnread(int id)
        {
            var value = _context.Messages.Find(id);
            if (value == null)
            {
                return NotFound();
            }
            value.IsRead = false;
            _context.SaveChanges();
            TempData["Success"] = "Mesaj okunmadı olarak işaretlendi.";
            return RedirectToAction("MessageList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            if (value == null)
            {
                return NotFound();
            }
            _context.Messages.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Mesaj silindi.";
            return RedirectToAction("MessageList");
        }
    }
}