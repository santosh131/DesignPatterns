using System;
using System.Collections.Generic;
using System.Text;

namespace Strategy
{
    public class StrategyService2 : IStrategyService2
    {
        public void Execute(string strategyType)
        {
            IStrategy strategy = StrategyFactory.CreateStrategy(strategyType);
            strategy.ExecuteStrategy();
        }
    }
}
