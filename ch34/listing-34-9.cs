// Listing 34.9: property patterns on unions, and a switch that looks inside a result
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// The rule: a property pattern with names applies to the union itself, a type pattern to its contents
Pet rex = new Dog("Rex", "Labrador");
Console.WriteLine($"rex is Dog {{ Breed: \"Labrador\" }}: {rex is Dog { Breed: "Labrador" }}");
Console.WriteLine($"rex is IAnimal {{ Name: \"Rex\" }}:   {rex is IAnimal { Name: "Rex" }}");
Console.WriteLine($"rex is {{ Value: Dog {{ Name: \"Rex\" }} }}: {rex is { Value: Dog { Name: "Rex" } }}");
Console.WriteLine($"rex is {{ Kind: \"dog\" }}:         {rex is { Kind: "dog" }}");

// The desk of section 22.7, reduced to its types: a result is a loan or a refusal, and a refusal is one of five
var ana = new Member(7, "Ana", MaxLoans: 2);
var ion = new Member(8, "Ion", MaxLoans: 3) { Blocked = true };
var emma = new Book("978-0141439587", "Emma");
CheckoutResult[] results =
[
    new Loan(ana, emma, new DateOnly(2027, 1, 25)),
    (Refusal)new MemberBlocked(ion),
    (Refusal)new AlreadyOnLoan(emma, new DateOnly(2027, 1, 25)),
    (Refusal)new LimitReached(ana),
    (Refusal)new NoSuchBook("978-0000000000"),
    default,
];

// One switch, two levels: the arms look through the result into the refusal, and into its data
foreach (CheckoutResult result in results)
{
    string answer = result switch
    {
        Loan { Due: var due, Member.Name: var name } => $"OK   {name}, until {due:yyyy-MM-dd}",
        Refusal { Value: MemberBlocked { Member.Name: var name } } => $"STOP {name} is blocked: send to the office",
        Refusal { Value: AlreadyOnLoan { DueBack: var back } } => $"WAIT back on {back:yyyy-MM-dd}: offer a reservation",
        Refusal { Value: LimitReached or NoSuchMember } refusal => $"NO   {refusal.Message} (the member)",
        Refusal refusal => $"NO   {refusal.Message}",
        null => "NO   (empty result)",
    };
    Console.WriteLine(answer);
}

interface IAnimal { string Name { get; } }
record Dog(string Name, string Breed) : IAnimal;
record Cat(string Name) : IAnimal;
union Pet(Dog, Cat)
{
    public string Kind => Value switch { Dog => "dog", Cat => "cat", _ => "none" };
}

record Member(int Id, string Name, int MaxLoans) { public bool Blocked { get; init; } }
record Book(string Isbn, string Title);
record Loan(Member Member, Book Book, DateOnly Due);
record NoSuchMember(int Id);
record NoSuchBook(string Isbn);
record MemberBlocked(Member Member);
record AlreadyOnLoan(Book Book, DateOnly DueBack);
record LimitReached(Member Member);
union Refusal(NoSuchMember, NoSuchBook, MemberBlocked, AlreadyOnLoan, LimitReached)
{
    public string Message => this switch
    {
        NoSuchMember m => $"there is no member {m.Id}",
        NoSuchBook b => $"there is no book {b.Isbn}",
        MemberBlocked b => $"{b.Member.Name} is blocked",
        AlreadyOnLoan l => $"\"{l.Book.Title}\" is on loan until {l.DueBack:yyyy-MM-dd}",
        LimitReached l => $"{l.Member.Name} already has {l.Member.MaxLoans} books",
        null => "no reason given",
    };
}
union CheckoutResult(Loan, Refusal);
