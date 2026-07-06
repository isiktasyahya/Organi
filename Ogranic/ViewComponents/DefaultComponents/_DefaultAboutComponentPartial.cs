using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultAboutComponentPartial : ViewComponent
    {
        private readonly IGenericDal<About> _aboutDal;

        public _DefaultAboutComponentPartial(IGenericDal<About> aboutDal)
        {
            _aboutDal = aboutDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _aboutDal.GetList().FirstOrDefault();
            return View(values);
        }
    }
}
