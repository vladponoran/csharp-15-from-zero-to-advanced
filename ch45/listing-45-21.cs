// Listing 45.21: a real service on the internet: which book has this ISBN?
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

Console.OutputEncoding = Encoding.UTF8;
using var client = new HttpClient { BaseAddress = new Uri("https://openlibrary.org/"), Timeout = TimeSpan.FromSeconds(20) };
client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("HttpClientExample", "1.0"));

foreach (string isbn in new[] { "9780441013593", "9780141183633", "9789919999926" })
{
    try
    {
        // Only the fields that are needed, and only the best answer
        SearchAnswer? answer = await client.GetFromJsonAsync(
            $"search.json?isbn={isbn}&fields=title,author_name,first_publish_year,number_of_pages_median&limit=1", Json.Default.SearchAnswer);
        Console.WriteLine(answer?.Docs is [var found, ..]
            ? $"{isbn}: {found.Title} by {string.Join(", ", found.AuthorName ?? ["?"])}, {found.FirstPublishYear}, about {found.NumberOfPagesMedian} pages"
            : $"{isbn}: not known");
    }
    catch (Exception e) when (e is HttpRequestException or IOException or TaskCanceledException or JsonException)
    {
        Console.WriteLine($"{isbn}: no answer ({e.Message})");
    }
    await Task.Delay(1100);                                        // the service asks for at most one request per second
}

record SearchAnswer(FoundBook[]? Docs);

// Everything can be missing: these data were typed in by thousands of volunteers
record FoundBook(string? Title, string[]? AuthorName, int? FirstPublishYear, int? NumberOfPagesMedian);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(SearchAnswer))]
partial class Json : JsonSerializerContext;
