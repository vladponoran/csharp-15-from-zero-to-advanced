#:property PublishAot=false
// Listing 51.4: a report that takes too long
using System.Diagnostics;
using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string text = Samples.Text(lines: 60_000);

long start = Stopwatch.GetTimestamp();
Loan[] loans = Yearbook.Read(text);
long read = Stopwatch.GetTimestamp();
int readers = Yearbook.CountReaders(loans);
long counted = Stopwatch.GetTimestamp();
string table = Yearbook.Table(loans);
long end = Stopwatch.GetTimestamp();

Console.WriteLine($"{loans.Length} loans, {readers} readers, {table.Length} characters");
Show("read", start, read);
Show("count the readers", read, counted);
Show("make the table", counted, end);
Show("everything", start, end);

static void Show(string what, long from, long to) =>
    Console.WriteLine($"{what,-18} {Stopwatch.GetElapsedTime(from, to).TotalMilliseconds,6:0} ms");

public record Loan(DateOnly Day, string Title, string Reader);

public static class Yearbook
{
    public static Loan[] Read(string text)
    {
        var loans = new List<Loan>();
        foreach (string line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] parts = line.Split(';');
            loans.Add(new Loan(DateOnly.ParseExact(parts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture), parts[1], parts[2]));
        }
        return [.. loans];
    }

    public static int CountReaders(Loan[] loans)
    {
        var known = new List<string>();
        foreach (Loan loan in loans)
        {
            if (!known.Contains(loan.Reader))
            {
                known.Add(loan.Reader);
            }
        }
        return known.Count;
    }

    public static string Table(Loan[] loans)
    {
        var table = new StringBuilder();
        foreach (var month in loans.GroupBy(loan => loan.Day.Month).OrderBy(month => month.Key))
        {
            var best = month.GroupBy(loan => loan.Title).OrderByDescending(title => title.Count()).ThenBy(title => title.Key, StringComparer.Ordinal).First();
            table.AppendLine($"{month.Key,2}  {month.Count(),5} loans, most often {best.Key}");
        }
        return table.ToString();
    }
}

public static class Samples
{
    public static string Text(int lines)
    {
        var random = new Random(51);
        var text = new StringBuilder();
        for (int i = 0; i < lines; i++)
        {
            DateOnly day = new DateOnly(2026, 1, 1).AddDays(random.Next(365));
            text.Append($"{day:yyyy-MM-dd};Title {random.Next(2_000)};Reader {random.Next(9_000)}\n");
        }
        return text.ToString();
    }
}
