using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class BrandController : Controller
    {
        private readonly IGenericDal<Brand> _brandDal;

        public BrandController(IGenericDal<Brand> brandDal)
        {
            _brandDal = brandDal;
        }

        public IActionResult BrandList()
        {
            var values = _brandDal.GetList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateBrand()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateBrand(Brand brand)
        {
            _brandDal.Insert(brand);
            return RedirectToAction("BrandList");
        }

        public IActionResult DeleteBrand(int id)
        {
            var value = _brandDal.GetById(id);
            _brandDal.Delete(value);
            return RedirectToAction("BrandList");
        }
        [HttpGet]
        public IActionResult UpdateBrand(int id)
        {
            var values = _brandDal.GetById(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateBrand(Brand brand)
        {
            _brandDal.Update(brand);
            return RedirectToAction("BrandList");
        }
    }
}
