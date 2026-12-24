// Listing 43.19: time zones and their names
foreach (string id in new[] { "Europe/Bucharest", "GTB Standard Time", "Asia/Kolkata", "UTC", "Europe/Bukarest" })
{
    Console.WriteLine(TimeZoneInfo.TryFindSystemTimeZoneById(id, out TimeZoneInfo? zone)
        ? $"{id,-19}found: Id {zone.Id}, base offset {zone.BaseUtcOffset}, changes its clocks: {zone.SupportsDaylightSavingTime}, IANA name: {zone.HasIanaId}"
        : $"{id,-19}not found");
}
try
{
    TimeZoneInfo.FindSystemTimeZoneById("Europe/Bukarest");
}
catch (TimeZoneNotFoundException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

// The two families of names
TimeZoneInfo.TryConvertIanaIdToWindowsId("Europe/Bucharest", out string? windows);
TimeZoneInfo.TryConvertWindowsIdToIanaId("GTB Standard Time", out string? iana);
TimeZoneInfo.TryConvertWindowsIdToIanaId("GTB Standard Time", "GR", out string? greek);
Console.WriteLine($"Europe/Bucharest -> {windows} -> {iana}, for Greece {greek}");

TimeZoneInfo bucharest = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"), athens = TimeZoneInfo.FindSystemTimeZoneById("Europe/Athens");
Console.WriteLine($"the same rules: {bucharest.HasSameRules(athens)}, equal: {bucharest.Equals(athens)}");
Console.WriteLine($"asked again, the same object: {ReferenceEquals(bucharest, TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"))}");
