#!/usr/bin/env dotnet
#:project Lectern/src/Lectern.Core
#:project Lectern/src/Lectern.Services
#:include ../ch45/LocalServer.cs
#:include StandIn.cs
// Listing 54.5: four different answers to the question which book this is
using System.Text;
using Lectern;
using Lectern.Services;

Console.OutputEncoding = Encoding.UTF8;
LocalServer server = StandIn.Start(latency: TimeSpan.FromMilliseconds(50), busy: 1);      // each question is refused once
var counter = new CountingHandler { InnerHandler = new SocketsHttpHandler() };
var source = OpenLibrary.Create(counter, TimeProvider.System, server.Address, distance: TimeSpan.FromMilliseconds(200));

await ShowAsync("9789730000016");                                              // everything is there
await ShowAsync("9780143039433");                                              // the year is missing
await ShowAsync("9789919999926");                                              // nobody knows this number
await ShowAsync("2000000000015");                                              // not an ISBN
await server.DisposeAsync();                                                   // now there is no service at all
await ShowAsync("9780441013593");

async Task ShowAsync(string number)
{
    counter.Requests = 0;
    Lookup answer = await source.FindAsync((Ean)Ean.Parse(number).Value!, CancellationToken.None);
    string text = answer switch
    {
        Book book => $"a book, {book.Name} by {book.Author} ({book.Year}), {book.Pages} pages",
        Incomplete incomplete => incomplete.ToString(),
        NotKnown => "not known",
        NoAnswer(var reason) => $"no answer: {reason.Split(" (")[0]}",
    };
    Console.WriteLine($"{number}: {text}\n  requests: {counter.Requests}");
}

// The last link of the chain before the network
sealed class CountingHandler : DelegatingHandler
{
    public int Requests { get; set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        Requests++;
        return base.SendAsync(request, token);
    }
}
