#:package Microsoft.Extensions.Configuration.EnvironmentVariables@11.0.1
// Listing 50.27: a token that does not show itself
using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;

// Normally, somebody else does this outside of the program. The value is valid only for this process, and it is not a real one
Environment.SetEnvironmentVariable("READING_Service__Token", "not-a-real-token");
IConfigurationRoot configuration = new ConfigurationBuilder().AddEnvironmentVariables("READING_").Build();

string token = configuration["Service:Token"]
    ?? throw new InvalidOperationException("The token of the service is missing. Set the environment variable READING_Service__Token.");

Console.WriteLine($"careless: {new CarelessSettings("https://titles.example.com/", token)}");
var settings = new ServiceSettings("https://titles.example.com/", new Secret(token));
Console.WriteLine($"careful:  {settings}");

using var request = new HttpRequestMessage(HttpMethod.Get, settings.Address);
request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.Token.Reveal());      // the one place that needs it
Console.WriteLine($"the header has {request.Headers.Authorization.Parameter!.Length} characters");

Console.Write(configuration.GetDebugView());
Console.Write(configuration.GetDebugView(entry => entry.Key.Contains("Token", StringComparison.OrdinalIgnoreCase) ? "(hidden)" : entry.Value ?? ""));

public sealed record CarelessSettings(string Address, string Token);

public sealed record ServiceSettings(string Address, Secret Token);

public sealed class Secret(string value)
{
    public string Reveal() => value;                                          // easy to find in the source code
    public override string ToString() => "(hidden)";
}
