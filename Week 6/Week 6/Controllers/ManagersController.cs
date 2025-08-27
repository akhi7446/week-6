using DeptApi.Models;
using DeptApi.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeptApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManagersController : ControllerBase
    {
        private readonly DeptDbContext _context;

        public ManagersController(DeptDbContext context)
        {
            _context = context;
        }

        // Public: list managers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Manager>>> GetManagers()
        {
            return await _context.Managers.AsNoTracking().ToListAsync();
        }

        // Admin only: add manager
        [HttpPost]
        [BasicAuth]
        public async Task<ActionResult<Manager>> PostManager([FromBody] Manager manager)
        {
            // [ApiController] auto-validates DataAnnotations
            _context.Managers.Add(manager);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetManagers), new { id = manager.ManagerId }, manager);
        }

        // Admin only: update manager
        [HttpPut("{id}")]
        [BasicAuth]
        public async Task<IActionResult> PutManager(int id, [FromBody] Manager manager)
        {
            if (id != manager.ManagerId) return BadRequest("Route id and body id differ.");
            if (!await _context.Managers.AnyAsync(m => m.ManagerId == id)) return NotFound();

            _context.Entry(manager).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Admin only: delete manager
        [HttpDelete("{id}")]
        [BasicAuth]
        public async Task<IActionResult> DeleteManager(int id)
        {
            var manager = await _context.Managers.FindAsync(id);
            if (manager == null) return NotFound();

            // If manager has depts, Restrict delete (configured). Let’s check & return a friendly message:
            var hasDepts = await _context.Departments.AnyAsync(d => d.ManagerId == id);
            if (hasDepts) return Conflict("Cannot delete manager with assigned departments.");

            _context.Managers.Remove(manager);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
