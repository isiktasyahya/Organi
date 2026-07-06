using Microsoft.AspNetCore.Mvc;
using Ogranic.Context;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class TestimonialController : Controller
    {
        private readonly OgranicContext _context;
        private readonly IGenericDal<Testimonial> _testimonialDal;
        public TestimonialController(OgranicContext context, IGenericDal<Testimonial> testimonialDal)
        {
            _context = context;
            _testimonialDal = testimonialDal;
        }

        public IActionResult TestimonialList()
        {
            var values = _testimonialDal.GetList();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateTestimoial()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateTestimoial(Testimonial testimonial)
        {
            _testimonialDal.Insert(testimonial);
            return RedirectToAction("TestimonialList");
        }
        
        public IActionResult DeleteTestimonial(int id)
        {
            var values = _testimonialDal.GetById(id);
            _testimonialDal.Delete(values);
            return RedirectToAction("TestimonialList");
        }
        [HttpGet]
        public IActionResult UpdateTestimonial(int id)
        {
            var value = _testimonialDal.GetById(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult UpdateTestimonial(Testimonial testimonial)
        {
            _testimonialDal.Update(testimonial);
            return RedirectToAction("TestimonialList");
        }

    }
}
