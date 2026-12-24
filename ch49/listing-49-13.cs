// Listing 49.13: tests that influence each other
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class CounterTests
{
    [Fact]
    public void The_first_loan_has_the_number_1() => Assert.Equal(1, Loans.Register("Dune"));

    [Fact]
    public void Another_first_loan_has_the_number_1() => Assert.Equal(1, Loans.Register("Emma"));
}

public static class Loans
{
    private static int last;                                       // one for the whole program, and so for all the tests

    public static int Register(string title) => ++last;
}
