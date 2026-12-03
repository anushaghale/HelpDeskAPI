using HelpDeskAPI.Models;

namespace HelpDeskAPI.Interfaces;

public interface ITicketAttachmentRepository
{
    Task<List<TicketAttachment>> GetAttachments(int ticketId);

    Task<TicketAttachment?> GetAttachmentById(int id);

    Task AddAttachment(TicketAttachment attachment);

    Task DeleteAttachment(TicketAttachment attachment);
}