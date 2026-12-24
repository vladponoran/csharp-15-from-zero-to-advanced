using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Library;

// What the service knows about a book. Everything but the title can be missing.
public sealed record BookInfo(string Title, string? Author, int? Year, int? Pages);

public sealed record UnknownBook;

public sealed record NoAnswer(string Reason);

// Three different things, for which a caller has to do three different things.
public union Lookup(BookInfo, UnknownBook, NoAnswer);

// Asks Open Library, a free catalog that is written by volunteers, which book has a certain ISBN.
public sealed class TitleService(HttpClient http)
{
    // The network is a parameter, so that a program without a network can put something else in its place.
    public static TitleService Create(HttpMessageHandler network, TimeProvider clock)
    {
        var chain = new RetryHandler(clock)
        {
            InnerHandler = new PoliteHandler(clock, TimeSpan.FromSeconds(1))
            {
                InnerHandler = new LimitHandler(clock, TimeSpan.FromSeconds(10)) { InnerHandler = network },
            },
        };
        var http = new HttpClient(chain)
        {
            BaseAddress = new Uri("https://openlibrary.org/"),
            Timeout = TimeSpan.FromMinutes(3),                                // for all the attempts and pauses together
            MaxResponseContentBufferSize = 1_000_000,
        };
        http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("LibraryExample", "1.0"));
        return new TitleService(http);
    }

    // The key has the form that Isbn.Parse returns. Only a cancellation by the caller is an exception.
    public async Task<Lookup> FindAsync(string isbn, CancellationToken token = default)
    {
        string address = $"search.json?isbn={isbn.Replace("-", "")}&fields=title,author_name,first_publish_year,number_of_pages_median&limit=1";
        try
        {
            SearchAnswer? answer = await http.GetFromJsonAsync(address, OpenLibraryJson.Default.SearchAnswer, token);
            return answer switch
            {
                { Docs: [{ Title: string title } found, ..] } when !string.IsNullOrWhiteSpace(title) =>
                    new BookInfo(title.Trim(), found.AuthorName is [var first, ..] ? first : null, found.FirstPublishYear, found.NumberOfPagesMedian),
                { Docs: not null } => new UnknownBook(),
                _ => new NoAnswer("the answer has an unknown form"),
            };
        }
        catch (HttpRequestException e)
        {
            return new NoAnswer(e.StatusCode is null ? e.Message : $"the service answers {(int)e.StatusCode}");
        }
        catch (IOException)
        {
            return new NoAnswer("the connection broke off in the middle of the answer");
        }
        catch (Exception e) when (e is JsonException || e is InvalidOperationException { InnerException: ArgumentException })      // or an unknown character set
        {
            return new NoAnswer("the answer cannot be read");
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            return new NoAnswer("the service is too slow");
        }
    }
}

// The part of the answer that we need, in the form of the service. Nobody outside of this file sees it.
internal sealed record SearchAnswer(FoundBook?[]? Docs);

internal sealed record FoundBook(string? Title, string[]? AuthorName, int? FirstPublishYear, int? NumberOfPagesMedian);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(SearchAnswer))]
internal sealed partial class OpenLibraryJson : JsonSerializerContext;
