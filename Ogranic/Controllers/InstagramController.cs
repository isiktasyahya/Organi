using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class InstagramController : Controller
    {
        private readonly IGenericDal<InstagramPost> _instagramPostDal;

        public InstagramController(IGenericDal<InstagramPost> instagramPostDal)
        {
            _instagramPostDal = instagramPostDal;
        }

        public IActionResult InstagramPostList()
        {
            var values = _instagramPostDal.GetList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateInstagramPost()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateInstagramPost(InstagramPost ınstagramPost)
        {
            _instagramPostDal.Insert(ınstagramPost);
            return RedirectToAction("InstagramPostList");
        }

        public IActionResult DeleteInstagramPost(int id)
        {
            var values = _instagramPostDal.GetById(id);
            _instagramPostDal.Delete(values);
            return RedirectToAction("InstagramPostList");
        }

        [HttpGet]
        public IActionResult UpdateInstagramPost(int id)
        {
            var values = _instagramPostDal.GetById(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateInstagramPost(InstagramPost ınstagramPost)
        {
            _instagramPostDal.Update(ınstagramPost);
            return RedirectToAction("InstagramPostList");
        }


    }
}
