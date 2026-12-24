// Listing 49.11: tests that do not always run, and tests that talk
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class SpecialTests(ITestOutputHelper output)
{
    public static bool OnWindows => OperatingSystem.IsWindows();

    [Fact(Skip = "the new rule begins in May")]
    public void Later() => Assert.Fail("never executed");

    [Fact(Skip = "only for Windows", SkipUnless = nameof(OnWindows))]
    public void A_path_with_a_drive() => Assert.True(Path.IsPathFullyQualified("C:\\books"));

    [Fact]
    public void Decided_during_the_test()
    {
        Assert.SkipWhen(Environment.GetEnvironmentVariable("LIBRARY_SERVER") is null, "no server is configured");
        Assert.Fail("never executed");
    }

    [Fact(Explicit = true)]
    public void Only_on_request() => Thread.Sleep(5000);

    [Fact(DisplayName = "3 books in 2 boxes")]
    public void Boxes()
    {
        int boxes = (3 + 2 - 1) / 2;
        output.WriteLine($"calculated: {boxes} boxes");            // kept with the result of this test
        Assert.Equal(2, boxes);
    }

    [Fact, Trait("Category", "slow")]
    public void A_thousand_titles()
    {
        string[] titles = [.. Enumerable.Range(1, 1000).Select(i => $"Title {i}")];
        TestContext.Current.AddWarning("this one should be faster");
        Assert.Distinct(titles);
    }
}
