using Microsoft.AspNetCore.Mvc;

namespace Ogranic.Controllers
{
    public class UILayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
