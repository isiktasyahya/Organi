using Microsoft.AspNetCore.Mvc;
using Ogranic.CQRSPattern.Handlers;

namespace Ogranic.ViewComponents.ProductListComponents
{
    public class _ProductListShopListWithCategoriesComponentPartial:ViewComponent
    {
        private readonly GetCategoryQueryHandler _handler;

        public _ProductListShopListWithCategoriesComponentPartial(GetCategoryQueryHandler handler)
        {
            _handler = handler;
        }

        public IViewComponentResult Invoke()
        {
            var values = _handler.Handle();
            return View(values);
        }
    }
}
