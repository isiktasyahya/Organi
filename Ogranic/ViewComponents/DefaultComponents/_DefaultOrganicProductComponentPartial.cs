using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultOrganicProductComponentPartial:ViewComponent
    {
        private readonly IGenericDal<Product> _productDal;

        public _DefaultOrganicProductComponentPartial(IGenericDal<Product> productDal)
        {
            _productDal = productDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _productDal.GetList().OrderByDescending(x => x.ProductId).Take(4).OrderBy(x=>x.ProductId).ToList();
            return View(values);
        }
    }
}
