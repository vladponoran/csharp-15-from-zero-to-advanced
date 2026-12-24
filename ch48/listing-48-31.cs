#!/usr/bin/env dotnet
// Listing 48.31: the project file at the top of a program
#:package Humanizer@2.14.1
#:property AssemblyTitle="Letters of the library"
#:property PublishAot=false
#:include words/*.cs
#:exclude words/Draft.cs
using System.Reflection;
using Humanizer;

Console.WriteLine($"[{Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>()?.Title}]");
#if WITH_GREETING
Console.WriteLine($"{Greeting.Text},");
#endif
Console.WriteLine($"you have {"book".ToQuantity(2, ShowQuantityAs.Words)} at home.");
#if FORMAL
Console.WriteLine("(formal)");
#endif
Console.WriteLine($"{Farewell.Text}!");
