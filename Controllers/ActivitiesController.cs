using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingApi.Models;

namespace TrainingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly TrainingDbContext _db;

    public ActivitiesController(TrainingDbContext db)
    {
        _db = db;
    }

    // GET api/activities
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetAll()
    {
        return await _db.Activities.Include(a => a.Exercise).ToListAsync();
    }

    // GET api/activities/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetById(int id)
    {
        var activity = await _db.Activities.Include(a => a.Exercise).FirstOrDefaultAsync(a => a.Id == id);
        if (activity == null) return NotFound();
        return activity;
    }

    // POST api/activities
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

    // PUT api/activities/1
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

    // DELETE api/activities/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var activity = await _db.Activities.FindAsync(id);
        if (activity == null) return NotFound();
        _db.Activities.Remove(activity);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // GET api/activities/summary?date=2026-12-10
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

    // GET api/activities/summary/month?month=2026-12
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
