// Listing 9.13: a local function sees the variable, not a copy of its value
int total = 0;
Add(5);
Add(10);
Console.WriteLine($"total after two calls: {total}");

int factor = 2;
Console.WriteLine($"Scale(10) with factor 2: {Scale(10)}");
factor = 3;
Console.WriteLine($"Scale(10) with factor 3: {Scale(10)}");

void Add(int amount)
{
    total += amount;            // changes the variable of the top-level code
}

int limit = 100;
Console.WriteLine($"Clip(250) = {Clip(250)}, Twice(4) = {Twice(4)}, limit is still {limit}");

int Scale(int value) => value * factor;   // reads factor when it is called

static int Clip(int value)
{
    int limit = 50;                          // a local of Clip that hides the outer limit
    return value > limit ? limit : value;
}

int Twice(int limit) => limit * 2;           // a parameter that hides the outer limit
