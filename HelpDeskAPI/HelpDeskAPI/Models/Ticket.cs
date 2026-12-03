namespace HelpDeskAPI.Models;

public class Ticket
{

    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";

    public string Priority { get; set; } = "Medium";

    public string Category { get; set; } = "Other";

    public int UserId { get; set; }

    public User User { get; set; }
    public int? AssignedTechnicianId { get; set; }

    public User? AssignedTechnician { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<TicketComment> Comments { get; set; }
    = new List<TicketComment>();
}
