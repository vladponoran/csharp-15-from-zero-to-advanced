// LibraryCatalog.cs: the books of a library, each with its stock
sealed class LibraryCatalog
{
    private (Book Book, Stock Stock)[] entries = [];

    public int Count => entries.Length;

    public bool Add(Book book, int copies)
    {
        int index = IndexOf(book.Isbn);
        if (index >= 0)
        {
            if (entries[index].Book != book)
            {
                throw new ArgumentException($"Another book already has ISBN {book.Isbn}.");
            }
            entries[index].Stock = entries[index].Stock with { Total = entries[index].Stock.Total + copies };
            return false;                                // a known book: only more copies
        }
        entries = [.. entries, (book, new Stock(copies, 0))];
        return true;
    }

    public (Book Book, Stock Stock) Find(Isbn isbn)
    {
        int index = IndexOf(isbn);
        return index >= 0 ? entries[index] : throw new KeyNotFoundException($"No book has ISBN {isbn}.");
    }

    public (bool Done, string Message) Lend(Isbn isbn)
    {
        int index = IndexOf(isbn);
        if (index < 0)
        {
            return (false, $"unknown ISBN {isbn}");
        }
        var (book, stock) = entries[index];
        if (stock.Available == 0)
        {
            return (false, $"no copy of {book.Title} is available");
        }
        entries[index].Stock = stock.Lend();
        return (true, $"lent {book.Title}, {entries[index].Stock.Available} left");
    }

    public void Return(Isbn isbn)
    {
        int index = IndexOf(isbn);
        entries[index].Stock = entries[index].Stock.Return();
    }

    public Book Correct(Isbn isbn, Book corrected)
    {
        int index = IndexOf(isbn);
        if (corrected.Isbn != isbn)
        {
            throw new ArgumentException("A correction cannot change the ISBN.");
        }
        Book old = entries[index].Book;
        entries[index].Book = corrected;
        return old;
    }

    public (int Titles, int Copies, int OnLoan) Totals()
    {
        int copies = 0, onLoan = 0;
        foreach (var (_, stock) in entries)
        {
            copies += stock.Total;
            onLoan += stock.OnLoan;
        }
        return (entries.Length, copies, onLoan);
    }

    public (Book Oldest, Book Newest) Extremes()
    {
        Book oldest = entries[0].Book, newest = entries[0].Book;
        foreach (var (book, _) in entries)
        {
            if (book.Year < oldest.Year)
            {
                oldest = book;
            }
            if (book.Year > newest.Year)
            {
                newest = book;
            }
        }
        return (oldest, newest);
    }

    public (Genre Genre, int Titles)[] CountByGenre()
    {
        Genre[] genres = Enum.GetValues<Genre>();
        (Genre Genre, int Titles)[] counts = new (Genre, int)[genres.Length];
        for (int i = 0; i < genres.Length; i++)
        {
            counts[i] = (genres[i], 0);
            foreach (var (book, _) in entries)
            {
                if (book.Genre == genres[i])
                {
                    counts[i].Titles++;
                }
            }
        }
        return counts;
    }

    private int IndexOf(Isbn isbn)
    {
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Book.Isbn == isbn)
            {
                return i;
            }
        }
        return -1;
    }
}
