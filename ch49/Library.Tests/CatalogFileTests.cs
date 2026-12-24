using System.Collections.Immutable;

namespace Library.Tests;

public sealed class CatalogFileTests : IDisposable
{
    private readonly string folder = Path.Combine(AppContext.BaseDirectory, "test-files", Guid.NewGuid().ToString("N"));
    private readonly string path;

    public CatalogFileTests()
    {
        Directory.CreateDirectory(folder);
        path = Path.Combine(folder, "catalog.json");
    }

    public void Dispose() => Directory.Delete(folder, recursive: true);        // only what this test has created

    [Fact]
    public async Task What_was_saved_can_be_read()
    {
        ImmutableArray<Publication> publications =
        [
            Samples.Dune with { Added = new DateOnly(2027, 2, 28) },
            new Book("978-9734600007", "Moromeții \"I\"", "Preda", 1955, 500) { Language = "ro" },
            new Magazine("0027-9358", 1, "National Geographic", 1888, 98),
        ];
        await CatalogFile.SaveAsync(path, publications, TestContext.Current.CancellationToken);

        var read = Assert.IsType<ImmutableArray<Publication>>((await CatalogFile.LoadAsync(path, TestContext.Current.CancellationToken)).Value);
        Assert.Equal(publications, read);
        Assert.Equal([path], Directory.GetFiles(folder));                      // no temporary file is left
    }

    [Theory]
    [InlineData("""[]""", "catalog.json is not a catalog")]
    [InlineData("""{"version":3}""", "catalog.json has the unknown version 3")]
    [InlineData("""{"version":2,"publications":[null]}""", "catalog.json: publication 1 is null")]
    [InlineData("""{"version":2,"publications":[]""", "catalog.json, line 1: ")]
    public async Task A_damaged_file_is_a_problem(string content, string expected)
    {
        await File.WriteAllTextAsync(path, content, TestContext.Current.CancellationToken);
        var problem = Assert.IsType<Problem>((await CatalogFile.LoadAsync(path, TestContext.Current.CancellationToken)).Value);
        Assert.StartsWith(expected, problem.Message);
    }
}
