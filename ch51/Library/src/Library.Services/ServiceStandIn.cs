using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Library;

// Plays the service on the internet, for the demonstration: always the same answers, and problems on request.
public sealed class ServiceStandIn(TimeProvider clock, Dictionary<string, string> answers) : HttpMessageHandler
{
    private readonly long start = clock.GetTimestamp();
    private readonly List<string> log = [];

    public bool IsDown { get; set; }

    public int BusyAnswers { get; set; }                                      // so many of the next requests are refused

    // When which number was asked for, since the last time somebody has read the log.
    public string TakeLog()
    {
        string text = string.Join(", ", log);
        log.Clear();
        return text;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string isbn = request.RequestUri!.Query.Split('=', '&')[1];
        log.Add($"{clock.GetElapsedTime(start).TotalSeconds:0.0} s ..{isbn[^4..]}");
        await Task.Yield();
        if (IsDown)
        {
            throw new HttpRequestException(HttpRequestError.ConnectionError, "the service cannot be reached");
        }
        if (BusyAnswers > 0)
        {
            BusyAnswers--;
            var busy = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            busy.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(5));
            return busy;
        }
        string json = $$"""{"numFound":1,"docs":[{{answers.GetValueOrDefault(isbn)}}]}""";
        return new HttpResponseMessage { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }
}
