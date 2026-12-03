using HelpDeskAPI.Data;
using HelpDeskAPI.Interfaces;
using HelpDeskAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskAPI.Repositories;

public class TicketAttachmentRepository : ITicketAttachmentRepository
{
    private readonly ApplicationDbContext _context;

    public TicketAttachmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TicketAttachment>> GetAttachments(int ticketId)
    {
        return await _context.TicketAttachments
            .Where(a => a.TicketId == ticketId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<TicketAttachment?> GetAttachmentById(int id)
    {
        return await _context.TicketAttachments
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAttachment(TicketAttachment attachment)
    {
        await _context.TicketAttachments.AddAsync(attachment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAttachment(TicketAttachment attachment)
    {
        _context.TicketAttachments.Remove(attachment);
        await _context.SaveChangesAsync();
    }
}