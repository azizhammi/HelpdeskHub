
using HelpdeskHub.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskHub.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Link each ticket to the user who created it.
        builder.Entity<Ticket>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(ticket => ticket.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Link each ticket to its assigned support agent.
        // NoAction avoids SQL Server's multiple cascade paths error.
        builder.Entity<Ticket>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(ticket => ticket.AssignedToUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
