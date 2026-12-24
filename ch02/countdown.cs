#!/usr/bin/env dotnet
// Listing 2.5: a file-based app with directives
#:package Humanizer@2.14.1
#:property PublishAot=false

using System.Globalization;
using Humanizer;

CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo("en-US");

DateTime release = new(2026, 11, 10);
DateTime today = new(2026, 12, 14);
TimeSpan since = today - release;

Console.WriteLine($".NET 11 was released {since.Humanize()} before {today:d MMMM yyyy}.");
Console.WriteLine($"That is {since.Days.ToWords()} days.");
Console.WriteLine($"\"single file app\" in title case: {"single file app".Titleize()}");
