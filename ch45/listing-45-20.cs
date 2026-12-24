#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.20: elements that can be used while the rest is still on its way
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

await using var server = new LocalServer(async context =>
{
    bool lines = context.Path == "/lines";
    context.Response.ContentType = lines ? "application/jsonl" : "application/json";
    for (int n = 1; n <= 4; n++)
    {
        string item = $$"""{"title":"Book {{n}}"}""";
        string text = lines ? $"{item}\n" : (n == 1 ? "[" : ",") + item + (n == 4 ? "]" : "");
        await context.Response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes(text));
        await context.Response.OutputStream.FlushAsync();
        await Task.Delay(200);                                     // the service is still searching
    }
});
using var client = new HttpClient { BaseAddress = server.Address };
await client.GetStringAsync("array");                              // warm up

long start = Stopwatch.GetTimestamp();
Title[]? all = await client.GetFromJsonAsync("array", Json.Default.TitleArray);
Console.WriteLine($"as an array:  the first of {all!.Length} after {Time()}");

start = Stopwatch.GetTimestamp();
await foreach (Title? title in client.GetFromJsonAsAsyncEnumerable("array", Json.Default.Title))
{
    Console.WriteLine($"one by one:   {title!.Name} after {Time()}");
}

// JSON Lines: one object in each line, and no array around them
start = Stopwatch.GetTimestamp();
await using Stream stream = await client.GetStreamAsync("lines");
await foreach (Title? title in JsonSerializer.DeserializeAsyncEnumerable(stream, Json.Default.Title, topLevelValues: true))
{
    Console.WriteLine($"line by line: {title!.Name} after {Time()}");
}

string Time() => $"{Stopwatch.GetElapsedTime(start).TotalMilliseconds,3:0} ms";

record Title([property: JsonPropertyName("title")] string Name);

[JsonSerializable(typeof(Title[]))]
partial class Json : JsonSerializerContext;
