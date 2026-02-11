using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace KT_11_Observer
{
    public class Customer : IObserver
    {
        private string _name;

        public Customer(string name)
        {
            _name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"Покупатель {_name} получил уведомление: {message}");
        }
    }

}
