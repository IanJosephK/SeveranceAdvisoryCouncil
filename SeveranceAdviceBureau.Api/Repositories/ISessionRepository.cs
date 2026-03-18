using SeveranceAdviceBureau.Api.Models;

namespace SeveranceAdviceBureau.Api.Repositories;

public interface ISessionRepository
{
    Task<CounselSession?> GetByIdAsync(Guid id);
    Task<List<CounselSession>> GetLeaderboardAsync(int count = 10);
    Task<bool> IncrementVoteAsync(Guid sessionId);
}
