// Listing 21.14: comparing by subtraction, and why it fails
Score[] scores = [new Score(10), new Score(int.MinValue), new Score(-5), new Score(int.MaxValue), new Score(0)];

Array.Sort(scores, new BySubtraction());
Console.WriteLine($"by subtraction: {Join(scores)}");

Array.Sort(scores, new ByCompareTo());
Console.WriteLine($"by CompareTo:   {Join(scores)}");

int max = int.MaxValue, min = int.MinValue;
Console.WriteLine($"int.MaxValue - int.MinValue = {max - min}");
Console.WriteLine($"-int.MinValue = {-min}, so negating a result is not safe either");

static string Join(Score[] items)
{
    string text = "";
    foreach (Score s in items) text += s.Value + " ";
    return text;
}

readonly struct Score(int value)
{
    public int Value { get; } = value;
}

sealed class BySubtraction : IComparer<Score>
{
    public int Compare(Score x, Score y) => x.Value - y.Value;            // wrong: may overflow
}

sealed class ByCompareTo : IComparer<Score>
{
    public int Compare(Score x, Score y) => x.Value.CompareTo(y.Value);   // right
}
