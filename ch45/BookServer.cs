// BookServer.cs: a service with an API for books, for the listings of Chapter 45
using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

public record Book(string Isbn, string Title, string Author, int Year);

// An error as an object: the usual form, described in RFC 9457
public record ProblemDetails(string? Title, int? Status, string? Detail);

public static class BookServer
{
    //  GET    /books          all books             200
    //  GET    /books/{isbn}   one book              200, 404
    //  POST   /books          a new book            201 with its address, 400, 409
    //  PUT    /books/{isbn}   changes a book        204, 400, 404
    //  DELETE /books/{isbn}   removes a book        204, 404
    public static LocalServer Start(params IEnumerable<Book> content)
    {
        var books = new ConcurrentDictionary<string, Book>(content.Select(b => KeyValuePair.Create(b.Isbn, b)));
        return new LocalServer(async context =>
        {
            string[] path = context.Path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            switch (context.Method, path)
            {
                case ("GET", ["books"]):
                    await context.SendJsonAsync(JsonSerializer.Serialize(books.Values.OrderBy(b => b.Title).ToArray(), BookJson.Default.BookArray));
                    break;
                case ("GET", ["books", var isbn]) when books.TryGetValue(isbn, out Book? book):
                    await context.SendJsonAsync(JsonSerializer.Serialize(book, BookJson.Default.Book));
                    break;
                case ("POST", ["books"]):
                    if (await ReadBookAsync(context) is Book added)
                    {
                        if (!books.TryAdd(added.Isbn, added))
                        {
                            await ProblemAsync(context, 409, "The book exists", $"There is already a book with the ISBN {added.Isbn}.");
                            break;
                        }
                        context.Response.Headers["Location"] = $"/books/{added.Isbn}";
                        await context.SendJsonAsync(JsonSerializer.Serialize(added, BookJson.Default.Book), 201);
                    }
                    break;
                case ("PUT", ["books", var isbn]) when books.ContainsKey(isbn):
                    if (await ReadBookAsync(context) is Book changed)
                    {
                        books[isbn] = changed with { Isbn = isbn };
                        context.Response.StatusCode = 204;
                    }
                    break;
                case ("DELETE", ["books", var isbn]) when books.TryRemove(isbn, out _):
                    context.Response.StatusCode = 204;
                    break;
                case ("GET" or "PUT" or "DELETE", ["books", var isbn]):
                    await ProblemAsync(context, 404, "Not found", $"There is no book with the ISBN {isbn}.");
                    break;
                default:
                    await ProblemAsync(context, 404, "Not found", $"{context.Method} {context.Path} means nothing here.");
                    break;
            }
        });
    }

    // A server never trusts what it receives
    private static async Task<Book?> ReadBookAsync(HttpListenerContext context)
    {
        try
        {
            Book? book = JsonSerializer.Deserialize(await context.ReadAsync(), BookJson.Default.Book);
            if (book is { Isbn.Length: > 0, Title.Length: > 0 })
            {
                return book;
            }
            await ProblemAsync(context, 400, "Not a book", "The ISBN or the title is missing.");
        }
        catch (JsonException e)
        {
            await ProblemAsync(context, 400, "Not a book", e.Message.Split(" Path:")[0]);
        }
        return null;
    }

    private static Task ProblemAsync(HttpListenerContext context, int status, string title, string detail) =>
        context.SendAsync(JsonSerializer.Serialize(new ProblemDetails(title, status, detail), BookJson.Default.ProblemDetails), status, "application/problem+json");
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Book[]))]
[JsonSerializable(typeof(ProblemDetails))]
internal partial class BookJson : JsonSerializerContext;
