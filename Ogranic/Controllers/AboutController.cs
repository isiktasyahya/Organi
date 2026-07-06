using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class AboutController : Controller
    {
        private readonly IGenericDal<About> _aboutDal;

        public AboutController(IGenericDal<About> aboutDal)
        {
            _aboutDal = aboutDal;
        }

        public IActionResult AboutList()
        {
            var values = _aboutDal.GetList();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateAbout()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateAbout(About about)
        {
            _aboutDal.Insert(about);
            return RedirectToAction("AboutList");
        }
        public IActionResult DeleteAbout(int id)
        {
            var values = _aboutDal.GetById(id);
            _aboutDal.Delete(values);
            return RedirectToAction("AboutList");
        }

        [HttpGet]
        public IActionResult UpdateAbout(int id)
        {
            var values = _aboutDal.GetById(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateAbout(About about)
        {
            _aboutDal.Update(about);
            return RedirectToAction("AboutList");
        }



    }
}
