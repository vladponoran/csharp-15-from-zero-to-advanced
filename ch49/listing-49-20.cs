// Listing 49.20: hours in milliseconds
#:package xunit.v3@4.0.4
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
#:property UseMicrosoftTestingPlatformRunner=true
using Microsoft.Extensions.Time.Testing;
using Xunit;

public class ReservationTests
{
    private readonly FakeTimeProvider clock = new(new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero));

    [Theory]
    [InlineData(47, true)]
    [InlineData(48, false)]
    public void A_reservation_is_valid_for_two_days(int hours, bool valid)
    {
        var reservation = new Reservation("Dune", clock);
        clock.Advance(TimeSpan.FromHours(hours));
        Assert.Equal(valid, reservation.IsValid);
    }

    [Fact]
    public async Task The_reader_is_reminded_after_one_day()
    {
        var reminded = new TaskCompletionSource<string>();
        Task job = new Reservation("Dune", clock).RemindAsync(reminded.SetResult, TestContext.Current.CancellationToken);

        clock.Advance(TimeSpan.FromHours(24) - TimeSpan.FromTicks(1));
        Assert.False(reminded.Task.IsCompleted);

        clock.Advance(TimeSpan.FromTicks(1));
        Assert.Equal("Dune is waiting for you", await reminded.Task);          // waits for the other thread, if there is one
        await job;
    }
}

public class Reservation(string title, TimeProvider clock)
{
    private readonly DateTimeOffset made = clock.GetUtcNow();

    public bool IsValid => clock.GetUtcNow() - made < TimeSpan.FromHours(48);

    public async Task RemindAsync(Action<string> remind, CancellationToken token)
    {
        await Task.Delay(TimeSpan.FromHours(24), clock, token);
        remind($"{title} is waiting for you");
    }
}
