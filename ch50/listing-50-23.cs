#:package Microsoft.Extensions.Configuration.Json@11.0.1
#:package Microsoft.Extensions.Configuration.EnvironmentVariables@11.0.1
#:package Microsoft.Extensions.Configuration.CommandLine@11.0.1
// Listing 50.23: four layers, and the last one wins
using Microsoft.Extensions.Configuration;

string environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";
IConfigurationRoot configuration = new ConfigurationBuilder()
    .SetBasePath(Path.GetFullPath("settings"))
    .AddJsonFile("appsettings.json")                                          // must exist
    .AddJsonFile($"appsettings.{environment}.json", optional: true)           // may be missing
    .AddEnvironmentVariables("READING_")                                      // only these, and without the prefix
    .AddCommandLine(args)
    .Build();

Console.WriteLine($"environment: {environment}");
Console.WriteLine(configuration.GetDebugView());
