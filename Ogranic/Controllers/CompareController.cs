using Microsoft.AspNetCore.Mvc;
using Ogranic.Context;
using Ogranic.Models;

namespace Ogranic.Controllers
{
    public class CompareController : Controller
    {
        private readonly OgranicContext _context;

        public CompareController(OgranicContext context)
        {
            _context = context;
        }

        // Karşılaştırma sayfası
        public IActionResult Index()
        {
            var ids = GetCompareList();

            var products = _context.Products
                .Where(x => ids.Contains(x.ProductId))
                .Select(p => new CompareProductViewModel
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    OldPrice = p.OldPrice,
                    AverageRating = p.AverageRating,
                    StockQuantity = p.StockQuantity,
                    Unit = p.Unit,
                    CategoryName = p.Category.Name,
                    // ↓ yeni besin alanları
                    Calories = p.Calories,
                    Protein = p.Protein,
                    Fat = p.Fat,
                    Carbohydrates = p.Carbohydrates,
                    Origin = p.Origin
                })
                .ToList();

            return View(products);
        }

        // Karşılaştırmaya ekle
        public IActionResult AddToCompare(int productId)
        {
            var ids = GetCompareList();

            if (!ids.Contains(productId))
            {
                if (ids.Count >= 4)   // en fazla 4 ürün
                {
                    TempData["CompareError"] = "En fazla 4 ürün karşılaştırabilirsiniz.";
                    return RedirectToAction("ProductList", "Default");
                }
                ids.Add(productId);
                SaveCompareList(ids);
            }

            return RedirectToAction("Index");
        }

        // Karşılaştırmadan çıkar
        public IActionResult RemoveFromCompare(int productId)
        {
            var ids = GetCompareList();
            ids.Remove(productId);
            SaveCompareList(ids);
            return RedirectToAction("Index");
        }

        // --- Session yardımcıları ---
        private List<int> GetCompareList()
        {
            var data = HttpContext.Session.GetString("CompareList");
            if (string.IsNullOrEmpty(data))
                return new List<int>();

            return data.Split(',').Select(int.Parse).ToList();
        }

        private void SaveCompareList(List<int> ids)
        {
            HttpContext.Session.SetString("CompareList", string.Join(",", ids));
        }
    }
}