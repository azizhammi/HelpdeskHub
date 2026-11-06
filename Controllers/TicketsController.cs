
using System.Security.Claims;
using HelpdeskHub.Data;
using HelpdeskHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskHub.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    private static readonly string[] ValidStatuses =
    [
        "Open",
        "In Progress",
        "Resolved"
    ];

    private static readonly string[] ValidPriorities =
    [
        "Low",
        "Medium",
        "High"
    ];

    private static readonly string[] ValidCategories =
    [
        "Hardware",
        "Software",
        "Network",
        "Account Access",
        "Other"
    ];

    public TicketsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(
        string? searchTerm,
        string? status,
        string? priority,
        string? category)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var query = _context.Tickets
            .AsNoTracking()
            .AsQueryable();

        if (User.IsInRole("Admin"))
        {
            // Admins can see every ticket.
        }
        else if (User.IsInRole("SupportAgent"))
        {
            // Support agents see only tickets assigned to them.
            query = query.Where(ticket =>
                ticket.AssignedToUserId == userId);
        }
        else
        {
            // Regular users see only tickets they created.
            query = query.Where(ticket =>
                ticket.CreatedByUserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();

            query = query.Where(ticket =>
                ticket.Title.Contains(term) ||
                ticket.Description.Contains(term) ||
                ticket.CreatedBy.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) &&
            ValidStatuses.Contains(status))
        {
            query = query.Where(ticket =>
                ticket.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(priority) &&
            ValidPriorities.Contains(priority))
        {
            query = query.Where(ticket =>
                ticket.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(category) &&
            ValidCategories.Contains(category))
        {
            query = query.Where(ticket =>
                ticket.Category == category);
        }

        var tickets = await query
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync();

        ViewBag.SearchTerm = searchTerm ?? string.Empty;
        ViewBag.SelectedStatus = status ?? string.Empty;
        ViewBag.SelectedPriority = priority ?? string.Empty;
        ViewBag.SelectedCategory = category ?? string.Empty;

        ViewBag.Statuses = ValidStatuses;
        ViewBag.Priorities = ValidPriorities;
        ViewBag.Categories = ValidCategories;

        return View(tickets);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var query = _context.Tickets
            .AsNoTracking()
            .AsQueryable();

        if (User.IsInRole("Admin"))
        {
            // Admins can open any ticket.
        }
        else if (User.IsInRole("SupportAgent"))
        {
            query = query.Where(ticket =>
                ticket.AssignedToUserId == userId);
        }
        else
        {
            query = query.Where(ticket =>
                ticket.CreatedByUserId == userId);
        }

        var ticket = await query.FirstOrDefaultAsync(
            ticket => ticket.Id == id);

        if (ticket == null)
        {
            return NotFound();
        }

        ViewBag.Statuses = ValidStatuses;

        if (User.IsInRole("Admin"))
        {
            ViewBag.SupportAgents = await GetSupportAgentsAsync();
        }

        return View(ticket);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Ticket());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        ModelState.Remove(nameof(Ticket.CreatedBy));
        ModelState.Remove(nameof(Ticket.CreatedByUserId));
        ModelState.Remove(nameof(Ticket.Status));
        ModelState.Remove(nameof(Ticket.AssignedTo));
        ModelState.Remove(nameof(Ticket.AssignedToUserId));
        ModelState.Remove(nameof(Ticket.CreatedAt));
        ModelState.Remove(nameof(Ticket.UpdatedAt));

        if (!ModelState.IsValid)
        {
            return View(ticket);
        }

        if (!ValidPriorities.Contains(ticket.Priority) ||
            !ValidCategories.Contains(ticket.Category))
        {
            ModelState.AddModelError(
                string.Empty,
                "Please select a valid category and priority.");

            return View(ticket);
        }

        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Challenge();
        }

        ticket.CreatedByUserId = user.Id;
        ticket.CreatedBy = user.FullName;
        ticket.AssignedTo = null;
        ticket.AssignedToUserId = null;
        ticket.Status = "Open";
        ticket.CreatedAt = DateTime.UtcNow;
        ticket.UpdatedAt = null;

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] =
            $"Ticket #{ticket.Id} was created successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        int id,
        string status)
    {
        if (!ValidStatuses.Contains(status))
        {
            return BadRequest("Invalid ticket status.");
        }

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var query = _context.Tickets.AsQueryable();

        if (User.IsInRole("Admin"))
        {
            // Admins can update any ticket.
        }
        else if (User.IsInRole("SupportAgent"))
        {
            query = query.Where(ticket =>
                ticket.AssignedToUserId == userId);
        }
        else
        {
            query = query.Where(ticket =>
                ticket.CreatedByUserId == userId);
        }

        var ticket = await query.FirstOrDefaultAsync(
            ticket => ticket.Id == id);

        if (ticket == null)
        {
            return NotFound();
        }

        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] =
            $"Ticket #{ticket.Id} status updated to {ticket.Status}.";

        return RedirectToAction(
            nameof(Details),
            new { id = ticket.Id });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(
        int id,
        string? assignedToUserId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(ticket => ticket.Id == id);

        if (ticket == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(assignedToUserId))
        {
            ticket.AssignedToUserId = null;
            ticket.AssignedTo = null;
        }
        else
        {
            var agent = await _userManager.FindByIdAsync(
                assignedToUserId);

            if (agent == null ||
                !await _userManager.IsInRoleAsync(
                    agent, "SupportAgent"))
            {
                return BadRequest(
                    "Please select a valid support agent.");
            }

            ticket.AssignedToUserId = agent.Id;
            ticket.AssignedTo = agent.FullName;
        }

        ticket.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] =
            string.IsNullOrWhiteSpace(assignedToUserId)
                ? $"Ticket #{ticket.Id} is now unassigned."
                : $"Ticket #{ticket.Id} was assigned successfully.";

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<List<ApplicationUser>> GetSupportAgentsAsync()
    {
        var agents = await _userManager.GetUsersInRoleAsync(
            "SupportAgent");

        return agents
            .OrderBy(agent => agent.FullName)
            .ToList();
    }
}
