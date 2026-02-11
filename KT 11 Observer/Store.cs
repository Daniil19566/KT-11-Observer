using System;
using System.Collections.Generic;
using System.Text;

namespace KT_11_Observer
{
    public class Store
    {
        private List<IObserver> _observers = new List<IObserver>();
        private bool _isProductAvailable;

        // Подписка
        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        // Отписка
        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        // Метод для изменения состояния товара
        public void SetProductAvailability(bool isAvailable)
        {
            _isProductAvailable = isAvailable;
            Notify();
        }

        // Оповещение всех подписчиков
        private void Notify()
        {
            string message = _isProductAvailable ? "Товар есть в наличии!" : "Товара нет на складе.";
            foreach (var observer in _observers)
            {
                observer.Update(message);
            }
        }
    }


}
