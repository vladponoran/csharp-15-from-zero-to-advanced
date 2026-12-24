// Listing 40.3: what a queue can do, and what it cannot do
const int PerMinute = 10;                                      // so many readers can be served in a minute

Show("steady,  9 per minute", _ => 9);
Show("bursts, 45 every 5 minutes", minute => minute % 5 == 0 ? 45 : 0);
Show("steady, 12 per minute", _ => 12);

static void Show(string title, Func<int, int> arrivals)
{
    int waiting = 0, longest = 0;
    var line = new List<int>();
    for (int minute = 0; minute < 60; minute++)
    {
        waiting += arrivals(minute);
        longest = Math.Max(longest, waiting);
        waiting -= Math.Min(waiting, PerMinute);
        if (minute % 10 == 9)
        {
            line.Add(waiting);
        }
    }
    Console.WriteLine($"{title,-27} longest line {longest,3}, left over after 10, 20, ... 60 minutes: {string.Join(" ", line)}");
}
