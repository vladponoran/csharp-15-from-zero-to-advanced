#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.17: a program that finds its own reports
using System.Reflection;

string[] titles = ["Dune", "Emma", "Kim", "Solaris"];

IReport[] reports =
[
    .. Assembly.GetExecutingAssembly().GetTypes()
        .Where(type => type is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false } && type.IsAssignableTo(typeof(IReport)))
        .Where(type => type.GetConstructor(Type.EmptyTypes) is not null)
        .Select(type => (IReport)Activator.CreateInstance(type)!)
        .OrderBy(report => report.Name, StringComparer.Ordinal),
];
foreach (IReport report in reports)
{
    Console.WriteLine($"{report.Name,-8} {report.Write(titles)}");
}

interface IReport
{
    string Name { get; }
    string Write(string[] titles);
}

abstract class LengthReport : IReport
{
    public abstract string Name { get; }
    public string Write(string[] titles) => Choose(titles);
    protected abstract string Choose(string[] titles);
}

sealed class Longest : LengthReport
{
    public override string Name => "longest";
    protected override string Choose(string[] titles) => titles.MaxBy(title => title.Length)!;
}

sealed class Shortest : LengthReport
{
    public override string Name => "shortest";
    protected override string Choose(string[] titles) => titles.MinBy(title => title.Length)!;
}

sealed class Counter : IReport
{
    public string Name => "count";
    public string Write(string[] titles) => $"{titles.Length} titles";
}

sealed class Search(string word) : IReport                     // needs an argument, so it is left out
{
    public string Name => "search";
    public string Write(string[] titles) => string.Join(", ", titles.Where(title => title.Contains(word)));
}
