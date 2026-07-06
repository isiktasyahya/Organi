using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess.ObserverDessignPattern;
using Ogranic.Models;

namespace Ogranic.Controllers
{
    [AllowAnonymous]

    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;

        public LoginController(SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            var result = await _signInManager.PasswordSignInAsync(
                model.Username, model.Password, false, false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Default");
            }

            // NEDEN başarısız olduğunu ayırt et
            if (result.IsNotAllowed)
            {
                ModelState.AddModelError("", "Hesap onaylı değil (email/telefon).");
            }
            else if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Hesap kilitli.");
            }
            else
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            }

            return View(model);
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();   // oturumu kapat
            return RedirectToAction("Index", "Default");   
        }
    }
}

