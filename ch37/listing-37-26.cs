// Listing 37.26: leaving out async and await, and when that changes the meaning
Console.WriteLine(await ForwardAsync("Dune"));                 // harmless

foreach (Func<Task<string>> read in new[] { ReadWrongAsync, ReadAsync, CatchWrongAsync, CatchAsync })
{
    try
    {
        Console.WriteLine($"{read.Method.Name}: {await read()}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"{read.Method.Name}: {e.GetType().Name} reached the caller");
    }
}

partial class Program
{
    // The task of the inner call is returned as it is
    static Task<string> ForwardAsync(string title) => new Connection().ReadAsync(title);

    static Task<string> ReadWrongAsync()
    {
        using var connection = new Connection();
        return connection.ReadAsync("Emma");                   // disposed here, while the read is in progress
    }

    static async Task<string> ReadAsync()
    {
        using var connection = new Connection();
        return await connection.ReadAsync("Emma");             // disposed after the read
    }

    static Task<string> CatchWrongAsync()
    {
        try
        {
            return new Connection().ReadAsync("");             // the exception comes later, in the task
        }
        catch (ArgumentException)
        {
            return Task.FromResult("(no title)");
        }
    }

    static async Task<string> CatchAsync()
    {
        try
        {
            return await new Connection().ReadAsync("");
        }
        catch (ArgumentException)
        {
            return "(no title)";
        }
    }
}

sealed class Connection : IDisposable
{
    private bool disposed;

    public async Task<string> ReadAsync(string title)
    {
        await Task.Delay(20);
        ObjectDisposedException.ThrowIf(disposed, this);
        ArgumentException.ThrowIfNullOrEmpty(title);
        return $"the text of {title}";
    }

    public void Dispose() => disposed = true;
}
