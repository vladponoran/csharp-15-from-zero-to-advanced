// Exercise 50.5: a choice, a format and a destination
using System.Net;

Book[] books = [new("Dune", 412), new("Emma", 474), new("Tom & Jerry; a study", 90)];

Export.Write(books, new CsvFormat(), Console.Out);
Export.Write(books.Where(book => book.Pages >= 450), new HtmlFormat(), Console.Out);
Export.Write(books, new MarkdownFormat(), Console.Out);                            // new, and nothing else was changed

public sealed record Book(string Title, int Pages);

public interface IBookFormat
{
    string Begin => "";
    string Line(Book book);
    string End => "";
}

public static class Export
{
    public static void Write(IEnumerable<Book> books, IBookFormat format, TextWriter output)
    {
        output.Write(format.Begin);
        foreach (Book book in books)
        {
            output.Write(format.Line(book));
        }
        output.Write(format.End);
    }
}

public sealed class CsvFormat : IBookFormat
{
    public string Line(Book book) => $"{Quote(book.Title)};{book.Pages}\n";

    private static string Quote(string text) => text.AsSpan().ContainsAny(";\"\r\n") ? $"\"{text.Replace("\"", "\"\"")}\"" : text;
}

public sealed class HtmlFormat : IBookFormat
{
    public string Begin => "<ul>\n";
    public string Line(Book book) => $"<li>{WebUtility.HtmlEncode(book.Title)} ({book.Pages})</li>\n";
    public string End => "</ul>\n";
}

public sealed class MarkdownFormat : IBookFormat
{
    public string Line(Book book) => $"- {book.Title}, {book.Pages} pages\n";
}
