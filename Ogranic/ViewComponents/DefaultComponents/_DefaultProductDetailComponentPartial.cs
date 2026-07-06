using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultProductDetailComponentPartial : ViewComponent
    {
        private readonly IGenericDal<ProductDetail> _productDetailDal;

        public _DefaultProductDetailComponentPartial(IGenericDal<ProductDetail> productDetailDal)
        {
            _productDetailDal = productDetailDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _productDetailDal.GetList().Take(4).ToList();
            return View(values);
        }
    }
}
