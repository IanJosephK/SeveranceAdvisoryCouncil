namespace SeveranceAdviceBureau.Api.Services;

public interface ILlmResponseStreamingClient
{
    IAsyncEnumerable<string> StreamResponseAsync(string systemPrompt, string userMessage, CancellationToken cancellationToken = default);
}
