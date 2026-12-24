// Challenge 3 (solution): arguments in reverse order, count as exit code
for (int i = args.Length - 1; i >= 0; i--)
{
    Console.WriteLine(args[i]);
}
return args.Length;
