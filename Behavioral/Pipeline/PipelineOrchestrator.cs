using System;
using System.Collections.Generic;
using System.Text;

namespace Pipeline
{
    public class PipelineOrchestrator
    {
        List<IPipelineStep> _steps = new List<IPipelineStep>();

        public PipelineOrchestrator AddStep(IPipelineStep step)
        {
            _steps.Add(step);
            return this;
        }

        public void Execute()
        {
            foreach (var step in _steps)
            {
                step.Execute();
            }
        }
    }
}
