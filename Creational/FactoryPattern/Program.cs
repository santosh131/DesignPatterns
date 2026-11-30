using FactoryPattern;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine("----------------Factory Pattern----------------");

var serviceProvider = new ServiceCollection()
    .AddTransient<EmailNotification>()
    .AddTransient<SMSNotification>()
    .AddTransient<MobileNotification>()
    .AddTransient<NotificationFactory>()
    .BuildServiceProvider();
var notficationFactory = serviceProvider.GetService<NotificationFactory>();
notficationFactory?.CreateNotification("email").SendNotification("Hello from Email");
notficationFactory?.CreateNotification("sms").SendNotification("Hello from SMS");
notficationFactory?.CreateNotification("mobile").SendNotification("Hello from Mobile");

Console.ReadLine();

//ILaptopCreator lc = new DellXpsConcreteCreator();
//ILaptop l = lc.GetLaptop("");
//Console.WriteLine("Selected laptop is " + l.GetName() + " with a  price of " + l.GetPrice());

//l = lc.GetLaptop("15");
//Console.WriteLine("Selected laptop is " + l.GetName() + " with a  price of " + l.GetPrice());

//lc = new DellGSeriesConcreteCreator();
//l = lc.GetLaptop("");
//Console.WriteLine("Selected laptop is " + l.GetName() + " with a  price of " + l.GetPrice());

//l = lc.GetLaptop("5");
//Console.WriteLine("Selected laptop is " + l.GetName() + " with a  price of " + l.GetPrice());

//lc = new DellVostroConcreteCreator();
//l = lc.GetLaptop("");
//Console.WriteLine("Selected laptop is " + l.GetName() + " with a  price of " + l.GetPrice());