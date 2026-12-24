using System.Net;
using Lectern.Services;
using Microsoft.Extensions.Time.Testing;
using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class OpenLibraryTests
{
    private const string Dune = """{"docs":[{"title":"Dune","author_name":["Frank Herbert"],"first_publish_year":1965,"number_of_pages_median":604}]}""";

    private readonly FakeTimeProvider clock = new();

    [Fact]
    public async Task A_complete_answer_is_a_book()
    {
        var network = new Network(Dune);
        Lookup answer = await Create(network).FindAsync(DuneNumber, TestContext.Current.CancellationToken);
        Assert.Equal(new Book(DuneNumber, "Dune", 1965, "Frank Herbert", 604), answer.Value);
        Assert.StartsWith("https://books.example/search.json?isbn=9780441013593&", Assert.Single(network.Asked));
    }

    [Theory]
    [InlineData("""{"docs":[{"title":"Dune","author_name":["Frank Herbert"]}]}""", "Incomplete { Name = Dune, Year = , Author = Frank Herbert, Pages =  }")]
    [InlineData("""{"docs":[{"title":" Good\nOmens ","author_name":["Terry Pratchett","Neil Gaiman"]}]}""", "Incomplete { Name = Good Omens, Year = , Author = Terry Pratchett, Neil Gaiman, Pages =  }")]
    [InlineData("""{"docs":[{"title":"Dune","author_name":[null," "],"first_publish_year":0,"number_of_pages_median":-1}]}""", "Incomplete { Name = Dune, Year = , Author = , Pages =  }")]
    [InlineData("""{"docs":[]}""", "NotKnown { }")]
    [InlineData("""{"docs":[null]}""", "NotKnown { }")]
    [InlineData("""{"docs":[{"title":"  "}]}""", "NotKnown { }")]
    [InlineData("{}", "NoAnswer { Reason = the answer has an unknown form }")]
    [InlineData("null", "NoAnswer { Reason = the answer has an unknown form }")]
    [InlineData("<html>", "NoAnswer { Reason = the answer cannot be read }")]
    public async Task Everything_can_be_missing(string content, string expected) =>
        Assert.Equal(expected, (await Create(new Network(content)).FindAsync(DuneNumber, TestContext.Current.CancellationToken)).Value!.ToString());

    [Theory]
    [InlineData("2000000000015")]                                               // a game with a number of our own
    [InlineData("9790260000438")]                                               // printed music
    public async Task Nobody_is_asked_for_something_that_is_not_a_book(string number)
    {
        var network = new Network(Dune);
        Assert.IsType<NotKnown>((await Create(network).FindAsync((Ean)Ean.Parse(number).Value!, TestContext.Current.CancellationToken)).Value);
        Assert.Empty(network.Asked);
    }

    [Fact]
    public async Task A_busy_service_is_asked_again()
    {
        var network = new Network(Dune) { Busy = 2 };
        Assert.IsType<Book>((await FinishAsync(Create(network).FindAsync(DuneNumber, TestContext.Current.CancellationToken))).Value);
        Assert.Equal(3, network.Asked.Count);
    }

    [Fact]
    public async Task A_service_that_stays_busy_is_no_answer()
    {
        var network = new Network(Dune) { Busy = int.MaxValue };
        Lookup answer = await FinishAsync(Create(network).FindAsync(DuneNumber, TestContext.Current.CancellationToken));
        Assert.Equal(new NoAnswer("the service answers 503"), answer.Value);
    }

    [Fact]
    public async Task Who_does_not_want_to_wait_gets_an_exception()
    {
        using var stop = new CancellationTokenSource();
        Task<Lookup> question = Create(new Network(Dune) { Busy = int.MaxValue }).FindAsync(DuneNumber, stop.Token);
        await stop.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => question);
    }

    private OpenLibrary Create(Network network) => OpenLibrary.Create(network, clock, new Uri("https://books.example/"), TimeSpan.FromSeconds(1));

    // Lets the pauses pass in no time. The short real pause gives the program the chance to begin the next one (45.5).
    private async Task<Lookup> FinishAsync(Task<Lookup> question)
    {
        while (!question.IsCompleted)
        {
            clock.Advance(TimeSpan.FromSeconds(1));
            await Task.Delay(1, TestContext.Current.CancellationToken);
        }
        return await question;
    }

    private sealed class Network(string content) : HttpMessageHandler
    {
        public List<string> Asked { get; } = [];
        public int Busy { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Yield();
            Asked.Add(request.RequestUri!.AbsoluteUri);
            return Asked.Count <= Busy
                ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(content) };
        }
    }
}
