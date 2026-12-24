// Challenge 22: a stack machine whose instructions, faults and outcomes are unions
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Instruction[] average =
    [new Push(4), new Push(8), new Push(15), Op.Add, Op.Add, new Push(3), Op.Divide, Op.Print];
Instruction[] square = [new Push(7), Op.Dup, Op.Multiply, Op.Print, Op.Pop];
Instruction[] underflow = [new Push(1), Op.Add];
Instruction[] zero = [new Push(1), new Push(0), Op.Divide];
Instruction[] leftover = [new Push(1), new Push(2), new Push(3), Op.Swap, Op.Print];
Instruction[] jumpy = [new Push(5), new Jump(7)];
Instruction[] loop = [new Push(1), new Jump(0)];

Run("average", average);
Run("square", square);
Run("underflow", underflow);
Run("zero", zero);
Run("leftover", leftover);
Run("jumpy", jumpy);
Run("loop", loop);

static void Run(string name, Instruction[] program)
{
    Outcome outcome = Machine.Execute(program);
    string text = outcome switch
    {
        Completed done when done.Stack.Length == 0 => "completed, empty stack",
        Completed done => $"completed, stack: {string.Join(" ", done.Stack)}",
        Fault fault => $"fault at {fault.Position}: {fault.Describe()}",
    };
    Console.WriteLine($"{name,-10} {text}");
}

enum Op { Add, Subtract, Multiply, Divide, Dup, Swap, Pop, Print }
sealed record Push(double Number);
sealed record Jump(int Target);

union Instruction(Push, Op, Jump);

sealed record StackUnderflow(Op Operation, int Needed, int Available);
sealed record DivisionByZero;
sealed record BadJump(int Target);
sealed record StackFull(int Capacity);

union Problem(StackUnderflow, DivisionByZero, BadJump, StackFull);

sealed record Completed(double[] Stack);
sealed record Fault(int Position, Problem Problem)
{
    public string Describe() => Problem switch
    {
        StackUnderflow s => $"{s.Operation} needs {s.Needed} values, the stack has {s.Available}",
        DivisionByZero => "division by zero",
        BadJump j => $"no instruction {j.Target}",
        StackFull f => $"the stack is full ({f.Capacity} values)",
        null => "unknown problem",
    };
}

union Outcome(Completed, Fault);

static class Machine
{
    public static Outcome Execute(Instruction[] program)
    {
        double[] stack = new double[16];
        int size = 0, position;
        for (position = 0; position < program.Length; position++)
        {
            Problem? problem = program[position] switch
            {
                Push push => PushValue(push.Number),
                Jump jump when jump.Target >= 0 && jump.Target < program.Length =>
                    Goto(jump.Target),
                Jump jump => new BadJump(jump.Target),
                Op op => Apply(op),
                null => null,
            };
            // problem is Problem? (a Nullable<Problem>): patterns would test the contents
            if (problem.HasValue) return new Fault(position, problem.Value);
        }
        return new Completed(stack[..size]);

        Problem? PushValue(double number)
        {
            if (size == stack.Length) return new StackFull(stack.Length);
            stack[size++] = number;
            return null;
        }

        Problem? Goto(int target)
        {
            position = target - 1;           // the loop adds one
            return null;
        }

        Problem? Apply(Op op)
        {
            int needed = op is Op.Dup or Op.Pop or Op.Print ? 1 : 2;
            if (size < needed) return new StackUnderflow(op, needed, size);
            switch (op)
            {
                case Op.Dup: stack[size] = stack[size - 1]; size++; break;
                case Op.Pop: size--; break;
                case Op.Print: Console.WriteLine($"           print: {stack[size - 1]}"); break;
                case Op.Swap:
                    (stack[size - 1], stack[size - 2]) = (stack[size - 2], stack[size - 1]);
                    break;
                default:
                    double right = stack[--size], left = stack[size - 1];
                    if (op == Op.Divide && right == 0) return new DivisionByZero();
                    stack[size - 1] = op switch
                    {
                        Op.Add => left + right,
                        Op.Subtract => left - right,
                        Op.Multiply => left * right,
                        _ => left / right,
                    };
                    break;
            }
            return null;
        }
    }
}
