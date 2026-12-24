// Exercise 16.2: predict the output
new Child("x");

class Log
{
    public static int Say(string text)
    {
        Console.WriteLine(text);
        return 0;
    }
}

class Parent
{
    private int a = Log.Say("Parent field");

    public Parent() : this(Log.Say("Parent() arguments"))
    {
        Log.Say("Parent() body");
    }

    public Parent(int n) => Log.Say("Parent(int) body");
}

class Child : Parent
{
    private int b = Log.Say("Child field");

    public Child(string s) : base()
    {
        Log.Say($"Child(string) body: {s}");
    }
}
