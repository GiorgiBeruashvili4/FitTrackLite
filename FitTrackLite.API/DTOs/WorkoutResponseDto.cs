namespace FitTrackLite.API.DTOs;

public class WorkoutResponseDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public int DurationMinutes { get; set; }

    public string? Notes { get; set; }
}
