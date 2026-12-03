using HelpDeskAPI.DTOs;
using Microsoft.AspNetCore.Http;

namespace HelpDeskAPI.Interfaces;

public interface ITicketAttachmentService
{
    Task<List<TicketAttachmentResponseDto>?> GetAttachments(
        int ticketId, int userId, string role);

    Task<(TicketAttachmentResponseDto? Attachment, string? Error)> UploadAttachment(
        int ticketId, int userId, string role, IFormFile? file);

    Task<(byte[]? FileBytes, string? FileName, string? ContentType, string? Error)> DownloadAttachment(
        int attachmentId, int userId, string role);

    Task<(bool Success, string? Error)> DeleteAttachment(
        int attachmentId, int userId, string role);
}