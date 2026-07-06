using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class BestTrandingController : Controller
    {
        private readonly IGenericDal<BestTranding> _bestTrandingDal;

        public BestTrandingController(IGenericDal<BestTranding> bestTrandingDal)
        {
            _bestTrandingDal = bestTrandingDal;
        }

        public IActionResult BestTrandingList()
        {
            var values = _bestTrandingDal.GetList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateBestTranding()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBestTranding(BestTranding bestTranding)
        {
            _bestTrandingDal.Insert(bestTranding);
            return RedirectToAction("BestTrandingList");
        }

        public IActionResult DeleteBestTranding(int id)
        {
            var value = _bestTrandingDal.GetById(id);
            _bestTrandingDal.Delete(value);
            return RedirectToAction("BestTrandingList");
        }

        [HttpGet]
        public IActionResult UpdateBestTranding(int id)
        {
            var value = _bestTrandingDal.GetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateBestTranding(BestTranding bestTranding)
        {
            _bestTrandingDal.Update(bestTranding);
            return RedirectToAction("BestTrandingList");
        }
    }
}