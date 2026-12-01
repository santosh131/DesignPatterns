using System;
using System.Collections.Generic;
using System.Text;

namespace Pipeline
{
    internal class PipelineStep1 :IPipelineStep
    {
        public void Execute()
        {
            Console.WriteLine("Pipeline Step 1 executed.");
        }
    }
}
