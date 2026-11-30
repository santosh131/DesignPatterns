using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryPattern
{
    public interface INotification
    {
        public void SendNotification(string message);
    }
}
