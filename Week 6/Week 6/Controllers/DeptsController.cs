using DeptApi.Models;
using DeptApi.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeptApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeptsController : ControllerBase
    {
        private readonly DeptDbContext _context;

        public DeptsController(DeptDbContext context)
        {
            _context = context;
        }

        // Public: get all departments with manager info
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dept>>> GetDepartments()
        {
            var data = await _context.Departments
                .AsNoTracking()
                .Include(d => d.Manager)
                .ToListAsync();

            return data;
        }

        // Public: get one department
        [HttpGet("{id}")]
        public async Task<ActionResult<Dept>> GetDepartment(int id)
        {
            var dept = await _context.Departments
                .AsNoTracking()
                .Include(d => d.Manager)
                .FirstOrDefaultAsync(d => d.DeptId == id);

            if (dept == null) return NotFound();
            return dept;
        }

        // Admin only: add department
        [HttpPost]
        [BasicAuth]
        public async Task<ActionResult<Dept>> PostDept([FromBody] Dept dept)
        {
            // Validate Manager exists to avoid FK violation
            var managerExists = await _context.Managers.AnyAsync(m => m.ManagerId == dept.ManagerId);
            if (!managerExists) return BadRequest("ManagerId does not exist.");

            _context.Departments.Add(dept);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDepartment), new { id = dept.DeptId }, dept);
        }

        // Admin only: update department
        [HttpPut("{id}")]
        [BasicAuth]
        public async Task<IActionResult> PutDept(int id, [FromBody] Dept dept)
        {
            if (id != dept.DeptId) return BadRequest("Route id and body id differ.");

            // Validate Manager exists (if changed)
            var managerExists = await _context.Managers.AnyAsync(m => m.ManagerId == dept.ManagerId);
            if (!managerExists) return BadRequest("ManagerId does not exist.");

            if (!await _context.Departments.AnyAsync(d => d.DeptId == id))
                return NotFound();

            _context.Entry(dept).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Admin only: delete department
        [HttpDelete("{id}")]
        [BasicAuth]
        public async Task<IActionResult> DeleteDept(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept == null) return NotFound();

            _context.Departments.Remove(dept);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
