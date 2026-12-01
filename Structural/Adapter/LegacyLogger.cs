using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    public class LegacyLogger
    {
        public void LogInformation(string message)
        {
            Console.WriteLine($"LegacyLogger: {message}");
        }
    }
}
