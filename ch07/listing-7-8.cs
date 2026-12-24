// Listing 7.8: the switch expression
foreach (int day in (int[])[1, 3, 6, 7, 9])
{
    string kind = day switch
    {
        6 or 7 => "weekend",
        >= 1 and <= 5 => "weekday",
        _ => "not a day"
    };
    Console.WriteLine($"day {day}: {kind}");
}

foreach (int hour in (int[])[3, 9, 14, 20])
{
    Console.WriteLine($"{hour,2}:00 -> {hour switch
    {
        < 6 => "night",
        < 12 => "morning",
        < 18 => "afternoon",
        _ => "evening"
    }}");
}

string Play(string me, string other) => $"{me}-{other}" switch
{
    _ when me == other => "draw",
    "rock-scissors" or "scissors-paper" or "paper-rock" => "you win",
    _ => "you lose"
};
Console.WriteLine($"rock vs scissors: {Play("rock", "scissors")}");
Console.WriteLine($"paper vs scissors: {Play("paper", "scissors")}");
Console.WriteLine($"paper vs paper: {Play("paper", "paper")}");

double price = 100;
string customer = "student";
double final = customer switch
{
    "student" => price * 0.5,
    "senior" => price * 0.7,
    _ => price
};
Console.WriteLine($"{customer} pays {final}");
