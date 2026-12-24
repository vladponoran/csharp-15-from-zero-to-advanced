#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.15: the same without reflection, and whose options are used
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

await using var server = new LocalServer(context => context.SendJsonAsync("""{ "title": "Dune", "year": 1965 }"""));
using var client = new HttpClient { BaseAddress = server.Address };

Console.WriteLine($"context for the web: {await client.GetFromJsonAsync("", WebJson.Default.Book)}");
Console.WriteLine($"plain context:       {await client.GetFromJsonAsync("", PlainJson.Default.Book)}");
Console.WriteLine($"sent with it:        {await JsonContent.Create(new Book("Kim", 1901), PlainJson.Default.Book).ReadAsStringAsync()}");

record Book(string? Title, int Year);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Book))]
partial class WebJson : JsonSerializerContext;

[JsonSerializable(typeof(Book))]
partial class PlainJson : JsonSerializerContext;
