using HelpDeskAPI.Models;

namespace HelpDeskAPI.Interfaces;

public interface ITicketCommentRepository
{
    Task<List<TicketComment>> GetComments(int ticketId, bool includeInternal);

    Task AddComment(TicketComment comment);
    Task LoadCommentUser(TicketComment comment);
}