using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConferenceAttendees.Api.Data;

[Route("api/[controller]")]
[ApiController]
public class ReferralSourcesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public ReferralSourcesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/ReferralSource
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ReferralSource>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReferralSource>>> GetReferralSource()
    {
        return await _context.ReferralSources.ToListAsync();
    }

    // GET: api/ReferralSource/5
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ReferralSource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReferralSource>> GetReferralSource(System.Guid id)
    {
        var referralsource = await _context.ReferralSources.FindAsync(id);

        if (referralsource == null)
        {
            return NotFound();
        }

        return referralsource;
    }

    // PUT: api/ReferralSource/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutReferralSource(System.Guid? id, ReferralSource referralsource)
    {
        if (id != referralsource.Id)
        {
            return BadRequest();
        }

        _context.Entry(referralsource).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ReferralSourceExists(id))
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

    // POST: api/ReferralSource
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [ProducesResponseType(typeof(ReferralSource), StatusCodes.Status201Created)]
    public async Task<ActionResult<ReferralSource>> PostReferralSource(ReferralSource referralsource)
    {
        _context.ReferralSources.Add(referralsource);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetReferralSource", new { id = referralsource.Id }, referralsource);
    }

    // DELETE: api/ReferralSource/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReferralSource(System.Guid? id)
    {
        var referralsource = await _context.ReferralSources.FindAsync(id);
        if (referralsource == null)
        {
            return NotFound();
        }

        _context.ReferralSources.Remove(referralsource);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ReferralSourceExists(System.Guid? id)
    {
        return _context.ReferralSources.Any(e => e.Id == id);
    }
}
