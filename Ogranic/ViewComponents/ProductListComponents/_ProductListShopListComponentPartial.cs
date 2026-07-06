using Microsoft.AspNetCore.Mvc;
using Ogranic.CQRSPattern.Handlers;

namespace Ogranic.ViewComponents.ProductListComponents
{
    public class _ProductListShopListComponentPartial : ViewComponent
    {
        private readonly GetProductQueryHandler _getProductQueryHandler;

        public _ProductListShopListComponentPartial(GetProductQueryHandler getProductQueryHandler)
        {
            _getProductQueryHandler = getProductQueryHandler;
        }

        public IViewComponentResult Invoke()
        {
            // URL'den ?page=2 oku, yoksa 1 kabul et
            int page = 1;
            if (int.TryParse(Request.Query["page"], out int p) && p > 0)
                page = p;

            int pageSize = 9;

            var values = _getProductQueryHandler.Handle(page, pageSize);

            // Toplam sayfa sayısını View'a taşı (pagination linkleri için)
            int totalCount = _getProductQueryHandler.GetTotalCount();
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            ViewBag.CurrentPage = page;

            return View(values);
        }
    }
}