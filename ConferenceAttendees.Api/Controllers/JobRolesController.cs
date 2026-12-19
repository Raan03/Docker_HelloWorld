using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConferenceAttendees.Api.Data;

[Route("api/[controller]")]
[ApiController]
public class JobRolesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public JobRolesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/JobRole
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<JobRole>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<JobRole>>> GetJobRole()
    {
        return await _context.JobRoles.ToListAsync();
    }

    // GET: api/JobRole/5
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(JobRole), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JobRole>> GetJobRole(System.Guid id)
    {
        var jobrole = await _context.JobRoles.FindAsync(id);

        if (jobrole == null)
        {
            return NotFound();
        }

        return jobrole;
    }

    // PUT: api/JobRole/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PutJobRole(System.Guid? id, JobRole jobrole)
    {
        if (id != jobrole.Id)
        {
            return BadRequest();
        }

        _context.Entry(jobrole).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!JobRoleExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/JobRole
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [ProducesResponseType(typeof(JobRole), StatusCodes.Status201Created)]
    public async Task<ActionResult<JobRole>> PostJobRole(JobRole jobrole)
    {
        _context.JobRoles.Add(jobrole);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetJobRole", new { id = jobrole.Id }, jobrole);
    }

    // DELETE: api/JobRole/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteJobRole(System.Guid? id)
    {
        var jobrole = await _context.JobRoles.FindAsync(id);
        if (jobrole == null)
        {
            return NotFound();
        }

        _context.JobRoles.Remove(jobrole);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool JobRoleExists(System.Guid? id)
    {
        return _context.JobRoles.Any(e => e.Id == id);
    }
}
