using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryPattern
{
    public class SMSNotification : INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"SMS Notification: {message}");
        }
    }
}
