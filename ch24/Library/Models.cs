namespace Library;

public record Book(string Isbn, string Title, string Author, int Year)
{
    public override string ToString() => $"{Title} ({Year})";
}

public record Member(int Id, string Name)
{
    public override string ToString() => $"#{Id} {Name}";
}

public record Problem(string Message);

public union Result<T>(T, Problem);
