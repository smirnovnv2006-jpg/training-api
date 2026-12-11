using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingApi.Models;

namespace TrainingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingProgramsController : ControllerBase
{
    private readonly TrainingDbContext _db;

    public TrainingProgramsController(TrainingDbContext db)
    {
        _db = db;
    }

    // GET api/trainingprograms
    [HttpGet]
    public async Task<ActionResult<List<TrainingProgram>>> GetAll()
    {
        return await _db.TrainingPrograms.ToListAsync();
    }

    // GET api/trainingprograms/1
    [HttpGet("{id}")]
    public async Task<ActionResult<TrainingProgram>> GetById(int id)
    {
        var program = await _db.TrainingPrograms.FindAsync(id);
        if (program == null) return NotFound();
        return program;
    }

    // POST api/trainingprograms
    [HttpPost]
    public async Task<ActionResult<TrainingProgram>> Create(TrainingProgram program)
    {
        _db.TrainingPrograms.Add(program);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = program.Id }, program);
    }

    // PUT api/trainingprograms/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TrainingProgram program)
    {
        if (id != program.Id) return BadRequest();
        _db.Entry(program).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/trainingprograms/1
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
