#define AUDIT                                           // this file always wants its audit

static class Returns
{
    public static void Take(string title)
    {
        Trail.Write($"returned: {title}");
        Console.WriteLine($"{title} is back");
    }
}
