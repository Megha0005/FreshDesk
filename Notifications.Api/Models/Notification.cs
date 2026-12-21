// FILE: Models/Notification.cs
// WHAT: One message we "sent" (an email or an SMS) about a ticket.
// WHY:  A real service would call an email/SMS provider (SendGrid, Twilio...).
//       In class we only SAVE the message, so students can read it on the Notifications page.
//       ContactId points to a contact in Contacts.Api (no foreign key: other service, other database).

namespace Notifications.Api.Models;

public class Notification
{
    public int Id { get; set; }
    public string Event { get; set; } = "";        // TicketCreated, TicketReplied, TicketStatusChanged
    public int TicketId { get; set; }
    public int ContactId { get; set; }             // who gets it. 0 = the support team (staff)
    public string To { get; set; } = "";           // name shown on the screen
    public string Channel { get; set; } = "Email"; // Email, or SMS for Urgent tickets
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}