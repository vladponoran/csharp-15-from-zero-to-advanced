using System.Collections.Immutable;

namespace Library;

// The catalog file, in the form in which the acquisitions ask for it.
public sealed class SavedCatalog(string path) : ICatalogStorage
{
    public Task<Result<ImmutableArray<Publication>>> LoadAsync(CancellationToken token = default) => CatalogFile.LoadAsync(path, token);

    public Task SaveAsync(IEnumerable<Publication> publications, CancellationToken token = default) => CatalogFile.SaveAsync(path, publications, token);
}
