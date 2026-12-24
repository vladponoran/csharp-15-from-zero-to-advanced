// Listing 43.10: dates and times in JSON
#:property PublishAot=false
using System.Text.Json;

var loan = new Loan(
    new DateOnly(2027, 1, 11), new TimeOnly(18, 5), new DateTimeOffset(2027, 1, 11, 18, 5, 0, TimeSpan.FromHours(2)),
    new DateTime(2027, 1, 11, 16, 5, 0, DateTimeKind.Utc), new DateTime(2027, 1, 11, 16, 5, 0), TimeSpan.FromHours(26.5));
string json = JsonSerializer.Serialize(loan, new JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(json);
Loan copy = JsonSerializer.Deserialize<Loan>(json)!;
Console.WriteLine($"equal: {copy == loan}, kinds {copy.InUtc.Kind} and {copy.NoKind.Kind}");

Read<DateOnly>("\"2027-1-11\"");
Read<DateOnly>("\"11.01.2027\"");
Read<DateOnly>("\"2027-01-11T18:05:00\"");
Read<DateTime>("\"2027-01-11\"");
Read<DateTimeOffset>("\"2027-01-11T18:05:00Z\"");
Read<DateTimeOffset>("\"2027-01-11 18:05:00Z\"");
Read<TimeSpan>("\"24:00:00\"");

static void Read<T>(string json)
{
    try
    {
        Console.WriteLine($"{typeof(T).Name} {json}: {JsonSerializer.Serialize(JsonSerializer.Deserialize<T>(json))}");
    }
    catch (JsonException)
    {
        Console.WriteLine($"{typeof(T).Name} {json}: refused");
    }
}

record Loan(DateOnly Day, TimeOnly Time, DateTimeOffset Moment, DateTime InUtc, DateTime NoKind, TimeSpan Length);
