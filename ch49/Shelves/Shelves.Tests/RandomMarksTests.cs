namespace Shelves.Tests;

public class RandomMarksTests
{
    private const int Seed = 2027;
    private const string Characters = " AZaz019+-,.";
    private readonly Random random = new(Seed);                        // the same marks at every run

    private ShelfMark Next() =>
        new((char)random.Next('A', 'Z' + 1), random.Next(1, 1000), random.GetString("ABCDEFGHIJKLMNOPQRSTUVWXYZ", 3));

    [Fact]
    public void What_is_written_can_be_read()
    {
        for (int i = 0; i < 10_000; i++)
        {
            ShelfMark mark = Next();
            Assert.Equal(mark, ShelfMark.Parse(mark.ToString()));
        }
    }

    [Fact]
    public void Every_accepted_text_is_written_in_the_same_way()
    {
        for (int i = 0; i < 10_000; i++)
        {
            char[] text = Next().ToString().ToCharArray();
            text[random.Next(text.Length)] = Characters[random.Next(Characters.Length)];
            string changed = new(text);
            if (ShelfMark.TryParse(changed, out ShelfMark mark))
            {
                Assert.True(changed == mark.ToString(), $"seed {Seed}, round {i}: '{changed}' was read as '{mark}'");
            }
        }
    }
}
