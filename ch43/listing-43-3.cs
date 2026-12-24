// Listing 43.3: DateTimeOffset, a moment and the place where it was written down
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateTimeOffset bucharest = new(2027, 1, 11, 18, 0, 0, TimeSpan.FromHours(2));
DateTimeOffset london = new(2027, 1, 11, 16, 0, 0, TimeSpan.Zero);
DateTimeOffset kolkata = new(2027, 1, 11, 21, 30, 0, new TimeSpan(5, 30, 0));

Console.WriteLine($"{bucharest:O}\n{london:O}\n{kolkata:O}");
Console.WriteLine($"equal: {bucharest == london}, {london == kolkata}; the same digits as well: {bucharest.EqualsExact(london)}");
Console.WriteLine($"different moments in a set: {new HashSet<DateTimeOffset> { bucharest, london, kolkata }.Count}");
Console.WriteLine($"in New York it is {bucharest.ToOffset(TimeSpan.FromHours(-5)):HH:mm}");

// Sorted by the moment, not by the digits
DateTimeOffset[] calls = [bucharest.AddMinutes(-30), kolkata.AddHours(-1), london.AddMinutes(10)];
Console.WriteLine(string.Join(", ", calls.Order().Select(c => $"{c:HH:mm zzz}")));

// The offset has to agree with the kind of the DateTime
Console.WriteLine($"from UTC: {new DateTimeOffset(DateTime.UnixEpoch):O}");
try
{
    _ = new DateTimeOffset(DateTime.UnixEpoch, TimeSpan.FromHours(2));
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}
DateTimeOffset converted = new DateTime(2027, 7, 1, 12, 0, 0);     // allowed without a cast, and it depends on the computer
Console.WriteLine($"without a kind it gets the offset of this computer: {converted.Offset == TimeZoneInfo.Local.GetUtcOffset(converted)}");

// Unix time: seconds since 1970, in UTC
long seconds = bucharest.ToUnixTimeSeconds();
Console.WriteLine($"{seconds} is {DateTimeOffset.FromUnixTimeSeconds(seconds):O}");
Console.WriteLine($"milliseconds taken for seconds: {Read(1_799_683_200_000)}");
Console.WriteLine($"seconds taken for milliseconds: {DateTimeOffset.FromUnixTimeMilliseconds(seconds):O}");

static string Read(long value)
{
    try
    {
        return $"{DateTimeOffset.FromUnixTimeSeconds(value):O}";
    }
    catch (ArgumentOutOfRangeException e)
    {
        return e.GetType().Name;
    }
}
