using System;
using System.Collections.Generic;

namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 5: Паттерн Observer (5 типов)
    public interface INotificationObserver
    {
        void Update(string message);
    }

    public class EmailObserver : INotificationObserver
    {
        public void Update(string message) => Console.WriteLine("[EMAIL] " + message);
    }

    public class SmsObserver : INotificationObserver
    {
        public void Update(string message) => Console.WriteLine("[SMS] " + message);
    }

    public class TelegramObserver : INotificationObserver
    {
        public void Update(string message) => Console.WriteLine("[TG] " + message);
    }

    public class NotificationService
    {
        private readonly List<INotificationObserver> _observers = new List<INotificationObserver>();

        public void Subscribe(INotificationObserver observer) => _observers.Add(observer);
        public void Unsubscribe(INotificationObserver observer) => _observers.Remove(observer);

        public void notify_all(string text)
        {
            foreach (var obs in _observers)
                obs.Update(text);
        }
    }
}
