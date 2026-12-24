#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.32: one place that turns failures of the network into results
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

await using var server = new LocalServer(async context =>
{
    switch (context.Path)
    {
        case "/dune": await context.SendJsonAsync("""{"title":"Dune"}"""); break;
        case "/slow": await Task.Delay(2000); break;
        case "/busy": await context.SendAsync("", 503); break;
        case "/old": await context.SendAsync("<html>new address!</html>", type: "text/html"); break;
        case "/crash": context.Response.Abort(); break;
        case "/klingon": await context.SendAsync("{}", type: "application/json; charset=klingon"); break;
        case "/cut":                                                                        // the headers, and only a part of the content
            context.Response.ContentLength64 = 100;
            await context.Response.OutputStream.WriteAsync(new byte[10]);
            await context.Response.OutputStream.FlushAsync();
            await Task.Delay(100);
            context.Response.Abort();
            break;
        default: await context.SendAsync("", 404); break;
    }
});
using var client = new HttpClient { BaseAddress = server.Address, Timeout = TimeSpan.FromMilliseconds(500) };

foreach (string path in new[] { "dune", "slow", "busy", "old", "klingon", "crash", "cut", "emma" })
{
    Console.WriteLine($"{path,-7} {Describe(await Web.TryAsync(token => client.GetFromJsonAsync(path, Json.Default.Book, token)))}");
}

static string Describe(Result<Book> result) => result switch
{
    Book book => book.Title,
    Problem(var message, var passing) => message + (passing ? " Please try again later." : ""),
};

// What the caller cancels is no Problem: the exception goes on to the caller
using var stop = new CancellationTokenSource(100);
try
{
    await Web.TryAsync(token => client.GetFromJsonAsync("slow", Json.Default.Book, token), stop.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("stopped by us");
}

static class Web
{
    // Passing says whether the same request can succeed later
    public static async Task<Result<T>> TryAsync<T>(Func<CancellationToken, Task<T?>> ask, CancellationToken token = default) where T : class
    {
        try
        {
            return await ask(token) is T value ? value : new Problem("The service has sent an empty answer.", Passing: false);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            return new Problem("The service is too slow.", Passing: true);
        }
        catch (HttpRequestException e)
        {
            return e.StatusCode switch
            {
                HttpStatusCode.NotFound => new Problem("The service does not know this.", Passing: false),
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => new Problem("The service does not let us in.", Passing: false),
                HttpStatusCode.TooManyRequests or >= HttpStatusCode.InternalServerError => new Problem("The service is overloaded or broken.", Passing: true),
                null when e.HttpRequestError == HttpRequestError.SecureConnectionError => new Problem("The connection is not safe.", Passing: false),
                null => new Problem("The service cannot be reached.", Passing: true),
                HttpStatusCode other => new Problem($"The service refuses the request ({(int)other}).", Passing: false),
            };
        }
        catch (IOException)
        {
            return new Problem("The connection broke off in the middle of the answer.", Passing: true);
        }
        catch (Exception e) when (e is JsonException || e is InvalidOperationException { InnerException: ArgumentException })      // or an unknown character set
        {
            return new Problem("The service has sent something that we do not understand.", Passing: false);
        }
    }
}

record Book([property: JsonRequired] string Title);

record Problem(string Message, bool Passing);

union Result<T>(T, Problem) where T : notnull;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Book))]
partial class Json : JsonSerializerContext;
