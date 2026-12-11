using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingApi.Models;

namespace TrainingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExercisesController : ControllerBase
{
    private readonly TrainingDbContext _db;

    public ExercisesController(TrainingDbContext db)
    {
        _db = db;
    }

    // GET api/exercises
    [HttpGet]
    public async Task<ActionResult<List<Exercise>>> GetAll()
    {
        return await _db.Exercises.ToListAsync();
    }

    // GET api/exercises/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Exercise>> GetById(int id)
    {
        var exercise = await _db.Exercises.FindAsync(id);
        if (exercise == null) return NotFound();
        return exercise;
    }

    // POST api/exercises
    [HttpPost]
    public async Task<ActionResult<Exercise>> Create(Exercise exercise)
    {
        _db.Exercises.Add(exercise);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, exercise);
    }

    // PUT api/exercises/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Exercise exercise)
    {
        if (id != exercise.Id) return BadRequest();
        _db.Entry(exercise).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/exercises/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var exercise = await _db.Exercises.FindAsync(id);
        if (exercise == null) return NotFound();
        _db.Exercises.Remove(exercise);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
