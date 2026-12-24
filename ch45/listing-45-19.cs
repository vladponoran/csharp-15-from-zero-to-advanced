#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.19: many pages, one sequence
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

const int Total = 95, PageSize = 20;
await using var server = new LocalServer(context =>
{
    int after = int.Parse(context.Request.QueryString["after"] ?? "0");
    int[] numbers = [.. Enumerable.Range(after + 1, Math.Min(PageSize, Total - after))];
    int last = after + numbers.Length;
    Console.WriteLine($"  (the server sends {after + 1} to {last})");
    var page = new Page([.. numbers.Select(n => new Title(n, $"Book {n}"))], last < Total ? $"/titles?after={last}" : null);
    return context.SendJsonAsync(JsonSerializer.Serialize(page, Json.Default.Page));
});
using var client = new HttpClient { BaseAddress = server.Address };

Console.WriteLine("the first title with a 9 in its number after 40:");
await foreach (Title title in TitlesAsync(client))
{
    if (title.Number > 40 && title.Name.Contains('9'))
    {
        Console.WriteLine(title);
        break;                                                     // the last pages are never requested
    }
}
Console.WriteLine("all of them:");
Console.WriteLine($"{await TitlesAsync(client).CountAsync()} titles");

static async IAsyncEnumerable<Title> TitlesAsync(HttpClient client, [EnumeratorCancellation] CancellationToken token = default)
{
    string? next = "/titles";
    while (next is not null)
    {
        Page page = await client.GetFromJsonAsync(next, Json.Default.Page, token) ?? throw new JsonException("a page is null");
        foreach (Title title in page.Items)
        {
            yield return title;
        }
        next = page.Next;
    }
}

record Title(int Number, string Name);

record Page(Title[] Items, string? Next);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Page))]
partial class Json : JsonSerializerContext;
