// Listing 22.24: a closed hierarchy, a union, and the two together
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// 1. A closed hierarchy: shared data in the base, behavior in overrides
Notice[] notices =
    [new EmailNotice("Ana", "ana@example.com"), new LetterNotice("Dan", "12 Oak St.")];
foreach (Notice notice in notices)
{
    Console.WriteLine($"{notice.Recipient}: {notice.Channel}, costs {notice.Cost:F2}");
}

// 2. A union of types we do not own: string, DateOnly, TimeSpan and int
DateOnly today = new DateOnly(2026, 12, 16);
DueDate[] dues = [new DateOnly(2027, 1, 10), TimeSpan.FromDays(21), 14, "end of term"];
foreach (DueDate due in dues)
{
    Console.WriteLine($"{due.Value,-12} -> {Resolve(due, today)}");
}

// 3. A union whose case is a closed hierarchy: exhaustive through both
Message[] messages = [new EmailNotice("Eva", "eva@example.com"), "Library closed on Monday"];
foreach (Message message in messages)
{
    Console.WriteLine(Summary(message));
}

static string Resolve(DueDate due, DateOnly today) => due switch
{
    DateOnly date => date.ToString("yyyy-MM-dd"),
    TimeSpan span => today.AddDays((int)span.TotalDays).ToString("yyyy-MM-dd"),
    int days => today.AddDays(days).ToString("yyyy-MM-dd"),
    string rule => $"by rule: {rule}",
};

static string Summary(Message message) => message switch
{
    EmailNotice email => $"email to {email.Address}",
    LetterNotice letter => $"letter to {letter.Street}",
    string text => $"announcement: {text}",
};

closed record Notice(string Recipient)
{
    public abstract string Channel { get; }
    public abstract decimal Cost { get; }
}
sealed record EmailNotice(string Recipient, string Address) : Notice(Recipient)
{
    public override string Channel => "email";
    public override decimal Cost => 0.00m;
}
sealed record LetterNotice(string Recipient, string Street) : Notice(Recipient)
{
    public override string Channel => "letter";
    public override decimal Cost => 1.35m;
}

union DueDate(DateOnly, TimeSpan, int, string);
union Message(Notice, string);
