// Challenge 12 (solution): a small stack calculator with error reporting
Console.SetIn(new StringReader("push 8\npush 0\ndiv\npop\npush x\npush 4\nmul\nadd\nsqrt\npush 2147483647\npush 2\nmul\nprint"));
int[] stack = new int[4];
int count = 0, lineNumber = 0, errors = 0;
string? line;

while ((line = Console.ReadLine()) is not null)
{
    lineNumber++;
    try
    {
        Execute(line);
    }
    catch (InvalidOperationException e) when (e.Message.StartsWith("stack"))
    {
        Report($"stack error: {e.Message}");
    }
    catch (ArithmeticException e)                   // DivideByZeroException and OverflowException
    {
        Report($"arithmetic error ({e.GetType().Name}): {e.Message}");
    }
    catch (Exception e) when (e is FormatException or NotSupportedException)
    {
        Report($"input error: {e.Message}");
    }
    finally
    {
        Console.WriteLine($"  after line {lineNumber,2} \"{line}\": [{string.Join(", ", stack[..count])}]");
    }
}
Console.WriteLine($"{lineNumber} line(s), {errors} error(s)");

void Execute(string command)
{
    string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    switch (parts[0])
    {
        case "push":
            int value = int.Parse(parts[1]);
            if (count == stack.Length)
            {
                throw new InvalidOperationException("stack is full");
            }
            stack[count++] = value;
            break;
        case "pop":
            Pop();
            break;
        case "add":
        case "mul":
        case "div":
            if (count < 2)
            {
                throw new InvalidOperationException($"stack has {count} value(s), '{parts[0]}' needs 2");
            }
            int left = stack[count - 2], right = stack[count - 1];
            int result = parts[0] switch                // may throw: the stack is not changed yet
            {
                "add" => checked(left + right),
                "mul" => checked(left * right),
                _ => left / right,
            };
            count--;                                    // only now: two values out, the result in
            stack[count - 1] = result;
            break;
        case "print":
            Console.WriteLine($"top of the stack: {Peek()}");
            break;
        default:
            throw new NotSupportedException($"unknown command '{parts[0]}'");
    }
}

int Pop()
{
    if (count == 0)
    {
        throw new InvalidOperationException("stack is empty");
    }
    return stack[--count];
}

int Peek() => count > 0 ? stack[count - 1] : throw new InvalidOperationException("stack is empty");

void Report(string message)
{
    errors++;
    Console.WriteLine($"line {lineNumber}: {message}");
}
