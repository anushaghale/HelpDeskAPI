using HelpDeskAPI.Data;
using HelpDeskAPI.Interfaces;
using HelpDeskAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;

namespace HelpDeskAPI.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly ApplicationDbContext _context;

    public TicketRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ticket>> GetAllTickets(int page,
    int pageSize,
    string? status)
    {
        var query = _context.Tickets.AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }
         return await query
        .OrderBy(t => t.Id)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    }

    public async Task<Ticket?> GetTicketById(int id)
    {
        return await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddTicket(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch(DbUpdateException ex)
        {
            Console.WriteLine(ex.InnerException?.Message);
            throw;
        }
        
    }

    public async Task UpdateTicket(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTicket(Ticket ticket)
    {
        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
    }


    public async Task<List<Ticket>> GetTicketsByUserId(
        int userId,
        int page,
        int pageSize,
        string? status)
    {
        // 1. Start with tickets belonging to this employee
        var query = _context.Tickets
            .Where(t => t.UserId == userId);

        // 2. Apply status filter if provided
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        // 3. Apply pagination and retrieve tickets
        return await query
            .OrderBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetTotalTicketsByUserId(
    int userId,
    string? status)
    {
        var query = _context.Tickets
            .Where(t => t.UserId == userId);

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        return await query.CountAsync();
    }
    public async Task<int> GetTotalTickets(string? status)
    {
        var query = _context.Tickets.AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        return await query.CountAsync();
    }

    public async Task<List<Ticket>> GetTicketsByTechnicianId(
    int technicianId,
    int page,
    int pageSize,
    string? status)
    {
        var query = _context.Tickets
            .Where(t => t.AssignedTechnicianId == technicianId);

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        return await query
            .OrderBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetTotalTicketsByTechnicianId(
        int technicianId,
        string? status)
    {
        var query = _context.Tickets
            .Where(t => t.AssignedTechnicianId == technicianId);

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        return await query.CountAsync();
    }

}