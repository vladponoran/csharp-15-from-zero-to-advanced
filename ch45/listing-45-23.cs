#!/usr/bin/env dotnet
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
#:include RetryHandler.cs
// Listing 45.23: trying again, with growing pauses
using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Time.Testing;

await PlayAsync("fails twice", HttpMethod.Get, _ => new(HttpStatusCode.ServiceUnavailable), _ => throw new HttpRequestException("no connection"), Ok);
await PlayAsync("always fails", HttpMethod.Get, _ => new(HttpStatusCode.InternalServerError));
await PlayAsync("too many requests", HttpMethod.Get, _ => Busy(new RetryConditionHeaderValue(TimeSpan.FromSeconds(10))), Ok);
await PlayAsync("until a moment", HttpMethod.Get, clock => Busy(new RetryConditionHeaderValue(clock.GetUtcNow().AddSeconds(5))), Ok);
await PlayAsync("come back tomorrow", HttpMethod.Get, _ => Busy(new RetryConditionHeaderValue(TimeSpan.FromDays(1))), Ok);
await PlayAsync("a silent service", HttpMethod.Get, null, Ok);
await PlayAsync("a wrong certificate", HttpMethod.Get, _ => throw new HttpRequestException(HttpRequestError.SecureConnectionError), Ok);
await PlayAsync("not found", HttpMethod.Get, _ => new(HttpStatusCode.NotFound));
await PlayAsync("a POST", HttpMethod.Post, _ => new(HttpStatusCode.ServiceUnavailable), Ok);

static HttpResponseMessage Ok(TimeProvider clock) => new(HttpStatusCode.OK);

static HttpResponseMessage Busy(RetryConditionHeaderValue when)
{
    var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
    response.Headers.RetryAfter = when;
    return response;
}

// Plays the answers one after the other, the last one again and again, and prints when each request came. For null, there is no answer
static async Task PlayAsync(string name, HttpMethod method, params Func<TimeProvider, HttpResponseMessage>?[] answers)
{
    var clock = new FakeTimeProvider();
    var service = new ScriptedHandler(clock, answers);
    var limited = new LimitHandler(clock, TimeSpan.FromSeconds(10)) { InnerHandler = service };
    using var client = new HttpClient(new RetryHandler(clock, random: () => 1) { InnerHandler = limited });
    Task<HttpResponseMessage> sending = client.SendAsync(new HttpRequestMessage(method, "http://service.example/"));
    while (!sending.IsCompleted)
    {
        clock.Advance(TimeSpan.FromSeconds(1));                    // seconds pass in an instant
        await Task.Delay(50);                                      // and whoever has waited for this moment gets a chance to act
    }
    string result;
    try
    {
        using HttpResponseMessage response = await sending;
        result = $"{(int)response.StatusCode}";
    }
    catch (HttpRequestException e)
    {
        result = $"{e.HttpRequestError}";
    }
    Console.WriteLine($"{name,-19} {result} after requests at {string.Join(", ", service.Seconds)} s");
}

sealed class ScriptedHandler(TimeProvider clock, Func<TimeProvider, HttpResponseMessage>?[] answers) : HttpMessageHandler
{
    private readonly DateTimeOffset start = clock.GetUtcNow();

    public List<double> Seconds { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        Seconds.Add((clock.GetUtcNow() - start).TotalSeconds);
        Func<TimeProvider, HttpResponseMessage>? answer = answers[Math.Min(Seconds.Count, answers.Length) - 1];
        if (answer is null)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
        }
        return answer!(clock);
    }
}
