#!/usr/bin/env dotnet
#:include LocalServer.cs
// Exercise 45.2: following the links of an API
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

string[] titles = ["Dune", "Emma", "Dune", "Kim", "Dune", "Emma", "Persuasion"];
string? lastLink = null;                                           // what the last page says about the next one
await using var server = new LocalServer(context =>
{
    int page = int.Parse(context.Request.QueryString["page"] ?? "1");
    Loan[] loans = [.. titles.Index().Skip((page - 1) * 3).Take(3).Select(t => new Loan(t.Item, new DateOnly(2027, 3, 1).AddDays(t.Index)))];
    string? next = page < 3 ? $"</loans?page={page + 1}>; rel=\"next\"" : lastLink;
    if (next is not null)
    {
        context.Response.Headers["Link"] = $"</loans?page=1>; rel=\"first\", {next}";
    }
    return context.SendJsonAsync(JsonSerializer.Serialize(loans, Json.Default.LoanArray));
});
using var client = new HttpClient { BaseAddress = server.Address };

var counts = new Dictionary<string, int>();
await foreach (Loan loan in LoansAsync(client))
{
    counts[loan.Title] = counts.GetValueOrDefault(loan.Title) + 1;
}
foreach (var (title, count) in counts.OrderByDescending(c => c.Value).ThenBy(c => c.Key, StringComparer.Ordinal))
{
    Console.WriteLine($"{count} x {title}");
}
Console.WriteLine($"the first of April or later: {await LoansAsync(client).AnyAsync(l => l.Date >= new DateOnly(2027, 4, 1))}");

foreach (string link in new[] { "</loans?page=1>; rel=\"next\"", "<https://example.com/loans>; rel=\"next\"" })
{
    lastLink = link;
    try
    {
        Console.WriteLine($"{await LoansAsync(client).CountAsync()} loans");
    }
    catch (InvalidDataException e)
    {
        Console.WriteLine(e.Message);
    }
}

static async IAsyncEnumerable<Loan> LoansAsync(HttpClient client, [EnumeratorCancellation] CancellationToken token = default)
{
    var seen = new HashSet<Uri>();
    Uri? next = new(client.BaseAddress!, "loans?page=1");
    while (next is not null)
    {
        if (!seen.Add(next))
        {
            throw new InvalidDataException($"the pages go round in a circle: {next.PathAndQuery}");
        }
        if (Uri.Compare(next, client.BaseAddress, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) != 0)
        {
            throw new InvalidDataException($"the next page is on another server: {next.Host}");
        }
        using HttpResponseMessage response = await client.GetAsync(next, token);
        response.EnsureSuccessStatusCode();
        foreach (Loan loan in await response.Content.ReadFromJsonAsync(Json.Default.LoanArray, token) ?? [])
        {
            yield return loan;
        }
        next = NextOf(response) is string link ? new Uri(next, link) : null;
    }
}

// Link: </loans?page=1>; rel="first", </loans?page=3>; rel="next"
static string? NextOf(HttpResponseMessage response)
{
    if (!response.Headers.TryGetValues("Link", out IEnumerable<string>? lines))
    {
        return null;
    }
    foreach (string part in lines.SelectMany(line => line.Split(',', StringSplitOptions.TrimEntries)))
    {
        string[] pieces = part.Split(';', StringSplitOptions.TrimEntries);
        if (pieces[0] is ['<', .. var address, '>'] && pieces.Skip(1).Any(p => p is "rel=\"next\"" or "rel=next"))
        {
            return address;
        }
    }
    return null;
}

record Loan(string Title, DateOnly Date);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Loan[]))]
partial class Json : JsonSerializerContext;
