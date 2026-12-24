namespace Lectern.App;

// The numbers that have no answer yet, one on each line, so that the next start knows them.
public sealed class OpenScans(string path)
{
    public IReadOnlyList<Ean> Load() =>
        File.Exists(path) ? [.. File.ReadLines(path).Select(line => Ean.Parse(line).Value).OfType<Ean>()] : [];

    // The new file is written completely, and then takes the place of the old one (41.6).
    public void Save(IEnumerable<Ean> open)
    {
        File.WriteAllLines(path + ".new", open.Select(ean => ean.Digits));
        File.Move(path + ".new", path, overwrite: true);
    }
}
