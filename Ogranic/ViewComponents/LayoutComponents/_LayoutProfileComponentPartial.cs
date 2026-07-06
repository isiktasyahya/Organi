using Microsoft.AspNetCore.Mvc;
using Ogranic.Context;

namespace Ogranic.ViewComponents.LayoutComponents
{
    public class _LayoutProfileComponentPartial:ViewComponent
    {
        private readonly OgranicContext _context;

        public _LayoutProfileComponentPartial(OgranicContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var userId = HttpContext.User.Identity.Name;

            // Sepetteki toplam ürün adedi
            int cartCount = _context.Carts
                .Where(x => x.UserId == userId)
                .SelectMany(x => x.Items)
                .Sum(i => (int?)i.Quantity) ?? 0;

            ViewBag.CartCount = cartCount;

            return View();
        }
    }
}
