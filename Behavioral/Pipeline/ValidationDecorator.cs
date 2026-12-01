using System;
using System.Collections.Generic;
using System.Text;

namespace Pipeline
{
    public class ValidationDecorator : IPipelineDecorator
    {
        private readonly IPipelineStep _pipelineStep;

        public ValidationDecorator(IPipelineStep pipelineStep)
        {
            _pipelineStep = pipelineStep;
        }
        public void Execute()
        {
            Console.WriteLine("ValidationDecorator: Before executing the step.");
            _pipelineStep.Execute();
        }
    }
}
