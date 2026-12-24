// LocalServer.cs: a small web server for the listings of Chapter 45. Only programs on this computer can reach it
using System.Net;
using System.Net.Sockets;
using System.Text;

public sealed class LocalServer : IAsyncDisposable
{
    private readonly HttpListener listener = new();
    private readonly Task loop;
    private bool closed;

    // The method receives each request together with the response that it has to fill.
    public LocalServer(Func<HttpListenerContext, Task> answer)
    {
        Address = new Uri($"http://localhost:{FreePort()}/");
        listener.Prefixes.Add(Address.ToString());
        listener.Start();
        loop = ListenAsync(answer);
    }

    public Uri Address { get; }

    private async Task ListenAsync(Func<HttpListenerContext, Task> answer)
    {
        while (true)
        {
            HttpListenerContext context;
            try
            {
                context = await listener.GetContextAsync();
            }
            catch (Exception) when (closed)
            {
                return;                                            // DisposeAsync has been called
            }
            _ = AnswerAsync(context, answer);                      // the next request does not wait for this one
        }
    }

    private static async Task AnswerAsync(HttpListenerContext context, Func<HttpListenerContext, Task> answer)
    {
        try
        {
            await answer(context);
            context.Response.Close();
        }
        catch (Exception)
        {
            context.Response.Abort();                              // the client has gone away, or the listing has a mistake
        }
    }

    public async ValueTask DisposeAsync()
    {
        closed = true;
        listener.Close();
        await loop;
    }

    // Port 0 means: any port that nobody uses
    private static int FreePort()
    {
        using var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        return ((IPEndPoint)probe.LocalEndpoint).Port;
    }
}

public static class LocalServerExtensions
{
    extension(HttpListenerContext context)
    {
        public string Method => context.Request.HttpMethod;

        public string Path => context.Request.Url!.AbsolutePath;

        public async Task<string> ReadAsync()
        {
            using var reader = new StreamReader(context.Request.InputStream);
            return await reader.ReadToEndAsync();
        }

        public async Task SendAsync(string text, int status = 200, string type = "text/plain; charset=utf-8")
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            context.Response.StatusCode = status;
            context.Response.ContentType = type;
            context.Response.ContentLength64 = bytes.Length;
            await context.Response.OutputStream.WriteAsync(bytes);
        }

        public Task SendJsonAsync(string json, int status = 200) => context.SendAsync(json, status, "application/json; charset=utf-8");
    }
}
