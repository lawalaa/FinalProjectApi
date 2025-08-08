using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProjectApi.Data;
using FinalProjectApi.Models;

namespace FinalProjectApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamMembersController : ControllerBase
{
    private readonly AppDbContext _db;
    public TeamMembersController(AppDbContext db) => _db = db;

    // READ: nullable id -> null/0 returns first 5
    [HttpGet("{id:int?}")]
    public async Task<IActionResult> Get(int? id)
    {
        if (id is null or 0)
            return Ok(await _db.TeamMembers.OrderBy(x => x.Id).Take(5).ToListAsync());

        var item = await _db.TeamMembers.FindAsync(id.Value);
        return item is null ? NotFound() : Ok(item);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Post(TeamMember model)
    {
        _db.TeamMembers.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, TeamMember model)
    {
        if (id != model.Id) return BadRequest();
        _db.Entry(model).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.TeamMembers.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
