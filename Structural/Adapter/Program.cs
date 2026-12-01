using Adapter;

Console.WriteLine("Adapter pattern");

ICustomLogger customLogger = new LegacyAdapter(new LegacyLogger());
customLogger.Log("This is a log message using the adapter pattern.");