using System.ComponentModel.DataAnnotations;

namespace SeveranceAdviceBureau.Api.DTOs;

public class DeliberateRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(1000)]
    public string Dilemma { get; set; } = string.Empty;
}
