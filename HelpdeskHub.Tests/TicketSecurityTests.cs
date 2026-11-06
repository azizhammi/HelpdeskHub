using Xunit;
using HelpdeskHub.Data;
using HelpdeskHub.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace HelpdeskHub.Tests;

public sealed class TicketSecurityTests
{
    private const string RegularUserId = "regular-user-1";
    private const string OtherUserId = "regular-user-2";
    private const string AgentId = "support-agent-1";

    [Fact]
    public async Task RegularUser_CanViewOwnTicket()
    {
        using var factory = new HelpdeskHubTestFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        await SeedTicketsAsync(factory);

        AuthenticateAs(client, RegularUserId, "User");

        var response = await client.GetAsync("/Tickets/Details/101");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task RegularUser_CannotViewAnotherUsersTicket()
    {
        using var factory = new HelpdeskHubTestFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        await SeedTicketsAsync(factory);

        AuthenticateAs(client, RegularUserId, "User");

        var response = await client.GetAsync("/Tickets/Details/202");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SupportAgent_CanViewTicketAssignedToThem()
    {
        using var factory = new HelpdeskHubTestFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        await SeedTicketsAsync(factory);

        AuthenticateAs(client, AgentId, "SupportAgent");

        var response = await client.GetAsync("/Tickets/Details/303");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SupportAgent_CannotViewTicketAssignedToAnotherAgent()
    {
        using var factory = new HelpdeskHubTestFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        await SeedTicketsAsync(factory);

        AuthenticateAs(client, AgentId, "SupportAgent");

        var response = await client.GetAsync("/Tickets/Details/404");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RegularUser_CannotAccessAdminDashboard()
    {
        using var factory = new HelpdeskHubTestFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        await SeedTicketsAsync(factory);

        AuthenticateAs(client, RegularUserId, "User");

        var response = await client.GetAsync("/Admin/Index");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Administrator_CanAccessAdminDashboard()
    {
        using var factory = new HelpdeskHubTestFactory();
        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        await SeedTicketsAsync(factory);

        AuthenticateAs(client, "admin-user-1", "Admin");

        var response = await client.GetAsync("/Admin/Index");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static void AuthenticateAs(
        HttpClient client,
        string userId,
        string role)
    {
        client.DefaultRequestHeaders.Remove("X-Test-UserId");
        client.DefaultRequestHeaders.Remove("X-Test-Role");

        client.DefaultRequestHeaders.Add("X-Test-UserId", userId);
        client.DefaultRequestHeaders.Add("X-Test-Role", role);
    }

    private static async Task SeedTicketsAsync(
        HelpdeskHubTestFactory factory)
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        await db.Database.EnsureCreatedAsync();

        db.Tickets.AddRange(
            new Ticket
            {
                Id = 101,
                Title = "My ticket",
                Description = "Created by the regular user.",
                Category = "Software",
                Priority = "Medium",
                Status = "Open",
                CreatedBy = "Regular User",
                CreatedByUserId = RegularUserId,
                CreatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Id = 202,
                Title = "Someone else's ticket",
                Description = "Created by another user.",
                Category = "Hardware",
                Priority = "High",
                Status = "Open",
                CreatedBy = "Other User",
                CreatedByUserId = OtherUserId,
                CreatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Id = 303,
                Title = "Assigned to this agent",
                Description = "This ticket belongs to the current agent.",
                Category = "Network",
                Priority = "Medium",
                Status = "In Progress",
                CreatedBy = "Regular User",
                CreatedByUserId = RegularUserId,
                AssignedTo = "Support Agent",
                AssignedToUserId = AgentId,
                CreatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                Id = 404,
                Title = "Assigned to a different agent",
                Description = "This ticket belongs to another agent.",
                Category = "Account Access",
                Priority = "Low",
                Status = "Open",
                CreatedBy = "Other User",
                CreatedByUserId = OtherUserId,
                AssignedTo = "Another Agent",
                AssignedToUserId = "support-agent-2",
                CreatedAt = DateTime.UtcNow
            });

        await db.SaveChangesAsync();
    }
}