
using System.Text.Json;
using HelpdeskHub.Data;
using HelpdeskHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskHub.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var tickets = await _context.Tickets
            .AsNoTracking()
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync();

        // Main statistics
        ViewBag.TotalTickets = tickets.Count;

        ViewBag.OpenTickets = tickets.Count(
            ticket => ticket.Status == "Open");

        ViewBag.InProgressTickets = tickets.Count(
            ticket => ticket.Status == "In Progress");

        ViewBag.ResolvedTickets = tickets.Count(
            ticket => ticket.Status == "Resolved");

        ViewBag.UnassignedTickets = tickets.Count(
            ticket => ticket.AssignedToUserId == null);

        ViewBag.HighPriorityTickets = tickets.Count(
            ticket => ticket.Priority == "High");

        // Status chart
        var statusLabels = new[]
        {
            "Open",
            "In Progress",
            "Resolved"
        };

        var statusValues = new[]
        {
            ViewBag.OpenTickets,
            ViewBag.InProgressTickets,
            ViewBag.ResolvedTickets
        };

        ViewBag.StatusChartDataJson = JsonSerializer.Serialize(new
        {
            labels = statusLabels,
            data = statusValues
        });

        // Priority chart
        var priorityLabels = new[]
        {
            "High",
            "Medium",
            "Low"
        };

        var priorityValues = new[]
        {
            tickets.Count(ticket => ticket.Priority == "High"),
            tickets.Count(ticket => ticket.Priority == "Medium"),
            tickets.Count(ticket => ticket.Priority == "Low")
        };

        ViewBag.PriorityChartDataJson = JsonSerializer.Serialize(new
        {
            labels = priorityLabels,
            data = priorityValues
        });

        // Category chart
        var categoryGroups = tickets
            .GroupBy(
                ticket => string.IsNullOrWhiteSpace(ticket.Category)
                    ? "Uncategorized"
                    : ticket.Category.Trim(),
                StringComparer.OrdinalIgnoreCase)
            .Select(group => new
            {
                Category = group.Key,
                Count = group.Count()
            })
            .OrderByDescending(group => group.Count)
            .ToList();

        ViewBag.CategoryChartDataJson = JsonSerializer.Serialize(new
        {
            labels = categoryGroups.Select(group => group.Category),
            data = categoryGroups.Select(group => group.Count)
        });

        return View(tickets);
    }

    [HttpGet]
    public async Task<IActionResult> SupportAgents()
    {
        var users = await _userManager.Users
            .OrderBy(user => user.FullName)
            .ToListAsync();

        var agents = new List<SupportAgentViewModel>();

        foreach (var user in users)
        {
            var isAgent = await _userManager.IsInRoleAsync(
                user, "SupportAgent");

            var isAdmin = await _userManager.IsInRoleAsync(
                user, "Admin");

            agents.Add(new SupportAgentViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                IsSupportAgent = isAgent,
                IsAdmin = isAdmin
            });
        }

        return View(agents);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSupportAgent(
        string userId,
        bool makeSupportAgent)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return BadRequest();
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return NotFound();
        }

        // Administrators keep their existing role.
        // They can also be assigned tickets as support agents.
        if (makeSupportAgent)
        {
            if (!await _userManager.IsInRoleAsync(
                user, "SupportAgent"))
            {
                var result = await _userManager.AddToRoleAsync(
                    user, "SupportAgent");

                if (!result.Succeeded)
                {
                    TempData["ErrorMessage"] =
                        string.Join("; ",
                            result.Errors.Select(error => error.Description));

                    return RedirectToAction(nameof(SupportAgents));
                }
            }

            TempData["SuccessMessage"] =
                $"{user.FullName} is now a support agent.";
        }
        else
        {
            if (await _userManager.IsInRoleAsync(
                user, "SupportAgent"))
            {
                var result = await _userManager.RemoveFromRoleAsync(
                    user, "SupportAgent");

                if (!result.Succeeded)
                {
                    TempData["ErrorMessage"] =
                        string.Join("; ",
                            result.Errors.Select(error => error.Description));

                    return RedirectToAction(nameof(SupportAgents));
                }
            }

            // Clear existing assignments before removing the role.
            var assignedTickets = await _context.Tickets
                .Where(ticket => ticket.AssignedToUserId == user.Id)
                .ToListAsync();

            foreach (var ticket in assignedTickets)
            {
                ticket.AssignedToUserId = null;
                ticket.AssignedTo = null;
                ticket.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Support-agent access was removed from {user.FullName}. " +
                "Their assigned tickets are now unassigned.";
        }

        return RedirectToAction(nameof(SupportAgents));
    }
}

public class SupportAgentViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsSupportAgent { get; set; }
    public bool IsAdmin { get; set; }
}
