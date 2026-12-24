#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.3: the whole answer: status, headers and content
using System.Net;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

await using var server = new LocalServer(context =>
{
    context.Response.Headers["X-Shelf"] = "B-12";
    return context.SendAsync("Nana, Émile Zola");
});
using var client = new HttpClient { BaseAddress = server.Address };

using HttpResponseMessage response = await client.GetAsync("books/nana");
Console.WriteLine($"status:   {(int)response.StatusCode} {response.StatusCode}, as text '{response.ReasonPhrase}', success: {response.IsSuccessStatusCode}");
Console.WriteLine($"compared: {response.StatusCode == HttpStatusCode.OK}, HTTP version {response.Version}");

// Headers about the answer, and headers about the content
Console.WriteLine($"X-Shelf:  {response.Headers.GetValues("X-Shelf").Single()}, there is a date: {response.Headers.Date is not null}");
Console.WriteLine($"content:  {response.Content.Headers.ContentType}, {response.Content.Headers.ContentLength} bytes");
Console.WriteLine($"X-Room:   {(response.Headers.TryGetValues("X-Room", out var rooms) ? rooms.First() : "no such header")}");

string text = await response.Content.ReadAsStringAsync();
Console.WriteLine($"text:     {text.Length} characters: {text}");
Console.WriteLine($"request:  {response.RequestMessage!.Method} {response.RequestMessage.RequestUri!.AbsolutePath}");
