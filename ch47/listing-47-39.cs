#!/usr/bin/env dotnet
#:property NoWarn=$(NoWarn);IL2026;IL2057;IL2070;IL2075;IL3050
// Listing 47.39: what reflection finds, before and after publishing
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;

Console.WriteLine($"new code at run time: {RuntimeFeature.IsDynamicCodeSupported}");
object magazine = new Magazine { Title = "Clouds", Issue = 7 };
string word = string.Concat("tropeR".Reverse());               // a name that is put together at run time

Ask("properties, typeof written here", () => Names(typeof(Book).GetProperties()));
Ask("properties, typeof handed over", () => PropertiesOf(typeof(Summary)));
Ask("properties, asked of an object", () => Names(magazine.GetType().GetProperties()));
Ask("the property Issue, used directly", () => $"{((Magazine)magazine).Issue}");
Ask("a type by a constant name", () => Type.GetType("Summary")?.Name);
Ask("a type by a name put together", () => Type.GetType(word)?.Name);
Ask("all the classes of the program", () => Names(typeof(Book).Assembly.GetTypes().Where(type => !type.Name.Contains('<'))));
Ask("a list of strings, made now", () => Make(typeof(string)));
Ask("a list of days, made now", () => Make(typeof(DayOfWeek)));

static string PropertiesOf(Type type) => Names(type.GetProperties());

static string Names(IEnumerable<MemberInfo> members) => string.Join(", ", members.Select(member => member.Name));

static string Make(Type type) => $"{((ICollection)Activator.CreateInstance(typeof(List<>).MakeGenericType(type))!).Count} elements";

static void Ask(string what, Func<string?> question)
{
    string answer;
    try
    {
        answer = question() is { Length: > 0 } text ? text : "nothing";
    }
    catch (Exception e)
    {
        answer = e.GetType().Name;
    }
    Console.WriteLine($"{what,-34} {answer}");
}

class Book { public required string Title { get; init; } public int Year { get; init; } }
class Magazine { public required string Title { get; init; } public int Issue { get; init; } }
class Report { public string Text => "everything is fine"; }
class Summary { public string Text => "short"; }
