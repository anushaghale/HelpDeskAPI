using Microsoft.AspNetCore.Http;

namespace HelpDeskAPI.DTOs;

public class UploadTicketAttachmentDto
{
    public IFormFile? File { get; set; }
}