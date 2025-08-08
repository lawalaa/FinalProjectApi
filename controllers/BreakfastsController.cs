using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProjectApi.Data;
using FinalProjectApi.Models;

namespace FinalProjectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BreakfastsController : ControllerBase
{
    private readonly AppDbContext _db;
    public BreakfastsController(AppDbContext db) => _db = db;

    [HttpGet("{id:int?}")]
    public async Task<IActionResult> Get(int? id)
    {
        if (id is null or 0)
            return Ok(await _db.Breakfasts.OrderBy(x => x.Id).Take(5).ToListAsync());

        var item = await _db.Breakfasts.FindAsync(id.Value);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Post(Breakfast model)
    {
        _db.Breakfasts.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Breakfast model)
    {
        if (id != model.Id) return BadRequest();
        _db.Entry(model).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Breakfasts.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
