using Microsoft.AspNetCore.Mvc;

namespace Ogranic.ViewComponents.LayoutComponents
{
    public class _LayoutMobileComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
