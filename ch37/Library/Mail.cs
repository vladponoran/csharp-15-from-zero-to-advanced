using System.Collections.Immutable;

namespace Library;

// Sends notices by mail without making the desk wait, and without losing sight of a single one.
public sealed class MailRoom(Func<Member, string, Task> sendAsync)
{
    private readonly List<(Member Member, Task Sending)> outbox = [];

    // An ordinary event handler: it starts the work, keeps the task and returns.
    public void OnActivity(object? sender, DeskEventArgs e) =>
        outbox.Add((e.Member, sendAsync(e.Member, e.Message)));

    // Waits for everything that has been started, and reports what could not be sent.
    public async Task<ImmutableArray<Problem>> CloseAsync()
    {
        var problems = ImmutableArray.CreateBuilder<Problem>();
        foreach (var (member, sending) in outbox)
        {
            try
            {
                await sending;
            }
            catch (IOException e)
            {
                problems.Add(new Problem($"no mail to {member.Name}: {e.Message}"));
            }
        }
        outbox.Clear();
        return problems.ToImmutable();
    }
}
