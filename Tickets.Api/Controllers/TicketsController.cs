using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Clients;
using Tickets.Api.Data;
using Tickets.Api.Models;

namespace Tickets.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController(TicketDb db, ContactsClient contacts, ILogger<TicketsController> logger) : ControllerBase
    {
        [HttpGet]
        public async Task<List<Ticket>> GetAll(string? search, string? status)
        {
            var query = db.Tickets.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.Subject.Contains(search) || (t.Description != null && t.Description.Contains(search)) || t.ContactName.Contains(search));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(t => t.Status == status);
            }
            return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Ticket>> GetOne(int id)
        {
            var ticket = await db.Tickets.FindAsync(id);
            return ticket is null ? NotFound() : ticket;
        }

        [HttpPost]
        public async Task<ActionResult<Ticket>> Create(Ticket ticket)
        {
            if (string.IsNullOrWhiteSpace(ticket.Subject))
            {
                return BadRequest("Subject is required.");
            }
            var (contact, error) = await FindContact(ticket.ContactId);
            if (error is not null) return error;
            if (contact is null) return StatusCode(503, "Contacts service returned no contact.");

            ticket.Id = 0;
            ticket.ContactName = contact.Name;
            ticket.CreatedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            logger.LogInformation("Ticket {Id} created", ticket.Id);
            return CreatedAtAction(nameof(GetOne), new { id = ticket.Id }, ticket);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Ticket>> Update(int id, Ticket input)
        {
            var ticket = await db.Tickets.FindAsync(id);
            if (ticket is null)
            {
                return NotFound();
            }
            var (contact, error) = await FindContact(input.ContactId);
            if (error is not null) return error;
            if (contact is null) return StatusCode(503, "Contacts service returned no contact.");
            ticket.Subject = input.Subject;
            ticket.Description = input.Description;
            ticket.Status = input.Status;
            ticket.Priority = input.Priority;
            ticket.ContactId = contact.Id;
            ticket.ContactName = contact.Name;
            ticket.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            logger.LogInformation("Ticket {Id} updated", ticket.Id);
            return Ok(ticket);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var ticket = await db.Tickets.FindAsync(id);
            if (ticket is null)
            {
                return NotFound();
            }
            db.Tickets.Remove(ticket);
            await db.SaveChangesAsync();
            return Ok();
        }

        private async Task<(ContactDto?, ActionResult?)> FindContact(int contactId)
        {
            try
            {
                var contact = await contacts.GetContactAsync(contactId);
                if (contact is null)
                {
                    return (null, BadRequest($"Contact with Id {contactId} not found."));
                }
                return (contact, null);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "Error fetching contact with Id {ContactId}", contactId);
                return (null, StatusCode(503, "Contacts service unavailable."));
            }
        }
    }
}
