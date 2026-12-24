#!/usr/bin/env dotnet
#:package Microsoft.Extensions.Http.Resilience@11.1.0
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
#:include LocalServer.cs
// Listing 45.28: a circuit breaker leaves a sick service alone
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Time.Testing;
using Polly;
using Polly.CircuitBreaker;

int requests = 0;
bool healthy = false;
await using var server = new LocalServer(context =>
{
    requests++;
    return healthy ? context.SendAsync("sunny") : context.SendAsync("out of order", 500);
});

var clock = new FakeTimeProvider();
var services = new ServiceCollection();
services.AddHttpClient("weather", client => client.BaseAddress = server.Address)
    .AddResilienceHandler("breaker", builder =>
    {
        builder.TimeProvider = clock;
        builder.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            MinimumThroughput = 4,
            FailureRatio = 0.5,
            SamplingDuration = TimeSpan.FromSeconds(30),
            BreakDuration = TimeSpan.FromSeconds(10),
        });
    });
await using ServiceProvider provider = services.BuildServiceProvider();
using HttpClient client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("weather");

await AskAsync(6, "the service is ill");
clock.Advance(TimeSpan.FromSeconds(11));
await AskAsync(3, "11 seconds later, still ill");
healthy = true;
clock.Advance(TimeSpan.FromSeconds(11));
await AskAsync(3, "another 11 seconds later, healthy");

async Task AskAsync(int times, string when)
{
    var results = new List<string>();
    requests = 0;
    for (int i = 0; i < times; i++)
    {
        clock.Advance(TimeSpan.FromMilliseconds(100));
        try
        {
            using HttpResponseMessage response = await client.GetAsync("today");
            results.Add($"{(int)response.StatusCode}");
        }
        catch (BrokenCircuitException)
        {
            results.Add("not asked");
        }
    }
    Console.WriteLine($"{when}: {string.Join(", ", results)}; the service has seen {requests} request(s)");
}
