using HelpDeskAPI.DTOs;
using HelpDeskAPI.Interfaces;
using HelpDeskAPI.Models;

namespace HelpDeskAPI.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IUserRepository _userRepository;

        public TicketService(ITicketRepository ticketRepository, IUserRepository userRepository)
        {
            _ticketRepository = ticketRepository;
            _userRepository = userRepository;
        }

        public async Task<Ticket> CreateTicket(Ticket ticket)
        {
            ticket.Title = ticket.Title.Trim();
            ticket.Description = ticket.Description.Trim();

            ticket.Status = string.IsNullOrWhiteSpace(ticket.Status)
                ? "Pending"
                : ticket.Status;

            ticket.Priority = string.IsNullOrWhiteSpace(ticket.Priority)
                ? "Medium"
                : ticket.Priority;

            ticket.Category = string.IsNullOrWhiteSpace(ticket.Category)
                ? "Other"
                : ticket.Category;

            ticket.CreatedAt = DateTime.UtcNow;

            await _ticketRepository.AddTicket(ticket);

            return ticket;
        }

        public async Task<Ticket?> GetTicketById(int id)
        {
            return await _ticketRepository.GetTicketById(id);
        }

        public async Task<Ticket?> UpdateTicket(int id, Ticket updatedTicket, int userId, string role)
        {
            var ticket = await _ticketRepository.GetTicketById(id);
            if (ticket == null) return null;
            if (role == "Technician")
            {
                if (ticket.AssignedTechnicianId != userId) return null;
                ticket.Status = updatedTicket.Status;
            }
            else if (role == "Employee")
            {
                if (ticket.UserId != userId) return null;
                ticket.Title = updatedTicket.Title;
                ticket.Description = updatedTicket.Description;
            }
            else if (role == "Admin")
            {
                ticket.Title = updatedTicket.Title; ticket.Description = updatedTicket.Description;
                ticket.Status = updatedTicket.Status; ticket.Priority = updatedTicket.Priority; ticket.Category = updatedTicket.Category;
            }
            else return null;
            ticket.UpdatedAt = DateTime.UtcNow;
            await _ticketRepository.UpdateTicket(ticket);
            return ticket;
        }

        public async Task<bool> DeleteTicket(int id, int userId, bool isAdmin)
        {
            var ticket = await _ticketRepository.GetTicketById(id);

            if (ticket == null)
            {
                return false;
            }

            if (!isAdmin && ticket.UserId != userId)
            {
                return false;
            }

            await _ticketRepository.DeleteTicket(ticket);

            return true;
        }


       public async Task<PaginatedResponse<Ticket>> GetTicketsForUser(
      int userId,
      string role,
      int page,
      int pageSize,
      string? status)
        {
            List<Ticket> tickets;
            int totalRecords;

            if (role == "Admin")
            {
                tickets = await _ticketRepository.GetAllTickets(
                    page, pageSize, status);

                totalRecords = await _ticketRepository.GetTotalTickets(status);
            }
            else if (role == "Technician")
            {
                tickets = await _ticketRepository.GetTicketsByTechnicianId(
                    userId, page, pageSize, status);

                totalRecords = await _ticketRepository.GetTotalTicketsByTechnicianId(
                    userId, status);
            }
            else
            {
                tickets = await _ticketRepository.GetTicketsByUserId(
                    userId, page, pageSize, status);

                totalRecords = await _ticketRepository.GetTotalTicketsByUserId(
                    userId, status);
            }

            return new PaginatedResponse<Ticket>
            {
                Data = tickets,
                CurrentPage = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize)
            };
        }

        public async Task<Ticket?> GetTicketByIdForUser(int ticketId, int userId, string role)
        {
            var ticket = await _ticketRepository.GetTicketById(ticketId);
            if (ticket == null) return null;
            var allowed = role == "Admin" || (role == "Employee" && ticket.UserId == userId) ||
                (role == "Technician" && ticket.AssignedTechnicianId == userId);
            return allowed ? ticket : null;
        }

        public async Task<(Ticket? Ticket, string? Error)> AssignTicket(
        int ticketId,
        int technicianId)
        {
            // Find the ticket
            var ticket = await _ticketRepository.GetTicketById(ticketId);

            if (ticket == null)
            {
                return (null, "Ticket not found.");
            }

            // Find the selected technician
            var technician = await _userRepository.GetUserById(technicianId);

            if (technician == null || technician.Role != "Technician")
            {
                return (null, "Selected user is not a valid technician.");
            }

            // Assign technician
            ticket.AssignedTechnicianId = technicianId;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateTicket(ticket);

            return (ticket, null);
        }
    }
}