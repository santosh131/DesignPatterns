using System;
using System.Collections.Generic;
using System.Text;

namespace Pipeline
{
    public class PipelineStep2 : IPipelineStep
    {
        public void Execute()
        {
            Console.WriteLine("Pipeline Step 2 executed.");
        }
    }
}
