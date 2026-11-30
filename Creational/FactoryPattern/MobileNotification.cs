using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryPattern
{
    public class MobileNotification : INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"Mobile Notification: {message}");
        }
    }
}
