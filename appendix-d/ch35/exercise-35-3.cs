// Exercise 35.3: from an enum that is never complete to a closed hierarchy that is

// (a) The enum version: every member has an arm, and a cast still produces a value that has none
static Color NextColor(Color color) => color switch
{
    Color.Red => Color.Green,
    Color.Green => Color.Amber,
    Color.Amber => Color.Red,
    _ => throw new ArgumentOutOfRangeException(nameof(color), color, "not a color of the light"),
};

foreach (Color color in new[] { Color.Red, Color.Amber, (Color)3 })
{
    try
    {
        Console.WriteLine($"enum: {color} -> {NextColor(color)}");
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine($"enum: {e.ActualValue} rejected");
    }
}

// (b) and (c) The closed version: the states carry data, and the switch on the tuple needs no discard
Light light = new Red(SecondsLeft: 2);
bool[] buttonPressed = [false, true, false, false, false, true, false, false];
foreach (bool pressed in buttonPressed)
{
    Light next = Next(light, pressed);
    Console.WriteLine($"{Show(light),-16} button {(pressed ? "yes" : "no "),-3} -> {Show(next)}");
    light = next;
}

static Light Next(Light light, bool pressed) => (light, pressed) switch
{
    (Red { SecondsLeft: > 1 } red, _) => red with { SecondsLeft = red.SecondsLeft - 1 },
    (Red, _) => new Green(PedestrianWaiting: false),
    (Green { PedestrianWaiting: true }, _) => new Amber(),
    (Green, true) => new Green(PedestrianWaiting: true),
    (Green, false) => new Green(PedestrianWaiting: false),
    (Amber, _) => new Red(SecondsLeft: 3),
    (Flashing, _) => new Red(SecondsLeft: 3),
};

static string Show(Light light) => light switch
{
    Red(var seconds) => $"red ({seconds}s)",
    Green(true) => "green, waiting",
    Green => "green",
    Amber => "amber",
    Flashing => "flashing amber",
};

enum Color { Red, Green, Amber }

closed record Light;
sealed record Red(int SecondsLeft) : Light;
sealed record Green(bool PedestrianWaiting) : Light;
sealed record Amber : Light;
sealed record Flashing : Light;
