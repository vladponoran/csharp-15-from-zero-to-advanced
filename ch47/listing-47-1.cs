#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.1: what an assembly knows about itself
using System.Reflection;

Assembly program = typeof(Book).Assembly;                      // the assembly in which the class Book is
Console.WriteLine($"name:   {program.GetName().Name}, version {program.GetName().Version}");
Console.WriteLine($"file:   {Path.GetFileName(program.Location)}");
Console.WriteLine($"begins: {program.EntryPoint}");
Console.WriteLine($"needs:  {string.Join(", ", program.GetReferencedAssemblies().Select(name => name.Name))}");

Console.WriteLine("types:");
foreach (Type type in program.GetTypes())
{
    Console.WriteLine($"  {type}");
}

Assembly core = typeof(string).Assembly;
Console.WriteLine($"{core.GetName().Name}: more than 1,000 public types: {core.GetExportedTypes().Length > 1_000}");

class Book
{
    public string Title { get; set; } = "";

    public class Page;
}

interface ILendable;

enum Genre { Novel, Poetry }
