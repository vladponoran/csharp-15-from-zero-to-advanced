// Listing 6.14: Split and Join
string csv = "Ana,30,,Cluj";
string[] parts = csv.Split(',');
Console.WriteLine($"{parts.Length} parts: [{string.Join("|", parts)}]");

string[] noEmpty = csv.Split(',', StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"{noEmpty.Length} parts without empty ones: [{string.Join("|", noEmpty)}]");

string messy = " red ; green;  ; blue ";
string[] colors = messy.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"trimmed: [{string.Join("|", colors)}]");

string sentence = "one two  three\tfour\nfive";
string[] words = sentence.Split([' ', '\t', '\n'], StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"words: [{string.Join("|", words)}]");

string[] firstTwo = "a=1=2=3".Split('=', 2);
Console.WriteLine($"with a count of 2: [{string.Join("|", firstTwo)}]");

string[] byString = "2026--11--10".Split("--");
Console.WriteLine($"split by \"--\": [{string.Join("|", byString)}]");

int[] numbers = [3, 1, 4, 1, 5];
Console.WriteLine(string.Join(", ", numbers));
Console.WriteLine(string.Join(" -> ", "start", "middle", "end"));
Console.WriteLine(string.Concat("ab", "cd", "ef"));
