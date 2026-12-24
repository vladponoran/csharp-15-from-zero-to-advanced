#!/usr/bin/env dotnet
#:package Microsoft.Extensions.Http@11.0.1
#:include LocalServer.cs
#:include RetryHandler.cs
// Listing 45.26: a class that receives its client, and handlers for all requests
using Microsoft.Extensions.DependencyInjection;

int requests = 0;
await using var server = new LocalServer(context => ++requests % 3 == 0
    ? context.SendAsync($"weather for {context.Request.Headers["X-Branch"]}: sunny")
    : context.SendAsync("busy", 503));

var services = new ServiceCollection();
services.AddTransient<BranchHandler>();
services.AddHttpClient<WeatherService>(client => client.BaseAddress = server.Address)
    .AddHttpMessageHandler(() => new RetryHandler(TimeProvider.System))
    .AddHttpMessageHandler<BranchHandler>()
    .AddHttpMessageHandler(() => new LimitHandler(TimeProvider.System, TimeSpan.FromSeconds(10)))
    .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { MaxConnectionsPerServer = 8 });

await using ServiceProvider provider = services.BuildServiceProvider();
WeatherService weather = provider.GetRequiredService<WeatherService>();
Console.WriteLine($"{await weather.TodayAsync()}, after {requests} requests");
Console.WriteLine($"another object each time: {!ReferenceEquals(weather, provider.GetRequiredService<WeatherService>())}");

// Knows nothing about addresses, repetitions or factories
sealed class WeatherService(HttpClient http)
{
    public Task<string> TodayAsync(CancellationToken token = default) => http.GetStringAsync("today", token);
}

sealed class BranchHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        request.Headers.Remove("X-Branch");                        // a repeated request comes by several times
        request.Headers.Add("X-Branch", "north");
        return base.SendAsync(request, token);
    }
}
