using HelpDeskAPI.DTOs;
using HelpDeskAPI.Interfaces;
using HelpDeskAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HelpDeskAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTickets(
      [FromQuery] int page = 1,
      [FromQuery] int pageSize = 10,
      [FromQuery] string? status = null)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                message = "Page must be at least 1 and pageSize must be between 1 and 100."
            });
        }

        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var role = User.FindFirstValue(ClaimTypes.Role);

        var result = await _ticketService.GetTicketsForUser(
            userId,
            role!,
            page,
            pageSize,
            status
        );

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket(CreateTicketDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            UserId = userId
        };

        var result = await _ticketService.CreateTicket(ticket);

        return CreatedAtAction(nameof(GetTicketById),
            new { id = result.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTicketById(int id)
    {
        var userId = int.Parse(
       User.FindFirstValue(ClaimTypes.NameIdentifier)!
   );

        var isAdmin = User.IsInRole("Admin");

        var ticket = await _ticketService.GetTicketByIdForUser(
            id, userId, isAdmin
        );

        if (ticket == null)
        {
            return NotFound(new { message = "Ticket not found" });
        }

        return Ok(ticket);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTicket(
    int id,
    UpdateTicketDto dto)
    {

        var userId = int.Parse(
       User.FindFirstValue(ClaimTypes.NameIdentifier)!
   );

        var isAdmin = User.IsInRole("Admin");

        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status
        };

        var result = await _ticketService.UpdateTicket(id, ticket,userId, isAdmin);

        if (result == null)
        {
            return NotFound(new { message = "Ticket not found" });
        }

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var userId = int.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier)!
    );

        var isAdmin = User.IsInRole("Admin");
        var result = await _ticketService.DeleteTicket(id, userId, isAdmin);

        if (!result)
        {
            return NotFound(new { message = "Ticket not found" });
        }

        return NoContent();
    }

    [HttpPost("{id}/assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignTicket(
    int id,
    AssignTicketDto dto)
    {
        var result = await _ticketService.AssignTicket(
            id,
            dto.TechnicianId
        );

        if (result.Ticket == null)
        {
            return BadRequest(new
            {
                message = result.Error
            });
        }

        return Ok(new
        {
            message = "Ticket assigned successfully.",
            ticket = new
            {
                result.Ticket.Id,
                result.Ticket.Title,
                result.Ticket.Description,
                result.Ticket.Status,
                result.Ticket.Priority,
                result.Ticket.Category,
                result.Ticket.UserId,
                result.Ticket.AssignedTechnicianId,
                result.Ticket.CreatedAt,
                result.Ticket.UpdatedAt
            }
        });
    }

}