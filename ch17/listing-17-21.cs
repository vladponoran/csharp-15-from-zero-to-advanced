// Listing 17.21: The template method pattern: a fixed algorithm with replaceable steps
string[] titles = ["Dune", "Emma", "Ulysses"];
int[] loans = [12, 3, 7];

Report[] reports = [new TextReport(), new CsvReport()];
foreach (Report report in reports)
{
    report.Print(titles, loans);
    Console.WriteLine();
}

abstract class Report
{
    // The template method: public, not virtual, so the order of the steps cannot change
    public void Print(string[] titles, int[] loans)
    {
        WriteHeader();
        int total = 0;
        for (int i = 0; i < titles.Length; i++)
        {
            WriteRow(i + 1, titles[i], loans[i]);
            total += loans[i];
        }
        WriteFooter(total);
    }

    // Required steps: every report must provide them
    protected abstract void WriteHeader();
    protected abstract void WriteRow(int position, string title, int loans);

    // An optional step (a "hook"): a default that derived classes may replace
    protected virtual void WriteFooter(int total) => Console.WriteLine($"Total loans: {total}");
}

class TextReport : Report
{
    protected override void WriteHeader()
    {
        Console.WriteLine("Most borrowed titles");
        Console.WriteLine("--------------------");
    }

    protected override void WriteRow(int position, string title, int loans) =>
        Console.WriteLine($"{position}. {title,-10} {loans,3}");
}

class CsvReport : Report
{
    protected override void WriteHeader() => Console.WriteLine("position,title,loans");

    protected override void WriteRow(int position, string title, int loans) =>
        Console.WriteLine($"{position},\"{title}\",{loans}");

    // CSV files have no footer line
    protected override void WriteFooter(int total) { }
}
