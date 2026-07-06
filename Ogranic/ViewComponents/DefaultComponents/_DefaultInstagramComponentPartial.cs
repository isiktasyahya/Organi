using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultInstagramComponentPartial:ViewComponent
    {
        private readonly IGenericDal<InstagramPost> _instagramDal;

        public _DefaultInstagramComponentPartial(IGenericDal<InstagramPost> instagramDal)
        {
            _instagramDal = instagramDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _instagramDal.GetList().OrderByDescending(x => x.InstagramPostId).Take(5).ToList();
            return View(values);
        }
    }
}
