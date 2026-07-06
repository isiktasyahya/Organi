using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultServiceComponentPartial : ViewComponent
    {
        private readonly IGenericDal<Service> _serviceDal;

        public _DefaultServiceComponentPartial(IGenericDal<Service> serviceDal)
        {
            _serviceDal = serviceDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _serviceDal.GetList();
            return View(values);
        }
    }
}
