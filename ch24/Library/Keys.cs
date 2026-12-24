namespace Library;

public sealed class BookByIsbn : IKeyOf<string, Book>
{
    public string KeyOf(Book item) => item.Isbn;
}

public sealed class MemberById : IKeyOf<int, Member>
{
    public int KeyOf(Member item) => item.Id;
}

public sealed class ByAuthorThenYear : IComparer<Book>
{
    public int Compare(Book? x, Book? y)
    {
        if (x is null || y is null)
        {
            return x is null ? (y is null ? 0 : -1) : 1;   // null first, as Comparer<T>.Default does
        }
        int byAuthor = string.Compare(x.Author, y.Author, StringComparison.Ordinal);
        return byAuthor != 0 ? byAuthor : x.Year.CompareTo(y.Year);
    }
}
