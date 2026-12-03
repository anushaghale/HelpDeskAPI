
using HelpDeskAPI.Models;

namespace HelpDeskAPI.Interfaces;

public interface ITicketRepository
{
    // Get paginated tickets
    Task<List<Ticket>> GetAllTickets(
        int page,
        int pageSize,
        string? status);

    // Get paginated tickets belonging to one employee
    Task<List<Ticket>> GetTicketsByUserId(
        int userId,
        int page,
        int pageSize,
        string? status);

    // Count matching tickets
    Task<int> GetTotalTickets( string? status);

    // Count matching tickets belonging to one employee
    Task<int> GetTotalTicketsByUserId(int userId, string? status);

    // Existing operations
    Task<Ticket?> GetTicketById(int id);
    Task AddTicket(Ticket ticket);
    Task UpdateTicket(Ticket ticket);
    Task DeleteTicket(Ticket ticket);

    Task<List<Ticket>> GetTicketsByTechnicianId(
    int technicianId,
    int page,
    int pageSize,
    string? status);

    Task<int> GetTotalTicketsByTechnicianId(
        int technicianId,
        string? status);

}
