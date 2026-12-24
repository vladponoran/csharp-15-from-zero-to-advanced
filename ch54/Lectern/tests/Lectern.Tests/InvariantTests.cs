using static Lectern.Tests.Story;

namespace Lectern.Tests;

// What has to be true after every command, whatever people do. The commands are random, and the seed makes them repeatable.
public class InvariantTests
{
    [Theory]
    [InlineData(1), InlineData(2), InlineData(3), InlineData(4), InlineData(5)]
    public void The_library_is_always_in_order(int seed)
    {
        var random = new Random(seed);
        var story = new Story();
        int accepted = 0;
        for (int i = 0; i < 2000; i++)
        {
            story.After(random.Next(10) == 0 ? random.Next(1, 15) : 0);
            Command command = AnyCommand(random, story.Library);
            if (story.When(command) is Accepted { Events: [_, ..] })
            {
                accepted++;
            }
            Check(story.Library, story.Policy, $"seed {seed}, step {i}, {command}");
        }
        Assert.InRange(accepted, 200, 1800);                                    // otherwise, the test would hardly test anything
        Same(story.Library, story.Reopen().Library);
    }

    private static void Check(Library library, Policy policy, string where)
    {
        foreach (Member member in library.Members.Values)
        {
            Assert.True(library.LoansOf(member.Id).Count() <= policy.LimitFor(member.Kind), $"{where}: too many loans");
            Assert.True(member.Kind == MemberKind.Adult || member.Owes == Money.Zero, $"{where}: a child has to pay");
        }
        Assert.True(library.Holds.Distinct().Count() == library.Holds.Count, $"{where}: somebody waits twice");
        foreach (Copy copy in library.Copies.Values.Where(copy => copy.State is OnShelf))
        {
            Assert.True(library.Holds.All(hold => hold.Ean != copy.Ean), $"{where}: {copy.Id} stands on the shelf, and somebody waits for it");
        }
    }

    // The library that was built step by step, and the one that comes from the entries.
    private static void Same(Library expected, Library actual)
    {
        Assert.Equal(expected.Titles.Values.OrderBy(title => title.Name), actual.Titles.Values.OrderBy(title => title.Name));
        Assert.Equal(expected.Copies.Values.OrderBy(copy => copy.Id.Value), actual.Copies.Values.OrderBy(copy => copy.Id.Value));
        Assert.Equal(expected.Members.Values.OrderBy(member => member.Id.Value), actual.Members.Values.OrderBy(member => member.Id.Value));
        Assert.Equal(expected.Holds, actual.Holds);
    }

    // About six copies at a time. With more of them, something would always stand on the shelf, and nobody would ever have to wait.
    internal static Command AnyCommand(Random random, Library library)
    {
        CopyId[] copies = [.. library.Copies.Values.Where(copy => copy.State is not Withdrawn).Select(copy => copy.Id).OrderBy(id => id.Value)];
        CopyId copy = random.GetItems([.. copies, new CopyId(9999)], 1)[0];     // the last one does not exist
        var member = new MemberId(random.Next(1, 5));
        Ean ean = random.GetItems([DuneNumber, EmmaNumber, HarborNumber], 1)[0];
        return random.Next(22) switch
        {
            < 6 => new Lend(copy, member),
            < 10 => new Return(copy),
            < 14 => new Reserve(ean, member),
            14 => new Renew(copy),
            15 => new Cancel(ean, member),
            16 => new Pay(member, new Money(random.Next(1, 26) / 5m)),              // 0.2 to 5, in steps of 20 cents, like the fees
            17 => new Extend(member),
            18 => new CloseDay(),
            19 => new UndoLoan(copy, "the wrong number"),
            20 => new Waive(member, new Money(random.Next(1, 26) / 5m), "a mistake"),
            _ => copies.Length < 6 ? new AddCopy(ean) : new Withdraw(copy, "damaged"),
        };
    }
}
