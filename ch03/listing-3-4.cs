// Listing 3.4: top-level statements, a local function and a type
string language = "C#";
int version = 15;

PrintBanner($"{language} {version}");
Console.WriteLine($"Next year: {language} {Next(version)}");

void PrintBanner(string text)
{
    string line = new string('=', text.Length);
    Console.WriteLine(line);
    Console.WriteLine(text);
    Console.WriteLine(line);
}

static int Next(int v) => v + 1;
