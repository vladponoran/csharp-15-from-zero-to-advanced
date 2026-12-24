// Listing 26.6: List<T>.Sort is not stable
List<Loan> loans = [];
for (int i = 1; i <= 20; i++)
{
    loans.Add(new Loan(i, i % 2 == 0 ? "Ana" : "Ion"));   // numbered in the order they were made
}

List<Loan> unstable = [.. loans];
unstable.Sort(new ByReader());
Console.WriteLine($"by reader:         {string.Join(" ", unstable)}");

List<Loan> stable = [.. loans];
stable.Sort(new ByReaderThenNumber());                    // a tie-breaker restores the original order
Console.WriteLine($"by reader, number: {string.Join(" ", stable)}");

record Loan(int Number, string Reader)
{
    public override string ToString() => $"{Reader[0]}{Number}";
}

sealed class ByReader : IComparer<Loan>
{
    public int Compare(Loan? x, Loan? y) => string.CompareOrdinal(x?.Reader, y?.Reader);
}

sealed class ByReaderThenNumber : IComparer<Loan>
{
    public int Compare(Loan? x, Loan? y)
    {
        int byReader = string.CompareOrdinal(x?.Reader, y?.Reader);
        return byReader != 0 ? byReader : (x?.Number ?? 0).CompareTo(y?.Number ?? 0);
    }
}
