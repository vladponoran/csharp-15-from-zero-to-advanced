using System.Reflection;

namespace Library.Tests;

public class ArchitectureTests
{
    private static string[] KnownBy(string project) =>
        [.. Assembly.Load(project).GetReferencedAssemblies().Select(name => name.Name!).Order(StringComparer.Ordinal)];

    [Theory]
    [InlineData("Library.Core", "")]
    [InlineData("Library.Storage", "Library.Core")]
    [InlineData("Library.Services", "Library.Core")]
    [InlineData("Library.App", "Library.Core Library.Services Library.Storage")]
    public void A_project_knows_only(string project, string expected) =>
        Assert.Equal(expected, string.Join(' ', KnownBy(project).Where(name => name.StartsWith("Library.", StringComparison.Ordinal))));

    [Theory]
    [InlineData("System.Net.Http")]
    [InlineData("System.Console")]
    public void The_core_does_without(string assembly) => Assert.DoesNotContain(assembly, KnownBy("Library.Core"));
}
