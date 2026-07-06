using Ogranic.DataAccess.ObserverDessignPattern;
using Ogranic.Entities;   
namespace Ogranic.ObserverPattern
{
    public interface IObserver
    {
        void CreateNewUser(AppUser appUser);
    }
}