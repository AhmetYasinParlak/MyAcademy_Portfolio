using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_Portfolio.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
