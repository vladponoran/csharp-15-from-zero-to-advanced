#!/usr/bin/env dotnet
// Listing 45.31: HTTPS, and a certificate that nobody has vouched for
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

using X509Certificate2 current = Create(-1, 30), expired = Create(-30, -1);
int port = Serve(current), oldPort = Serve(expired);

await TryAsync("normal", new SocketsHttpHandler(), "localhost", port);
await TryAsync("this one is known", Trusting(Fingerprint(current)), "localhost", port);
await TryAsync("and under another name", Trusting(Fingerprint(current)), "127.0.0.1", port);
await TryAsync("known, but expired", Trusting(Fingerprint(expired)), "localhost", oldPort);

// A certificate made and signed by ourselves, for the name localhost
static X509Certificate2 Create(int firstDay, int lastDay)
{
    using RSA key = RSA.Create(2048);
    var wish = new CertificateRequest("CN=localhost", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    var names = new SubjectAlternativeNameBuilder();
    names.AddDnsName("localhost");
    wish.CertificateExtensions.Add(names.Build());
    using X509Certificate2 made = wish.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(firstDay), DateTimeOffset.UtcNow.AddDays(lastDay));
    return X509CertificateLoader.LoadPkcs12(made.Export(X509ContentType.Pfx), null);
}

static string Fingerprint(X509Certificate certificate) => certificate.GetCertHashString(HashAlgorithmName.SHA256);

// Accepts one certain certificate in addition to those that the system trusts, only for its name and only while it is valid
static SocketsHttpHandler Trusting(string hash)
{
    var handler = new SocketsHttpHandler();
    handler.SslOptions.RemoteCertificateValidationCallback = (_, certificate, chain, errors) =>
    {
        X509ChainStatusFlags[] reasons = [.. chain!.ChainStatus.Select(s => s.Status)];
        Console.WriteLine($"    ({errors}: {string.Join(", ", reasons)})");
        return errors == SslPolicyErrors.None
            || errors == SslPolicyErrors.RemoteCertificateChainErrors
                && reasons is [X509ChainStatusFlags.UntrustedRoot]
                && Fingerprint(certificate!) == hash;
    };
    return handler;
}

async Task TryAsync(string what, SocketsHttpHandler handler, string host, int port)
{
    Console.WriteLine($"{what}:");
    using var client = new HttpClient(handler);
    try
    {
        Console.WriteLine($"    {await client.GetStringAsync($"https://{host}:{port}/")}");
    }
    catch (HttpRequestException e)
    {
        Console.WriteLine($"    {e.HttpRequestError}: {e.Message}\n    <- {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
    }
}

static int Serve(X509Certificate2 certificate)
{
    var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    _ = ServeAsync(listener, certificate);
    return ((IPEndPoint)listener.LocalEndpoint).Port;
}

static async Task ServeAsync(TcpListener listener, X509Certificate2 certificate)
{
    while (true)
    {
        try
        {
            using TcpClient connection = await listener.AcceptTcpClientAsync();
            await using var secure = new SslStream(connection.GetStream());
            await secure.AuthenticateAsServerAsync(certificate);
            await secure.ReadAtLeastAsync(new byte[10_000], 1);
            await secure.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: 6\r\nConnection: close\r\n\r\nsecret"));
        }
        catch (Exception e) when (e is IOException or System.Security.Authentication.AuthenticationException)
        {
            // the client did not like the certificate
        }
    }
}
