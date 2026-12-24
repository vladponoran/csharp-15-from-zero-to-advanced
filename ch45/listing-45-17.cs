#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.17: answers that are not what one hoped for
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

const string Good = """{"title":"Dune","year":1965}""";
await using var server = new LocalServer(context => context.Path switch
{
    "/good" => context.SendJsonAsync(Good),
    "/plain" => context.SendAsync(Good),                                                     // JSON, but called text/plain
    "/html" => context.SendAsync("<html>Please sign in</html>", type: "text/html"),          // a login page, with status 200
    "/null" => context.SendJsonAsync("null"),
    "/nothing" => context.SendAsync("", 204),
    "/cut" => context.SendJsonAsync(Good[..^8]),
    "/other" => context.SendJsonAsync("""{"error":"no such book"}"""),                       // an error, with status 200
    "/charset" => context.SendAsync(Good, type: "application/json; charset=klingon"),
    _ => context.SendJsonAsync("""{"title":"Not found"}""", 404),
});
using var client = new HttpClient { BaseAddress = server.Address };

foreach (string path in new[] { "good", "plain", "html", "null", "nothing", "cut", "other", "charset", "missing" })
{
    string answer;
    try
    {
        answer = (await client.GetFromJsonAsync(path, Json.Default.Book))?.ToString() ?? "null";
    }
    catch (Exception e) when (e is HttpRequestException or JsonException or InvalidOperationException)
    {
        answer = $"{e.GetType().Name}: {e.Message.Split(" | ")[0]}";
    }
    Console.WriteLine($"{path,-8} {answer}");
}

record Book([property: JsonRequired] string Title, int Year);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Book))]
partial class Json : JsonSerializerContext;
