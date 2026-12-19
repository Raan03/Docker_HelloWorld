using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConferenceAttendees.Api.Data;

[Route("api/[controller]")]
[ApiController]
public class GendersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public GendersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Gender
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Gender>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Gender>>> GetGender()
    {
        return await _context.Genders.ToListAsync();
    }

    // GET: api/Gender/5
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Gender), StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<Gender>> GetGender(System.Guid id)
    {
        var gender = await _context.Genders.FindAsync(id);

        if (gender == null)
        {
            return NotFound();
        }

        return gender;
    }

    // PUT: api/Gender/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutGender(System.Guid? id, Gender gender)
    {
        if (id != gender.Id)
        {
            return BadRequest();
        }

        _context.Entry(gender).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GenderExists(id))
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

    // POST: api/Gender
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [ProducesResponseType(typeof(Gender), StatusCodes.Status201Created)]
    public async Task<ActionResult<Gender>> PostGender(Gender gender)
    {
        _context.Genders.Add(gender);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetGender", new { id = gender.Id }, gender);
    }

    // DELETE: api/Gender/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteGender(System.Guid? id)
    {
        var gender = await _context.Genders.FindAsync(id);
        if (gender == null)
        {
            return NotFound();
        }

        _context.Genders.Remove(gender);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool GenderExists(System.Guid? id)
    {
        return _context.Genders.Any(e => e.Id == id);
    }
}
