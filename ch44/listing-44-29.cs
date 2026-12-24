// Listing 44.29: counting the attempts of ^(\w+\s?)*$
foreach (int n in new[] { 5, 10, 15, 20, 25 })
{
    string good = new('a', n), bad = good + "!";
    Console.WriteLine($"{n} letters: {Attempts(good),2} attempt(s) with a good end, {Attempts(bad),10} with a bad one");
}

// The same search as the engine: a group takes as many letters as possible, and gives them back one by one
static long Attempts(string text)
{
    long attempts = 0;
    Groups(0);
    return attempts;

    bool Groups(int position)
    {
        int end = position;
        while (end < text.Length && char.IsLetter(text[end]))
        {
            end++;
        }
        for (int stop = end; stop > position; stop--)              // this group ends at stop, the next one begins there
        {
            if (Groups(stop))
            {
                return true;
            }
        }
        attempts++;
        return position == text.Length;                            // is this the end of the text?
    }
}
