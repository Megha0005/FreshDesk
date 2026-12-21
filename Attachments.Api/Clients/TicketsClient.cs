// FILE: Clients/TicketsClient.cs
// WHAT: A typed HttpClient. The ONLY place where Attachments.Api talks to Tickets.Api.
// WHY:  Attachments.Api does not know who owns which ticket. So before it lists, uploads or
//       downloads a file it ASKS Tickets.Api: "may this person see ticket 7?".
//       It passes the caller's token on, and Tickets.Api answers 404 for someone else's ticket.
// LINKS: registered in Program.cs -> AddHttpClient<TicketsClient>(...)

namespace Attachments.Api.Clients;

public class TicketsClient(HttpClient http, IHttpContextAccessor ctx)
{
    // GET http://localhost:5082/api/tickets/7
    // true  = the caller may see the ticket.
    // false = no such ticket, or it is not theirs (404).
    // Throws when Tickets.Api is down (the controller turns that into 503).
    public async Task<bool> CanAccessAsync(int ticketId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"api/tickets/{ticketId}");
        var auth = ctx.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(auth))
            request.Headers.TryAddWithoutValidation("Authorization", auth);

        var response = await http.SendAsync(request);
        if (response.StatusCode is System.Net.HttpStatusCode.NotFound
                                or System.Net.HttpStatusCode.Forbidden
                                or System.Net.HttpStatusCode.Unauthorized)
            return false;

        response.EnsureSuccessStatusCode();   // any other error → throw
        return true;
    }
}