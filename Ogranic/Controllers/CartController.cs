using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogranic.ChainOfResponsibilityPattern;
using Ogranic.Context;
using Ogranic.Entities;
using Ogranic.Models;

namespace Ogranic.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly OgranicContext _context;

        public CartController(OgranicContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            var product = _context.Products.FirstOrDefault(x => x.ProductId == productId);
            if (product == null)
            {
                TempData["CartError"] = "Ürün bulunamadı.";
                return RedirectToAction("ProductList", "Default");
            }

            var request = new CartRequest
            {
                Product = product,
                Quantity = quantity
            };

            var validator = new QuantityHandler();
            validator
                .SetNext(new ProductActiveHandler())
                .SetNext(new StockHandler());

            var result = validator.Handle(request);

            if (!result.IsValid)
            {
                TempData["CartError"] = result.Message;
                return RedirectToAction("ProductList", "Default");
            }

            var userId = User.Identity.Name;

            var cart = _context.Carts.FirstOrDefault(x => x.UserId == userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            var existingItem = _context.CartItems
                .FirstOrDefault(x => x.CartId == cart.CartId && x.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.Price
                });
            }

            _context.SaveChanges();

            TempData["CartSuccess"] = product.Name + " sepete eklendi.";
            return RedirectToAction("ProductList", "Default");
        }

        public IActionResult Index()
        {
            var userId = User.Identity.Name;

            var cart = _context.Carts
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

            return View(cart);
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int cartItemId)
        {
            var item = _context.CartItems.FirstOrDefault(x => x.CartItemId == cartItemId);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ---- MİKTAR GÜNCELLE (+/–) ----
        [HttpPost]
        public IActionResult UpdateQuantity(int cartItemId, string operation)
        {
            var item = _context.CartItems.FirstOrDefault(x => x.CartItemId == cartItemId);
            if (item != null)
            {
                if (operation == "increase")
                {
                    item.Quantity++;
                }
                else if (operation == "decrease")
                {
                    item.Quantity--;
                    if (item.Quantity <= 0)
                    {
                        _context.CartItems.Remove(item);   // 0'a düşerse sil
                    }
                }
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}