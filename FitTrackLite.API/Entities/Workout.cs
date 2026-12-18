namespace FitTrackLite.API.Entities;

public class Workout
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public int DurationMinutes { get; set; }

    public string? Notes { get; set; }
}
