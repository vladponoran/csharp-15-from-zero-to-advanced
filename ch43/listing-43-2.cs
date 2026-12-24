// Listing 43.2: a DateTime and its Kind
var plain = new DateTime(2027, 1, 11, 18, 0, 0);
var utc = new DateTime(2027, 1, 11, 18, 0, 0, DateTimeKind.Utc);
var local = new DateTime(2027, 1, 11, 18, 0, 0, DateTimeKind.Local);

Console.WriteLine($"{plain.Kind}, {utc.Kind}, {local.Kind}");
Console.WriteLine($"DateTime.Now is {DateTime.Now.Kind}, UtcNow is {DateTime.UtcNow.Kind}, Today is {DateTime.Today.Kind}");
Console.WriteLine($"equal: {plain == utc} {utc == local}, difference {utc - local}");          // Kind plays no part

// Converting: a DateTime without a kind is taken for whatever is convenient
TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset(plain);
Console.WriteLine($"ToUniversalTime treats it as local: {plain.ToUniversalTime() == plain - offset}");
Console.WriteLine($"ToLocalTime treats it as UTC:       {plain.ToLocalTime() == plain + TimeZoneInfo.Local.GetUtcOffset(utc)}");
Console.WriteLine($"twice in the same direction: UTC stays UTC: {utc.ToUniversalTime() == utc}");

DateTime repaired = DateTime.SpecifyKind(plain, DateTimeKind.Utc);  // the same digits with another label
Console.WriteLine($"after SpecifyKind: {repaired:O}");
Console.WriteLine($"before:            {plain:O}");
Console.WriteLine($"arithmetic keeps the kind: {utc.AddDays(1).Kind}, Date too: {utc.Date.Kind}");
