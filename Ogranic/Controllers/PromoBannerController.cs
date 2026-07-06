using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class PromoBannerController : Controller
    {
        private readonly IGenericDal<PromoBanner> _promoBannerDal;

        public PromoBannerController(IGenericDal<PromoBanner> promoBannerDal)
        {
            _promoBannerDal = promoBannerDal;
        }

        public IActionResult PromoBannerList()
        {
            var values = _promoBannerDal.GetList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreatePromoBanner()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreatePromoBanner(PromoBanner promoBanner)
        {
            _promoBannerDal.Insert(promoBanner);
            return RedirectToAction("PromoBannerList");
        }

        public IActionResult DeletePromoBanner(int id)
        {
            var value = _promoBannerDal.GetById(id);
            _promoBannerDal.Delete(value);
            return RedirectToAction("PromoBannerList");
        }

        [HttpGet]
        public IActionResult UpdatePromoBanner(int id)
        {
            var value = _promoBannerDal.GetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdatePromoBanner(PromoBanner promoBanner)
        {
            _promoBannerDal.Update(promoBanner);
            return RedirectToAction("PromoBannerList");
        }
    }
}