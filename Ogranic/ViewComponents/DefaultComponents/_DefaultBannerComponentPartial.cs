using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultBannerComponentPartial : ViewComponent
    {
        private readonly IGenericDal<Banner> _bannerDal;

        public _DefaultBannerComponentPartial(IGenericDal<Banner> bannerDal)
        {
            _bannerDal = bannerDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _bannerDal.GetList().FirstOrDefault();
            return View(values);
        }
    }
}
