using HelpDeskAPI.Models;
using HelpDeskAPI.DTOs;

namespace HelpDeskAPI.Interfaces;

public interface ITicketService
{
    Task<Ticket?> GetTicketById(int id);

    Task<Ticket> CreateTicket(Ticket ticket);

    Task<Ticket?> UpdateTicket(int id, Ticket updatedTicket, int userId, bool isAdmin);

    Task<bool> DeleteTicket(int id, int userId, bool isAdmin);
    Task<PaginatedResponse<Ticket>> GetTicketsForUser(int userId, string role, int page,
    int pageSize,
    string? status);

    Task<Ticket?> GetTicketByIdForUser(int ticketId, int userId, bool isAdmin);
    Task<(Ticket? Ticket, string? Error)> AssignTicket(
    int ticketId,
    int technicianId
);


}