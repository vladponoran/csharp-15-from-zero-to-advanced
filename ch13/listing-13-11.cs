// Listing 13.11: non-nullable fields, constructors and [MemberNotNull]
using System.Diagnostics.CodeAnalysis;

Report daily = new Report("Daily sales");
daily.AddLine("12 orders");
daily.AddLine("3 returns");
Console.WriteLine(daily.Render());

Report empty = new Report();
Console.WriteLine(empty.Render());

empty.Clear("Weekly sales");
empty.AddLine("80 orders");
Console.WriteLine(empty.Render());

class Report
{
    private string title;                           // non-nullable: every constructor must set it
    private string[] lines;
    private int count;

    public Report(string title)
    {
        Clear(title);                               // the helper sets both fields
    }

    public Report() : this("Untitled")
    {
    }

    [MemberNotNull(nameof(title), nameof(lines))]   // promises: after Clear, both fields are not null
    public void Clear(string newTitle)
    {
        title = newTitle;
        lines = new string[4];
        count = 0;
    }

    public void AddLine(string line)
    {
        lines[count] = line;
        count++;
    }

    public string Render() => $"[{title}] {count} line(s): {string.Join("; ", lines[..count])}";
}
