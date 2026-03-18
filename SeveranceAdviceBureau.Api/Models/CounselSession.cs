namespace SeveranceAdviceBureau.Api.Models;

public class CounselSession
{
    public Guid Id { get; set; }
    public string Dilemma { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Votes { get; set; } = 0;
    public List<AdviserResponse> AdviserResponses { get; set; } = new();
}
