using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    public interface ICustomLogger
    {
        public void Log(string message);
    }
}
