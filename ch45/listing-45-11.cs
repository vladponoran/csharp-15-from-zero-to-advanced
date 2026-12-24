#!/usr/bin/env dotnet
#:include LocalServer.cs
// Listing 45.11: a large answer, as it arrives
using System.Diagnostics;

const int PartSize = 1_000_000, Parts = 5;
await using var server = new LocalServer(async context =>
{
    context.Response.ContentLength64 = PartSize * Parts;
    for (int i = 0; i < Parts; i++)
    {
        await context.Response.OutputStream.WriteAsync(new byte[PartSize]);
        await Task.Delay(100);                                     // a slow connection
    }
});
using var client = new HttpClient { BaseAddress = server.Address };
(await client.GetAsync("", HttpCompletionOption.ResponseHeadersRead)).Dispose();       // warm up

// Normally, GetAsync waits for the whole content
long start = Stopwatch.GetTimestamp();
using (HttpResponseMessage response = await client.GetAsync("scans.zip"))
{
    Console.WriteLine($"GetAsync:            back after {Time()}, all {response.Content.Headers.ContentLength} bytes are in memory");
}

// On request, it is back as soon as the headers are there
start = Stopwatch.GetTimestamp();
using (HttpResponseMessage response = await client.GetAsync("scans.zip", HttpCompletionOption.ResponseHeadersRead))
{
    Console.WriteLine($"ResponseHeadersRead: back after {Time()}");
    response.EnsureSuccessStatusCode();
    long total = response.Content.Headers.ContentLength ?? 0, received = 0;
    await using Stream stream = await response.Content.ReadAsStreamAsync();
    byte[] buffer = new byte[81_920];
    int read, shown = 0;
    while ((read = await stream.ReadAsync(buffer)) > 0)
    {
        received += read;
        if (received * 5 / total > shown)
        {
            shown = (int)(received * 5 / total);
            Console.WriteLine($"  {shown * 20,3} % after {Time()}");
        }
    }
}

// Into a file, which gets its real name only when it is complete
string folder = Directory.CreateDirectory("files-45-11").FullName, file = Path.Combine(folder, "scans.zip");
await using (Stream source = await client.GetStreamAsync("scans.zip"))
await using (FileStream target = File.Create(file + ".part"))
{
    await source.CopyToAsync(target);
}
File.Move(file + ".part", file, overwrite: true);
Console.WriteLine($"{Path.GetFileName(file)}: {new FileInfo(file).Length} bytes");
Directory.Delete(folder, recursive: true);

// A limit for answers that are read into memory
using var careful = new HttpClient { BaseAddress = server.Address, MaxResponseContentBufferSize = 100_000 };
try
{
    await careful.GetByteArrayAsync("scans.zip");
}
catch (HttpRequestException e)
{
    Console.WriteLine($"{e.HttpRequestError}: {e.Message}");
}

string Time() => $"{Stopwatch.GetElapsedTime(start).TotalMilliseconds,3:0} ms";
