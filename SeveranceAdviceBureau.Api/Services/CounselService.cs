using System.Runtime.CompilerServices;
using System.Threading.Channels;
using SeveranceAdviceBureau.Api.Data;
using SeveranceAdviceBureau.Api.Models;

namespace SeveranceAdviceBureau.Api.Services;

public class CounselService : ICounselService
{
    private readonly ILlmResponseStreamingClient _client;
    private readonly BureauDbContext _db;

    public CounselService(ILlmResponseStreamingClient client, BureauDbContext db)
    {
        _client = client;
        _db = db;
    }

    public async IAsyncEnumerable<SseChunk> DeliberateAsync(
        string dilemma,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var session = new CounselSession
        {
            Id = Guid.NewGuid(),
            Dilemma = dilemma,
            CreatedAt = DateTime.UtcNow
        };

        var adviserTexts = new Dictionary<string, string>();
        var channel = Channel.CreateUnbounded<SseChunk>();

        // Fire all 5 adviser calls in parallel
        var adviserTasks = AdviserPersonas.AdviserIds.Select(adviserId =>
            Task.Run(async () =>
            {
                var sb = new System.Text.StringBuilder();
                try
                {
                    await foreach (var chunk in _client.StreamResponseAsync(
                        AdviserPersonas.SystemPrompts[adviserId],
                        $"A person has come to the severed floor with the following dilemma: {dilemma}",
                        cancellationToken))
                    {
                        sb.Append(chunk);
                        await channel.Writer.WriteAsync(new SseChunk(adviserId, chunk), cancellationToken);
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    sb.Append($"[Error: adviser {adviserId} could not respond]");
                    await channel.Writer.WriteAsync(new SseChunk(adviserId, $"[Error: adviser {adviserId} could not respond]"), cancellationToken);
                }
                lock (adviserTexts)
                {
                    adviserTexts[adviserId] = sb.ToString();
                }
            }, cancellationToken)
        ).ToArray();

        // When all advisers complete, signal by writing a sentinel and then handle directive
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.WhenAll(adviserTasks);

                // Now fire the directive call
                var responseSummary = string.Join("\n\n", adviserTexts.Select(kv => $"{kv.Key}: {kv.Value}"));
                var directivePromptMessage = $"Dilemma: {dilemma}\n\nAdviser Responses:\n{responseSummary}";

                var directiveSb = new System.Text.StringBuilder();
                await foreach (var chunk in _client.StreamResponseAsync(
                    AdviserPersonas.DirectivePrompt,
                    directivePromptMessage,
                    cancellationToken))
                {
                    directiveSb.Append(chunk);
                    await channel.Writer.WriteAsync(new SseChunk("directive", chunk), cancellationToken);
                }

                // Save to database
                session.AdviserResponses = adviserTexts.Select(kv => new AdviserResponse
                {
                    Id = Guid.NewGuid(),
                    SessionId = session.Id,
                    AdviserId = kv.Key,
                    FullText = kv.Value
                }).ToList();

                session.AdviserResponses.Add(new AdviserResponse
                {
                    Id = Guid.NewGuid(),
                    SessionId = session.Id,
                    AdviserId = "directive",
                    FullText = directiveSb.ToString()
                });

                _db.Sessions.Add(session);
                await _db.SaveChangesAsync(cancellationToken);

                // Send the session ID as a final event
                await channel.Writer.WriteAsync(new SseChunk("session_id", session.Id.ToString()), cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                await channel.Writer.WriteAsync(new SseChunk("error", ex.Message), cancellationToken);
            }
            finally
            {
                channel.Writer.Complete();
            }
        }, cancellationToken);

        await foreach (var chunk in channel.Reader.ReadAllAsync(cancellationToken))
        {
            yield return chunk;
        }
    }
}
