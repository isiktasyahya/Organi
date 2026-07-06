using Microsoft.AspNetCore.Identity;

namespace Ogranic.DataAccess.ObserverDessignPattern
{
    public class AppUser:IdentityUser<int>
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string City { get; set; }
        public string District { get; set; } // İlçe
    }
}
