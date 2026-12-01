using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    public class LegacyAdapter : ICustomLogger
    {
        private readonly LegacyLogger _legacyLogger;

        public LegacyAdapter(LegacyLogger legacyLogger)
        {
            _legacyLogger = legacyLogger;
        }

        public void Log(string message)
        {
            Console.WriteLine($"LegacyAdapter: {message}");
            _legacyLogger.LogInformation(message);
        }
    }
}
