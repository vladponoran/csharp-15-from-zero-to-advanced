// Listing 49.34: comparing with an approved text
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Globalization;
using System.Runtime.CompilerServices;
using Xunit;

public class StatementTests
{
    private static readonly Statement ana = new("Ana Pop", [("Dune", 1.25m), ("Emma", 0.5m)]);

    [Fact]
    public void Statement_with_two_fines() => Approved.Check(ana.ToString());

    [Fact]
    public void Statement_without_fines() => Approved.Check(new Statement("Ion Radu", []).ToString());
}

public static class Approved
{
    // Compares with approved/<name of the test>.txt, in the folder of the source file.
    public static void Check(string received, [CallerMemberName] string test = "", [CallerFilePath] string source = "")
    {
        string folder = Path.Combine(Path.GetDirectoryName(source)!, "approved");
        string approvedFile = Path.Combine(folder, test + ".txt"), receivedFile = Path.Combine(folder, test + ".received.txt");

        string approved = File.Exists(approvedFile) ? File.ReadAllText(approvedFile).ReplaceLineEndings("\n") : "";
        received = received.ReplaceLineEndings("\n");                  // Windows and Linux end a line in different ways
        if (approved == received)
        {
            File.Delete(receivedFile);
            return;
        }
        File.WriteAllText(receivedFile, received);
        TestContext.Current.TestOutputHelper?.WriteLine($"if the new text is right, copy {test}.received.txt over {test}.txt");
        Assert.Equal(approved, received);
    }
}

public record Statement(string Reader, (string Title, decimal Fine)[] Fines)
{
    public override string ToString()
    {
        var text = new System.Text.StringBuilder();
        text.AppendLine(CultureInfo.InvariantCulture, $"Statement for {Reader}");
        foreach ((string title, decimal fine) in Fines)
        {
            text.AppendLine(CultureInfo.InvariantCulture, $"  {title,-10}{fine,8:F2}");
        }
        text.AppendLine(CultureInfo.InvariantCulture, $"  {"total",-10}{Fines.Sum(f => f.Fine),8}");
        return text.ToString();
    }
}
