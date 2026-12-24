// Listing 37.3: a chain of continuations becomes ordinary statements, with a loop, try and finally
string? report = await ReportAsync("good.txt");
Console.WriteLine($"report: {report}");
Console.WriteLine($"report: {await ReportAsync("flaky.txt")}");
Console.WriteLine($"report: {await ReportAsync("lost.txt") ?? "(none)"}");

static async Task<string?> ReportAsync(string file)
{
    for (int attempt = 1; attempt <= 3; attempt++)             // a loop that contains await
    {
        try
        {
            string text = await ReadAsync(file, attempt);
            int[] pages = [.. text.Split('\n').Select(line => int.Parse(line.Split(';')[2]))];
            return $"{pages.Length} books, {pages.Sum()} pages";
        }
        catch (IOException e)                                  // the original exception, not an AggregateException
        {
            Console.WriteLine($"  attempt {attempt}: {e.Message}");
            await Task.Delay(50 * attempt);                    // await is allowed in catch...
        }
        finally
        {
            await LogAsync($"{file}, attempt {attempt}");      // ...and in finally
        }
    }
    return null;
}

static async Task<string> ReadAsync(string file, int attempt)
{
    await Task.Delay(50);
    return file switch
    {
        "flaky.txt" when attempt < 2 => throw new IOException("the connection was reset"),
        "lost.txt" => throw new FileNotFoundException("there is no such file"),
        _ => "Dune;1965;412\nEmma;1815;474\nPersuasion;1817;249",
    };
}

static async Task LogAsync(string text)
{
    await Task.Delay(10);
    Console.WriteLine($"  log: {text}");
}
