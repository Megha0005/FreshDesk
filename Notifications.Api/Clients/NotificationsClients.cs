// FILE: Clients/NotificationsClient.cs
// WHAT: A typed HttpClient. The ONLY place where Tickets.Api talks to Notifications.Api.
// WHY:  "Fire and forget": a notification is nice to have, a ticket is must have.
//       So if Notifications.Api is down we only LOG it. The ticket is still saved.
//       (Compare with ContactsClient: there a failure returns 503, because a ticket needs a contact.)
// LINKS: registered in Program.cs -> AddHttpClient<NotificationsClient>(...)
//        called by TicketsController after a ticket is created, replied to, or its status changes.

namespace Tickets.Api.Clients;

public class NotificationsClient(HttpClient http, IHttpContextAccessor ctx, ILogger<NotificationsClient> log)
{
    // POST http://localhost:5084/api/notifications
    // contactId 0 = the support team (staff), otherwise the customer's contact id.
    public async Task SendAsync(string eventName, int ticketId, string ticketSubject,
                                int contactId, string to, string priority, string message)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "api/notifications")
            {
                Content = JsonContent.Create(new
                {
                    @event = eventName,
                    ticketId,
                    ticketSubject,
                    contactId,
                    to,
                    priority,
                    message
                })
            };

            // Pass the caller's token on (Notifications.Api checks tokens too).
            var auth = ctx.HttpContext?.Request.Headers.Authorization.ToString();
            if (!string.IsNullOrEmpty(auth))
                request.Headers.TryAddWithoutValidation("Authorization", auth);

            var response = await http.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)   // down, slow, or an error: never break the ticket because of it
        {
            log.LogWarning("Notification not sent (Notifications.Api): {Message}", ex.Message);
        }
    }
}