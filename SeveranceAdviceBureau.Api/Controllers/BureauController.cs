using Microsoft.AspNetCore.Mvc;
using SeveranceAdviceBureau.Api.DTOs;
using SeveranceAdviceBureau.Api.Repositories;
using SeveranceAdviceBureau.Api.Services;
using System.Text.Json;

namespace SeveranceAdviceBureau.Api.Controllers;

[ApiController]
[Route("api/bureau")]
public class BureauController : ControllerBase
{
    private readonly ICounselService _counselService;
    private readonly ISessionRepository _sessionRepository;

    public BureauController(ICounselService counselService, ISessionRepository sessionRepository)
    {
        _counselService = counselService;
        _sessionRepository = sessionRepository;
    }

    [HttpPost("deliberate")]
    public async Task Deliberate([FromBody] DeliberateRequest request, CancellationToken cancellationToken)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";

        await foreach (var chunk in _counselService.DeliberateAsync(request.Dilemma, cancellationToken))
        {
            var json = JsonSerializer.Serialize(new { adviserId = chunk.AdviserId, text = chunk.Text });
            await Response.WriteAsync($"data: {json}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }
    }

    [HttpPost("{sessionId}/vote")]
    public async Task<IActionResult> Vote(Guid sessionId)
    {
        var success = await _sessionRepository.IncrementVoteAsync(sessionId);
        if (!success) return NotFound();
        return Ok(new { success = true });
    }

    [HttpGet("leaderboard")]
    public async Task<IActionResult> GetLeaderboard()
    {
        var sessions = await _sessionRepository.GetLeaderboardAsync();
        var entries = sessions.Select(s => new LeaderboardEntryDto
        {
            Id = s.Id,
            Dilemma = s.Dilemma,
            Directive = s.AdviserResponses.FirstOrDefault(a => a.AdviserId == "directive")?.FullText ?? "",
            Votes = s.Votes,
            CreatedAt = s.CreatedAt
        }).ToList();
        return Ok(entries);
    }

    [HttpGet("{sessionId}")]
    public async Task<IActionResult> GetSession(Guid sessionId)
    {
        var session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session == null) return NotFound();

        var dto = new SessionDto
        {
            Id = session.Id,
            Dilemma = session.Dilemma,
            CreatedAt = session.CreatedAt,
            Votes = session.Votes,
            Responses = session.AdviserResponses
                .Where(a => a.AdviserId != "directive")
                .ToDictionary(a => a.AdviserId, a => a.FullText),
            Directive = session.AdviserResponses
                .FirstOrDefault(a => a.AdviserId == "directive")?.FullText ?? ""
        };
        return Ok(dto);
    }
}
