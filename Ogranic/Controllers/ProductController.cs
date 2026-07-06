using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class ProductController : Controller
    {
        private readonly IGenericDal<Product> _productDal;
        private readonly IGenericDal<Category> _categoryDal;
        public ProductController(IGenericDal<Product> productDal, IGenericDal<Category> categoryDal)
        {
            _productDal = productDal;
            _categoryDal = categoryDal;
        }

        private List<SelectListItem> GetCategorySelectList()
        {
            return _categoryDal.GetList().
                Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.CategoryId.ToString()
                }).ToList();
        }
        public IActionResult ProductList(int page = 1, string sort = "default")
        {
            int pageSize = 10;  // her sayfada 10 ürün

            ViewBag.Categories = _categoryDal.GetList();

            var allProducts = _productDal.GetList();

            // --- ÖZET SAYIMLAR (tüm ürünler üzerinden, sayfadan bağımsız) ---
            ViewBag.TotalProducts = allProducts.Count;
            ViewBag.ActiveCount = allProducts.Count(x => x.IsActive);
            ViewBag.OutOfStockCount = allProducts.Count(x => x.StockQuantity == 0);
            ViewBag.DiscountedCount = allProducts.Count(x => x.DiscountPercentage.HasValue && x.DiscountPercentage > 0);

            // --- SIRALAMA ---
            switch (sort)
            {
                case "stock_asc":
                    allProducts = allProducts.OrderBy(x => x.StockQuantity).ToList();
                    break;
                case "stock_desc":
                    allProducts = allProducts.OrderByDescending(x => x.StockQuantity).ToList();
                    break;
                case "price_asc":
                    allProducts = allProducts.OrderBy(x => x.Price).ToList();
                    break;
                case "price_desc":
                    allProducts = allProducts.OrderByDescending(x => x.Price).ToList();
                    break;
                case "name_asc":
                    allProducts = allProducts.OrderBy(x => x.Name).ToList();
                    break;
                case "rating_desc":
                    allProducts = allProducts.OrderByDescending(x => x.AverageRating).ToList();
                    break;
                default:
                    allProducts = allProducts.OrderBy(x => x.ProductId).ToList();
                    break;
            }

            // --- SAYFALAMA ---
            int totalPages = (int)Math.Ceiling(allProducts.Count / (double)pageSize);

            var values = allProducts
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentSort = sort;  // dropdown'da seçili kalsın

            return View(values);
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            ViewBag.Categories = GetCategorySelectList();
            return View();
        }
        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            _productDal.Insert(product);
            return RedirectToAction("ProductList");
        }

        public IActionResult DeleteProduct(int id)
        {
            var value = _productDal.GetById(id);
            _productDal.Delete(value);
            return RedirectToAction("ProductList");
        }

        [HttpGet]
        public IActionResult UpdateProduct(int id)
        {
            ViewBag.Categories = GetCategorySelectList();
            var value = _productDal.GetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateProduct(Product product)
        {
            _productDal.Update(product);
            return RedirectToAction("ProductList");
        }
    }
}
