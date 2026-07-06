using Microsoft.AspNetCore.Mvc;

namespace Ogranic.ViewComponents.ProductListComponents
{
    public class _ProductListPopUpComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
