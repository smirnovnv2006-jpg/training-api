using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingApi.Models;

namespace TrainingApi.Controllers;

/// <summary>
/// Контроллер управления активностями (записями тренировок).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly TrainingDbContext _db;

    public ActivitiesController(TrainingDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Получить список всех активностей.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetAll()
    {
        return await _db.Activities.Include(a => a.Exercise).ToListAsync();
    }

    /// <summary>
    /// Получить активность по ID.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetById(int id)
    {
        var activity = await _db.Activities.Include(a => a.Exercise).FirstOrDefaultAsync(a => a.Id == id);
        if (activity == null) return NotFound();
        return activity;
    }

    /// <summary>
    /// Создать активность. Лимит 1440 минут в день.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Activity>> Create(Activity activity)
    {
        // Правило 1: не больше 1440 минут в день
        var dayTotal = await _db.Activities
            .Where(a => a.Date == activity.Date)
            .SumAsync(a => a.Minutes);
        if (dayTotal + activity.Minutes > 1440)
            return BadRequest("Превышен лимит 1440 минут в день");

        // Правило 2: нельзя выбрать неактивное упражнение
        var exercise = await _db.Exercises.FindAsync(activity.ExerciseId);
        if (exercise == null) return BadRequest("Упражнение не найдено");
        if (!exercise.IsActive) return BadRequest("Нельзя выбрать неактивное упражнение");

        _db.Activities.Add(activity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = activity.Id }, activity);
    }

    /// <summary>
    /// Обновить активность. Поле exerciseId менять нельзя.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Activity activity)
    {
        if (id != activity.Id) return BadRequest();

        var existing = await _db.Activities.FindAsync(id);
        if (existing == null) return NotFound();

        // Правило 3: если упражнение стало неактивным — нельзя менять поле ExerciseId
        var exercise = await _db.Exercises.FindAsync(activity.ExerciseId);
        if (exercise == null || !exercise.IsActive)
        {
            if (existing.ExerciseId != activity.ExerciseId)
                return BadRequest("Нельзя изменить упражнение: оно неактивно");
        }

        // Правило 1 (проверка при изменении даты/минут)
        if (existing.Date != activity.Date || existing.Minutes != activity.Minutes)
        {
            var dayTotal = await _db.Activities
                .Where(a => a.Date == activity.Date && a.Id != id)
                .SumAsync(a => a.Minutes);
            if (dayTotal + activity.Minutes > 1440)
                return BadRequest("Превышен лимит 1440 минут в день");
        }

        existing.Date = activity.Date;
        existing.Minutes = activity.Minutes;
        existing.Notes = activity.Notes;
        existing.ExerciseId = activity.ExerciseId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Удалить активность.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var activity = await _db.Activities.FindAsync(id);
        if (activity == null) return NotFound();
        _db.Activities.Remove(activity);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Итоги дня: сумма минут и цвет стикера.
    /// </summary>
    /// <param name="date">Дата (yyyy-MM-dd).</param>
    [HttpGet("summary")]
    public async Task<ActionResult<object>> GetDaySummary([FromQuery] DateOnly? date)
    {
        if (date == null) return BadRequest("Укажи дату: ?date=2026-12-10");

        var activities = await _db.Activities
            .Where(a => a.Date == date)
            .Include(a => a.Exercise)
            .ToListAsync();

        var totalMinutes = activities.Sum(a => a.Minutes);

        // Цвет стикера по правилам задания
        string stickerColor;
        if (totalMinutes < 30) stickerColor = "yellow";
        else if (totalMinutes <= 90) stickerColor = "green";
        else stickerColor = "red";

        return new
        {
            date,
            totalMinutes,
            stickerColor,
            activitiesCount = activities.Count,
            activities = activities.Select(a => new
            {
                a.Id,
                a.Minutes,
                a.Notes,
                exerciseName = a.Exercise?.Name
            })
        };
    }

    /// <summary>
    /// Итоги месяца: сумма минут и количество записей.
    /// </summary>
    /// <param name="month">Месяц (yyyy-MM).</param>
    [HttpGet("summary/month")]
    public async Task<ActionResult<object>> GetMonthSummary([FromQuery] string? month)
    {
        if (string.IsNullOrEmpty(month)) return BadRequest("Укажи месяц: ?month=2026-12");

        // превращаем "2026-12" в границы месяца: с 1 декабря по 1 января (не включая)
        if (!DateOnly.TryParse(month + "-01", out var start))
            return BadRequest("Формат месяца: yyyy-MM, например 2026-12");
        var end = start.AddMonths(1);

        var activities = await _db.Activities
            .Where(a => a.Date >= start && a.Date < end)   // это SQL понимает
            .ToListAsync();

        var totalMinutes = activities.Sum(a => a.Minutes);

        return new
        {
            month,
            totalMinutes,
            activitiesCount = activities.Count
        };
    }
}
