using System;
using System.Collections.Generic;
using System.Text;

namespace Pipeline
{
    public interface IPipelineStep
    {
        public void Execute();
    }
}
