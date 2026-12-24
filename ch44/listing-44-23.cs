// Listing 44.23: a pattern checks the form, not the meaning
using System.Globalization;
using System.Text.RegularExpressions;

foreach (string text in new[] { "2027-04-16", "2027-02-30", "2027-99-99", "16.04.2027" })
{
    bool form = Regex.IsMatch(text, @"^\d{4}-\d\d-\d\d\z");
    bool date = DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    Console.WriteLine($"{text}: form {form,-5} date {date}");
}

// A number up to 255, first as a pattern, then as a number
string[] numbers = ["0", "255", "256", "007", "-1", "1000"];
Console.WriteLine($"pattern: {string.Join(" ", numbers.Where(n => Regex.IsMatch(n, @"^(?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\z")))}");
Console.WriteLine($"number:  {string.Join(" ", numbers.Where(n => byte.TryParse(n, NumberStyles.None, CultureInfo.InvariantCulture, out _)))}");

// An ISBN has a check digit. The pattern brings it into one form, and the calculation decides
foreach (string text in new[] { "978-0-441-01359-3", "978 0441013593", "978-0441013539", "978-044101359" })
{
    string digits = Regex.Replace(text, "[- ]", "");
    bool form = Regex.IsMatch(digits, @"^97[89][0-9]{10}\z");
    int sum = form ? digits.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum() : -1;
    Console.WriteLine($"{text,-18} form {form,-5} check digit {sum % 10 == 0}");
}

// An e-mail address: something, @, something with a dot. Only a message can prove more
foreach (string text in new[] { "ana@example.com", "o'hara+books@mail.example.org", "ana@example", "ana at example.com", "a@b.c d" })
{
    Console.WriteLine($"{text,-30} {Regex.IsMatch(text, @"^[^@\s]+@[^@\s]+\.[^@\s]+\z")}");
}
