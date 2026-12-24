// Exercise 17.3: Notifications with a template method
Notification email = new EmailNotification();
Notification sms = new SmsNotification();

Notification[] channels = [email, email, sms, sms, sms];
string[] recipients = ["ana@example.com", "dan.example.com", "+40721234567", "0721234567", "+4072123"];
string text = "Your book 'Dune' is waiting at the front desk until Friday.";

for (int i = 0; i < channels.Length; i++)
{
    bool sent = channels[i].Send(recipients[i], text);
    Console.WriteLine($"  -> {(sent ? "sent" : "NOT sent: invalid recipient")}");
}

abstract class Notification
{
    // The template method: validate, format, deliver, always in this order
    public bool Send(string recipient, string text)
    {
        Console.WriteLine($"{GetType().Name} to {recipient}");
        if (!IsValidRecipient(recipient))
        {
            return false;
        }
        Deliver(recipient, Format(text));
        return true;
    }

    protected abstract bool IsValidRecipient(string recipient);

    protected virtual string Format(string text) => text;

    protected abstract void Deliver(string recipient, string formatted);
}

class EmailNotification : Notification
{
    protected override bool IsValidRecipient(string recipient)
    {
        int at = recipient.IndexOf('@');
        return at > 0 && recipient.IndexOf('.', at) > at + 1 && !recipient.EndsWith('.');
    }

    protected override string Format(string text) =>
        $"Hello,\n{text}\nThe Library team";

    protected override void Deliver(string recipient, string formatted)
    {
        Console.WriteLine($"  [email] {formatted.Replace("\n", "\n          ")}");
    }
}

class SmsNotification : Notification
{
    private const int MaxLength = 40;

    protected override bool IsValidRecipient(string recipient)
    {
        if (recipient.Length < 9 || recipient.Length > 16 || recipient[0] != '+')
        {
            return false;
        }
        for (int i = 1; i < recipient.Length; i++)
        {
            if (recipient[i] < '0' || recipient[i] > '9')
            {
                return false;
            }
        }
        return true;
    }

    protected override string Format(string text) =>
        text.Length <= MaxLength ? text : text[..(MaxLength - 3)] + "...";

    protected override void Deliver(string recipient, string formatted) =>
        Console.WriteLine($"  [sms] {formatted} ({formatted.Length} characters)");
}
