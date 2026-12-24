using System.Diagnostics;

namespace Library;

public sealed partial class LendingDesk
{
    // What must be true before a loan, a return, or a list of late books. It reads all the loans, so only Debug builds pay for it.
    [Conditional("DEBUG")]
    private void CheckState()
    {
        foreach (Loan loan in active.Values)
        {
            if (books.Find(loan.Book.Isbn) is not Book)
            {
                throw new InvalidOperationException($"{loan.Book.Title} is on loan, but it is no longer in the store");
            }
        }
        foreach (var (isbn, line) in waiting)
        {
            if (line.Count == 0 || !active.ContainsKey(isbn))
            {
                throw new InvalidOperationException($"the line for {isbn} waits for nothing");
            }
        }
    }
}
