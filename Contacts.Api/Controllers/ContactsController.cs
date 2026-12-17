using Microsoft.AspNetCore.Mvc;
using Contacts.Api.Data;
using Contacts.Api.Models;
using Microsoft.EntityFrameworkCore;
[ApiController]
[Route("api/[controller]")]


public class ContactsController(ContactsDb db, ILogger<ContactsController> logger) : ControllerBase
{

    [HttpGet]
    public async Task<List<Contact>> GetAll(String? search)
    {
        var query = db.Contacts.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.name.Contains(search) || c.email.Contains(search) || (c.company != null && c.company.Contains(search)));
        }

        return await query.OrderBy(c => c.name).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Contact>> GetOne(int id)
    {
        var contact = await db.Contacts.FindAsync(id);

        return contact is null ? NotFound() : contact;
    }

    [HttpPost]
    public async Task<ActionResult<Contact>> Create(Contact contact)
    {
        if (string.IsNullOrWhiteSpace(contact.name) || string.IsNullOrWhiteSpace(contact.email))
        {
            return BadRequest("Name and Email are required.");
        }
        contact.id = 0;
        contact.createdAt = DateTime.UtcNow;
        db.Contacts.Add(contact);
        await db.SaveChangesAsync();
        logger.LogInformation("Contact {Id} created", contact.id);
        return CreatedAtAction(nameof(GetOne), new { id = contact.id }, contact);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Contact>> Update(int id, Contact input)
    {
        var contact = await db.Contacts.FindAsync(id);
        if (contact is null)
        {
            return NotFound();
        }

        contact.name = input.name;
        contact.email = input.email;
        contact.phone = input.phone;
        contact.company = input.company;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var contact = await db.Contacts.FindAsync(id);
        if (contact is null)
        {
            return NotFound();
        }
        db.Contacts.Remove(contact);
        await db.SaveChangesAsync();
        return NoContent();
    }

}
