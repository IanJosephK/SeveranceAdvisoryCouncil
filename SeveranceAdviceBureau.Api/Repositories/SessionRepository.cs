using Microsoft.EntityFrameworkCore;
using SeveranceAdviceBureau.Api.Data;
using SeveranceAdviceBureau.Api.Models;

namespace SeveranceAdviceBureau.Api.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly BureauDbContext _db;

    public SessionRepository(BureauDbContext db)
    {
        _db = db;
    }

    public async Task<CounselSession?> GetByIdAsync(Guid id)
    {
        return await _db.Sessions
            .Include(s => s.AdviserResponses)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<CounselSession>> GetLeaderboardAsync(int count = 10)
    {
        return await _db.Sessions
            .Include(s => s.AdviserResponses)
            .OrderByDescending(s => s.Votes)
            .ThenByDescending(s => s.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<bool> IncrementVoteAsync(Guid sessionId)
    {
        var session = await _db.Sessions.FindAsync(sessionId);
        if (session == null) return false;
        session.Votes++;
        await _db.SaveChangesAsync();
        return true;
    }
}
