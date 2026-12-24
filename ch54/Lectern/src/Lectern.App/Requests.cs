using System.Globalization;

namespace Lectern.App;

// What somebody wants to know. A question changes nothing, so the rules are not asked.
public closed record Question;
public sealed record Find(string Text) : Question;
public sealed record ShowMember(MemberId Member) : Question;
public sealed record ShowLate : Question;
public sealed record ShowPopular : Question;
public sealed record Help : Question;

// The scanner is a keyboard for the computer: it types the number of a book, and then Enter.
public sealed record Scan(Ean Ean);

// Waits until all the numbers that were scanned have an answer.
public sealed record Wait;

// A line that was typed: something to do, something to answer, something for the intake, or something that we do not understand.
public union Request(Command, Question, Scan, Wait, Problem);

public static class Requests
{
    // The form of each line. Help shows this list.
    public static readonly string[] Forms =
    [
        "<number> (a new copy, the title is looked up), wait",
        "add book <number>; <name>; <year>; <author>; <pages>",
        "add audiobook <number>; <name>; <year>; <author>; <reader>; <minutes>",
        "add game <number>; <name>; <year>; <players from>; <players to>",
        "copy <number>",
        "withdraw <copy> <reason>",
        "join adult <name>, join child <name>",
        "extend <member>",
        "lend <copy> to <member>, renew <copy>, return <copy>",
        "reserve <number> for <member>, cancel <number> for <member>",
        "pay <member> <amount>",
        "undo <copy> <reason>, waive <member> <amount> <reason>",
        "close",
        "find <words>, member <member>, late, popular, help, exit",
    ];

    public static Request Parse(string line) => line.Split(' ', StringSplitOptions.RemoveEmptyEntries) switch
    {
        ["add", var type, .. var rest] => NewTitle(type, string.Join(' ', rest).Split(';', StringSplitOptions.TrimEntries)),
        ["copy", .. { Length: > 0 } number] => WithEan(string.Concat(number), ean => new AddCopy(ean)),
        ["withdraw", var copy, .. { Length: > 0 } reason] when IsNumber(copy, out int id) => new Withdraw(new CopyId(id), string.Join(' ', reason)),

        ["join", "adult", .. var name] => new Join(string.Join(' ', name), MemberKind.Adult),
        ["join", "child", .. var name] => new Join(string.Join(' ', name), MemberKind.Child),
        ["extend", var member] when IsNumber(member, out int id) => new Extend(new MemberId(id)),

        ["lend", var copy, "to", var member] when IsNumber(copy, out int id) && IsNumber(member, out int to) => new Lend(new CopyId(id), new MemberId(to)),
        ["renew", var copy] when IsNumber(copy, out int id) => new Renew(new CopyId(id)),
        ["return", var copy] when IsNumber(copy, out int id) => new Return(new CopyId(id)),

        ["reserve", var number, "for", var member] when IsNumber(member, out int id) => WithEan(number, ean => new Reserve(ean, new MemberId(id))),
        ["cancel", var number, "for", var member] when IsNumber(member, out int id) => WithEan(number, ean => new Cancel(ean, new MemberId(id))),
        ["pay", var member, var amount] when IsNumber(member, out int id) && AmountOf(amount) is Money money => new Pay(new MemberId(id), money),
        ["undo", var copy, .. { Length: > 0 } reason] when IsNumber(copy, out int id) => new UndoLoan(new CopyId(id), string.Join(' ', reason)),
        ["waive", var member, var amount, .. { Length: > 0 } reason] when IsNumber(member, out int id) && AmountOf(amount) is Money money =>
            new Waive(new MemberId(id), money, string.Join(' ', reason)),
        ["close"] => new CloseDay(),

        ["find", .. var words] => new Find(string.Join(' ', words)),
        ["member", var member] when IsNumber(member, out int id) => new ShowMember(new MemberId(id)),
        ["late"] => new ShowLate(),
        ["popular"] => new ShowPopular(),
        ["help"] => new Help(),

        [{ Length: 13 } number] when number.All(char.IsAsciiDigit) => WithEan(number, ean => new Scan(ean)),
        ["wait"] => new Wait(),
        _ => new Problem("this is not one of the forms that 'help' shows"),
    };

    private static Request NewTitle(string type, string[] fields)
    {
        if (fields is not [var number, var name, var yearText, .. var rest] || !IsNumber(yearText, out int year))
        {
            return new Problem("a title needs a number, a name and a year, with semicolons in between");
        }
        return WithEan(number, ean => (type, rest) switch
        {
            ("book", [var author, var pages]) when IsNumber(pages, out int count) => new AddTitle(new Book(ean, name, year, author, count)),
            ("audiobook", [var author, var reader, var minutes]) when IsNumber(minutes, out int count) =>
                new AddTitle(new AudioBook(ean, name, year, author, reader, count)),
            ("game", [var from, var to]) when IsNumber(from, out int min) && IsNumber(to, out int max) => new AddTitle(new Game(ean, name, year, min, max)),
            _ => new Problem($"these are not the fields of a title of the type '{type}'"),
        });
    }

    private static Request WithEan(string number, Func<Ean, Request> next) => Ean.Parse(number) switch
    {
        Ean ean => next(ean),
        Problem problem => problem,
    };

    private static bool IsNumber(string text, out int value) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value > 0;

    private static Money? AmountOf(string text) =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal amount) && amount == decimal.Round(amount, 2)
            ? new Money(amount) : null;
}
