using System.ComponentModel.DataAnnotations;

namespace FitTrackLite.API.DTOs;

public class WorkoutCreateDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime? Date { get; set; }

    [Range(1, 600)]
    public int DurationMinutes { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}
