// Exercise 2.4 (solution): Humanizer in a file-based app
#:package Humanizer@2.14.1
#:property PublishAot=false

using System.Globalization;
using Humanizer;

CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo("en-US");

Console.WriteLine(1234.ToWords());
Console.WriteLine("some_snake_case_name".Humanize());
