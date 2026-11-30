using System;
using System.Collections.Generic;
using System.Text;

namespace Strategy
{
    public class StrategyDecorator : IStrategyService2
    {
        private readonly IStrategyService2 _strategyService2;

        public StrategyDecorator(IStrategyService2 strategyService2)
        {
            _strategyService2 = strategyService2;
        }

        public void Execute(string strategyType)
        {
            Console.WriteLine("Before executing strategy - example logging");
            _strategyService2.Execute(strategyType);
        }
    }
}
