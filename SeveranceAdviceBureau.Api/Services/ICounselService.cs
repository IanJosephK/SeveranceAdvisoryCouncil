namespace SeveranceAdviceBureau.Api.Services;

public record SseChunk(string AdviserId, string Text);

public interface ICounselService
{
    IAsyncEnumerable<SseChunk> DeliberateAsync(string dilemma, CancellationToken cancellationToken = default);
}
