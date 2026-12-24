// Exercise 48.1: which lines are printed?
#define A
#undef B
#if A
#define B
#else
#define C
#endif
#if DEBUG
#undef A
#endif

#if A && B || C
Console.WriteLine("1");
#elif B
Console.WriteLine("2");
#else
Console.WriteLine("3");
#endif

#if !A == DEBUG
Console.WriteLine("4");
#endif

#if NEVER
/*
#endif
Console.WriteLine("5");
/* */

string text = """
#if A
6
#endif
""";
Console.WriteLine(text.Split('\n').Length);
