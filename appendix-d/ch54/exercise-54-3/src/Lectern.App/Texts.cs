using System.Globalization;
using Lectern.Services;

namespace Lectern.App;

// Everything that people read. The rules return data, and this is the only place that turns it into sentences.
public static class Texts
{
    public static string Greet(Desk desk) =>
        $"{desk.Today:yyyy-MM-dd}, {desk.Library.Titles.Count} titles, {desk.Library.Members.Count} members. 'help' shows what can be typed.";

    public static IEnumerable<string> Answer(Desk desk, Request request) => request switch
    {
        Command command => desk.Handle(command) switch
        {
            Accepted { Events: [] } => ["nothing to do"],
            Accepted(var events) => events.Select(happened => Describe(happened, desk.Library)),
            Refusal refusal => [$"no: {Explain(refusal, desk.Library)}"],
        },
        Question question => Answer(desk, question),
        Scan(var ean) => Answer(desk, new AddCopy(ean)),                        // without an intake, there are only the titles that we know
        Wait => ["nothing to do"],
        Problem(var message) => [$"? {message}"],
    };

    private static IEnumerable<string> Answer(Desk desk, Question question) => question switch
    {
        Find(var text) => desk.Library.Find(text).Take(20).Select(Describe).DefaultIfEmpty("nothing was found"),
        ShowMember(var id) => desk.Library.AccountOf(id) is Account account ? Describe(account) : [$"no: {Explain(new UnknownMember(id), desk.Library)}"],
        ShowLate => desk.Library.LateLoans(desk.Today)
            .Select(late => $"{late.Days,3} days  {late.Copy} {late.Title.Name}, {late.Member.Name} ({late.Member.Id})")
            .DefaultIfEmpty("nothing is late"),
        ShowPopular => desk.History.MostPopular(desk.Library).Take(5).Select(pair => $"{pair.Loans,3} x  {pair.Title.Name}").DefaultIfEmpty("no loans yet"),
        Help => Requests.Forms,
    };

    // What has become of a scan. If somebody has to type, the line is prepared as far as possible.
    public static IEnumerable<string> Tell(News news, Library library) => news.Outcome switch
    {
        Arrived(var events) => events.Select(happened => Describe(happened, library)),
        Incomplete(var name, var year, var author, var pages) =>
        [
            $"{news.Ean}: a part is missing. Please complete this line, and then scan the book again:",
            $"add book {news.Ean}; {name.Replace(';', ',')}; {year?.ToString(CultureInfo.InvariantCulture) ?? "<year>"}; "
                + $"{author?.Replace(';', ',') ?? "<author>"}; {pages?.ToString(CultureInfo.InvariantCulture) ?? "<pages>"}",
        ],
        NotKnown => [$"{news.Ean}: the service does not know it. Please add the title ('help' shows how), and then scan it again"],
        NoAnswer(var reason) => [$"{news.Ean}: no answer, {reason}. It will be asked again at the next start"],
    };

    public static string Describe(Event happened, Library library) => happened switch
    {
        TitleAdded(var title) => $"new title: {title.Name}",
        CopyAdded(var copy, var ean) => $"write the number {copy} into {library.Titles[ean].Name}",
        CopyWithdrawn(var copy, var reason) => $"{NameOf(copy, library)} is withdrawn: {reason}",
        MemberJoined(var member, var name, _, var until) => $"{name} is member {member} until {until:yyyy-MM-dd}",
        MembershipExtended(var member, var until) => $"{NameOf(member, library)} is a member until {until:yyyy-MM-dd}",
        CopyLent(var copy, var member, var due) => $"{NameOf(member, library)} has {NameOf(copy, library)} until {due:yyyy-MM-dd}",
        LoanRenewed(var copy, var due) => $"{NameOf(copy, library)} is renewed until {due:yyyy-MM-dd}",
        CopyReturned(var copy) => $"{NameOf(copy, library)} is back",
        HoldPlaced(var ean, var member) => $"{NameOf(member, library)} waits for {library.Titles[ean].Name}",
        HoldCancelled(var ean, var member) => $"{NameOf(member, library)} no longer waits for {library.Titles[ean].Name}",
        CopySetAside(var copy, var member, var until) => $"put {NameOf(copy, library)} behind the desk for {NameOf(member, library)}, until {until:yyyy-MM-dd}",
        CopyReleased(var copy) => $"{NameOf(copy, library)} was not picked up",
        FeeCharged(var member, var amount, var copy) => $"{NameOf(member, library)} owes {amount} for {NameOf(copy, library)}",
        FeePaid(var member, var amount) => $"{NameOf(member, library)} has paid {amount}, and owes {library.Members[member].Owes}",
        LoanUndone(var copy, var member, var reason) => $"the loan of {NameOf(copy, library)} to {NameOf(member, library)} was a mistake: {reason}",
        FeeWaived(var member, var amount, var reason) =>
            $"{NameOf(member, library)} does not have to pay {amount}, and owes {library.Members[member].Owes}: {reason}",
    };

    public static string Explain(Refusal refusal, Library library) => refusal switch
    {
        UnknownTitle(var ean) => $"there is no title with the number {ean}",
        UnknownCopy(var copy) => $"there is no copy {copy}",
        UnknownMember(var member) => $"there is no member {member}",
        NameMissing => "the name is missing",
        TitleExists(var name) => $"this is the number of {name}, which is already there",
        MembershipEnded(var on) => $"the membership ended on {on:yyyy-MM-dd}",
        OwesTooMuch(var owes) => $"{owes} are not paid yet",
        TooManyLoans(var limit) => $"{limit} loans are the limit",
        NotAvailable(OnShelf) => "it stands on the shelf",
        NotAvailable(OnLoan(var by, var due, _)) => $"{NameOf(by, library)} has it until {due:yyyy-MM-dd}",
        NotAvailable(SetAside(var reader, var until)) => $"it is set aside for {NameOf(reader, library)} until {until:yyyy-MM-dd}",
        NotAvailable(Withdrawn(var reason)) => $"it was withdrawn: {reason}",
        NotOnLoan(var copy) => $"{NameOf(copy, library)} is not on loan",
        TooManyRenewals(var limit) => $"it can be renewed {limit} times, and not more",
        OthersAreWaiting(var count) => $"others are waiting for it: {count}",
        StandsOnShelf(var copy) => $"the copy {copy} stands on the shelf",
        NoCopies => "the library has no copy of it",
        AlreadyAsked => "this member has it or waits for it",
        NoHold => "this member does not wait for it",
        WrongAmount(var owes) => $"the member owes {owes}",
        ReasonMissing => "the reason is missing",
    };

    private static string Describe(Hit hit) =>
        $"{hit.Title.Ean}  {Describe(hit.Title)}: {hit.OnShelf} of {hit.Copies} on the shelf" + (hit is { OnShelf: 0, NextBack: DateOnly day } ? $", back on {day:yyyy-MM-dd}" : "");

    private static string Describe(Title title) => title switch
    {
        Book book => $"{book.Name}, {book.Author} ({book.Year}), {book.Pages} pages",
        AudioBook audio => $"{audio.Name}, {audio.Author}, read by {audio.Reader}, {audio.Minutes / 60}:{audio.Minutes % 60:00} hours",
        Game game => $"{game.Name}, for {game.MinPlayers} to {game.MaxPlayers} players",
    };

    private static IEnumerable<string> Describe(Account account) =>
    [
        $"{account.Member.Name}, {(account.Member.Kind == MemberKind.Child ? "child, " : "")}until {account.Member.Until:yyyy-MM-dd}, owes {account.Member.Owes}",
        .. account.Loans.Select(loan => $"  has {loan.Copy} {loan.Title.Name} until {loan.Due:yyyy-MM-dd}"),
        .. account.Ready.Select(ready => $"  can pick up {ready.Copy} {ready.Title.Name} until {ready.Until:yyyy-MM-dd}"),
        .. account.Waiting.Select(waiting => $"  is number {waiting.Place} in line for {waiting.Title.Name}"),
    ];

    private static string NameOf(CopyId copy, Library library) => $"{copy} {library.Titles[library.Copies[copy].Ean].Name}";

    private static string NameOf(MemberId member, Library library) => library.Members[member].Name;
}
