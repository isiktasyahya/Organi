using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultProductComponentPartial : ViewComponent
    {
        private readonly IGenericDal<Product> _productDal;

        public _DefaultProductComponentPartial(IGenericDal<Product> productDal)
        {
            _productDal = productDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _productDal.GetList().Take(9).ToList();
            return View(values);
        }
    }
}
