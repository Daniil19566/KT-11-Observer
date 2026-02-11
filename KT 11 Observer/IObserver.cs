using System;
using System.Collections.Generic;
using System.Text;

namespace KT_11_Observer
{
    public interface IObserver
    {
        void  Update(string message);
            
    }
}
