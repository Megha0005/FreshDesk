// FILE: Controllers/TicketsController.cs
// WHAT: The 5 ticket operations: list/search, view one, create, update, delete.
// WHY:  Create and update need a valid contact, so they CALL Contacts.Api (sync HTTP).
//       List, view and delete do NOT call Contacts.Api, so they keep working
//       even when Contacts.Api is down. (Try it in class: stop Contacts.Api.)
//       AFTER saving, create / update / reply also tell Notifications.Api (email/SMS).
//       If it is down, we only log it.
//
//   GET    /api/tickets?search=login&status=Open  -> list, search, filter
//   GET    /api/tickets/7                         -> view one ticket
//   POST   /api/tickets                           -> create (checks the contact)
//   PUT    /api/tickets/7                         -> update (checks the contact)
//   DELETE /api/tickets/7                         -> delete
//   GET    /api/tickets/7/replies                 -> the conversation on a ticket
//   POST   /api/tickets/7/replies                 -> add a reply
//   GET    /api/tickets/replies                   -> all replies (staff only, for Reports.Api)
//
// WHO MAY DO WHAT (roles come from the token made by Auth.Api):
//   Customer -> sees and replies to ONLY their own tickets, can raise new ones
//   Agent    -> sees all tickets, replies, changes status/priority
//   Admin    -> everything an agent does + delete

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Clients;
using Tickets.Api.Data;
using Tickets.Api.Models;

namespace Tickets.Api.Controllers;

// WHAT: [ApiController] = this class answers with JSON and reads JSON bodies for us.
[ApiController]
// WHAT: every URL in this class starts with /api/tickets.
[Route("api/tickets")]
[Authorize]   // WHAT: no valid token → 401 for every method in this class
public class TicketsController(
    TicketsDb db,
    ContactsClient contacts,
    NotificationsClient notifications,
    ILogger<TicketsController> log) : ControllerBase
{
    // WHAT: small helpers that read the token of the caller.
    // "User" = the logged-in person, filled by UseAuthentication() from the token.
    private bool IsCustomer => User.IsInRole("Customer");
    private int MyContactId => int.Parse(User.FindFirst("contactId")?.Value ?? "0");

    // WHAT: a customer may only touch their own tickets; staff may touch all.
    private bool CanSee(Ticket t) => !IsCustomer || t.ContactId == MyContactId;

    // GET /api/tickets?search=...&status=...
    // WHAT: both come from the URL and both are optional.
    [HttpGet]
    public async Task<List<Ticket>> GetAll(string? search, string? status)
    {
        var query = db.Tickets.AsQueryable();

        // WHAT: a customer gets ONLY their own tickets (contactId from the token).
        if (IsCustomer)
            query = query.Where(t => t.ContactId == MyContactId);

        // WHAT: filter by words in subject, description or contact name.
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Subject.Contains(search)
                                  || (t.Description != null && t.Description.Contains(search))
                                  || t.ContactName.Contains(search));   // works thanks to the copy

        // WHAT: filter by status, like "Open" or "Closed".
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status == status);

        // WHAT: newest first, then run the SQL and return the rows as JSON.
        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    // GET /api/tickets/7
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ticket>> GetOne(int id)
    {
        // WHAT: find by Id. Not found → 404, found → 200 with the ticket.
        var ticket = await db.Tickets.FindAsync(id);

        // WHAT: someone else's ticket → 404, so a customer cannot even learn it exists.
        return ticket is null || !CanSee(ticket) ? NotFound() : ticket;
    }

    // POST /api/tickets
    // WHAT: "ticket" = the JSON body the caller sent.
    [HttpPost]
    public async Task<ActionResult<Ticket>> Create(Ticket ticket)
    {
        // WHAT: no subject → 400 Bad Request.
        if (string.IsNullOrWhiteSpace(ticket.Subject))
            return BadRequest("Subject is required.");

        if (IsCustomer)
        {
            ticket.ContactId = MyContactId;
            ticket.Status = "Open";
        }

        ContactDto? contact;
        try
        {
            // WHAT: HTTP call → GET http://localhost:5081/api/contacts/{id}
            contact = await contacts.GetContactAsync(ticket.ContactId);
        }
        catch (Exception ex)   // network error, timeout, open circuit breaker
        {
            // WHY: the other service being down is not OUR crash.
            //      We log it and give the caller a clear 503 instead of a 500.
            log.LogWarning("Contacts.Api is not answering: {Message}", ex.Message);
            return StatusCode(503, "Contacts service is down. Please try again later.");
        }

        // WHAT: Contacts.Api said 404 → no such contact → 400 Bad Request.
        if (contact is null)
            return BadRequest($"Contact {ticket.ContactId} does not exist.");

        // 2. Save the ticket with a copy of the contact's name.
        // WHY:  the list page can show the name without calling Contacts.Api every time.
        ticket.Id = 0;                                  // the database gives the Id
        ticket.ContactName = contact.Name;
        ticket.CreatedAt = ticket.UpdatedAt = DateTime.UtcNow;

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();                    // runs the INSERT

        log.LogInformation("Ticket {Id} created for contact {ContactId}", ticket.Id, ticket.ContactId);

        // Tell Notifications.Api: one message for the customer, one for the support team.
        // Both go at the same time (WhenAll), so a slow service delays us once, not twice.
        // If that service is down, SendAsync only logs it. The ticket is already saved.
        await Task.WhenAll(
            notifications.SendAsync("TicketCreated", ticket.Id, ticket.Subject, ticket.ContactId,
                ticket.ContactName, ticket.Priority,
                $"Hi {ticket.ContactName}, we received your ticket \"{ticket.Subject}\". We will reply soon."),
            notifications.SendAsync("TicketCreated", ticket.Id, ticket.Subject, 0,
                "Support team", ticket.Priority,
                $"New {ticket.Priority} ticket from {ticket.ContactName}: {ticket.Subject}"));

        // WHAT: 201 Created + Location header (/api/tickets/8) + the new ticket.
        return CreatedAtAction(nameof(GetOne), new { id = ticket.Id }, ticket);
    }

    // PUT /api/tickets/7
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Agent,Admin")]   // customers cannot change status or priority
    public async Task<IActionResult> Update(int id, Ticket input)
    {
        // WHAT: load the ticket. Not found → 404.
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();

        ContactDto? contact;
        try
        {
            contact = await contacts.GetContactAsync(input.ContactId);
        }
        catch (Exception ex)
        {
            log.LogWarning("Contacts.Api is not answering: {Message}", ex.Message);
            return StatusCode(503, "Contacts service is down. Please try again later.");
        }

        if (contact is null)
            return BadRequest($"Contact {input.ContactId} does not exist.");

        var oldStatus = ticket.Status;           // remember it, to know if the status changed

        // WHAT: copy the new values onto the loaded ticket.
        ticket.Subject = input.Subject;
        ticket.Description = input.Description;
        ticket.Status = input.Status;
        ticket.Priority = input.Priority;
        ticket.ContactId = input.ContactId;
        ticket.ContactName = contact.Name;       // refresh the copy of the name
        ticket.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();             // runs the UPDATE

        // Status changed (e.g. Open -> Resolved)? Tell the customer.
        if (oldStatus != ticket.Status)
            await notifications.SendAsync("TicketStatusChanged", ticket.Id, ticket.Subject, ticket.ContactId,
                ticket.ContactName, ticket.Priority,
                $"Hi {ticket.ContactName}, your ticket \"{ticket.Subject}\" is now {ticket.Status}.");

        // WHAT: 204 No Content = done, nothing to send back.
        return NoContent();
    }

    // DELETE /api/tickets/7
    // WHY: no call to Contacts.Api here, so delete works even if it is down.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]   // only the admin may delete
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();

        // WHAT: delete the ticket's replies too (same database, so we can do it here).
        db.TicketReplies.RemoveRange(db.TicketReplies.Where(r => r.TicketId == id));
        db.Tickets.Remove(ticket);
        await db.SaveChangesAsync();             // runs the DELETEs

        return NoContent();
    }

    // GET /api/tickets/7/replies
    // WHAT: the conversation on one ticket, oldest first.
    [HttpGet("{id:int}/replies")]
    public async Task<ActionResult<List<TicketReply>>> GetReplies(int id)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null || !CanSee(ticket)) return NotFound();

        return await db.TicketReplies.Where(r => r.TicketId == id)
                                     .OrderBy(r => r.CreatedAt)
                                     .ToListAsync();
    }

    // POST /api/tickets/7/replies   body: { "message": "..." }
    // WHAT: add a reply. The author's name and role come from the TOKEN, not the body.
    public record ReplyRequest(string Message);

    [HttpPost("{id:int}/replies")]
    public async Task<ActionResult<TicketReply>> AddReply(int id, ReplyRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Message)) return BadRequest("Message is required.");

        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null || !CanSee(ticket)) return NotFound();

        var reply = new TicketReply
        {
            TicketId = id,
            AuthorName = User.Identity?.Name ?? "",                  // "name" claim
            AuthorRole = User.FindFirst("role")?.Value ?? "",
            Message = req.Message,
            CreatedAt = DateTime.UtcNow
        };

        db.TicketReplies.Add(reply);
        ticket.UpdatedAt = DateTime.UtcNow;                          // the ticket "moved"
        await db.SaveChangesAsync();

        // A staff reply goes to the customer. A customer reply goes to the support team.
        if (IsCustomer)
            await notifications.SendAsync("TicketReplied", ticket.Id, ticket.Subject, 0, "Support team",
                ticket.Priority, $"{reply.AuthorName} replied on ticket #{ticket.Id}: {reply.Message}");
        else
            await notifications.SendAsync("TicketReplied", ticket.Id, ticket.Subject, ticket.ContactId,
                ticket.ContactName, ticket.Priority,
                $"Hi {ticket.ContactName}, {reply.AuthorName} replied on your ticket #{ticket.Id}: {reply.Message}");

        return reply;
    }

    // GET /api/tickets/replies    (staff only)
    // WHAT: every reply of every ticket, in ONE call.
    // WHY:  Reports.Api needs them to count answers and measure reply time.
    //       One call is better than asking for the replies of each ticket (many calls).
    [HttpGet("replies")]
    [Authorize(Roles = "Agent,Admin")]
    public async Task<List<TicketReply>> GetAllReplies()
        => await db.TicketReplies.OrderBy(r => r.CreatedAt).ToListAsync();
}