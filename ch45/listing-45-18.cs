#!/usr/bin/env dotnet
#:include LocalServer.cs
#:include BookServer.cs
// Listing 45.18: a class that speaks HTTP, so that the rest of the program does not have to
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

await using LocalServer server = BookServer.Start(new Book("978-0441013593", "Dune", "Frank Herbert", 1965));
using var http = new HttpClient { BaseAddress = server.Address };
var api = new BookApi(http);

var kim = new Book("978-0141183633", "Kim", "Rudyard Kipling", 1901);
foreach (Result<Book> result in new[]
{
    await api.FindAsync("978-0441013593"), await api.FindAsync("978-0000000000"), await api.FindAsync("a/../b?c"),
    await api.AddAsync(kim), await api.AddAsync(kim), await api.AddAsync(kim with { Title = "" }),
})
{
    Console.WriteLine(result switch
    {
        Book book => $"{book.Title} by {book.Author}",
        Problem(var message) => $"problem: {message}",
    });
}
Console.WriteLine($"all: {string.Join(", ", (await api.AllAsync()).Select(b => b.Title))}");

public record Problem(string Message);

public union Result<T>(T, Problem) where T : notnull;

// Expected refusals are a Problem. If the service cannot be reached or is broken, there is an exception
public sealed class BookApi(HttpClient http)
{
    public async Task<Book[]> AllAsync(CancellationToken token = default) =>
        await http.GetFromJsonAsync("books", BookJson.Default.BookArray, token) ?? [];

    public async Task<Result<Book>> FindAsync(string isbn, CancellationToken token = default)
    {
        using HttpResponseMessage response = await http.GetAsync($"books/{Uri.EscapeDataString(isbn)}", token);
        return await ReadAsync(response, token);
    }

    public async Task<Result<Book>> AddAsync(Book book, CancellationToken token = default)
    {
        using HttpResponseMessage response = await http.PostAsJsonAsync("books", book, BookJson.Default.Book, token);
        return await ReadAsync(response, token);
    }

    private static async Task<Result<Book>> ReadAsync(HttpResponseMessage response, CancellationToken token)
    {
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync(BookJson.Default.Book, token)
                ?? throw new JsonException("the service has answered with null");
        }
        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound or HttpStatusCode.Conflict)
        {
            return new Problem(await ReasonAsync(response, token));
        }
        response.EnsureSuccessStatusCode();                        // throws for everything else
        throw new InvalidOperationException();                     // never reached
    }

    // The reason in the answer, if there is one that we understand, and otherwise the status
    private static async Task<string> ReasonAsync(HttpResponseMessage response, CancellationToken token)
    {
        if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
        {
            try
            {
                ProblemDetails? details = await response.Content.ReadFromJsonAsync(BookJson.Default.ProblemDetails, token);
                if (details?.Detail is string detail)
                {
                    return detail;
                }
            }
            catch (JsonException)
            {
                // an error about an error: the status has to be enough
            }
        }
        return $"the service answers {(int)response.StatusCode} {response.ReasonPhrase}";
    }
}
