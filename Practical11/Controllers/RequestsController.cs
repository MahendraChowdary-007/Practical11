using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practical11.Data;
using Practical11.Models;

namespace Practical11.Controllers;

public class RequestsController : Controller
{
    private readonly CampusDbContext _context;

    public RequestsController(CampusDbContext context)
    {
        _context = context;
    }

    // Dashboard + Search & Status Filter
    public async Task<IActionResult> Index(string? search, string? status)
    {
        var allRequests = await _context.CampusServiceRequests.ToListAsync();

        ViewBag.TotalCount = allRequests.Count;
        ViewBag.PendingCount = allRequests.Count(r => r.Status == "Pending");
        ViewBag.InProgressCount = allRequests.Count(r => r.Status == "In Progress");
        ViewBag.ResolvedCount = allRequests.Count(r => r.Status == "Resolved");

        var query = _context.CampusServiceRequests.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r =>
                r.StudentName.Contains(search) ||
                r.Title.Contains(search) ||
                r.Category.Contains(search) ||
                r.Email.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query = query.Where(r => r.Status == status);
        }

        ViewBag.Search = search;
        ViewBag.Status = status;

        var filtered = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
        return View(filtered);
    }

    // GET: Requests/Create
    public IActionResult Create()
    {
        return View(new CampusServiceRequest());
    }

    // POST: Requests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CampusServiceRequest request)
    {
        if (ModelState.IsValid)
        {
            request.CreatedAt = DateTime.Now;
            _context.Add(request);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(request);
    }

    // GET: Requests/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var request = await _context.CampusServiceRequests.FirstOrDefaultAsync(m => m.Id == id);
        if (request == null) return NotFound();
        return View(request);
    }

    // GET: Requests/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var request = await _context.CampusServiceRequests.FindAsync(id);
        if (request == null) return NotFound();
        return View(request);
    }

    // POST: Requests/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CampusServiceRequest request)
    {
        if (id != request.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(request);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(request);
    }

    // Inline Status Update from Dashboard
    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var request = await _context.CampusServiceRequests.FindAsync(id);
        if (request != null)
        {
            request.Status = status;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: Requests/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var request = await _context.CampusServiceRequests.FindAsync(id);
        if (request != null)
        {
            _context.CampusServiceRequests.Remove(request);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
