// Exercise 4.4 (solution): character codes
char[] letters = ['a', 'z', 'A', 'Z', '0', '9'];
foreach (char c in letters)
{
    Console.WriteLine($"'{c}' = {(int)c}");
}

char lower = 'g';
char upper = (char)(lower - 'a' + 'A');
Console.WriteLine($"'{lower}' in upper case is '{upper}'");
