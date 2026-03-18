namespace SeveranceAdviceBureau.Api.Models;

public class AdviserResponse
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string AdviserId { get; set; } = string.Empty;
    public string FullText { get; set; } = string.Empty;
    public CounselSession Session { get; set; } = null!;
}
