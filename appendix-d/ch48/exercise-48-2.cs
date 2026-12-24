#!/usr/bin/env dotnet
// Exercise 48.2: messages in three levels, chosen by the build
#:property DefineConstants=$(DefineConstants);$(Log)
using System.Diagnostics;

int described = 0;
Log.Problem("the printer is out of paper");
Log.Detail($"looking at {Describe("Dune")}");
Console.WriteLine($"done, {described} description(s)");

string Describe(string title)
{
    described++;
    return $"the book {title}";
}

static class Log
{
    // Whoever wants the details wants the problems as well.
    [Conditional("LOG_PROBLEMS"), Conditional("LOG_DETAILS")]
    public static void Problem(string text) => Console.WriteLine($"PROBLEM {text}");

    [Conditional("LOG_DETAILS")]
    public static void Detail(string text) => Console.WriteLine($"detail  {text}");
}
