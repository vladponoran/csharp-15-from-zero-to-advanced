// Listing 15.31: Loans/LoanRules.cs, constants, a static readonly field and a static method
namespace Lending.Loans;

public static class LoanRules
{
    public const int MaxLoansPerMember = 2;
    public const int PeriodDays = 21;

    public static readonly string DeskName =        // known only when the program runs
        Environment.GetEnvironmentVariable("LENDING_DESK") ?? "Main desk";

    public static int DueDay(int dayOfYear) => dayOfYear + PeriodDays;
}
