using System.ComponentModel.DataAnnotations;
namespace HelpDeskAPI.DTOs;
public class UpdateTicketDto
{
 [Required, StringLength(100, MinimumLength=3)] public string Title { get; set; } = string.Empty;
 [Required, StringLength(500)] public string Description { get; set; } = string.Empty;
 [Required, RegularExpression("^(Pending|InProgress|Resolved)$")] public string Status { get; set; } = string.Empty;
 [RegularExpression("^(Low|Medium|High|Critical)$")] public string Priority { get; set; } = "Medium";
 [RegularExpression("^(Hardware|Software|Network|Access|Other)$")] public string Category { get; set; } = "Other";
}
