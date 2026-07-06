using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class ProductDetailController : Controller
    {
        private readonly IGenericDal<ProductDetail> _productDetailDal;
        private readonly IGenericDal<Product> _productDal;

        public ProductDetailController(IGenericDal<ProductDetail> productDetailDal,
                                       IGenericDal<Product> productDal)
        {
            _productDetailDal = productDetailDal;
            _productDal = productDal;
        }

        // Ürün dropdown listesini hazırlayan yardımcı metot
        private List<SelectListItem> GetProductSelectList()
        {
            return _productDal.GetList()
                .Select(p => new SelectListItem
                {
                    Text = p.Name,
                    Value = p.ProductId.ToString()
                }).ToList();
        }

        public IActionResult ProductDetailList()
        {
            var values = _productDetailDal.GetList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateProductDetail()
        {
            ViewBag.Products = GetProductSelectList();
            return View();
        }

        [HttpPost]
        public IActionResult CreateProductDetail(ProductDetail productDetail)
        {
            _productDetailDal.Insert(productDetail);
            return RedirectToAction("ProductDetailList");
        }

        public IActionResult DeleteProductDetail(int id)
        {
            var value = _productDetailDal.GetById(id);
            _productDetailDal.Delete(value);
            return RedirectToAction("ProductDetailList");
        }

        [HttpGet]
        public IActionResult UpdateProductDetail(int id)
        {
            ViewBag.Products = GetProductSelectList();
            var value = _productDetailDal.GetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateProductDetail(ProductDetail productDetail)
        {
            _productDetailDal.Update(productDetail);
            return RedirectToAction("ProductDetailList");
        }
    }
}