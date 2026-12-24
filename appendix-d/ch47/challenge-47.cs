#!/usr/bin/env dotnet
#:property PublishAot=false
// Challenge 47: a small framework for tests
using System.Reflection;

return await TestRunner.RunAsync(Assembly.GetExecutingAssembly(), args is [var word] ? word : "") == 0 ? 0 : 1;

[AttributeUsage(AttributeTargets.Method)]
sealed class TestAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
    public string? Skip { get; set; }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
sealed class CaseAttribute(params object?[] values) : Attribute { public object?[] Values { get; } = values; }

sealed class TestFailedException(string message) : Exception(message);

static class Check
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new TestFailedException($"expected {expected}, but it was {actual}");
        }
    }

    public static async Task ThrowsAsync<TException>(Func<Task> action) where TException : Exception
    {
        try
        {
            await action();
        }
        catch (TException)
        {
            return;
        }
        throw new TestFailedException($"expected a {typeof(TException).Name}, but nothing was thrown");
    }
}

static class TestRunner
{
    public static async Task<int> RunAsync(Assembly assembly, string filter)
    {
        int passed = 0, failed = 0, skipped = 0;
        var tests =
            from type in assembly.GetTypes()
            where type is { IsClass: true, ContainsGenericParameters: false } && (!type.IsAbstract || type.IsSealed)
            orderby type.Name
            from method in type.GetMethods()
            let test = method.GetCustomAttribute<TestAttribute>()
            where test is not null
            let cases = method.GetCustomAttributes<CaseAttribute>().Select(c => c.Values).DefaultIfEmpty([])
            from values in cases
            let name = $"{type.Name}.{test.Name ?? method.Name}{(values is [] ? "" : $"({string.Join(", ", values.Select(v => v ?? "null"))})")}"
            where name.Contains(filter, StringComparison.OrdinalIgnoreCase)
            select (type, method, values, name, test.Skip);

        foreach ((Type type, MethodInfo method, object?[] values, string name, string? skip) in tests)
        {
            if (skip is not null)
            {
                skipped++;
                Console.WriteLine($"skipped {name}: {skip}");
                continue;
            }
            string? trouble = await RunOneAsync(type, method, values);
            if (trouble is null)
            {
                passed++;
                Console.WriteLine($"passed  {name}");
            }
            else
            {
                failed++;
                Console.WriteLine($"FAILED  {name}\n          {trouble}");
            }
        }
        Console.WriteLine($"{passed} passed, {failed} failed, {skipped} skipped");
        return failed;
    }

    // A new object for each test, so that no test sees what another one has left behind
    private static async Task<string?> RunOneAsync(Type type, MethodInfo method, object?[] values)
    {
        try
        {
            object? target = method.IsStatic ? null : Activator.CreateInstance(type, BindingFlags.DoNotWrapExceptions | BindingFlags.Public | BindingFlags.Instance, null, null, null);
            using (target as IDisposable)                      // an exception in Dispose is also a failure of the test
            {
                object? result = method.Invoke(target, BindingFlags.DoNotWrapExceptions, null, values, null);
                switch (result)
                {
                    case Task task: await task; break;
                    case ValueTask task: await task; break;
                }
            }
            return null;
        }
        catch (TestFailedException e)
        {
            return e.Message;
        }
        catch (Exception e)
        {
            return $"{e.GetType().Name}: {e.Message}";
        }
    }
}

// What is tested: the rules for the length of a loan, with a mistake in it
static class Rules
{
    public static int LoanDays(int pages) => pages switch
    {
        <= 0 => throw new ArgumentOutOfRangeException(nameof(pages)),
        < 300 => 14,
        > 300 => 21,                                           // and exactly 300?
        _ => 0,
    };
}

class RulesTests
{
    [Test]
    [Case(100, 14), Case(299, 14), Case(300, 21), Case(412, 21)]
    public void Days(int pages, int days) => Check.Equal(days, Rules.LoanDays(pages));

    [Test("no pages")]
    public Task Refused() => Check.ThrowsAsync<ArgumentOutOfRangeException>(() => Task.FromResult(Rules.LoanDays(0)));
}

sealed class ListTests : IDisposable
{
    private readonly List<string> titles = ["Dune"];

    [Test] public void Add() { titles.Add("Emma"); Check.Equal(2, titles.Count); }
    [Test] public void StartsNew() => Check.Equal(1, titles.Count);
    [Test] public async Task Later() { await Task.Delay(10); Check.Equal("Kim", titles[0]); }
    [Test(Skip = "the shelf is being repaired")] public void Shelf() { }
    [Test] public void WithoutCase(int number) { }

    public void Dispose() => titles.Clear();
}
