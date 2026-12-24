namespace Lectern.Services;

// Where the data of a book come from. Whoever uses this does not know that it is a service on the internet.
public interface ITitleSource
{
    Task<Lookup> FindAsync(Ean ean, CancellationToken token);
}

// Four different answers, because the librarian has to do four different things. A Book is complete, and its name is not empty.
public union Lookup(Book, Incomplete, NotKnown, NoAnswer);

public sealed record Incomplete(string Name, int? Year, string? Author, int? Pages);    // somebody has to look into the book
public sealed record NotKnown;                                                  // somebody has to type everything
public sealed record NoAnswer(string Reason);                                   // nobody has to type anything: ask again later
