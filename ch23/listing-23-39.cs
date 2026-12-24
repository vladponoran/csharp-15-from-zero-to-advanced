// Listing 23.39: when the library adds a member with the same name
ReportV1 oldReport = new ReportV1("Loans", 42);
ReportV2 newReport = new ReportV2("Loans", 42);

// The same source line, compiled against two versions of the library
Console.WriteLine($"version 1: {oldReport.Summary()}");
Console.WriteLine($"version 2: {newReport.Summary()}");

// Version 1 of a class from a library: no Summary method
sealed class ReportV1(string title, int count)
{
    public string Title => title;
    public int Count => count;
}

// Version 2 of the same class: the library added its own Summary
sealed class ReportV2(string title, int count)
{
    public string Title => title;
    public int Count => count;
    public string Summary() => $"{title}";       // a different idea of a summary
}

// Our extension methods, written against version 1
static class ReportExtensions
{
    public static string Summary(this ReportV1 report) => $"{report.Title}: {report.Count} items";
    public static string Summary(this ReportV2 report) => $"{report.Title}: {report.Count} items";
}
