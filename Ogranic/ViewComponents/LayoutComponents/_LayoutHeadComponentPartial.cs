using Microsoft.AspNetCore.Mvc;

namespace Ogranic.ViewComponents.LayoutComponents
{
    public class _LayoutHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
