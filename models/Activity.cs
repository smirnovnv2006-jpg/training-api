namespace TrainingApi.Models;

public class Activity
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int Minutes { get; set; }
    public string? Notes { get; set; }
    public int ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
}