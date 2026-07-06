using Ogranic.DataAccess.ObserverDessignPattern;
using System;

namespace Ogranic.ObserverPattern
{
    public class ObserverObjects
    {
        private readonly List<IObserver> _observers;   

        public ObserverObjects()
        {
            _observers = new List<IObserver>();          
        }

        public void RegisterObserver(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void RemveObserver(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObserver(AppUser appUser)
        {
            _observers.ForEach(x =>
            {
                x.CreateNewUser(appUser);
            });
        }



    }
}