using HelpDeskAPI.DTOs;

namespace HelpDeskAPI.Interfaces;

public interface ITicketCommentService
{
    Task<List<TicketCommentResponseDto>?> GetComments(
        int ticketId, int userId, string role);

    Task<(TicketCommentResponseDto? Comment, string? Error)> AddComment(
        int ticketId,
        int userId,
        string role,
        CreateTicketCommentDto dto);
}