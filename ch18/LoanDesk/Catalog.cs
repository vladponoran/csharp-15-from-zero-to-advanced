namespace LoanDesk;

public static class Catalog
{
    // One method for every format: TFormat is chosen by the caller, and its static members are called.
    public static void Print<TFormat>(ILoanable[] items) where TFormat : ICatalogFormat
    {
        Console.WriteLine(TFormat.Header);
        foreach (ILoanable item in items)
        {
            Console.WriteLine(TFormat.Row(item));
        }
        string footer = TFormat.Footer(items.Length);
        if (footer.Length > 0)
        {
            Console.WriteLine(footer);
        }
    }

    public static decimal TotalFines(ILoanable[] items, int daysOut)
    {
        decimal total = 0;
        foreach (ILoanable item in items)
        {
            if (item.Borrower is not null)
            {
                decimal fine = item.FineFor(daysOut - item.LoanDays);
                Console.WriteLine($"  {item.Id,-8}{daysOut - item.LoanDays,4} days late  fine {fine,6:F2}");
                total += fine;
            }
        }
        return total;
    }
}
