using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConferenceAttendees.Api.Data;
using System.Net;

[Route("api/[controller]")]
[ApiController]
public class AttendeesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public AttendeesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Attendee
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Attendee>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Attendee>>> GetAttendee()
    {
        return await _context.Attendees.ToListAsync();
    }

    // GET: api/Attendee/5
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Attendee), StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]

    public async Task<ActionResult<Attendee>> GetAttendee(System.Guid id)
    {
        var attendee = await _context.Attendees.FindAsync(id);

        if (attendee == null)
        {
            return NotFound();
        }

        return attendee;
    }

    // PUT: api/Attendee/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> PutAttendee(System.Guid? id, Attendee attendee)
    {
        if (id != attendee.Id)
        {
            return BadRequest();
        }

        _context.Entry(attendee).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AttendeeExists(id))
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

    // POST: api/Attendee
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [ProducesResponseType(typeof(Attendee), StatusCodes.Status201Created)]
    public async Task<ActionResult<Attendee>> PostAttendee(Attendee attendee)
    {
        _context.Attendees.Add(attendee);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetAttendee", new { id = attendee.Id }, attendee);
    }

    // DELETE: api/Attendee/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> DeleteAttendee(System.Guid? id)
    {
        var attendee = await _context.Attendees.FindAsync(id);
        if (attendee == null)
        {
            return NotFound();
        }

        _context.Attendees.Remove(attendee);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AttendeeExists(System.Guid? id)
    {
        return _context.Attendees.Any(e => e.Id == id);
    }
}
