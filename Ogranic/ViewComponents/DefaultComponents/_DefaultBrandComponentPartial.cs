using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultBrandComponentPartial : ViewComponent
    {
        private readonly IGenericDal<Brand> _brandDal;

        public _DefaultBrandComponentPartial(IGenericDal<Brand> brandDal)
        {
            _brandDal = brandDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _brandDal.GetList().Take(1).ToList();
            return View(values);
        }
    }
}
