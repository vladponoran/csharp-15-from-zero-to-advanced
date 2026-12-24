#!/usr/bin/env dotnet
#:include LocalServer.cs
#:property PublishAot=false
// Listing 45.14: objects instead of text
using System.Net.Http.Json;
using System.Text.Json;

const string Dune = """{ "isbn": "978-0441013593", "title": "Dune", "author": "Frank Herbert", "year": "1965", "shelf": "B-12" }""";
await using var server = new LocalServer(async context =>
{
    if (context.Method == "GET")
    {
        await context.SendJsonAsync(Dune);
        return;
    }
    Console.WriteLine($"{context.Method}: {context.Request.ContentType}, length {context.Request.ContentLength64}, "
        + $"Transfer-Encoding '{context.Request.Headers["Transfer-Encoding"]}'\n    {await context.ReadAsync()}");
    context.Response.StatusCode = 204;
});
using var client = new HttpClient { BaseAddress = server.Address };

// Three steps, or one
string json = await client.GetStringAsync("books/dune");
Book? first = JsonSerializer.Deserialize<Book>(json, JsonSerializerOptions.Web);
Book? second = await client.GetFromJsonAsync<Book>("books/dune");
Console.WriteLine($"{second}\nthe same: {first == second}");

// The serializer alone has other habits: exact names, and no numbers in quotation marks
try
{
    JsonSerializer.Deserialize<Book>(json.Replace("isbn", "Isbn").Replace("title", "Title").Replace("author", "Author").Replace("year", "Year"));
}
catch (JsonException e)
{
    Console.WriteLine($"without the options for the web: {e.Message.Split(" | ")[0]}");
}

// The other direction
var emma = new Book("978-0141439587", "Emma", "Jane Austen", 1815);
using HttpResponseMessage posted = await client.PostAsJsonAsync("books", emma);
using HttpResponseMessage put = await client.PutAsJsonAsync("books/emma", emma with { Year = 1816 });

// A content of its own: for a request with headers, or for a server that wants to know the length
using var content = JsonContent.Create(emma);
await content.LoadIntoBufferAsync();
using HttpResponseMessage measured = await client.PostAsync("books", content);

record Book(string Isbn, string Title, string Author, int Year);
