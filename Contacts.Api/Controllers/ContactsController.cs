using Contacts.Api.Data;
using Contacts.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Api.Controllers;

// WHO MAY DO WHAT (roles come from the token made by Auth.Api):
//   GET all / search -> Agent, Admin
//   GET one          -> Agent, Admin, or a Customer reading THEIR OWN contact
//   POST (create)    -> Agent, Admin, Service (= Auth.Api at signup)
//   PUT (update)     -> Agent, Admin
//   DELETE           -> Admin only

[ApiController]
[Route("api/contacts")]
[Authorize] // WHAT: no valid token → 401 for every method in this class
public class ContactsController(ContactsDb db, ILogger<ContactsController> log) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Agent,Admin")] // customers may not list everybody
    // WHAT: "search" comes from the URL (?search=ram). It is optional (string? = may be null).
    public async Task<List<Contact>> GetAll(string? search)
    {
        // WHAT: start a query on the Contacts table. Nothing goes to SQL yet.
        // WHY:  we can add a Where only when needed, then run it once at the end.
        var query = db.Contacts.AsQueryable();

        // WHAT: only if the user typed something, filter by name, email or company.
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search)
                                  || c.Email.Contains(search)
                                  || (c.Company != null && c.Company.Contains(search))); // Company may be empty, so check null first

        // WHAT: sort by name, then ToListAsync() runs the SQL and returns the rows.
        // WHY:  "await" = wait for the database without blocking the server.
        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Contact>> GetOne(int id)
    {
        // WHAT: a Customer may only read their own contact.
        //       "contactId" is written in their token by Auth.Api at signup.
        // WHY:  Tickets.Api calls this with the customer's token when they raise a ticket.
        if (User.IsInRole("Customer") && User.FindFirst("contactId")?.Value != id.ToString())
            return Forbid(); // 403

        // WHAT: FindAsync = find a row by its primary key (Id).
        var contact = await db.Contacts.FindAsync(id);

        // WHAT: no row → 404 Not Found. Row found → 200 with the contact as JSON.
        return contact is null ? NotFound() : contact;
    }

    [HttpPost]
    [Authorize(Roles = "Agent,Admin,Service")] // Service = Auth.Api creating a contact at signup
    public async Task<ActionResult<Contact>> Create(Contact contact)
    {
        // WHAT: simple check. Missing Name or Email → 400 Bad Request.
        // WHY:  never save half-empty data.
        if (string.IsNullOrWhiteSpace(contact.Name) || string.IsNullOrWhiteSpace(contact.Email))
            return BadRequest("Name and Email are required.");

        contact.Id = 0;                      // the database gives the Id
        contact.CreatedAt = DateTime.UtcNow; // the server sets the time, not the caller

        // WHAT: Add = "plan to insert". SaveChangesAsync = run the INSERT now.
        db.Contacts.Add(contact);
        await db.SaveChangesAsync();

        // WHAT: write a log line. {Id} is filled with contact.Id.
        log.LogInformation("Contact {Id} created", contact.Id);

        // WHAT: 201 Created + a Location header (/api/contacts/6) + the new contact.
        // WHY:  REST rule: after creating, tell the caller where the new thing lives.
        return CreatedAtAction(nameof(GetOne), new { id = contact.Id }, contact);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Agent,Admin")]
    public async Task<IActionResult> Update(int id, Contact input)
    {
        // WHAT: load the row first. Not found → 404.
        var contact = await db.Contacts.FindAsync(id);
        if (contact is null) return NotFound();

        // WHAT: copy the new values onto the loaded row.
        // WHY:  EF Core notices which fields changed and writes an UPDATE for them.
        contact.Name = input.Name;
        contact.Email = input.Email;
        contact.Phone = input.Phone;
        contact.Company = input.Company;

        await db.SaveChangesAsync();

        // WHAT: 204 No Content = "done, nothing to send back".
        return NoContent();
    }

    // DELETE /api/contacts/5
    // Note: this service does NOT know about tickets. Old tickets keep their copy
    // of the contact's name. (Class question: how would Tickets.Api find out? -> an event.)
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")] // only the admin may delete
    public async Task<IActionResult> Delete(int id)
    {
        // WHAT: load the row. Not found → 404.
        var contact = await db.Contacts.FindAsync(id);
        if (contact is null) return NotFound();

        // WHAT: Remove = "plan to delete". SaveChangesAsync = run the DELETE now.
        db.Contacts.Remove(contact);
        await db.SaveChangesAsync();

        // WHAT: 204 No Content = deleted, nothing to send back.
        return NoContent();
    }
}