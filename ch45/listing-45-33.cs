// Listing 45.33: tests without a network
using System.Net;

await TestAsync("asks the right address", async () =>
{
    var service = new StubHandler(_ => Text("sunny"));
    string answer = await Weather(service).TodayAsync("Bucharest & Ilfov");
    Check("sunny", answer);
    Check("GET https://weather.example/today?town=Bucharest%20%26%20Ilfov", service.Requests.Single());
});
await TestAsync("an unknown town", async () =>
    Check("unknown", await Weather(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound))).TodayAsync("Atlantis")));
await TestAsync("no network", async () =>
    Check("no answer", await Weather(new StubHandler(_ => throw new HttpRequestException(HttpRequestError.ConnectionError))).TodayAsync("Cluj")));
await TestAsync("a slow service", async () =>
    Check("no answer", await Weather(new StubHandler(_ => throw new TaskCanceledException("", new TimeoutException()))).TodayAsync("Cluj")));

static WeatherService Weather(HttpMessageHandler handler) => new(new HttpClient(handler) { BaseAddress = new Uri("https://weather.example/") });

static HttpResponseMessage Text(string text) => new(HttpStatusCode.OK) { Content = new StringContent(text) };

static void Check(string expected, string actual)
{
    if (expected != actual)
    {
        throw new InvalidOperationException($"expected '{expected}', and got '{actual}'");
    }
}

static async Task TestAsync(string name, Func<Task> test)
{
    try
    {
        await test();
        Console.WriteLine($"passed  {name}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"FAILED  {name}: {e.Message}");
    }
}

sealed class WeatherService(HttpClient http)
{
    public async Task<string> TodayAsync(string town)
    {
        try
        {
            using HttpResponseMessage response = await http.GetAsync($"today?town={town}");
            return response.StatusCode == HttpStatusCode.NotFound
                ? "unknown"
                : await response.EnsureSuccessStatusCode().Content.ReadAsStringAsync();
        }
        catch (Exception e) when (e is HttpRequestException || e.InnerException is TimeoutException)
        {
            return "no answer";
        }
    }
}

// Answers without a network, and remembers what was asked
sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> answer) : HttpMessageHandler
{
    public List<string> Requests { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        Requests.Add($"{request.Method} {request.RequestUri!.AbsoluteUri}");
        await Task.Yield();                                        // a real answer never comes at once either
        return answer(request);
    }
}
