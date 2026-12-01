using System;
using System.Collections.Generic;
using System.Text;

namespace Pipeline
{
    public class LoggingDecorator : IPipelineDecorator
    {
        private readonly IPipelineStep _pipelineStep;

        public LoggingDecorator(IPipelineStep pipelineStep)
        {
            _pipelineStep = pipelineStep;
        }

        public void Execute()
        {
            Console.WriteLine("LoggingDecorator: Before executing the step.");
            _pipelineStep.Execute();
        }
    }
}
