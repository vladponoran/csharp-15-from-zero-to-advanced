#!/usr/bin/env dotnet
#:include LocalServer.cs
#:include BookServer.cs
// Listing 45.16: the life of a book in a JSON API
using System.Net.Http.Json;

await using LocalServer server = BookServer.Start(new Book("978-0441013593", "Dune", "Frank Herbert", 1965));
using var client = new HttpClient { BaseAddress = server.Address };

// Create
var kim = new Book("978-0141183633", "Kim", "Rudyard Kipling", 1900);
using HttpResponseMessage created = await client.PostAsJsonAsync("books", kim, BookJson.Default.Book);
Uri location = created.EnsureSuccessStatusCode().Headers.Location!;
Console.WriteLine($"POST:   {(int)created.StatusCode}, the new book is at {location}");
using HttpResponseMessage again = await client.PostAsJsonAsync("books", kim, BookJson.Default.Book);
Console.WriteLine($"POST:   {(int)again.StatusCode} {again.Content.Headers.ContentType}: {await again.Content.ReadAsStringAsync()}");

// Read
Book? copy = await client.GetFromJsonAsync(location, BookJson.Default.Book);
Console.WriteLine($"GET:    {copy}, equal: {copy == kim}");

// Update, and look at the whole list
using HttpResponseMessage updated = await client.PutAsJsonAsync(location, kim with { Year = 1901 }, BookJson.Default.Book);
Book[] all = await client.GetFromJsonAsync("books", BookJson.Default.BookArray) ?? [];
Console.WriteLine($"PUT:    {(int)updated.StatusCode}, now there are: {string.Join(", ", all.Select(b => $"{b.Title} ({b.Year})"))}");

// Delete
using HttpResponseMessage deleted = await client.DeleteAsync(location), gone = await client.GetAsync(location);
Console.WriteLine($"DELETE: {(int)deleted.StatusCode}, and then GET: {(int)gone.StatusCode}");

// GetFromJsonAsync throws, because it could only return a book
try
{
    await client.GetFromJsonAsync(location, BookJson.Default.Book);
}
catch (HttpRequestException e)
{
    Console.WriteLine($"GetFromJsonAsync: {e.GetType().Name}, {e.StatusCode}");
}
