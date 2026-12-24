// Exercise 19.3: a traffic light
LightState state = LightState.Red;
int elapsed = 0;
for (int step = 0; step < 5; step++)
{
    Console.WriteLine($"{elapsed,3} s: {state,-9} for {Duration(state)} s");
    elapsed += Duration(state);
    state = Next(state);
}

LightState unset = default;
Console.WriteLine($"default: {unset}, next: {Next(unset)}");

string[] inputs = ["green", "YELLOW", "2", "Blue", "Red, Green"];
foreach (string input in inputs)
{
    Console.WriteLine($"'{input}': {(TryRead(input, out LightState s) ? s.ToString() : "rejected")}");
}

static LightState Next(LightState state) => state switch
{
    LightState.Red => LightState.RedYellow,
    LightState.RedYellow => LightState.Green,
    LightState.Green => LightState.Yellow,
    LightState.Yellow => LightState.Red,
    _ => LightState.Red                               // Off, and any unnamed value
};

static int Duration(LightState state) => state switch
{
    LightState.Red => 30,
    LightState.RedYellow => 2,
    LightState.Green => 25,
    LightState.Yellow => 3,
    _ => 0
};

static bool TryRead(string text, out LightState state)
{
    return Enum.TryParse(text, ignoreCase: true, out state)
        && char.IsLetter(text[0])                     // names only, not numbers
        && !text.Contains(',')                        // one value, not a combination
        && Enum.IsDefined(state);
}

enum LightState
{
    Off,
    Red,
    RedYellow,
    Green,
    Yellow
}
