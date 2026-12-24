// Listing 33.9: the operators of Chapters 31 and 32 translated into SQL by Entity Framework Core
#:package Microsoft.EntityFrameworkCore.Sqlite@11.0.1
#:property PublishAot=false
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

var db = new LibraryDb();
db.Database.OpenConnection();                    // an in-memory SQLite database lives as long as its connection
db.Database.EnsureCreated();
db.Books.AddRange(
    new Book { Isbn = "978-0441013593", Title = "Dune", Author = "Herbert", Year = 1965, Pages = 412 },
    new Book { Isbn = "978-0141439587", Title = "Emma", Author = "Austen", Year = 1815, Pages = 474 },
    new Book { Isbn = "978-0061054884", Title = "The Dispossessed", Author = "Le Guin", Year = 1974, Pages = 387 },
    new Book { Isbn = "978-0140449136", Title = "Persuasion", Author = "Austen", Year = 1817, Pages = 249 });
db.Loans.AddRange(
    new Loan { Isbn = "978-0441013593", Member = "Ana" },
    new Loan { Isbn = "978-0140449136", Member = "Ion" },
    new Loan { Isbn = "978-0000000001", Member = "Maria" },
    new Loan { Isbn = null, Member = "Dan" });
db.SaveChanges();
LibraryDb.ShowSql = true;

// 1. A query is an IQueryable<T>: ToQueryString shows its SQL without running it
var modern = db.Books.Where(b => b.Year > 1900).OrderBy(b => b.Title).Select(b => new { b.Title, b.Pages });
Console.WriteLine($"-- {modern.GetType().Name}, not run yet:\n{modern.ToQueryString()}");

// 2. Single fetches two rows, to detect a second one
Console.WriteLine($"=> {db.Books.Single(b => b.Isbn == "978-0441013593").Title}");

// 3. Any becomes EXISTS
Console.WriteLine($"=> {db.Books.Any(b => b.Pages > 1000)}");

// 4. Skip and Take become LIMIT and OFFSET, with parameters
Console.WriteLine($"=> {string.Join(", ", db.Books.OrderBy(b => b.Title).Skip(1).Take(2).Select(b => b.Title))}");

// 5. GroupBy with aggregates becomes GROUP BY; only the keys and the numbers come back
var shelves = db.Books.GroupBy(b => b.Author).Select(g => new { Author = g.Key, Count = g.Count(), Pages = g.Sum(b => b.Pages) });
Console.WriteLine($"=> {string.Join(", ", shelves.AsEnumerable().Select(s => $"{s.Author} {s.Count}/{s.Pages}"))}");

// 6. FullJoin (.NET 11 and EF Core 11) becomes FULL JOIN; the NULL key of Dan's loan matches nothing
var stock = db.Books.FullJoin(db.Loans, b => b.Isbn, l => l.Isbn, (b, l) => new { Title = b!.Title, Member = l!.Member });
foreach (var row in stock)
{
    Console.WriteLine($"=> {row.Title ?? "(no book)",-16} {row.Member ?? "(no loan)"}");
}

// 7. MaxBy becomes ORDER BY ... DESC with LIMIT 1
Console.WriteLine($"=> {db.Books.MaxBy(b => b.Pages)?.Title}");

class Book
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Year { get; set; }
    public int Pages { get; set; }
}

class Loan
{
    public int Id { get; set; }
    public string? Isbn { get; set; }
    public string Member { get; set; } = "";
}

class LibraryDb : DbContext
{
    public static bool ShowSql;
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite("Data Source=:memory:").AddInterceptors(new SqlPrinter());

    // Prints the text of every command that EF Core sends to the database
    class SqlPrinter : DbCommandInterceptor
    {
        public override DbCommand CommandInitialized(CommandEndEventData eventData, DbCommand command)
        {
            if (ShowSql)
            {
                Console.WriteLine($"-- sent to the database:\n{command.CommandText}");
            }
            return command;
        }
    }
}
