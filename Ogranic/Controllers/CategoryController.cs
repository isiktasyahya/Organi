using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ogranic.DataAccess;
using Ogranic.Entities;

namespace Ogranic.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IGenericDal<Category> _categoryDal;

        public CategoryController(IGenericDal<Category> categoryDal)
        {
            _categoryDal = categoryDal;
        }

        // Üst kategori dropdown'ı (kendi listesinden)
        private List<SelectListItem> GetParentCategorySelectList(int? excludeId = null)
        {
            return _categoryDal.GetList()
                .Where(c => excludeId == null || c.CategoryId != excludeId)  // kendini üst seçemesin
                .Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.CategoryId.ToString()
                }).ToList();
        }

        public IActionResult CategoryList()
        {
            var values = _categoryDal.GetList();
            ViewBag.AllCategories = values;  // üst kategori adını göstermek için
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            ViewBag.ParentCategories = GetParentCategorySelectList();
            return View();
        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            _categoryDal.Insert(category);
            return RedirectToAction("CategoryList");
        }

        public IActionResult DeleteCategory(int id)
        {
            var value = _categoryDal.GetById(id);
            _categoryDal.Delete(value);
            return RedirectToAction("CategoryList");
        }

        [HttpGet]
        public IActionResult UpdateCategory(int id)
        {
            ViewBag.ParentCategories = GetParentCategorySelectList(id);  // kendini hariç tut
            var value = _categoryDal.GetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateCategory(Category category)
        {
            _categoryDal.Update(category);
            return RedirectToAction("CategoryList");
        }
    }
}