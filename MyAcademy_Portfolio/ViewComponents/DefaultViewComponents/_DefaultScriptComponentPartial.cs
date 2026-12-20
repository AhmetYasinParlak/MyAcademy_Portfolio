using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_Portfolio.ViewComponents.DefaultViewComponents
{
    public class _DefaultScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}