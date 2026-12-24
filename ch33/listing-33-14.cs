// Listing 33.14: multiple enumeration: every operator that runs a query runs all of it again
int reads = 0, checks = 0;
IEnumerable<string> Loans()                       // stands for a slow source: a file, a database
{
    foreach (string loan in new[] { "Ana: Dune", "Ion: Emma", "Ion: Kim", "Maria: Ulysses", "Dan: Beloved" })
    {
        reads++;
        yield return loan;
    }
}
bool IsLate(string loan)                          // stands for an expensive check
{
    checks++;
    return loan.Contains('I') || loan.Contains('M');
}

// A report that asks four questions of one query
IEnumerable<string> late = Loans().Where(IsLate);
Report("query", late);

// The same report on a list: the query runs once, when the list is made
reads = checks = 0;
List<string> lateList = late.ToList();
Console.WriteLine($"ToList:  {reads} reads, {checks} checks");
reads = checks = 0;
Report("list", lateList);

void Report(string label, IEnumerable<string> loans)
{
    if (!loans.Any())
    {
        return;
    }
    Console.Write($"{label}: {loans.Count()} late, first {loans.First()}:");
    foreach (string loan in loans)
    {
        Console.Write($" [{loan}]");
    }
    Console.WriteLine();
    Console.WriteLine($"{label}: {reads} reads, {checks} checks");
}
