namespace TrainingApi.Models;

/// <summary>
/// Запись о проведённой тренировке.
/// </summary>
public class Activity
{
    /// <summary>
    /// Уникальный идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Дата тренировки.
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Длительность в минутах (максимум 1440 в день).
    /// </summary>
    public int Minutes { get; set; }

    /// <summary>
    /// Заметка о тренировке.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Идентификатор упражнения.
    /// </summary>
    public int ExerciseId { get; set; }

    /// <summary>
    /// Связанное упражнение.
    /// </summary>
    public Exercise? Exercise { get; set; }
}
