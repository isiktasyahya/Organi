using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultSalePromoBannerComponentPartial:ViewComponent
    {
        private readonly IGenericDal<PromoBanner> _promoBannerDal;

        public _DefaultSalePromoBannerComponentPartial(IGenericDal<PromoBanner> promoBannerDal)
        {
            _promoBannerDal = promoBannerDal;
        }

        public IViewComponentResult Invoke()
        {
            var value = _promoBannerDal.GetList()
                                      .Where(x => x.IsActive && x.DisplayOrder == 2)
                                      .FirstOrDefault();
            return View(value);
        }
    }
}
