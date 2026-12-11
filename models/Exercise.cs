namespace TrainingApi.Models;

public class Exercise
{
    /// <summary>
    /// Упражнение в тренировочной программе.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название упражнения.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор программы.
    /// </summary>
    public int TrainingProgramId { get; set; }

    /// <summary>
    /// Связанная программа.
    /// </summary>
    public TrainingProgram? TrainingProgram { get; set; }

    /// <summary>
    /// Флаг активности. Неактивные упражнения нельзя использовать в активностях.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
