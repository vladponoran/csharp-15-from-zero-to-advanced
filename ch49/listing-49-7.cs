// Listing 49.7: what "equal" means
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class EqualityTests
{
    private static readonly Shelf first = new("A", ["Dune", "Emma"]), second = new("A", ["Dune", "Emma"]);

    [Fact]
    public void Lists_are_compared_element_by_element() => Assert.Equal(first.Titles, second.Titles);

    [Fact]
    public void Even_a_list_and_an_array() => Assert.Equal<IEnumerable<string>>(["Dune", "Emma"], first.Titles);

    [Fact]
    public void Sets_have_no_order() => Assert.Equal(new HashSet<int> { 1, 2, 3 }, new HashSet<int> { 3, 2, 1 });

    [Fact]
    public void Dictionaries_have_none_either() =>
        Assert.Equal(new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 }, new Dictionary<string, int> { ["b"] = 2, ["a"] = 1 });

    [Fact]
    public void A_record_with_a_list() => Assert.Equal(first, second);

    [Fact]
    public void The_same_with_Equivalent() => Assert.Equivalent(first, second);

    [Fact]
    public void Equivalent_accepts_more_than_was_expected() =>
        Assert.Equivalent(new { Name = "A" }, first);              // one property is enough, and the type does not matter

    [Fact]
    public void Unless_it_is_strict() => Assert.Equivalent(new { Name = "A" }, first, strict: true);

    [Fact]
    public void Two_moments() =>
        Assert.Equal(new DateTime(2027, 3, 1, 9, 0, 0), new DateTime(2027, 3, 1, 9, 0, 1), precision: TimeSpan.FromSeconds(2));
}

public record Shelf(string Name, List<string> Titles);
