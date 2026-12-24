// Listing 24.19: a throw helper that returns any type
string? configured = null;
int pages = -3;

try
{
    string name = configured ?? Fail.With<string>("No library name is configured.");
    Console.WriteLine(name);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"caught: {e.Message}");
}

try
{
    int checkedPages = pages >= 0 ? pages : Fail.With<int>($"Page count {pages} is negative.");
    Console.WriteLine(checkedPages);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"caught: {e.Message}");
}

static class Fail
{
    public static T With<T>(string message) => throw new InvalidOperationException(message);
}
