// Exercise 20.1: a playlist of records with element-by-element equality
using System.Text;

Track[] tracks =
[
    new Track("So What", "Miles Davis", 562),
    new Track("Blue in Green", "Miles Davis", 337),
    new Track("Naima", "John Coltrane", 261),
];
Playlist first = new Playlist("Evening", tracks);
Playlist second = new Playlist("Evening", [.. tracks]);       // equal contents, another array
Console.WriteLine(first);
Console.WriteLine($"separate arrays, equal: {first == second}, same hash code: {first.GetHashCode() == second.GetHashCode()}");

Playlist longer = first with { Tracks = [.. first.Tracks, new Track("Freddie Freeloader", "Miles Davis", 589)] };
Console.WriteLine(longer);
Console.WriteLine(first);
Console.WriteLine($"longer == first: {longer == first}");

Playlist renamed = first with { Name = "Night" };
Console.WriteLine($"renamed == first: {renamed == first}");

record Track(string Title, string Artist, int Seconds);

record Playlist(string Name, Track[] Tracks)
{
    public virtual bool Equals(Playlist? other)
    {
        if (other is null || EqualityContract != other.EqualityContract
            || Name != other.Name || Tracks.Length != other.Tracks.Length)
        {
            return false;
        }
        for (int i = 0; i < Tracks.Length; i++)
        {
            if (Tracks[i] != other.Tracks[i])
            {
                return false;
            }
        }
        return true;
    }

    public override int GetHashCode()
    {
        int hash = Name.GetHashCode();
        foreach (Track track in Tracks)
        {
            hash = HashCode.Combine(hash, track);
        }
        return hash;
    }

    protected virtual bool PrintMembers(StringBuilder builder)
    {
        int total = 0;
        foreach (Track track in Tracks)
        {
            total += track.Seconds;
        }
        builder.Append($"{Name}, {Tracks.Length} tracks, {total / 60}:{total % 60:00}");
        return true;
    }
}
