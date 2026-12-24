// Listing 5.7: & | ^ on bool evaluate both operands
int attempts = 0;

bool a = Validate("name") & Validate("email");
Console.WriteLine($"& result: {a}, attempts: {attempts}");

attempts = 0;
bool b = Validate("name") && Validate("email");
Console.WriteLine($"&& result: {b}, attempts: {attempts}");

attempts = 0;
bool allValid = true;
allValid &= Validate("phone");
allValid &= Validate("city");
Console.WriteLine($"allValid after &=: {allValid}, attempts: {attempts}");

bool anyChanged = false;
anyChanged |= Save("first");
anyChanged |= Save("second");
Console.WriteLine($"anyChanged after |=: {anyChanged}");

bool Validate(string field)
{
    attempts++;
    Console.WriteLine($"  validating {field}");
    return field != "name";
}

bool Save(string item)
{
    Console.WriteLine($"  saving {item}");
    return item == "first";
}
