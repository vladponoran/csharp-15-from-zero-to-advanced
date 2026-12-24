// Listing 49.25: the network as a test double
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Net;
using Xunit;

public class WeatherTests
{
    private readonly List<string> requests = [];

    private WeatherService Service(Func<HttpResponseMessage> answer) =>
        new(new HttpClient(new StubHandler(request =>
        {
            requests.Add($"{request.Method} {request.RequestUri!.AbsoluteUri}");
            return answer();
        })) { BaseAddress = new Uri("https://weather.example/") });

    [Fact]
    public async Task Asks_the_right_address()
    {
        WeatherService service = Service(() => new HttpResponseMessage { Content = new StringContent("sunny") });

        Assert.Equal("sunny", await service.TodayAsync("Bucharest & Ilfov"));

        Assert.Equal("GET https://weather.example/today?town=Bucharest%20%26%20Ilfov", Assert.Single(requests));
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "unknown")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "no answer")]
    [InlineData(HttpStatusCode.Unauthorized, "no answer")]
    public async Task Answers_without_weather(HttpStatusCode status, string expected) =>
        Assert.Equal(expected, await Service(() => new HttpResponseMessage(status)).TodayAsync("Atlantis"));

    public static IEnumerable<TheoryDataRow<Exception>> Failures =>
    [
        new(new HttpRequestException(HttpRequestError.ConnectionError)) { Label = "no connection" },
        new(new TaskCanceledException("", new TimeoutException())) { Label = "too slow" },
    ];

    [Theory]
    [MemberData(nameof(Failures), DisableDiscoveryEnumeration = true)]
    public async Task No_answer_at_all(Exception failure) =>
        Assert.Equal("no answer", await Service(() => throw failure).TodayAsync("Cluj"));
}

public sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> answer) : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        await Task.Yield();                                            // like a network: the caller has to wait
        return answer(request);
    }
}

public sealed class WeatherService(HttpClient http)
{
    public async Task<string> TodayAsync(string town)
    {
        try
        {
            using HttpResponseMessage response = await http.GetAsync($"today?town={Uri.EscapeDataString(town)}");
            return response.StatusCode == HttpStatusCode.NotFound
                ? "unknown"
                : await response.EnsureSuccessStatusCode().Content.ReadAsStringAsync();
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException { InnerException: TimeoutException })
        {
            return "no answer";
        }
    }
}
