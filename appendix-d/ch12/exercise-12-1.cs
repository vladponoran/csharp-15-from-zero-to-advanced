// Exercise 12.1 (solution): a calculator that survives bad input
string[] lines = ["12 + 30", "7 / 0", "2147483647 * 2", "five - 1", "9 % 4", "8 ^ 2", "100 / 7"];
int processed = 0, failed = 0;
foreach (string line in lines)
{
    try
    {
        Console.WriteLine($"{line,-16} = {Evaluate(line)}");
    }
    catch (FormatException)
    {
        Console.WriteLine($"{line,-16} : a number is not valid");
        failed++;
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine($"{line,-16} : division by zero");
        failed++;
    }
    catch (OverflowException)
    {
        Console.WriteLine($"{line,-16} : the result does not fit in an int");
        failed++;
    }
    catch (NotSupportedException e)
    {
        Console.WriteLine($"{line,-16} : {e.Message}");
        failed++;
    }
    finally
    {
        processed++;
    }
}
Console.WriteLine($"processed {processed} line(s), {failed} failed");

static int Evaluate(string expression)
{
    string[] parts = expression.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 3)
    {
        throw new FormatException("Expected: number operator number.");
    }
    int left = int.Parse(parts[0]);
    int right = int.Parse(parts[2]);
    return parts[1] switch
    {
        "+" => checked(left + right),
        "-" => checked(left - right),
        "*" => checked(left * right),
        "/" => left / right,
        "%" => left % right,
        _ => throw new NotSupportedException($"operator '{parts[1]}' is not supported"),
    };
}
