#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.5: putting addresses together
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

await using var server = new LocalServer(context => context.SendAsync(context.Request.RawUrl!));

// The base address and a relative one: the slashes decide
foreach (var (root, relative) in new[] { ("v1/", "books"), ("v1", "books"), ("v1/", "/books"), ("v1/", "../books"), ("v1/", "") })
{
    using var client = new HttpClient { BaseAddress = new Uri(server.Address, root) };
    Console.WriteLine($"{root,-3} + {relative,-8} -> {await client.GetStringAsync(relative)}");
}

using var http = new HttpClient { BaseAddress = server.Address };

// A text in an address has to be escaped, or it changes the address
foreach (string title in new[] { "War and Peace", "Q&A", "C# 15", "What? (A Story)", "50% off", "Ștefan", "a/b" })
{
    string plain = await http.GetStringAsync($"books?title={title}");
    string escaped = await http.GetStringAsync($"books?title={Uri.EscapeDataString(title)}");
    Console.WriteLine($"{title,-16} {plain,-32} {escaped}");
}

// The parts of an address
var address = new Uri("https://example.com:8443/v1/books/dune?lang=en&page=2#reviews");
Console.WriteLine($"{address.Scheme} | {address.Host} | {address.Port} | {address.AbsolutePath} | {address.Query} | {address.Fragment}");
Console.WriteLine($"standard ports: {new Uri("http://example.com").Port} and {new Uri("https://example.com").Port}");
Console.WriteLine($"from outside: {Uri.TryCreate("htp:/example", UriKind.Absolute, out Uri? odd)} with the scheme '{odd?.Scheme}', "
    + $"{Uri.TryCreate("example.com", UriKind.Absolute, out _)}");
