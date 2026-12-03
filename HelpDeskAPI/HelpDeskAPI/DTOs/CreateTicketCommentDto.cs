using System.ComponentModel.DataAnnotations;

namespace HelpDeskAPI.DTOs;

public class CreateTicketCommentDto
{
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Content { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;
}