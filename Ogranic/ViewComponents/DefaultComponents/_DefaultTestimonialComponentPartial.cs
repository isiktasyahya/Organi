using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.ViewComponents.DefaultComponents
{
    public class _DefaultTestimonialComponentPartial : ViewComponent
    {
        private readonly IGenericDal<Testimonial> _testimonialDal;

        public _DefaultTestimonialComponentPartial(IGenericDal<Testimonial> testimonialDal)
        {
            _testimonialDal = testimonialDal;
        }

        public IViewComponentResult Invoke()
        {
            var values = _testimonialDal.GetList().Where(x => x.IsActive == true).Take(5).ToList();
            return View(values);
        }
    }
}
