// Listing 42.4: a text that does not fit the class exactly
#:property PublishAot=false
using System.Text.Json;

Read("complete", """{"Title":"Dune","Year":1965,"Subtitle":"A novel"}""");
Read("Year is missing", """{"Title":"Dune"}""");
Read("both are missing", "{}");
Read("something unknown", """{"Title":"Dune","Year":1965,"Color":"red"}""");
Read("another order", """{ "Year" : 1965, "Title" : "Dune" }""");
Read("other letters", """{"title":"Dune","YEAR":1965}""");
Read("null for a string", """{"Title":null,"Year":1965}""");
Read("twice", """{"Title":"Dune","Title":"Emma","Year":1965}""");
Read("the text null", "null");

static void Read(string what, string json)
{
    Book? book = JsonSerializer.Deserialize<Book>(json);
    Console.WriteLine($"{what,-18} {(book is null ? "no book at all" : $"title {Quoted(book.Title)}, year {book.Year}, subtitle {Quoted(book.Subtitle)}")}");
}

static string Quoted(string? text) => text is null ? "null" : $"'{text}'";

record Book(string Title, int Year)
{
    public string Subtitle { get; init; } = "(none)";
}
