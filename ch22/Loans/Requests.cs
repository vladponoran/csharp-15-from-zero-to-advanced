// Requests.cs: one line of the desk's script, parsed into a union of requests
public sealed record CheckoutRequest(int MemberId, string Isbn);
public sealed record ReturnRequest(string Isbn);
public sealed record AdvanceDays(int Days);
public sealed record BadLine(string Text, string Problem);

public union Request(CheckoutRequest, ReturnRequest, AdvanceDays, BadLine)
{
    // "borrow 1 978-0441013593", "return 978-0441013593", "wait 30"
    public static Request Parse(string line)
    {
        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return new BadLine(line, "empty line");
        return words[0] switch
        {
            "borrow" when words.Length == 3 && int.TryParse(words[1], out int id) =>
                new CheckoutRequest(id, words[2]),
            "return" when words.Length == 2 => new ReturnRequest(words[1]),
            "wait" when words.Length == 2 && int.TryParse(words[1], out int days) && days > 0 =>
                new AdvanceDays(days),
            "borrow" or "return" or "wait" => new BadLine(line, "wrong arguments"),
            _ => new BadLine(line, $"unknown command '{words[0]}'"),
        };
    }
}
