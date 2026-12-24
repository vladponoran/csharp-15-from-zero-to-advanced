// Listing 43.23: from the clock on the wall to a moment, with a decision for the difficult hours
TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");
foreach (DateTime wall in new DateTime[] { new(2027, 1, 11, 9, 0, 0), new(2027, 3, 28, 3, 30, 0), new(2027, 10, 31, 3, 30, 0) })
{
    Console.WriteLine($"{wall:yyyy-MM-dd HH:mm}: {zone.ToMoment(wall):yyyy-MM-dd HH:mm zzz}, the second time: {zone.ToMoment(wall, second: true):yyyy-MM-dd HH:mm zzz}");
}

static class TimeZoneExtensions
{
    extension(TimeZoneInfo zone)
    {
        // A time in the gap is moved forward by the length of the gap. Of a time that exists twice, the first is taken unless the caller wants the second.
        public DateTimeOffset ToMoment(DateTime wall, bool second = false)
        {
            wall = DateTime.SpecifyKind(wall, DateTimeKind.Unspecified);        // a time in this zone, whatever it was before
            if (zone.IsAmbiguousTime(wall))
            {
                TimeSpan[] offsets = zone.GetAmbiguousTimeOffsets(wall);
                return new DateTimeOffset(wall, second ? offsets.Min() : offsets.Max());
            }
            if (zone.IsInvalidTime(wall))
            {
                TimeSpan before = zone.GetUtcOffset(wall.AddDays(-1));          // the offset that was valid until the gap
                return TimeZoneInfo.ConvertTime(new DateTimeOffset(wall, before), zone);
            }
            return new DateTimeOffset(wall, zone.GetUtcOffset(wall));
        }
    }
}
