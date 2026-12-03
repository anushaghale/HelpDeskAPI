using HelpDeskAPI.DTOs;
using HelpDeskAPI.Interfaces;
using HelpDeskAPI.Models;

namespace HelpDeskAPI.Services;

public class TicketCommentService : ITicketCommentService
{
    private readonly ITicketCommentRepository _commentRepository;
    private readonly ITicketService _ticketService;

    public TicketCommentService(
        ITicketCommentRepository commentRepository,
        ITicketService ticketService)
    {
        _commentRepository = commentRepository;
        _ticketService = ticketService;
    }

    public async Task<List<TicketCommentResponseDto>?> GetComments(
        int ticketId, int userId, string role)
    {
        var ticket = await _ticketService.GetTicketByIdForUser(
            ticketId, userId, role);

        if (ticket == null)
            return null;

        bool includeInternal = role == "Admin" || role == "Technician";

        var comments = await _commentRepository.GetComments(
            ticketId, includeInternal);

        return comments.Select(c => new TicketCommentResponseDto
        {
            Id = c.Id,
            TicketId = c.TicketId,
            UserId = c.UserId,
            UserName = c.User.Name,
            Content = c.Content,
            IsInternal = c.IsInternal,
            CreatedAt = c.CreatedAt
        }).ToList();
    }

    public async Task<(TicketCommentResponseDto? Comment, string? Error)> AddComment(
        int ticketId,
        int userId,
        string role,
        CreateTicketCommentDto dto)
    {
        var ticket = await _ticketService.GetTicketByIdForUser(
            ticketId, userId, role);

        if (ticket == null)
            return (null, "Ticket not found or you do not have permission.");

        if (role == "Employee" && dto.IsInternal)
            return (null, "Employees cannot create internal notes.");

        if (role != "Admin" && role != "Technician" && role != "Employee")
            return (null, "You do not have permission.");

        if (string.IsNullOrWhiteSpace(dto.Content))
            return (null, "Comment content cannot be empty.");

        var comment = new TicketComment
        {
            TicketId = ticketId,
            UserId = userId,
            Content = dto.Content.Trim(),
            IsInternal = role == "Employee" ? false : dto.IsInternal,
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepository.AddComment(comment);

        await _commentRepository.LoadCommentUser(comment);

        return (new TicketCommentResponseDto
        {
            Id = comment.Id,
            TicketId = comment.TicketId,
            UserId = comment.UserId,
            UserName = comment.User.Name,
            Content = comment.Content,
            IsInternal = comment.IsInternal,
            CreatedAt = comment.CreatedAt
        }, null);
    }
}