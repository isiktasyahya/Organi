using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultBestTrendingComponentPartial : ViewComponent
    {
        private readonly IGenericDal<BestTranding> _bestTrandingDal;

        public _DefaultBestTrendingComponentPartial(IGenericDal<BestTranding> bestTrandingDal)
        {
            _bestTrandingDal = bestTrandingDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _bestTrandingDal.GetList();
            return View(values);
        }
    }
}
