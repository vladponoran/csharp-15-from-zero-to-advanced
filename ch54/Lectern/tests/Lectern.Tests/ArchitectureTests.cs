using System.Reflection;

namespace Lectern.Tests;

public class ArchitectureTests
{
    [Theory]
    [InlineData("Lectern.Core", "")]
    [InlineData("Lectern.Services", "Lectern.Core")]
    [InlineData("Lectern.Storage", "Lectern.Core")]
    [InlineData("Lectern.App", "Lectern.Core Lectern.Services Lectern.Storage")]
    public void A_project_knows_only(string project, string expected) =>
        Assert.Equal(expected, string.Join(' ', Assembly.Load(project).GetReferencedAssemblies()
            .Select(name => name.Name!).Where(name => name.StartsWith("Lectern.", StringComparison.Ordinal)).Order(StringComparer.Ordinal)));
}
