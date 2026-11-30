using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryPattern
{
    public class EmailNotification : INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"Email Notification: {message}");
        }
    }
}
