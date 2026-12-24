// Challenge 34: the life of one copy of a book, as a state machine written with patterns
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var ana = new Member("Ana");
var ion = new Member("Ion");
var day = new DateOnly(2027, 1, 4);
Event[] events =
[
    new Lend(ana, day),
    new Reserve(ion, day.AddDays(2)),
    new Lend(ion, day.AddDays(3)),                  // refused: on loan
    new Return(day.AddDays(25)),                    // 4 days late: goes on hold for Ion until day 32
    new Lend(ana, day.AddDays(26)),                 // refused: held for Ion
    new Expire(day.AddDays(30)),                    // too early
    new Lend(ion, day.AddDays(31)),
    new Return(day.AddDays(60)),                    // 8 days late
    new Reserve(ana, day.AddDays(61)),              // refused: on the shelf, borrow it
    new Lend(ana, day.AddDays(61)),
    new ReportLost(day.AddDays(70)),
    new Return(day.AddDays(90)),                    // a lost copy comes back
    new ReportLost(day.AddDays(91)),                // refused: not on loan
];

State state = new Available();
Console.WriteLine($"{"",-22} {Show(state)}");
foreach (Event e in events)
{
    (State next, string? note) = Step(state, e);
    Console.WriteLine($"{Show(e),-22} {Show(next)}{(note is null ? "" : $"   ({note})")}");
    state = next;
}

// One switch over the pair (state, event): every allowed transition is an arm; everything else is refused
static (State, string?) Step(State state, Event e) => (state, e) switch
{
    (Available, Lend(var m, var d)) => (new OnLoan(m, d.AddDays(21)), null),
    (Available, Reserve) => (state, "refused: the copy is on the shelf, borrow it"),
    (OnLoan(var holder, _), Reserve(var m, _)) when m == holder => (state, "refused: the reader already has it"),
    (OnLoan(var holder, var due), Reserve(var m, _)) => (new OnLoanReserved(holder, due, m), null),
    (OnLoan(_, var due), Return(var d)) when d > due => (AfterReturn(state, d), $"{d.DayNumber - due.DayNumber} days late"),
    (OnLoanReserved(_, var due, _), Return(var d)) when d > due => (AfterReturn(state, d), $"{d.DayNumber - due.DayNumber} days late"),
    (OnLoan or OnLoanReserved, Return(var d)) => (AfterReturn(state, d), null),
    (OnHold(var m, _), Lend(var who, var d)) when who == m => (new OnLoan(who, d.AddDays(21)), null),
    (OnHold(var m, _), Lend) => (state, $"refused: held for {m.Name}"),
    (OnHold(_, var until), Expire(var d)) when d > until => (new Available(), null),
    (OnHold, Expire) => (state, "the hold has not expired yet"),
    (OnLoan or OnLoanReserved, ReportLost) => (new Lost(), null),
    (Lost, Return) => (new Available(), "found again"),
    (_, Lend) => (state, "refused: not available"),
    (_, ReportLost) => (state, "refused: only a copy on loan can be lost"),
    _ => (state, "ignored"),
};

// After a return, the copy goes on hold for the reader in line, or back to the shelf
static State AfterReturn(State state, DateOnly returned) => state switch
{
    OnLoanReserved { Next: var next } => new OnHold(next, Until: returned.AddDays(7)),
    _ => new Available(),
};

static string Show(object item) => item switch
{
    Lend(var m, var d) => $"{d:MM-dd} {m.Name} borrows",
    Reserve(var m, var d) => $"{d:MM-dd} {m.Name} reserves",
    Return(var d) => $"{d:MM-dd} returned",
    Expire(var d) => $"{d:MM-dd} hold checked",
    ReportLost(var d) => $"{d:MM-dd} reported lost",
    State state => ShowState(state),
    _ => "?",
};

static string ShowState(State state) => state switch
{
    Available => "on the shelf",
    OnLoan(var m, var due) => $"on loan to {m.Name} until {due:MM-dd}",
    OnLoanReserved(var m, var due, var next) => $"on loan to {m.Name} until {due:MM-dd}, {next.Name} waiting",
    OnHold(var m, var until) => $"held for {m.Name} until {until:MM-dd}",
    Lost => "lost",
    _ => "?",
};

record Member(string Name);

abstract record State;
record Available : State;
record OnLoan(Member Reader, DateOnly Due) : State;
record OnLoanReserved(Member Reader, DateOnly Due, Member Next) : State;
record OnHold(Member Reader, DateOnly Until) : State;
record Lost : State;

abstract record Event(DateOnly Day);
record Lend(Member Reader, DateOnly Day) : Event(Day);
record Reserve(Member Reader, DateOnly Day) : Event(Day);
record Return(DateOnly Day) : Event(Day);
record Expire(DateOnly Day) : Event(Day);
record ReportLost(DateOnly Day) : Event(Day);
