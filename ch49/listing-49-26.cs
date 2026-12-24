// Listing 49.26: tests with files, in a folder of their own
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public sealed class NoteFileTests : IAsyncLifetime
{
    private readonly string folder = Path.Combine(AppContext.BaseDirectory, "test-files", Guid.NewGuid().ToString("N"));
    private string path = "";

    public async ValueTask InitializeAsync()                           // before each test, after the constructor
    {
        Directory.CreateDirectory(folder);
        path = Path.Combine(folder, "notes.txt");
        await File.WriteAllTextAsync(path, "old note\n", TestContext.Current.CancellationToken);
    }

    public ValueTask DisposeAsync()                                    // after each test, also after one that has failed
    {
        Directory.Delete(folder, recursive: true);                     // only what this test has created
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task What_was_saved_can_be_read()
    {
        string[] notes = ["call Ana", "răspuns pentru Ion", ""];
        await NoteFile.SaveAsync(path, notes);
        Assert.Equal(notes, await NoteFile.LoadAsync(path));
    }

    [Fact]
    public async Task If_saving_fails_the_old_notes_remain()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => NoteFile.SaveAsync(path, NotesThatEndBadly()));

        Assert.Equal(["old note"], await NoteFile.LoadAsync(path));
        Assert.Equal([path], Directory.GetFiles(folder));              // and nothing else is left behind

        static IEnumerable<string> NotesThatEndBadly()
        {
            yield return "call Ana";
            throw new InvalidOperationException("the power has failed");
        }
    }
}

public static class NoteFile
{
    public static async Task SaveAsync(string path, IEnumerable<string> notes)
    {
        string temporary = path + ".new";
        try
        {
            await File.WriteAllLinesAsync(temporary, notes);
            File.Move(temporary, path, overwrite: true);
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }

    public static async Task<string[]> LoadAsync(string path) => await File.ReadAllLinesAsync(path);
}
