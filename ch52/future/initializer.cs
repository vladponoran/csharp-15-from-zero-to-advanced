var bell = new Bell { Tone = 440, Rung += () => Console.WriteLine("ding") };
bell.Ring();
class Bell { public int Tone; public event Action? Rung; public void Ring() => Rung?.Invoke(); }
