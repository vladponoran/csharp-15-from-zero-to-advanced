// Exercise 49.3: a door that is locked for a while
#:package xunit.v3@4.0.4
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
#:property UseMicrosoftTestingPlatformRunner=true
using Microsoft.Extensions.Time.Testing;
using Xunit;

public class LoginGuardTests
{
    private readonly FakeTimeProvider clock = new(new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero));
    private readonly LoginGuard guard;

    public LoginGuardTests() => guard = new LoginGuard("1815", clock);

    private void Fail(int times)
    {
        for (int i = 0; i < times; i++)
        {
            Assert.False(guard.TryOpen("0000"));
        }
    }

    [Fact]
    public void Two_mistakes_are_forgiven()
    {
        Fail(2);
        Assert.True(guard.TryOpen("1815"));
    }

    [Fact]
    public void After_three_mistakes_even_the_right_code_is_refused()
    {
        Fail(3);
        Assert.False(guard.TryOpen("1815"));
    }

    [Theory]
    [InlineData(899, false)]
    [InlineData(900, true)]
    public void The_lock_ends_after_15_minutes(int seconds, bool expected)
    {
        Fail(3);
        clock.Advance(TimeSpan.FromSeconds(seconds));
        Assert.Equal(expected, guard.TryOpen("1815"));
    }

    [Fact]
    public void An_attempt_during_the_lock_does_not_make_it_longer()
    {
        Fail(3);
        clock.Advance(TimeSpan.FromMinutes(14));
        Fail(1);
        clock.Advance(TimeSpan.FromMinutes(1));
        Assert.True(guard.TryOpen("1815"));
    }

    [Fact]
    public void A_success_clears_the_mistakes()
    {
        Fail(2);
        guard.TryOpen("1815");
        Fail(2);
        Assert.True(guard.TryOpen("1815"));
    }

    [Fact]
    public void After_a_lock_there_are_three_new_attempts()
    {
        Fail(3);
        clock.Advance(TimeSpan.FromMinutes(15));
        Fail(2);
        Assert.True(guard.TryOpen("1815"));
    }

    [Fact]
    public void After_a_lock_three_more_mistakes_lock_again()
    {
        Fail(3);
        clock.Advance(TimeSpan.FromMinutes(15));
        Fail(3);
        Assert.False(guard.TryOpen("1815"));
    }
}

public sealed class LoginGuard(string code, TimeProvider clock)
{
    private static readonly TimeSpan pause = TimeSpan.FromMinutes(15);
    private int mistakes;
    private long? lockedAt;                                                    // a timestamp: a clock that is corrected does not matter

    public bool TryOpen(string attempt)
    {
        if (lockedAt is long start)
        {
            if (clock.GetElapsedTime(start) < pause)
            {
                return false;
            }
            (lockedAt, mistakes) = (null, 0);
        }
        if (attempt == code)
        {
            mistakes = 0;
            return true;
        }
        if (++mistakes == 3)
        {
            lockedAt = clock.GetTimestamp();
        }
        return false;
    }
}
