using HelpDeskAPI.DTOs;
using HelpDeskAPI.Interfaces;
using HelpDeskAPI.Models;

namespace HelpDeskAPI.Services;

public class TicketAttachmentService : ITicketAttachmentService
{
    private readonly ITicketAttachmentRepository _repository;
    private readonly ITicketService _ticketService;
    private readonly IWebHostEnvironment _environment;

    private const long MaxFileSize = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    {
        ".pdf", ".png", ".jpg", ".jpeg",
        ".doc", ".docx", ".xls", ".xlsx", ".txt"
    };

    public TicketAttachmentService(
        ITicketAttachmentRepository repository,
        ITicketService ticketService,
        IWebHostEnvironment environment)
    {
        _repository = repository;
        _ticketService = ticketService;
        _environment = environment;
    }

    public async Task<List<TicketAttachmentResponseDto>?> GetAttachments(
        int ticketId, int userId, string role)
    {
        var ticket = await _ticketService.GetTicketByIdForUser(
            ticketId, userId, role);

        if (ticket == null)
            return null;

        var attachments = await _repository.GetAttachments(ticketId);

        return attachments.Select(a => MapToDto(a)).ToList();
    }

    public async Task<(TicketAttachmentResponseDto? Attachment, string? Error)>
        UploadAttachment(int ticketId, int userId, string role, IFormFile? file)
    {
        var ticket = await _ticketService.GetTicketByIdForUser(
            ticketId, userId, role);

        if (ticket == null)
            return (null, "Ticket not found or you do not have permission.");

        if (file == null || file.Length == 0)
            return (null, "Please select a file.");

        if (file.Length > MaxFileSize)
            return (null, "File size cannot exceed 10 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            return (null, "This file type is not allowed.");

        var storageFolder = Path.Combine(
            _environment.ContentRootPath,
            "App_Data",
            "TicketAttachments");

        Directory.CreateDirectory(storageFolder);

        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(storageFolder, storedFileName);

        await using (var stream = new FileStream(filePath, FileMode.CreateNew))
        {
            await file.CopyToAsync(stream);
        }

        var attachment = new TicketAttachment
        {
            TicketId = ticketId,
            UploadedByUserId = userId,
            OriginalFileName = Path.GetFileName(file.FileName),
            StoredFileName = storedFileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _repository.AddAttachment(attachment);
        }
        catch
        {
            if (File.Exists(filePath))
                File.Delete(filePath);

            throw;
        }

        return (MapToDto(attachment), null);
    }

    public async Task<(byte[]? FileBytes, string? FileName,
        string? ContentType, string? Error)> DownloadAttachment(
        int attachmentId, int userId, string role)
    {
        var attachment = await _repository.GetAttachmentById(attachmentId);

        if (attachment == null)
            return (null, null, null, "Attachment not found.");

        var ticket = await _ticketService.GetTicketByIdForUser(
            attachment.TicketId, userId, role);

        if (ticket == null)
            return (null, null, null, "You do not have permission.");

        var filePath = Path.Combine(
            _environment.ContentRootPath,
            "App_Data",
            "TicketAttachments",
            attachment.StoredFileName);

        if (!File.Exists(filePath))
            return (null, null, null, "Stored file not found.");

        var bytes = await File.ReadAllBytesAsync(filePath);

        return (bytes, attachment.OriginalFileName,
            attachment.ContentType, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAttachment(
        int attachmentId, int userId, string role)
    {
        var attachment = await _repository.GetAttachmentById(attachmentId);

        if (attachment == null)
            return (false, "Attachment not found.");

        var ticket = await _ticketService.GetTicketByIdForUser(
            attachment.TicketId, userId, role);

        if (ticket == null)
            return (false, "You do not have permission.");

        if (role != "Admin" && attachment.UploadedByUserId != userId)
            return (false, "You can only delete files you uploaded.");

        var filePath = Path.Combine(
            _environment.ContentRootPath,
            "App_Data",
            "TicketAttachments",
            attachment.StoredFileName);

        await _repository.DeleteAttachment(attachment);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return (true, null);
    }

    private static TicketAttachmentResponseDto MapToDto(
        TicketAttachment attachment)
    {
        return new TicketAttachmentResponseDto
        {
            Id = attachment.Id,
            TicketId = attachment.TicketId,
            UploadedByUserId = attachment.UploadedByUserId,
            OriginalFileName = attachment.OriginalFileName,
            ContentType = attachment.ContentType,
            FileSize = attachment.FileSize,
            CreatedAt = attachment.CreatedAt
        };
    }
}