using HelpDeskAPI.DTOs;
using HelpDeskAPI.Interfaces;
using HelpDeskAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace HelpDeskAPI.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    private readonly ITicketCommentService _commentService;

    private readonly ITicketAttachmentService _attachmentService;
    public TicketsController(
    ITicketService ticketService,
    ITicketCommentService commentService,
    ITicketAttachmentService attachmentService)
    {
        _ticketService = ticketService;
        _commentService = commentService;
        _attachmentService = attachmentService;
    }
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role) ?? "";
    private static TicketResponseDto ToResponse(Ticket t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        Priority = t.Priority,
        Category = t.Category,
        UserId = t.UserId,
        AssignedTechnicianId = t.AssignedTechnicianId,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt
    };
    [HttpGet]
    public async Task<IActionResult> GetTickets([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? status = null)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100) return BadRequest(new { message = "Page must be at least 1 and pageSize must be between 1 and 100." });
        var result = await _ticketService.GetTicketsForUser(CurrentUserId, CurrentRole, page, pageSize, status);
        return Ok(new PaginatedResponse<TicketResponseDto> { Data = result.Data.Select(ToResponse).ToList(), CurrentPage = result.CurrentPage, PageSize = result.PageSize, TotalRecords = result.TotalRecords, TotalPages = result.TotalPages });
    }
    [HttpPost, Authorize(Roles = "Employee,Admin")]
    public async Task<IActionResult> CreateTicket(CreateTicketDto dto)
    {
        var t = new Ticket { Title = dto.Title.Trim(), Description = dto.Description.Trim(), Priority = dto.Priority, Category = dto.Category, UserId = CurrentUserId, Status = "Pending", CreatedAt = DateTime.UtcNow };
        var created = await _ticketService.CreateTicket(t); return CreatedAtAction(nameof(GetTicketById), new { id = created.Id }, ToResponse(created));
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTicketById(int id) { var t = await _ticketService.GetTicketByIdForUser(id, CurrentUserId, CurrentRole); return t == null ? NotFound(new { message = "Ticket not found." }) : Ok(ToResponse(t)); }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTicket(int id, UpdateTicketDto dto)
    {
        var t = await _ticketService.UpdateTicket(id, new Ticket { Title = dto.Title.Trim(), Description = dto.Description.Trim(), Status = dto.Status, Priority = dto.Priority, Category = dto.Category }, CurrentUserId, CurrentRole);
        return t == null ? NotFound(new { message = "Ticket not found or you do not have permission to update it." }) : Ok(ToResponse(t));
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTicket(int id) { if (CurrentRole == "Technician") return Forbid(); var ok = await _ticketService.DeleteTicket(id, CurrentUserId, CurrentRole == "Admin"); return ok ? NoContent() : NotFound(new { message = "Ticket not found or you do not have permission to delete it." }); }
    [HttpPost("{id:int}/assign"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignTicket(int id, AssignTicketDto dto)
    {
        var result = await _ticketService.AssignTicket(id, dto.TechnicianId);
        if (result.Ticket == null) return result.Error == "Ticket not found." ? NotFound(new { message = result.Error }) : BadRequest(new { message = result.Error });
        return Ok(new { message = "Ticket assigned successfully.", ticket = ToResponse(result.Ticket) });
    }
    [HttpGet("{id:int}/comments")]
    public async Task<IActionResult> GetComments(int id)
    {
        var comments = await _commentService.GetComments(
            id,
            CurrentUserId,
            CurrentRole
        );

        if (comments == null)
        {
            return NotFound(new
            {
                message = "Ticket not found or you do not have permission."
            });
        }

        return Ok(comments);
    }

    [HttpPost("{id:int}/comments")]
    public async Task<IActionResult> AddComment(
        int id,
        CreateTicketCommentDto dto)
    {
        var result = await _commentService.AddComment(
            id,
            CurrentUserId,
            CurrentRole,
            dto
        );

        if (result.Comment == null)
        {
            if (result.Error == "Ticket not found or you do not have permission.")
                return NotFound(new { message = result.Error });

            if (result.Error == "You do not have permission.")
                return Forbid();

            return BadRequest(new { message = result.Error });
        }

        return Ok(result.Comment);
    }

    // GET: api/Tickets/5/attachments
    [HttpGet("{id:int}/attachments")]
    public async Task<IActionResult> GetAttachments(int id)
    {
        var attachments = await _attachmentService.GetAttachments(
            id, CurrentUserId, CurrentRole);

        if (attachments == null)
            return NotFound(new { message = "Ticket not found or you do not have permission." });

        return Ok(attachments);
    }

    // POST: api/Tickets/5/attachments
    [HttpPost("{id:int}/attachments")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadAttachment(
        int id, [FromForm] UploadTicketAttachmentDto dto)
    {
        var result = await _attachmentService.UploadAttachment(
            id, CurrentUserId, CurrentRole, dto.File);

        if (result.Attachment == null)
        {
            if (result.Error == "Ticket not found or you do not have permission.")
                return NotFound(new { message = result.Error });

            return BadRequest(new { message = result.Error });
        }

        return Ok(result.Attachment);
    }

    // GET: api/Tickets/attachments/5/download
    [HttpGet("attachments/{attachmentId:int}/download")]
    public async Task<IActionResult> DownloadAttachment(int attachmentId)
    {
        var result = await _attachmentService.DownloadAttachment(
            attachmentId, CurrentUserId, CurrentRole);

        if (result.FileBytes == null)
        {
            if (result.Error == "Attachment not found.")
                return NotFound(new { message = result.Error });

            if (result.Error == "Stored file not found.")
                return NotFound(new { message = result.Error });

            return Forbid();
        }

        return File(
            result.FileBytes,
            result.ContentType ?? "application/octet-stream",
            result.FileName ?? "attachment");
    }

    // DELETE: api/Tickets/attachments/5
    [HttpDelete("attachments/{attachmentId:int}")]
    public async Task<IActionResult> DeleteAttachment(int attachmentId)
    {
        var result = await _attachmentService.DeleteAttachment(
            attachmentId, CurrentUserId, CurrentRole);

        if (!result.Success)
        {
            if (result.Error == "Attachment not found.")
                return NotFound(new { message = result.Error });

            return Forbid();
        }

        return NoContent();
    }
}

