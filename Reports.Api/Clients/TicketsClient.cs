// FILE: Clients/TicketsClient.cs
// WHAT: A typed HttpClient. The ONLY place where Reports.Api talks to Tickets.Api.
// WHY:  Reports owns no data. It asks Tickets.Api for tickets and replies, then does the maths.
// LINKS: registered in Program.cs -> AddHttpClient<TicketsClient>(...)

namespace Reports.Api.Clients;

// Only the fields Reports.Api needs. NOT the classes of the other service.
public record TicketDto(int Id, string Subject, string Status, string Priority, DateTime CreatedAt);
public record ReplyDto(int Id, int TicketId, string AuthorName, string AuthorRole, DateTime CreatedAt);

public class TicketsClient(HttpClient http, IHttpContextAccessor ctx)
{
    // GET http://localhost:5082/api/tickets           (all tickets: the caller is staff)
    public Task<List<TicketDto>> GetTicketsAsync() => GetAsync<TicketDto>("api/tickets");

    // GET http://localhost:5082/api/tickets/replies   (all replies in one call)
    public Task<List<ReplyDto>> GetRepliesAsync() => GetAsync<ReplyDto>("api/tickets/replies");

    private async Task<List<T>> GetAsync<T>(string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);

        // Pass the caller's token on. Tickets.Api only gives ALL tickets to staff.
        var auth = ctx.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(auth))
            request.Headers.TryAddWithoutValidation("Authorization", auth);

        var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<T>>() ?? [];
    }
}