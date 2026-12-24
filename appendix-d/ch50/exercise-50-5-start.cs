// Exercise 50.5: a class that has to be changed every week
var export = new Export { Format = "csv" };
export.Run([("Dune", 412), ("Emma", 474)]);
export.Format = "html";
export.Run([("Dune", 412), ("Emma", 474)]);

public class Export
{
    public string Format = "csv";
    public bool OnlyLongBooks;

    public void Run((string Title, int Pages)[] books)
    {
        string text = "";
        foreach (var book in books)
        {
            if (OnlyLongBooks && book.Pages < 450)
            {
                continue;
            }
            if (Format == "csv")
            {
                text += book.Title + ";" + book.Pages + "\n";
            }
            else if (Format == "html")
            {
                text += "<li>" + book.Title + " (" + book.Pages + ")</li>\n";
            }
        }
        if (Format == "html")
        {
            text = "<ul>\n" + text + "</ul>\n";
        }
        Console.Write(text);
    }
}
