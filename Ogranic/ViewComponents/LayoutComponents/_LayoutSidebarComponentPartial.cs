using Microsoft.AspNetCore.Mvc;
using Ogranic.Context;
using Ogranic.Models;

namespace Ogranic.ViewComponents.LayoutComponents   // senin namespace'ine göre ayarla
{
    public class _LayoutSidebarComponentPartial : ViewComponent
    {
        private readonly OgranicContext _context;

        public _LayoutSidebarComponentPartial(OgranicContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var userId = HttpContext.User.Identity.Name;

            var items = _context.Carts
                .Where(x => x.UserId == userId)
                .SelectMany(x => x.Items)
                .Select(i => new CartItemViewModel
                {
                    CartItemId = i.CartItemId,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ImageUrl = i.Product.ImageUrl,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                })
                .ToList();

            return View(items);
        }
    }
}