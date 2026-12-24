// Listing 47.28: attributes that make the compiler speak (build only)
using System.Diagnostics.CodeAnalysis;

var desk = new Desk();
desk.Give("Dune");                                             // old, but it still works
desk.GiveAway("Dune");                                         // no longer allowed
desk.Take("Dune");                                             // with a number and an address of its own
desk.Predict("Dune");                                          // may change or disappear
string text = desk.Find(null);
Console.WriteLine(text.Length);

class Desk
{
    [Obsolete("Use Lend instead.")]
    public void Give(string title) { }

    [Obsolete("Books are not given away.", error: true)]
    public void GiveAway(string title) { }

    [Obsolete("Use Return instead.", DiagnosticId = "LIB001", UrlFormat = "https://example.com/messages/{0}")]
    public void Take(string title) { }

    [Experimental("LIB100")]
    public void Predict(string title) { }

    [return: NotNullIfNotNull(nameof(isbn))]
    public string? Find(string? isbn) => isbn;
}
