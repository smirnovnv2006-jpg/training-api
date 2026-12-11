namespace TrainingApi.Models;

/// <summary>
/// Тренировочная программа.
/// </summary>
public class TrainingProgram
{
    /// <summary>
    /// Уникальный идентификатор программы.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название программы (например, "Силовая").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Тип программы (Силовая, Кардио, Растяжка).
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Флаг активности. Неактивные программы нельзя использовать при создании упражнений.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
