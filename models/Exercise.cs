namespace TrainingApi.Models;

public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TrainingProgramId { get; set; }
    public TrainingProgram? TrainingProgram { get; set; }
    public bool IsActive { get; set; } = true;
}