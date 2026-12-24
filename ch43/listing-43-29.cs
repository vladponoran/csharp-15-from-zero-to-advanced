// Listing 43.29: pauses, limits and rhythms on a clock that is moved by hand
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
using Microsoft.Extensions.Time.Testing;

var clock = new FakeTimeProvider();
Task pause = Task.Delay(TimeSpan.FromHours(3), clock);
clock.Advance(TimeSpan.FromHours(3) - TimeSpan.FromMilliseconds(1));
Console.Write($"Task.Delay: {pause.IsCompleted}, ");
clock.Advance(TimeSpan.FromMilliseconds(1));
Console.WriteLine($"{pause.IsCompleted}");

// A limit for a task that never ends
Task endless = new TaskCompletionSource().Task;
Task limited = endless.WaitAsync(TimeSpan.FromDays(1), clock);
clock.Advance(TimeSpan.FromDays(1));
Console.WriteLine($"WaitAsync: {limited.Status}, {limited.Exception?.InnerException?.GetType().Name}");

// The source of the tokens has the clock, and CancelAfter uses it
using var stop = new CancellationTokenSource(TimeSpan.FromMinutes(10), clock);
clock.Advance(TimeSpan.FromMinutes(9));
stop.CancelAfter(TimeSpan.FromMinutes(5));                         // counted from now
clock.Advance(TimeSpan.FromMinutes(4));
Console.Write($"CancellationTokenSource: {stop.IsCancellationRequested}, ");
clock.Advance(TimeSpan.FromMinutes(1));
Console.WriteLine($"{stop.IsCancellationRequested}");

// A PeriodicTimer keeps at most one tick that nobody has fetched
using var rhythm = new PeriodicTimer(TimeSpan.FromHours(1), clock);
ValueTask<bool> next = rhythm.WaitForNextTickAsync();
clock.Advance(TimeSpan.FromMinutes(59));
Console.Write($"PeriodicTimer: {next.IsCompleted}, ");
clock.Advance(TimeSpan.FromMinutes(1));
Console.Write($"{next.IsCompleted}, result {await next}; ");
clock.Advance(TimeSpan.FromHours(5));
Console.WriteLine($"after five more hours: {rhythm.WaitForNextTickAsync().IsCompleted}, and once more: {rhythm.WaitForNextTickAsync().IsCompleted}");

// What does not know the clock
Console.WriteLine($"DateTime.UtcNow is somewhere else: {DateTime.UtcNow.Year != clock.GetUtcNow().Year}");
