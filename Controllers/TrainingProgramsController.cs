using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingApi.Models;

namespace TrainingApi.Controllers;

/// <summary>
/// Контроллер управления тренировочными программами.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TrainingProgramsController : ControllerBase
{
    private readonly TrainingDbContext _db;

    public TrainingProgramsController(TrainingDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Получить список всех программ.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TrainingProgram>>> GetAll()
    {
        return await _db.TrainingPrograms.ToListAsync();
    }

    /// <summary>
    /// Получить программу по ID.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    [HttpGet("{id}")]
    public async Task<ActionResult<TrainingProgram>> GetById(int id)
    {
        var program = await _db.TrainingPrograms.FindAsync(id);
        if (program == null) return NotFound();
        return program;
    }

    /// <summary>
    /// Создать новую программу.
    /// </summary>
    /// <param name="program">Данные программы.</param>
    [HttpPost]
    public async Task<ActionResult<TrainingProgram>> Create(TrainingProgram program)
    {
        _db.TrainingPrograms.Add(program);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = program.Id }, program);
    }

    /// <summary>
    /// Обновить программу.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    /// <param name="program">Новые данные.</param>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TrainingProgram program)
    {
        if (id != program.Id) return BadRequest();
        _db.Entry(program).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Удалить программу.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var program = await _db.TrainingPrograms.FindAsync(id);
        if (program == null) return NotFound();
        _db.TrainingPrograms.Remove(program);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
