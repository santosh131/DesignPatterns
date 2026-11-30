using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryPattern
{
    public class NotificationFactory 
    {
        public INotification CreateNotification(string type)
        {
            switch (type.ToLower())
            {
                case "email":
                    return new EmailNotification();
                case "sms":
                    return new SMSNotification();
                case "mobile":
                    return new MobileNotification();
                default:
                    throw new ArgumentException("Invalid notification type");
            }
        }
    }
}
