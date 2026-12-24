// Listing 49.18: mistakes in asynchronous tests that the compiler reports
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class AsyncMistakes
{
    [Fact]
    public async void Nobody_can_wait_for_me() => await Task.Delay(10, TestContext.Current.CancellationToken);

    [Fact]
    public void Not_awaited()
    {
        Assert.ThrowsAsync<IOException>(() => Task.Delay(10, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void The_wrong_Throws() => Assert.Throws<IOException>(() => Task.FromException(new IOException()));

    [Fact]
    public void Blocked() => Assert.Equal(7, Task.FromResult(7).Result);

    [Fact]
    public async Task Cannot_be_stopped() => await Task.Delay(10);
}
