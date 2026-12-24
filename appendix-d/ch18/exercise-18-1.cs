// Exercise 18.1: a media player built on two interfaces
IPlayable[] queue = [new Song("Blue in Green", 337), new Podcast("History Hour", 2_710), new RadioStream("Jazz FM")];

int total = 0;
foreach (IPlayable item in queue)
{
    Console.WriteLine(item.Play());
    if (item is IPausable pausable)
    {
        pausable.Pause();
        Console.WriteLine($"  paused: {pausable.IsPaused}");
        pausable.Resume();
    }
    else
    {
        Console.WriteLine("  cannot be paused");
    }
    if (item.Seconds > 0)
    {
        total += item.Seconds;
    }
}
Console.WriteLine($"Recorded length of the queue: {total / 60} min {total % 60} s");

interface IPlayable
{
    string Title { get; }
    int Seconds { get; }                        // 0 for live streams
    string Play();
}

interface IPausable : IPlayable
{
    bool IsPaused { get; }
    void Pause();
    void Resume();
}

class Song(string title, int seconds) : IPausable
{
    public string Title => title;
    public int Seconds => seconds;
    public bool IsPaused { get; private set; }
    public string Play() => $"Song: {Title} ({Seconds / 60}:{Seconds % 60:D2})";
    public void Pause() => IsPaused = true;
    public void Resume() => IsPaused = false;
}

class Podcast(string title, int seconds) : IPausable
{
    private int position;

    public string Title => title;
    public int Seconds => seconds;
    public bool IsPaused { get; private set; }
    public string Play() => $"Podcast: {Title}, from second {position}";

    public void Pause()
    {
        IsPaused = true;
        position = 120;                         // a real player would remember where it stopped
    }

    public void Resume() => IsPaused = false;
}

class RadioStream(string station) : IPlayable
{
    public string Title => station;
    public int Seconds => 0;
    public string Play() => $"Live: {Title}";
}
