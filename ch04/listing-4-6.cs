// Listing 4.6: bool and char
Console.OutputEncoding = System.Text.Encoding.UTF8;

bool isReady = true;
bool isEmpty = 3 > 5;
Console.WriteLine($"isReady = {isReady}, isEmpty = {isEmpty}");

char letter = 'A';
char next = (char)(letter + 1);
Console.WriteLine($"letter = {letter}, code = {(int)letter}, next = {next}");

char digit = '7';
Console.WriteLine($"'7' is a digit: {char.IsDigit(digit)}, numeric value: {digit - '0'}");

char romanian = 'ă';
Console.WriteLine($"'ă' has code {(int)romanian} (U+{(int)romanian:X4}), upper case: {char.ToUpperInvariant(romanian)}");

char tab = '\t';
char quote = '\'';
char backslash = '\\';
Console.WriteLine($"[{quote}] [{backslash}] [\u00A9], and a tab has code {(int)tab}");
