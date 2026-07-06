using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class BlogController : Controller
    {
        private readonly IGenericDal<Blog> _blogDal;

        public BlogController(IGenericDal<Blog> blogDal)
        {
            _blogDal = blogDal;
        }

        public IActionResult BlogList()
        {
            var values = _blogDal.GetList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateBlog()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBlog(Blog blog)
        {
            _blogDal.Insert(blog);
            return RedirectToAction("BlogList");
        }

        public IActionResult DeleteBlog(int id)
        {
            var value = _blogDal.GetById(id);
            _blogDal.Delete(value);
            return RedirectToAction("BlogList");
        }

        [HttpGet]
        public IActionResult UpdateBlog(int id)
        {
            var value = _blogDal.GetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateBlog(Blog blog)
        {
            _blogDal.Update(blog);
            return RedirectToAction("BlogList");
        }
    }
}