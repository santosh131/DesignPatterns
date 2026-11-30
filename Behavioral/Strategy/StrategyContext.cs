using System;
using System.Collections.Generic;
using System.Text;

namespace Strategy
{
    public class StrategyContext
    {
        private IStrategy _strategy;

        public void SetStrategyContext(IStrategy strategy)
        {
            _strategy = strategy;
        }

        public void Execute()
        {
            _strategy?.ExecuteStrategy();
        }
    }
}
