// Listing 49.12: something expensive that several tests share
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class SearchTests(WordIndex index) : IClassFixture<WordIndex>
{
    [Fact]
    public void Finds_a_word() => Assert.Equal([0, 2], index.Find("Sea"));

    [Fact]
    public void Ignores_the_case() => Assert.Equal(index.Find("Sea"), index.Find("SEA"));

    [Fact]
    public void An_unknown_word_has_no_places() => Assert.Empty(index.Find("mountain"));
}

// Created once, before the first test of the class, and closed after the last one
public sealed class WordIndex : IDisposable
{
    private readonly ILookup<string, int> places;

    public WordIndex()
    {
        Console.WriteLine("building the index");
        string[] titles = ["The Old Man and the Sea", "Emma", "The Sea"];
        places = titles.SelectMany((title, i) => title.Split(' ').Select(word => (Word: word, Place: i)))
                       .ToLookup(pair => pair.Word, pair => pair.Place, StringComparer.OrdinalIgnoreCase);
    }

    public IEnumerable<int> Find(string word) => places[word];

    public void Dispose() => Console.WriteLine("closing the index");
}
