// Listing 33.10: what a provider cannot translate, and what happens when a query is enumerated twice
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

// 1. A method of our own inside Where: EF Core cannot turn it into SQL, and says so when the query runs
try
{
    var classics = db.Books.Where(b => Rules.IsClassic(b.Year)).ToList();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"=> {e.GetType().Name}: {e.Message[..e.Message.IndexOf(" Additional")]}");
}

// 2. The same method in the final Select is allowed: the columns come from SQL, the call runs in C#
var labels = db.Books.Where(b => b.Pages > 300).Select(b => new { b.Title, Classic = Rules.IsClassic(b.Year) });
Console.WriteLine($"=> {string.Join(", ", labels.AsEnumerable().Select(l => $"{l.Title}: {l.Classic}"))}");

// 3. AsEnumerable splits the work: Where runs in SQL, the rest in memory
var mixed = db.Books.Where(b => b.Author == "Austen").AsEnumerable().Where(b => Rules.IsClassic(b.Year));
Console.WriteLine($"=> {string.Join(", ", mixed.Select(b => b.Title))}");

// 4. Every operator that runs the query sends a new command: Count, then First
var austen = db.Books.Where(b => b.Author == "Austen").Select(b => b.Title);
Console.WriteLine($"=> count {austen.Count()}");
Console.WriteLine($"=> first {austen.First()}");
List<string> once = austen.ToList();             // one command; the list is then read in memory
Console.WriteLine($"=> {once.Count} titles, first {once[0]}, from one command");

// 5. Comparisons follow the database: SQLite compares text case-sensitively by default
Console.WriteLine($"=> 'austen' found: {db.Books.Any(b => b.Author == "austen")}, with ToLower: {db.Books.Any(b => b.Author.ToLower() == "austen")}");

static class Rules
{
    public static bool IsClassic(int year) => year < 1900;
}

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
