using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practical11.Data;
using Practical11.Models;

namespace Practical11.Controllers;

[Route("api/requests")]
[ApiController]
public class RequestsApiController : ControllerBase
{
    private readonly CampusDbContext _context;

    public RequestsApiController(CampusDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CampusServiceRequest>>> GetRequests()
    {
        return await _context.CampusServiceRequests.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CampusServiceRequest>> GetRequest(int id)
    {
        var item = await _context.CampusServiceRequests.FindAsync(id);
        if (item == null) return NotFound();
        return item;
    }

    [HttpPost]
    public async Task<ActionResult<CampusServiceRequest>> PostRequest(CampusServiceRequest request)
    {
        _context.CampusServiceRequests.Add(request);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetRequest), new { id = request.Id }, request);
    }
}
