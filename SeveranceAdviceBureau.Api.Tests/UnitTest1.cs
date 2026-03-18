using Microsoft.EntityFrameworkCore;
using Moq;
using SeveranceAdviceBureau.Api.Data;
using SeveranceAdviceBureau.Api.Services;
using System.Runtime.CompilerServices;

namespace SeveranceAdviceBureau.Api.Tests;

public class CounselServiceTests
{
    private static BureauDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<BureauDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var db = new BureauDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    private static Mock<ILlmResponseStreamingClient> CreateMockClient(Dictionary<string, string>? customResponses = null)
    {
        var mock = new Mock<ILlmResponseStreamingClient>();

        mock.Setup(c => c.StreamResponseAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .Returns<string, string, CancellationToken>((systemPrompt, userMessage, ct) =>
            {
                // Determine which adviser based on system prompt content
                string adviserId = "unknown";
                foreach (var kvp in AdviserPersonas.SystemPrompts)
                {
                    if (systemPrompt == kvp.Value)
                    {
                        adviserId = kvp.Key;
                        break;
                    }
                }

                // Check for directive prompt
                if (systemPrompt == AdviserPersonas.DirectivePrompt)
                    adviserId = "directive";

                string response = customResponses != null && customResponses.ContainsKey(adviserId)
                    ? customResponses[adviserId]
                    : $"Mock response from {adviserId}";

                return ToAsyncEnumerable(response.Split(' ').Select(w => w + " "));
            });

        return mock;
    }

    private static async IAsyncEnumerable<string> ToAsyncEnumerable(
        IEnumerable<string> items,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var item in items)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            yield return item;
        }
    }

    [Fact]
    public async Task DeliberateAsync_CallsAllFiveAdvisersInParallel()
    {
        // Arrange
        var calledAdvisers = new List<string>();
        var lockObj = new object();
        var mockClient = new Mock<ILlmResponseStreamingClient>();

        mockClient.Setup(c => c.StreamResponseAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .Returns<string, string, CancellationToken>((systemPrompt, userMessage, ct) =>
            {
                string adviserId = "directive";
                foreach (var kvp in AdviserPersonas.SystemPrompts)
                {
                    if (systemPrompt == kvp.Value)
                    {
                        adviserId = kvp.Key;
                        break;
                    }
                }
                lock (lockObj)
                {
                    calledAdvisers.Add(adviserId);
                }
                return ToAsyncEnumerable(new[] { $"Response from {adviserId}" });
            });

        var db = CreateInMemoryDb();
        var service = new CounselService(mockClient.Object, db);

        // Act
        var chunks = new List<SseChunk>();
        await foreach (var chunk in service.DeliberateAsync("Test dilemma"))
        {
            chunks.Add(chunk);
        }

        // Assert — all 5 advisers were called
        foreach (var id in AdviserPersonas.AdviserIds)
        {
            Assert.Contains(id, calledAdvisers);
        }
        Assert.Equal(5, calledAdvisers.Count(a => a != "directive"));
    }

    [Fact]
    public async Task DeliberateAsync_DirectiveOnlyAfterAllAdvisersComplete()
    {
        // Arrange
        var adviserCompletionOrder = new List<string>();
        var lockObj = new object();
        var mockClient = CreateMockClient();

        var db = CreateInMemoryDb();
        var service = new CounselService(mockClient.Object, db);

        // Act
        var chunks = new List<SseChunk>();
        await foreach (var chunk in service.DeliberateAsync("Test dilemma"))
        {
            chunks.Add(chunk);
        }

        // Assert — directive chunks only appear after all adviser chunks
        var adviserIds = new HashSet<string>(AdviserPersonas.AdviserIds);
        int lastAdviserIndex = -1;
        int firstDirectiveIndex = int.MaxValue;

        for (int i = 0; i < chunks.Count; i++)
        {
            if (adviserIds.Contains(chunks[i].AdviserId))
                lastAdviserIndex = i;
            if (chunks[i].AdviserId == "directive" && i < firstDirectiveIndex)
                firstDirectiveIndex = i;
        }

        Assert.True(lastAdviserIndex < firstDirectiveIndex,
            "Directive chunks must only appear after all adviser chunks are complete.");
    }

    [Fact]
    public async Task DeliberateAsync_SavesSessionToDatabase()
    {
        // Arrange
        var mockClient = CreateMockClient();
        var db = CreateInMemoryDb();
        var service = new CounselService(mockClient.Object, db);

        // Act
        var chunks = new List<SseChunk>();
        await foreach (var chunk in service.DeliberateAsync("Should I take this job?"))
        {
            chunks.Add(chunk);
        }

        // Assert — session was saved
        var sessions = await db.Sessions.Include(s => s.AdviserResponses).ToListAsync();
        Assert.Single(sessions);

        var session = sessions[0];
        Assert.Equal("Should I take this job?", session.Dilemma);
        Assert.Equal(0, session.Votes);

        // All 5 advisers + directive = 6 responses
        Assert.Equal(6, session.AdviserResponses.Count);
        foreach (var id in AdviserPersonas.AdviserIds)
        {
            Assert.Contains(session.AdviserResponses, r => r.AdviserId == id);
        }
        Assert.Contains(session.AdviserResponses, r => r.AdviserId == "directive");
    }

    [Fact]
    public async Task DeliberateAsync_EmitsSessionIdAsLastChunk()
    {
        // Arrange
        var mockClient = CreateMockClient();
        var db = CreateInMemoryDb();
        var service = new CounselService(mockClient.Object, db);

        // Act
        var chunks = new List<SseChunk>();
        await foreach (var chunk in service.DeliberateAsync("Test dilemma"))
        {
            chunks.Add(chunk);
        }

        // Assert — last chunk is session_id
        var sessionIdChunk = chunks.Last(c => c.AdviserId == "session_id");
        Assert.NotNull(sessionIdChunk);
        Assert.True(Guid.TryParse(sessionIdChunk.Text, out _), "session_id should be a valid GUID");
    }

    [Fact]
    public async Task DeliberateAsync_StreamsChunksFromAllAdvisers()
    {
        // Arrange
        var mockClient = CreateMockClient();
        var db = CreateInMemoryDb();
        var service = new CounselService(mockClient.Object, db);

        // Act
        var adviserIdsReceived = new HashSet<string>();
        await foreach (var chunk in service.DeliberateAsync("My cat won't listen"))
        {
            if (chunk.AdviserId != "session_id" && chunk.AdviserId != "error")
                adviserIdsReceived.Add(chunk.AdviserId);
        }

        // Assert — we got chunks from all 5 advisers + directive
        foreach (var id in AdviserPersonas.AdviserIds)
        {
            Assert.Contains(id, adviserIdsReceived);
        }
        Assert.Contains("directive", adviserIdsReceived);
    }
}

// Placeholder for live API integration test — uncomment and set GEMINI_API_KEY to run
// public class GeminiIntegrationTests
// {
//     [Fact(Skip = "Requires GEMINI_API_KEY environment variable")]
//     public async Task LiveApiCall_ReturnsStreamedResponse()
//     {
//         var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
//         if (string.IsNullOrEmpty(apiKey)) return;
//
//         var httpClient = new HttpClient();
//         var config = new ConfigurationBuilder()
//             .AddInMemoryCollection(new Dictionary<string, string?> { ["GEMINI_API_KEY"] = apiKey })
//             .Build();
//
//         var client = new GeminiStreamingClient(httpClient, config);
//         var chunks = new List<string>();
//
//         await foreach (var chunk in client.StreamResponseAsync(
//             AdviserPersonas.SystemPrompts["mark"],
//             "A person has come to the severed floor with the following dilemma: Should I eat breakfast?"))
//         {
//             chunks.Add(chunk);
//         }
//
//         Assert.NotEmpty(chunks);
//         var fullResponse = string.Join("", chunks);
//         Assert.True(fullResponse.Length > 10, "Response should be substantial");
//     }
// }
