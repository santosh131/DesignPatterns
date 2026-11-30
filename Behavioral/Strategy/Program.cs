using Microsoft.Extensions.DependencyInjection;
using Strategy;

var serviceProvider = new ServiceCollection()
    .AddTransient<StrategyA>()
    .AddTransient<StrategyB>()
    .AddTransient<StrategyC>()
    .AddSingleton<Func<string, IStrategy>>(sp => key =>
    {
        return key switch
        {
            "A" => sp.GetRequiredService<StrategyA>(),
            "B" => sp.GetRequiredService<StrategyB>(),
            "C" => sp.GetRequiredService<StrategyC>(),
            _ => throw new ArgumentException($"Invalid strategy key: {key}")
        };

    })
    .AddScoped<StrategyContextOrService>()
    .AddScoped<StrategyContext>()
    .AddScoped<StrategyService>()
    .AddTransient<StrategyService2>()
    .AddTransient<IStrategyService2>(x => new StrategyDecorator(x.GetRequiredService<StrategyService2>()))
    .BuildServiceProvider();


Console.WriteLine("-----------------Strategy Pattern-----------------");
var serviceContext = serviceProvider.GetService<StrategyContext>();
serviceContext?.SetStrategyContext(serviceProvider.GetService<StrategyA>());
serviceContext?.Execute();

Console.WriteLine("-----------------Strategy Pattern implementation 2-----------------");
var strategyContextOrService = serviceProvider.GetService<StrategyContextOrService>();
strategyContextOrService?.Execute("A");
strategyContextOrService?.Execute("B");
strategyContextOrService?.Execute("C");


Console.WriteLine("-----------------Strategy Pattern with Factory Pattern-----------------");
var strategy = serviceProvider.GetService<StrategyService>();
strategy?.Execute("A");
strategy?.Execute("B");


Console.WriteLine("-----------------Strategy Pattern with Factory & Decorator Pattern-----------------");
var strategy2 = serviceProvider.GetService<IStrategyService2>();
strategy2?.Execute("A");
strategy2?.Execute("B");

Console.ReadLine();
