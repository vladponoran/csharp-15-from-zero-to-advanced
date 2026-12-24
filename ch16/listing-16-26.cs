// Listing 16.26: copies with MemberwiseClone: shallow and deep
Playlist original = new Playlist("Road trip", ["Highway", "Rain", "Coast"]);
Playlist shallow = original.ShallowCopy();
Playlist deep = original.DeepCopy();

shallow.Rename("Road trip (copy)");                 // a field of the copy: the original keeps its name
shallow.Replace(0, "Motorway");                     // an element of the shared array: both see it

Console.WriteLine($"original: {original}");
Console.WriteLine($"shallow:  {shallow}");
Console.WriteLine($"deep:     {deep}");
Console.WriteLine($"constructors run: {Playlist.Created}, copies are new objects: {!object.ReferenceEquals(original, shallow)}");

class Playlist
{
    private string name;
    private string[] tracks;

    public Playlist(string name, string[] tracks)
    {
        this.name = name;
        this.tracks = tracks;
        Created++;
    }

    public static int Created { get; private set; }

    public void Rename(string newName) => name = newName;
    public void Replace(int index, string track) => tracks[index] = track;

    public Playlist ShallowCopy() => (Playlist)MemberwiseClone();     // copies the fields, not what they refer to

    public Playlist DeepCopy()
    {
        Playlist copy = (Playlist)MemberwiseClone();
        copy.tracks = (string[])tracks.Clone();     // a new array for the copy
        return copy;
    }

    public override string ToString() => $"{name}: {string.Join(", ", tracks)}";
}
