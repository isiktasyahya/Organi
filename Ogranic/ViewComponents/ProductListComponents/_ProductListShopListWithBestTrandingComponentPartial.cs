using Microsoft.AspNetCore.Mvc;
using Ogranic.CQRSPattern.Handlers;

namespace Ogranic.ViewComponents.ProductListComponents
{
    public class _ProductListShopListWithBestTrandingComponentPartial:ViewComponent
    {
        private readonly GetProductWithTrandingQueryHandler _handle;

        public _ProductListShopListWithBestTrandingComponentPartial(GetProductWithTrandingQueryHandler handle)
        {
            _handle = handle;
        }

        public IViewComponentResult Invoke()
        {
            var values = _handle.Handle();
            return View(values);
        }
    }
}
