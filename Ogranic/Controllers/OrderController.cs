using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogranic.Context;
using Ogranic.Entities;
using Ogranic.UnitOfWorkPattern;

namespace Ogranic.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly OgranicContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(OgranicContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public IActionResult CompleteOrder()
        {
            var userId = User.Identity.Name;

            // 1) Kullanıcının sepetini ürünleriyle çek
            var cart = _context.Carts
                .Where(x => x.UserId == userId)
                .SelectMany(x => x.Items)
                .Select(i => new
                {
                    i.CartItemId,
                    i.ProductId,
                    ProductName = i.Product.Name,
                    i.Quantity,
                    i.UnitPrice
                })
                .ToList();

            // Sepet boşsa geri dön
            if (!cart.Any())
            {
                TempData["OrderError"] = "Sepetiniz boş.";
                return RedirectToAction("Index", "Cart");
            }

            // 2) Sipariş başlığını oluştur
            decimal subTotal = cart.Sum(x => x.UnitPrice * x.Quantity);

            var order = new Order
            {
                OrderNumber = "ORG-" + DateTime.Now.Ticks.ToString().Substring(10),  // basit benzersiz no
                UserId = userId,
                SubTotal = subTotal,
                DiscountAmount = 0,
                TotalAmount = subTotal,
                Status = "Beklemede",
                ShippingAddress = "Adres bilgisi girilmedi",   // ileride formdan alınır
                CreatedAt = DateTime.Now
            };

            _context.Orders.Add(order);
            _context.SaveChanges();   // OrderId oluşsun diye (OrderItem'lar buna bağlanacak)

            // 3) Her sepet ürününü OrderItem'a çevir
            foreach (var item in cart)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    ProductNameSnapshot = item.ProductName,   // ürün adını sabitliyoruz
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Total = item.UnitPrice * item.Quantity
                });
            }

            // 4) Sepeti temizle
            var cartItems = _context.CartItems
                .Where(x => cart.Select(c => c.CartItemId).Contains(x.CartItemId));
            _context.CartItems.RemoveRange(cartItems);

            // 5) HEPSİNİ TEK SEFERDE KAYDET (Unit of Work)
            _unitOfWork.Commit();

            TempData["OrderSuccess"] = "Siparişiniz alındı! Sipariş No: " + order.OrderNumber;
            return RedirectToAction("Success", new { orderNumber = order.OrderNumber });
        }

        // Sipariş başarı sayfası
        public IActionResult Success(string orderNumber)
        {
            ViewBag.OrderNumber = orderNumber;
            return View();
        }
    }
}