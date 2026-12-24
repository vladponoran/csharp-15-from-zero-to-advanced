using Lectern.App;
using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class AppTests
{
    [Fact]
    public void Lines_become_requests()
    {
        Assert.Equal(new Lend(Dune1, Ana), Requests.Parse("lend 1 to 1").Value);
        Assert.Equal(new Reserve(EmmaNumber, Mia), Requests.Parse("reserve 978-0141439587 for 3").Value);
        Assert.Equal(new Pay(Ana, new Money(2.40m)), Requests.Parse("pay 1 2.40").Value);
        Assert.Equal(new UndoLoan(Dune1, "wrong card"), Requests.Parse("undo 1 wrong card").Value);
        Assert.Equal(new Waive(Ana, new Money(2.40m), "we were closed"), Requests.Parse("waive 1 2.40 we were closed").Value);
        Assert.Equal(new Find("frank herbert"), Requests.Parse("find  frank herbert").Value);
        Assert.Equal(
            new AddTitle(new Game(HarborNumber, "Harbor Master", 2024, 2, 4)),
            Requests.Parse("add game 2000000000015; Harbor Master; 2024; 2; 4").Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("lend 1")]
    [InlineData("lend one to 1")]
    [InlineData("lend 0 to 1")]
    [InlineData("reserve 9780441013594 for 1")]
    [InlineData("pay 1 -2")]
    [InlineData("pay 1 2.405")]
    [InlineData("undo 1")]
    [InlineData("waive 1 2.40")]
    [InlineData("add film 2000000000015; The Lighthouse; 2019; 109")]
    [InlineData("add book 9780441013593; Dune; soon; Frank Herbert; 412")]
    public void What_is_not_understood_is_a_problem(string line) => Assert.IsType<Problem>(Requests.Parse(line).Value);

    [Fact]
    public void A_late_return_is_explained()
    {
        Story story = new Story().Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Ion)).After(23);
        Assert.Equal(
            ["#3 Emma is back", "Ana Radu owes EUR 0.40 for #3 Emma", "put #3 Emma behind the desk for Ion Pop, until 2027-03-29"],
            Texts.Answer(story.Desk, Requests.Parse("return 3")));
        Assert.Equal(["no: it is set aside for Ion Pop until 2027-03-29"], Texts.Answer(story.Desk, Requests.Parse("lend 3 to 1")));
    }

    [Fact]
    public void There_is_a_sentence_for_everything()
    {
        var random = new Random(53);
        var story = new Story();
        for (int i = 0; i < 2000; i++)
        {
            story.After(random.Next(20) == 0 ? random.Next(1, 30) : 0);
            Command command = InvariantTests.AnyCommand(random, story.Library);
            string[] answer = [.. Texts.Answer(story.Desk, command), .. Texts.Answer(story.Desk, new ShowMember(new MemberId(random.Next(1, 5))))];
            Assert.All(answer, text => Assert.False(string.IsNullOrWhiteSpace(text)));
        }
        Assert.All((Question[])[new Find(""), new ShowLate(), new ShowPopular(), new Help()], question => Assert.NotEmpty(Texts.Answer(story.Desk, question)));
    }
}
