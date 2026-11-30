using System;
using System.Collections.Generic;
using System.Text;

namespace Strategy
{
    public class StrategyFactory
    {
        public static IStrategy CreateStrategy(string strategyType)
        {
            return strategyType switch
            {
                "A" => new StrategyA(),
                "B" => new StrategyB(),
                "C" => new StrategyC(),
                _ => throw new ArgumentException("Invalid strategy type")
            };
        }
    }
}
