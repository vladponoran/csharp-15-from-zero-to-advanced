// Listing 14.24: the complete order of initialization, with a primary constructor
Report report = new Report("sales") { Footer = "end" };
Console.WriteLine($"title {report.Title}, tags {report.TagCount}, footer {report.Footer}");
Console.WriteLine();
Report quick = new Report();
Console.WriteLine($"title {quick.Title}, tags {quick.TagCount}, footer {quick.Footer}");

class Report(string title, int pages = 1, params string[] tags)
{
    private readonly int created = Number("field initializer: created", 1);

    public string Title { get; } = Text($"property initializer: Title = {title}", title);

    public int TagCount { get; } = Number($"property initializer: TagCount = {tags.Length}", tags.Length);

    public int Pages { get; } = Number($"property initializer: Pages = {pages}", pages);

    public string Footer
    {
        get;
        set => field = Text($"object initializer: Footer = {value}", value);
    } = Text("property initializer: Footer", "(none)");

    public Report() : this("untitled", 2, "draft", "internal")
    {
        Console.WriteLine($"  secondary constructor body, created = {created}");
    }

    private static string Text(string message, string value)    // static: usable in initializers
    {
        Console.WriteLine($"  {message}");
        return value;
    }

    private static int Number(string message, int value)
    {
        Console.WriteLine($"  {message}");
        return value;
    }
}
