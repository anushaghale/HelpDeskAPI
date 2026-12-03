using HelpDeskAPI.Data;
using HelpDeskAPI.Interfaces;
using HelpDeskAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskAPI.Repositories;

public class TicketCommentRepository : ITicketCommentRepository
{
    private readonly ApplicationDbContext _context;

    public TicketCommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TicketComment>> GetComments(
        int ticketId,
        bool includeInternal)
    {
        var query = _context.TicketComments
            .Include(c => c.User)
            .Where(c => c.TicketId == ticketId);

        if (!includeInternal)
        {
            query = query.Where(c => !c.IsInternal);
        }

        return await query
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task AddComment(TicketComment comment)
    {
        await _context.TicketComments.AddAsync(comment);
        await _context.SaveChangesAsync();
    }

    public async Task LoadCommentUser(TicketComment comment)
    {
        await _context.Entry(comment)
            .Reference(c => c.User)
            .LoadAsync();
    }
}