#!/usr/bin/env dotnet
#:include LocalServer.cs
// Challenge 45: a download that goes on where it has stopped
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;

byte[] scan = new byte[1_000_000];
new Random(45).NextBytes(scan);
int version = 1, breakAfter = 0;
bool knowsRanges = true;
var log = new List<string>();
await using var server = new LocalServer(async context =>
{
    HttpListenerResponse response = context.Response;
    string tag = $"\"v{version}\"";
    byte[] data = version == 1 ? scan : [.. scan.Reverse()];
    int from = 0;
    if (knowsRanges && context.Request.Headers["Range"] is string range && (context.Request.Headers["If-Range"] ?? tag) == tag)
    {
        from = int.Parse(range["bytes=".Length..^1]);                         // bytes=300000-
        if (from >= data.Length)
        {
            response.StatusCode = 416;
            response.Headers["Content-Range"] = $"bytes */{data.Length}";
            log.Add("416");
            return;
        }
        response.StatusCode = 206;
        response.Headers["Content-Range"] = $"bytes {from}-{data.Length - 1}/{data.Length}";
    }
    log.Add($"{response.StatusCode} from {from}");
    response.Headers["ETag"] = tag;
    response.ContentLength64 = data.Length - from;
    int length = breakAfter > 0 ? Math.Min(breakAfter, data.Length - from) : data.Length - from;
    await response.OutputStream.WriteAsync(data, from, length);
    await response.OutputStream.FlushAsync();
    if (length < data.Length - from)
    {
        await Task.Delay(100);                                                // what was sent arrives, and then the connection breaks
        response.Abort();
    }
});
using var client = new HttpClient { BaseAddress = server.Address };
string folder = Directory.CreateDirectory("files-challenge-45").FullName, file = Path.Combine(folder, "scan.bin");

await TryAsync("without a problem", scan);

breakAfter = 300_000;
await TryAsync("breaks every 300,000 bytes", scan);

// Stopped by the user, and continued by the next start of the program
breakAfter = 0;
await PrepareAsync(400_000, "\"v1\"");
await TryAsync("the rest of yesterday", scan);

await PrepareAsync(400_000, "\"v1\"");
version = 2;
await TryAsync("a new version since then", [.. scan.Reverse()]);
version = 1;

await PrepareAsync(400_000, "\"v1\"");
knowsRanges = false;
await TryAsync("a server without ranges", scan);
knowsRanges = true;

await PrepareAsync(1_000_000, "\"v1\"");
await TryAsync("only the last step missing", scan);

await TryAsync("a wrong checksum", [1, 2, 3]);
Console.WriteLine($"files left: {Directory.GetFiles(folder).Length}");
Directory.Delete(folder, recursive: true);

// The state after an earlier attempt: a part of the content, and the tag that belongs to it
async Task PrepareAsync(int length, string tag)
{
    await File.WriteAllBytesAsync(file + ".part", scan[..length]);
    await File.WriteAllTextAsync(file + ".tag", tag);
}

async Task TryAsync(string what, byte[] expected)
{
    File.Delete(file);
    log.Clear();
    string result;
    try
    {
        await Download.RunAsync(client, "scan.bin", file, Convert.ToHexString(SHA256.HashData(expected)));
        result = (await File.ReadAllBytesAsync(file)).SequenceEqual(expected) ? "correct" : "WRONG CONTENT";
    }
    catch (InvalidDataException e)
    {
        result = e.Message;
    }
    Console.WriteLine($"{what,-27} {result,-24} {string.Join(", ", log)}");
}

static class Download
{
    private const int Attempts = 5;

    // Writes to file.part, and remembers in file.tag to which version this part belongs. An attempt that has brought something does not count
    public static async Task RunAsync(HttpClient client, string address, string file, string sha256, CancellationToken token = default)
    {
        string part = file + ".part", tagFile = file + ".tag";
        for (int failures = 0; ;)
        {
            long before = Length(part);
            try
            {
                await ContinueAsync(client, address, part, tagFile, token);
                break;
            }
            catch (Exception e) when (IsPassing(e, token))
            {
                failures = Length(part) > before ? 0 : failures + 1;
                if (failures == Attempts)
                {
                    throw;
                }
                await Task.Delay(TimeSpan.FromMilliseconds(100 * Math.Pow(2, failures)), token);
            }
        }

        string actual;
        await using (FileStream complete = File.OpenRead(part))
        {
            actual = Convert.ToHexString(await SHA256.HashDataAsync(complete, token));
        }
        File.Delete(tagFile);
        if (!actual.Equals(sha256, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(part);                                                // otherwise, the next attempt would go on with it
            throw new InvalidDataException("the checksum is wrong");
        }
        File.Move(part, file, overwrite: true);
    }

    private static async Task ContinueAsync(HttpClient client, string address, string part, string tagFile, CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        long have = Length(part);
        if (have > 0 && File.Exists(tagFile) && EntityTagHeaderValue.TryParse(await File.ReadAllTextAsync(tagFile, token), out EntityTagHeaderValue? known))
        {
            request.Headers.Range = new RangeHeaderValue(have, null);
            request.Headers.IfRange = new RangeConditionHeaderValue(known);   // the rest only if it is still the same version, and otherwise everything
        }
        using HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
        if (response.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable)
        {
            if (response.Content.Headers.ContentRange?.Length == have)
            {
                return;                                                       // we have everything already
            }
            File.Delete(part);                                                // it does not fit. Once more, from the beginning
            await ContinueAsync(client, address, part, tagFile, token);
            return;
        }
        response.EnsureSuccessStatusCode();
        bool goesOn = response.StatusCode == HttpStatusCode.PartialContent && response.Content.Headers.ContentRange?.From == have;
        if (response.StatusCode == HttpStatusCode.PartialContent && !goesOn)
        {
            throw new InvalidDataException("the server has sent another part");
        }
        if (!goesOn)
        {
            File.Delete(part);
            File.Delete(tagFile);
            if (response.Headers.ETag is { IsWeak: false } tag)
            {
                await File.WriteAllTextAsync(tagFile, tag.ToString(), token);
            }
        }
        await using Stream source = await response.Content.ReadAsStreamAsync(token);
        await using var target = new FileStream(part, goesOn ? FileMode.Append : FileMode.Create);
        await source.CopyToAsync(target, token);
    }

    private static bool IsPassing(Exception e, CancellationToken token) => e switch
    {
        HttpRequestException { StatusCode: HttpStatusCode status } => status is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests or >= HttpStatusCode.InternalServerError,
        HttpRequestException or HttpIOException => true,
        IOException { InnerException: System.Net.Sockets.SocketException } => true,
        OperationCanceledException => !token.IsCancellationRequested,
        _ => false,
    };

    private static long Length(string file) => File.Exists(file) ? new FileInfo(file).Length : 0;
}
