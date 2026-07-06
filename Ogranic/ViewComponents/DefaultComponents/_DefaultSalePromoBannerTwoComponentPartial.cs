using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultSalePromoBannerTwoComponentPartial : ViewComponent
    {
        private readonly IGenericDal<PromoBanner> _promoBannerDal;

        public _DefaultSalePromoBannerTwoComponentPartial(IGenericDal<PromoBanner> promoBannerDal)
        {
            _promoBannerDal = promoBannerDal;
        }

        public IViewComponentResult Invoke()
        {
            // DisplayOrder = 1 olan (üstteki, sayaçlı) bannerı getir
            var value = _promoBannerDal.GetList()
                                       .Where(x => x.IsActive && x.DisplayOrder == 1)
                                       .FirstOrDefault();
            return View(value);
        }
    }
}