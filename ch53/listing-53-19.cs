// Listing 53.19: the rules answer with data, and nothing is stored
#:project Lectern/src/Lectern.Core
using System.Globalization;
using Lectern;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var rules = new Rulebook(new Policy());
var library = Library.Empty;
var today = new DateOnly(2027, 3, 1);
Ean emma = (Ean)Ean.Parse("978-0141439587").Value!;
CopyId copy = new(1);
MemberId ana = new(1), ion = new(2), mia = new(3);

Do(new AddTitle(new Book(emma, "Emma", 1815, "Jane Austen", 474)));
Do(new AddCopy(emma));
Do(new Join("Ana Radu", MemberKind.Adult));
Do(new Join("Ion Pop", MemberKind.Adult));
Do(new Join("Mia Șerban", MemberKind.Child));
Do(new Lend(copy, ana));
Do(new Reserve(emma, ion));
Do(new Reserve(emma, mia));

today = today.AddDays(24);
Do(new Renew(copy));
Do(new Return(copy));
Do(new Lend(copy, mia));
Do(new Pay(ana, new Money(1)));

today = today.AddDays(6);
Do(new CloseDay());
Do(new Lend(copy, mia));

void Do(Command command)
{
    Console.WriteLine($"{today:MM-dd} {command}");
    switch (rules.Decide(library, command, today))
    {
        case Accepted(var events):
            foreach (Event happened in events)
            {
                Console.WriteLine($"        {happened}");
            }
            library = library.Apply(events);
            break;
        case Refusal refusal:
            Console.WriteLine($"        NO: {refusal}");
            break;
    }
}
