using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lectern.Services;

// Asks Open Library, a free catalog that is written by volunteers, which book has a certain number.
public sealed class OpenLibrary(HttpClient http) : ITitleSource
{
    // The network, the clock and the address come from outside. A test puts something else in their place.
    public static OpenLibrary Create(HttpMessageHandler network, TimeProvider clock, Uri address, TimeSpan distance)
    {
        var chain = new RetryHandler(clock)
        {
            InnerHandler = new PoliteHandler(clock, distance)
            {
                InnerHandler = new LimitHandler(clock, TimeSpan.FromSeconds(10)) { InnerHandler = network },
            },
        };
        var http = new HttpClient(chain)
        {
            BaseAddress = address,
            Timeout = TimeSpan.FromMinutes(3),                                  // for all the attempts and pauses together
            MaxResponseContentBufferSize = 1_000_000,
        };
        http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("LecternExample", "1.0"));
        return new OpenLibrary(http);
    }

    // Every failure is an answer. Only a cancellation by the caller is an exception.
    public async Task<Lookup> FindAsync(Ean ean, CancellationToken token)
    {
        if (ean.Digits is not (['9', '7', '8', ..] or ['9', '7', '9', not '0', ..]))
        {
            return new NotKnown();                                              // a game, printed music, or a number of our own: not an ISBN
        }
        string address = $"search.json?isbn={ean.Digits}&fields=title,author_name,first_publish_year,number_of_pages_median&limit=1";
        try
        {
            SearchAnswer? answer = await http.GetFromJsonAsync(address, OpenLibraryJson.Default.SearchAnswer, token);
            return answer switch
            {
                { Docs: [var found, ..] } when Clean(found?.Title) is string name => Complete(ean, name, found!),
                { Docs: not null } => new NotKnown(),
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

    // A Book has all its values. If one of them is missing, it is not a Book yet, and nobody invents the rest.
    private static Lookup Complete(Ean ean, string name, FoundBook found)
    {
        string? author = Clean(string.Join(", ", (found.AuthorName ?? []).Select(Clean).OfType<string>()));      // as on the cover, also if there are two
        int? year = found.FirstPublishYear is > 0 ? found.FirstPublishYear : null;
        int? pages = found.NumberOfPagesMedian is > 0 ? found.NumberOfPagesMedian : null;
        return (year, author, pages) is (int y, string a, int p) ? new Book(ean, name, y, a, p) : new Incomplete(name, year, author, pages);
    }

    // A text that a stranger has typed: without line breaks and other control characters, and null if nothing is left.
    private static string? Clean(string? text)
    {
        string[] words = string.Concat((text ?? "").Select(c => char.IsControl(c) ? ' ' : c)).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words is [] ? null : string.Join(' ', words);
    }
}

// The part of the answer that we need, in the form of the service. Everything can be missing.
internal sealed record SearchAnswer(FoundBook?[]? Docs);

internal sealed record FoundBook(string? Title, string?[]? AuthorName, int? FirstPublishYear, int? NumberOfPagesMedian);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(SearchAnswer))]
internal sealed partial class OpenLibraryJson : JsonSerializerContext;
