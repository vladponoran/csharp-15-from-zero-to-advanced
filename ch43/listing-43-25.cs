// Listing 43.25: a country changes its rules
var summerTime = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
    DateTime.MinValue.Date, DateTime.MaxValue.Date, TimeSpan.FromHours(1),
    TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 3, 0, 0), month: 3, week: 5, DayOfWeek.Sunday),
    TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 4, 0, 0), month: 10, week: 5, DayOfWeek.Sunday));
TimeZoneInfo old = TimeZoneInfo.CreateCustomTimeZone("Ruritania", TimeSpan.FromHours(2), "Ruritania", "standard", "summer", [summerTime]);
// The new law: no summer time any more
TimeZoneInfo updated = TimeZoneInfo.CreateCustomTimeZone("Ruritania", TimeSpan.FromHours(2), "Ruritania", "standard");

DateTime reading = new(2027, 7, 1, 18, 0, 0);                      // the poster says: 1 July, 18:00
DateTime savedAsUtc = TimeZoneInfo.ConvertTimeToUtc(reading, old);
DateTimeOffset savedWithOffset = new(reading, old.GetUtcOffset(reading));
(DateTime Wall, string Zone) savedAsAgreed = (reading, "Ruritania");

Console.WriteLine($"under the old rules:  {TimeZoneInfo.ConvertTimeFromUtc(savedAsUtc, old):HH:mm}, {savedWithOffset:HH:mm zzz}, {savedAsAgreed.Wall:HH:mm} {savedAsAgreed.Zone}");
Console.WriteLine($"UTC, new rules:       {TimeZoneInfo.ConvertTimeFromUtc(savedAsUtc, updated):HH:mm}");
Console.WriteLine($"offset, new rules:    {TimeZoneInfo.ConvertTime(savedWithOffset, updated):HH:mm zzz}");
Console.WriteLine($"agreed time and zone: {savedAsAgreed.Wall:HH:mm}, which is now {TimeZoneInfo.ConvertTimeToUtc(savedAsAgreed.Wall, updated):HH:mm} UTC");
