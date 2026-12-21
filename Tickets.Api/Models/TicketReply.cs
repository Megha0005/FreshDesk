// FILE: Models/TicketReply.cs
// WHAT: One message in a ticket's conversation ("Please try resetting again").
// WHY:  Customers and agents talk on a ticket. Replies belong to Tickets.Api,
//       so they live in the SAME database as tickets (FreshDeskTicketsDb).

namespace Tickets.Api.Models;

public class TicketReply
{
    public int Id { get; set; }
    public int TicketId { get; set; }                   // which ticket (same database, so a normal link)
    public string AuthorName { get; set; } = "";        // copied from the token: "name"
    public string AuthorRole { get; set; } = "";        // Customer / Agent / Admin (shown as a label)
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}