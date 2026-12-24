// Listing 15.33: Program.cs, the entry point of the project
using Lending.Loans;

Book dune = Book.Register("Dune");
Book emma = Book.Register("  Emma ");
Book ulysses = Book.Register("Ulysses");
Member ana = new Member("Ana");
Member dan = new Member("Dan");
LoanDesk desk = new LoanDesk();
int today = 120;                                    // the day of the year

Console.WriteLine(desk.Lend(dune, ana, today));
Console.WriteLine(desk.Lend(dune, dan, today));
Console.WriteLine(desk.Lend(emma, ana, today));
Console.WriteLine(desk.Lend(ulysses, ana, today));
Console.WriteLine(desk.Lend(ulysses, dan, today));
Console.WriteLine($"{LoanRules.DeskName}: {desk.LoansMade} loans, at most {LoanRules.MaxLoansPerMember} " +
    $"books for {LoanRules.PeriodDays} days");
Console.WriteLine($"namespaces: {typeof(Book).Namespace}, {typeof(Member).Namespace}, {typeof(LoanDesk).Namespace}");
