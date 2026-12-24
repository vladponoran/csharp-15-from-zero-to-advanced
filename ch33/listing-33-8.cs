// Listing 33.8: IQueryable<T>: a query that is kept as an expression tree until a provider runs it
#:property PublishAot=false
Book[] books =
[
    new("Dune", "Herbert", 1965), new("Emma", "Austen", 1815),
    new("The Dispossessed", "Le Guin", 1974), new("Persuasion", "Austen", 1817),
];

// The same query, on IEnumerable<T> and on IQueryable<T>
IEnumerable<string> local = books.Where(b => b.Year > 1900).OrderBy(b => b.Title).Select(b => b.Title);
IQueryable<string> queried = books.AsQueryable().Where(b => b.Year > 1900).OrderBy(b => b.Title).Select(b => b.Title);

Console.WriteLine($"IEnumerable: {local.GetType().Name}");
Console.WriteLine($"IQueryable:  {queried.GetType().Name}, element type {queried.ElementType.Name}");
Console.WriteLine($"provider:    {queried.Provider.GetType().Name}");
Console.WriteLine($"expression:  {queried.Expression}");
Console.WriteLine($"results:     {string.Join(", ", local)} / {string.Join(", ", queried)}");

// The static type chooses the operators: Queryable.Where takes an Expression, Enumerable.Where a Func
IQueryable<Book> q = books.AsQueryable();
IEnumerable<Book> e = q;                         // the same object, seen as IEnumerable<Book>
Console.WriteLine($"q.Where: {q.Where(b => b.Year < 1900).GetType().Name}");
Console.WriteLine($"e.Where: {e.Where(b => b.Year < 1900).GetType().Name}");

// AsEnumerable() switches to LINQ to Objects: what follows is no longer part of the tree
var mixed = q.Where(b => b.Year < 1900).AsEnumerable().Select(b => b.Title.ToUpperInvariant());
Console.WriteLine($"mixed:   {mixed.GetType().Name}: {string.Join(", ", mixed)}");

// Count is immediate on IQueryable too: the provider executes the tree and returns a number
Console.WriteLine($"count:   {q.Count(b => b.Author == "Austen")}");

record Book(string Title, string Author, int Year);
