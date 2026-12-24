// Book.cs: the immutable description of a title
enum Genre
{
    Fiction,
    Science,
    History,
}

record Author(string Name, int Born);

record Book(Isbn Isbn, string Title, Author Author, int Year, Genre Genre)
{
    public string Title { get; init; } = string.IsNullOrWhiteSpace(Title)
        ? throw new ArgumentException("A title is required.", nameof(Title))
        : Title.Trim();

    public override string ToString() => $"{Title} ({Author.Name}, {Year})";
}
