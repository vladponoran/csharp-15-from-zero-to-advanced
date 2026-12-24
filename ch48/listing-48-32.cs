#!/usr/bin/env dotnet
// Listing 48.32: a library in one file, and a project
#:ref calendar.cs
#:project Fingerprints/Prints
using Calendar;
using Prints;

Console.WriteLine($"due on {Loans.Due(new DateOnly(2027, 3, 1), 21):yyyy-MM-dd}");
Console.WriteLine($"{Fingerprint.Of("Dune;Herbert;1965")}, built for {Fingerprint.BuiltFor}");
Console.WriteLine($"{typeof(Loans).Assembly.GetName().Name}, {typeof(Fingerprint).Assembly.GetName().Name}");
