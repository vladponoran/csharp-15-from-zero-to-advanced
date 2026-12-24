#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.8: headers for all requests, for one request, and for the content
using System.Net.Http.Headers;

await using var server = new LocalServer(context =>
{
    var headers = context.Request.Headers;
    return context.SendAsync(string.Join("; ", headers.AllKeys.Where(k => k is not ("Host" or "Content-Length")).Order().Select(k => $"{k}: {headers[k]}")));
});
using var client = new HttpClient { BaseAddress = server.Address };
Console.WriteLine($"nothing set:  '{await client.GetStringAsync("")}'");

// For every request of this client. Set them before the first one, and then leave them alone
client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("ReadingRoom", "1.0"));
client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
client.DefaultRequestHeaders.Add("X-Branch", "north");
Console.WriteLine($"for all:      {await client.GetStringAsync("")}");

// For this one only
using var request = new HttpRequestMessage(HttpMethod.Post, "") { Content = new StringContent("[]", new MediaTypeHeaderValue("application/json")) };
request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "a-token");
request.Headers.AcceptLanguage.ParseAdd("ro, en;q=0.5");
request.Headers.Add("X-Branch", "south");
request.Content.Headers.ContentLanguage.Add("en");
using HttpResponseMessage response = await client.SendAsync(request);
Console.WriteLine($"for this one: {await response.Content.ReadAsStringAsync()}");

// What is refused
Try("the wrong place", () => client.DefaultRequestHeaders.Add("Content-Type", "text/plain"));
Try("the wrong form", () => client.DefaultRequestHeaders.Add("If-Modified-Since", "yesterday"));
Try("a line break", () => client.DefaultRequestHeaders.Add("X-Name", "Ana\r\nX-Admin: yes"));
Console.WriteLine($"without a check: {client.DefaultRequestHeaders.TryAddWithoutValidation("If-Modified-Since", "yesterday")}");

static void Try(string what, Action action)
{
    try
    {
        action();
    }
    catch (Exception e) when (e is InvalidOperationException or FormatException)
    {
        Console.WriteLine($"{what}: {e.GetType().Name}: {e.Message}");
    }
}
