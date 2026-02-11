using System;
using System.Collections.Generic;
using System.Text;

namespace KT_11_Observer
{
    public class Supplier : IObserver
    {
        private string _name;

        public Supplier(string name)
        {
            _name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"Поставщик {_name} получил уведомление: {message}");
            if (message == "Товара нет на складе.")
            {
                Console.WriteLine($"Поставщик {_name} готовится к поставке товара.");
            }
        }
    }

}
