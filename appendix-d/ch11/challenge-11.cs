// Challenge 11 (solution): settings with defaults and missing values
using System.Diagnostics.CodeAnalysis;
using System.Text;

string[] keys = ["host", "port", "timeout", "retries", "mode"];
string?[] values = ["example.org", "8080", "abc", null, "  "];
StringBuilder? log = new StringBuilder();

string host = Get(keys, values, "host") ?? "localhost";
int port = GetInt(keys, values, "port") ?? 80;
int timeout = GetInt(keys, values, "timeout") ?? GetInt(keys, values, "default-timeout") ?? 30;
int? retries = GetInt(keys, values, "retries");
string mode = Get(keys, values, "mode") ?? "normal";
Console.WriteLine($"host = {host}, port = {port}, timeout = {timeout}, retries = {retries?.ToString() ?? "not set"}, mode = {mode}");

if (TryGet(keys, values, "host", out string? found))
{
    log?.Append($"host has {found.Length} characters; ");
}
if (!TryGet(keys, values, "user", out _))
{
    log?.Append("user is not set; ");
}
Console.WriteLine($"log: {log}");

log = null;                                         // logging switched off
log?.Append("lost");                                // nothing happens
log?.Length = 0;                                    // nothing happens either

try
{
    string user = Get(keys, values, "user") ?? throw new InvalidOperationException("The setting 'user' is required.");
    Console.WriteLine(user);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"InvalidOperationException: {e.Message}");
}

static string? Get(string[] keys, string?[] values, string key)
{
    int index = Array.IndexOf(keys, key);
    if (index < 0)
    {
        return null;                                // unknown key
    }
    string? value = values[index];
    return string.IsNullOrWhiteSpace(value) ? null : value.Trim();   // blank counts as missing
}

static int? GetInt(string[] keys, string?[] values, string key) =>
    int.TryParse(Get(keys, values, key), out int number) ? number : null;

static bool TryGet(string[] keys, string?[] values, string key, [NotNullWhen(true)] out string? value)
{
    value = Get(keys, values, key);
    return value is not null;
}
