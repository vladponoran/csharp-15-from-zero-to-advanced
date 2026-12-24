// Listing 13.24: nested classes: a private helper type, and access to the outer class's members
Playlist playlist = new Playlist("Road trip");
playlist.Add("Morning Drive", 213);
playlist.Add("Open Road", 295);
playlist.Add("Night Highway", 354);
playlist.Print();
Console.WriteLine($"total: {playlist.FormatTotal()}");

Playlist.Stats stats = playlist.GetStats();         // a public nested class: usable outside, with its full name
Console.WriteLine($"{stats.Count} songs, the longest is {stats.Longest}");

class Playlist
{
    private readonly string name;
    private Entry[] entries = new Entry[2];
    private int count;

    public Playlist(string name)
    {
        this.name = name;
    }

    public void Add(string title, int seconds)
    {
        if (count == entries.Length)
        {
            Array.Resize(ref entries, entries.Length * 2);
        }
        entries[count] = new Entry(this, title, seconds);
        count++;
    }

    public void Print()
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(entries[i].Format());
        }
    }

    public string FormatTotal()
    {
        int total = 0;
        for (int i = 0; i < count; i++)
        {
            total += entries[i].Seconds;
        }
        return $"{total / 60}:{total % 60:D2}";
    }

    public Stats GetStats()
    {
        Stats result = new Stats();
        result.Count = count;
        result.Longest = "";
        int max = -1;
        for (int i = 0; i < count; i++)
        {
            if (entries[i].Seconds > max)
            {
                max = entries[i].Seconds;
                result.Longest = entries[i].Title;
            }
        }
        return result;
    }

    // Private nested class: an implementation detail, invisible outside Playlist
    private class Entry
    {
        private readonly Playlist owner;
        public readonly string Title;
        public readonly int Seconds;

        public Entry(Playlist owner, string title, int seconds)
        {
            this.owner = owner;
            Title = title;
            Seconds = seconds;
        }

        // A nested class can use the private members of the outer class, through an object
        public string Format() => $"[{owner.name}] {Title} ({Seconds / 60}:{Seconds % 60:D2})";
    }

    public class Stats
    {
        public int Count;
        public string Longest = "";
    }
}
