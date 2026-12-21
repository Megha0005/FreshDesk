// FILE: Models/Ticket.cs
// WHAT: One support ticket ("My login is not working").
// WHY:  Only Tickets.Api owns tickets.
//       ContactId points to a contact in ANOTHER service, so there is NO foreign key
//       and NO JOIN. We keep a COPY of the contact's name (ContactName) so the
//       ticket list still shows names even when Contacts.Api is down.

namespace Tickets.Api.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Subject { get; set; } = "";
    public string? Description { get; set; }
    public string Status { get; set; } = "Open";         // Open, Pending, Resolved, Closed
    public string Priority { get; set; } = "Medium";     // Low, Medium, High, Urgent
    public int ContactId { get; set; }                   // id in Contacts.Api (not a FK)
    public string ContactName { get; set; } = "";        // copy, filled from Contacts.Api
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}