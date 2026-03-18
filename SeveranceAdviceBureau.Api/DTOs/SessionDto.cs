namespace SeveranceAdviceBureau.Api.DTOs;

public class SessionDto
{
    public Guid Id { get; set; }
    public string Dilemma { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int Votes { get; set; }
    public Dictionary<string, string> Responses { get; set; } = new();
    public string Directive { get; set; } = string.Empty;
}

public class LeaderboardEntryDto
{
    public Guid Id { get; set; }
    public string Dilemma { get; set; } = string.Empty;
    public string Directive { get; set; } = string.Empty;
    public int Votes { get; set; }
    public DateTime CreatedAt { get; set; }
}
