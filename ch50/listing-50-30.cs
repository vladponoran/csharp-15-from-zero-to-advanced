#:package Microsoft.Extensions.Logging.Console@11.0.1
#:package Microsoft.Extensions.Configuration.Json@11.0.1
// Listing 50.30: the settings decide who may speak
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

string json = """
    {
      "Logging": {
        "LogLevel": {
          "Default": "Information",
          "Reading": "Warning",
          "Reading.Orders": "Debug",
          "System.Net.Http": "None"
        }
      }
    }
    """;
IConfiguration configuration = new ConfigurationBuilder().AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(json))).Build();
using ILoggerFactory factory = LoggerFactory.Create(builder => builder
    .AddConfiguration(configuration.GetSection("Logging"))
    .AddSimpleConsole());

LogLevel[] levels = [LogLevel.Debug, LogLevel.Information, LogLevel.Warning, LogLevel.Error];
Console.WriteLine($"{"",-22} {string.Join(" ", levels)}");
foreach (string category in (string[])["Shop", "Reading", "Reading.Desk", "Reading.Orders", "Reading.Orders.Mail", "ReadingRoom", "System.Net.Http"])
{
    ILogger logger = factory.CreateLogger(category);
    Console.WriteLine($"{category,-22} {string.Join(" ", levels.Select(level => (logger.IsEnabled(level) ? "yes" : "-").PadRight(level.ToString().Length)))}".TrimEnd());
}
