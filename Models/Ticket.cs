
using System.ComponentModel.DataAnnotations;

namespace HelpdeskHub.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = "Other";

    [Required]
    [StringLength(20)]
    public string Priority { get; set; } = "Medium";

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Open";

    [StringLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    public string? CreatedByUserId { get; set; }

    [StringLength(100)]
    public string? AssignedTo { get; set; }

    public string? AssignedToUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
