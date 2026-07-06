using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;
using System.Reflection.Metadata;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultBlogComponentPartial : ViewComponent
    {
        private readonly IGenericDal<Blog> _blogDal;

        public _DefaultBlogComponentPartial(IGenericDal<Blog> blogDal)
        {
            _blogDal = blogDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _blogDal.GetList().Take(4).ToList();
            return View(values);
        }
    }
}
