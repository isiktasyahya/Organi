using Microsoft.AspNetCore.Mvc;

namespace Ogranic.ViewComponents.ProductListComponents
{
    public class _ProductListBreadcrumbComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
