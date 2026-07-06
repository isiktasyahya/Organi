using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class ServiceController : Controller
    {
        private readonly IGenericDal<Service> _serviceDal;

        public ServiceController(IGenericDal<Service> serviceDal)
        {
            _serviceDal = serviceDal;
        }

        public IActionResult ServiceList()
        {
            var values = _serviceDal.GetList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateService()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateService(Service service)
        {
            _serviceDal.Insert(service);
            return RedirectToAction("ServiceList");
        }

        public IActionResult DeleteService(int id)
        {
            var value = _serviceDal.GetById(id);
            _serviceDal.Delete(value);
            return RedirectToAction("ServiceList");
        }

        [HttpGet]
        public IActionResult UpdateService(int id)
        {
            var value = _serviceDal.GetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateService(Service service)
        {
            _serviceDal.Update(service);
            return RedirectToAction("ServiceList");
        }
    }
}