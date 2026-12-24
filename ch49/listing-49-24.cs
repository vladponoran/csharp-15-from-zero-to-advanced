// Listing 49.24: a test of the result, and a test of the way to it
#:package xunit.v3@4.0.4
#:package NSubstitute@6.2.0
#:property UseMicrosoftTestingPlatformRunner=true
#:property PublishAot=false
using NSubstitute;
using Xunit;

public class NewsletterTests
{
    private static readonly string[] readers = ["Ana", "Ion"];

    [Fact]
    public void Every_reader_gets_the_news()
    {
        var mailbox = new FakeMailbox();
        new Newsletter(mailbox).Send(readers, "We are open on Sunday.");
        Assert.Equal(["Ana: We are open on Sunday.", "Ion: We are open on Sunday."], mailbox.Letters);
    }

    [Fact]
    public void Send_is_called_for_every_reader()
    {
        IMailbox mailbox = Substitute.For<IMailbox>();
        new Newsletter(mailbox).Send(readers, "We are open on Sunday.");
        mailbox.Received(1).Send("Ana", "We are open on Sunday.");
        mailbox.Received(1).Send("Ion", "We are open on Sunday.");
    }
}

public interface IMailbox
{
    void Send(string reader, string text);
    void SendAll(IEnumerable<string> readers, string text);            // new: one connection for all the letters
}

public class Newsletter(IMailbox mailbox)
{
    // Until yesterday: foreach (string reader in readers) { mailbox.Send(reader, text); }
    public void Send(IEnumerable<string> readers, string text) => mailbox.SendAll(readers, text);
}

public class FakeMailbox : IMailbox
{
    public List<string> Letters { get; } = [];

    public void Send(string reader, string text) => Letters.Add($"{reader}: {text}");

    public void SendAll(IEnumerable<string> readers, string text)
    {
        foreach (string reader in readers)
        {
            Send(reader, text);
        }
    }
}
