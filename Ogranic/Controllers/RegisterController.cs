using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ogranic.DataAccess.ObserverDessignPattern;
using Ogranic.Models;                 // RegisterViewModel burada (kendi namespace'ine göre ayarla)
using Ogranic.ObserverPattern;

namespace Ogranic.Controllers
{
    [AllowAnonymous]
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(RegisterViewModel model)
        {
            var appUser = new AppUser()
            {
                Name = model.Name,
                Surname = model.Surname,
                Email = model.Email,
                UserName = model.Username,
                City = "Belirtilmedi",       // ← boş olmasın diye
                District = "Belirtilmedi"     // ←
            };

            var result = await _userManager.CreateAsync(appUser, model.Password);

            if (result.Succeeded)
            {
                // ---- OBSERVER DEVREYE GİRİYOR ----
                ObserverObjects observer = new ObserverObjects();      // Subject

                observer.RegisterObserver(new CreateWelcomeMessage());      // hoşgeldin
                observer.RegisterObserver(new CreateMagazineAnnouncement()); // dergi
                observer.RegisterObserver(new CreateDiscountCode());         // indirim

                observer.NotifyObserver(appUser);   // hepsine haber ver → DB + mail

                return RedirectToAction("Index", "Login");   // kayıt başarılı → giriş sayfasına
            }

            // Kayıt başarısızsa hataları göster
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }
    }
}