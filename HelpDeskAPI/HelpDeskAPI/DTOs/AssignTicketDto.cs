using System.ComponentModel.DataAnnotations;

namespace HelpDeskAPI.DTOs;

public class AssignTicketDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int TechnicianId { get; set; }
}