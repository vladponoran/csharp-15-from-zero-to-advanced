// Listing 49.19: the test decides when something happens
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class SearchBoxTests
{
    [Fact]
    public async Task Only_the_last_search_counts()
    {
        var answers = new Dictionary<string, TaskCompletionSource<string>> { ["du"] = new(), ["dune"] = new() };
        var box = new SearchBox(text => answers[text].Task);

        Task first = box.SearchAsync("du");
        Task second = box.SearchAsync("dune");
        Assert.Equal("searching...", box.Text);

        answers["dune"].SetResult("Dune (1965)");                  // the second answer comes first
        await second;
        answers["du"].SetResult("Du Contrat social (1762)");       // and the first one too late
        await first;

        Assert.Equal("Dune (1965)", box.Text);
    }

    [Fact(Timeout = 300)]
    public async Task A_test_that_would_never_end()
    {
        var box = new SearchBox(text => Task.Delay(-1, TestContext.Current.CancellationToken).ContinueWith(_ => "never"));
        await box.SearchAsync("dune");
    }
}

public class SearchBox(Func<string, Task<string>> ask)
{
    public string Text { get; private set; } = "";

    public async Task SearchAsync(string text)
    {
        Text = "searching...";
        Text = await ask(text);
    }
}
