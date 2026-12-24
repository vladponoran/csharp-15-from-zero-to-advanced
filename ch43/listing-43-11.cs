// Listing 43.11: a length of time, its parts and its total
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeSpan span = new(1, 2, 30, 15);                                 // days, hours, minutes, seconds
Console.WriteLine($"{span}: Days {span.Days}, Hours {span.Hours}, Minutes {span.Minutes}, Seconds {span.Seconds}");
Console.WriteLine($"TotalDays {span.TotalDays:0.###}, TotalHours {span.TotalHours:0.###}, TotalMinutes {span.TotalMinutes}, TotalSeconds {span.TotalSeconds}");

Console.WriteLine($"an hour and a half: {TimeSpan.FromHours(1.5)}, {TimeSpan.FromHours(1, 30)}, {TimeSpan.FromMinutes(90)}, {new TimeSpan(1, 30, 0)}");
Console.WriteLine($"100 minutes: {TimeSpan.FromMinutes(100)}, 36 hours: {TimeSpan.FromHours(36)}");
Console.WriteLine($"a third of a second: {TimeSpan.FromSeconds(1.0 / 3)}, one tick: {new TimeSpan(1)}");
Console.WriteLine($"microseconds: {TimeSpan.FromMicroseconds(250)}, Microseconds {TimeSpan.FromMicroseconds(1250).Microseconds}, Milliseconds {TimeSpan.FromMicroseconds(1250).Milliseconds}");

TimeSpan late = TimeSpan.FromMinutes(-90);
Console.WriteLine($"negative: {late}, Hours {late.Hours}, Minutes {late.Minutes}, Duration {late.Duration()}, sign {Math.Sign(late.Ticks)}");
Console.WriteLine($"the longest: {TimeSpan.MaxValue}, about {TimeSpan.MaxValue.TotalDays / 365.25:0} years");
try
{
    Console.WriteLine(TimeSpan.FromDays(20_000_000));
}
catch (Exception e) when (e is OverflowException or ArgumentOutOfRangeException)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}");
}
