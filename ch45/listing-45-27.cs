#!/usr/bin/env dotnet
#:package Microsoft.Extensions.Http.Resilience@11.1.0
#:include LocalServer.cs
// Listing 45.27: resilience from a package
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

var defaults = new HttpStandardResilienceOptions();
Console.WriteLine($"""
    at the same time:  {defaults.RateLimiter.DefaultRateLimiterOptions.PermitLimit}
    everything:        {defaults.TotalRequestTimeout.Timeout.TotalSeconds} s
    retries:           {defaults.Retry.MaxRetryAttempts}, {defaults.Retry.BackoffType}, from {defaults.Retry.Delay.TotalSeconds} s on, random part: {defaults.Retry.UseJitter}
    circuit breaker:   {defaults.CircuitBreaker.FailureRatio:P0} of at least {defaults.CircuitBreaker.MinimumThroughput} requests in {defaults.CircuitBreaker.SamplingDuration.TotalSeconds} s, then a break of {defaults.CircuitBreaker.BreakDuration.TotalSeconds} s
    one attempt:       {defaults.AttemptTimeout.Timeout.TotalSeconds} s
    """);

int requests = 0;
await using var server = new LocalServer(context => ++requests % 3 == 0 ? context.SendAsync("sunny") : context.SendAsync("busy", 503));

var services = new ServiceCollection();
services.AddHttpClient("weather", client => client.BaseAddress = server.Address)
    .AddStandardResilienceHandler(options => options.Retry.Delay = TimeSpan.FromMilliseconds(10));
services.AddHttpClient("careful", client => client.BaseAddress = server.Address)
    .AddStandardResilienceHandler(options =>
    {
        options.Retry.Delay = TimeSpan.FromMilliseconds(10);
        options.Retry.DisableForUnsafeHttpMethods();
    });
await using ServiceProvider provider = services.BuildServiceProvider();
IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

foreach (string name in new[] { "weather", "careful" })
{
    foreach (HttpMethod method in new[] { HttpMethod.Get, HttpMethod.Post })
    {
        requests = 0;
        using HttpClient client = factory.CreateClient(name);
        using HttpResponseMessage response = await client.SendAsync(new HttpRequestMessage(method, "today"));
        Console.WriteLine($"{name}, {method,-4} {(int)response.StatusCode} after {requests} request(s)");
    }
}
