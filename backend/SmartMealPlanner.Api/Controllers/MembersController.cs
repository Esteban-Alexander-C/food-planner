using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMealPlanner.Api.Data;
using SmartMealPlanner.Api.DTOs;
using SmartMealPlanner.Api.Models;

namespace SmartMealPlanner.Api.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController : ControllerBase
{
    private readonly AppDbContext _context;

    // Inyección de dependencias: pedimos la base de datos en el constructor
    public MembersController(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/members
    [HttpGet]
    public async Task<ActionResult<IEnumerable<HouseholdMember>>> GetMembers()
    {
        var members = await _context.HouseholdMembers.ToListAsync();
        return Ok(members);
    }

    // POST /api/members
    [HttpPost]
    public async Task<ActionResult<HouseholdMember>> CreateMember(MemberRequestDto dto)
    {
        var member = new HouseholdMember
        {
            Name = dto.Name,
            Goal = dto.Goal,
            DietaryNotes = dto.DietaryNotes
        };

        _context.HouseholdMembers.Add(member);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMembers), new { id = member.Id }, member);
    }

    // PUT /api/members/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMember(int id, MemberRequestDto dto)
    {
        var member = await _context.HouseholdMembers.FindAsync(id);
        if (member is null)
            return NotFound();

        member.Name = dto.Name;
        member.Goal = dto.Goal;
        member.DietaryNotes = dto.DietaryNotes;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/members/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMember(int id)
    {
        var member = await _context.HouseholdMembers.FindAsync(id);
        if (member is null)
            return NotFound();

        _context.HouseholdMembers.Remove(member);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
