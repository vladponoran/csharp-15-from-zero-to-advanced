// Listing 14.29: four ways to handle an invalid value: throw, clamp, normalize, or try
Speaker speaker = new Speaker();

try
{
    speaker.Channel = 12;                           // throw: the caller made a mistake
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Channel = 12: {e.GetType().Name}, still {speaker.Channel}");
}

speaker.Volume = 150;                               // clamp: the nearest valid value
Console.WriteLine($"Volume = 150: stored {speaker.Volume}");

speaker.Name = "  Living   Room ";                  // normalize: one canonical form
Console.WriteLine($"Name: [{speaker.Name}]");

string[] inputs = ["7", "seven", "-3"];
foreach (string input in inputs)                    // try: invalid input is expected, not exceptional
{
    bool ok = speaker.TrySetChannel(input);
    Console.WriteLine($"TrySetChannel(\"{input}\"): {ok}, channel {speaker.Channel}");
}

speaker.TurnOff();
try
{
    speaker.Volume = 10;                            // the value is fine, the state is not
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Volume while off: {e.GetType().Name}: {e.Message}");
}

class Speaker
{
    private bool on = true;

    public int Channel
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 9);
            field = value;
        }
    } = 1;

    public int Volume
    {
        get;
        set
        {
            if (!on)
            {
                throw new InvalidOperationException("The speaker is off.");
            }
            field = Math.Clamp(value, 0, 100);
        }
    } = 20;

    public string Name
    {
        get;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
    } = "speaker";

    public bool TrySetChannel(string text)
    {
        if (int.TryParse(text, out int channel) && channel >= 1 && channel <= 9)
        {
            Channel = channel;
            return true;
        }
        return false;
    }

    public void TurnOff() => on = false;
}
