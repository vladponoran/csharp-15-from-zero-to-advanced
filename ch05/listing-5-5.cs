// Listing 5.5: comparison and logical operators
int age = 25;
bool hasTicket = true;
bool isMember = false;

Console.WriteLine($"age == 25: {age == 25}, age != 25: {age != 25}");
Console.WriteLine($"age < 18: {age < 18}, age >= 18: {age >= 18}");

bool canEnter = age >= 18 && hasTicket;
bool getsDiscount = age < 26 || isMember;
Console.WriteLine($"canEnter = {canEnter}, getsDiscount = {getsDiscount}");
Console.WriteLine($"!hasTicket = {!hasTicket}");
Console.WriteLine($"hasTicket ^ isMember = {hasTicket ^ isMember}");

bool inRange = age >= 18 && age <= 65;
Console.WriteLine($"18 <= age <= 65: {inRange}");

string a = "hello";
string b = new string(['h', 'e', 'l', 'l', 'o']);
Console.WriteLine($"a == b: {a == b}");

double nan = double.NaN, otherNan = double.NaN;
Console.WriteLine($"NaN < 1: {nan < 1}, NaN >= 1: {nan >= 1}, NaN == NaN: {nan == otherNan}, NaN != NaN: {nan != otherNan}");
double negativeZero = -0.0;
Console.WriteLine($"-0.0 == 0.0: {negativeZero == 0.0}");
