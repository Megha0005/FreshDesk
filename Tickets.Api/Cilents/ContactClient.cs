// FILE: Clients/ContactsClient.cs
// WHAT: A typed HttpClient. The ONLY place where Tickets.Api talks to Contacts.Api.
// WHY:  Services talk over the network (HTTP + JSON), never through the other's database.
//       IHttpClientFactory creates the HttpClient for us (BaseAddress, resilience).
// LINKS: registered in Program.cs -> AddHttpClient<ContactsClient>(...)

namespace Tickets.Api.Clients;

// Only the fields Tickets.Api needs. It is NOT the Contact class of the other service.
public record ContactDto(int Id, string Name, string Email);

// WHAT: (HttpClient http) is given by .NET, already set to Contacts.Api's address in Program.cs
//       (http://localhost:5081/ on this PC, http://contacts-api:8080/ in Docker).
// WHAT: (IHttpContextAccessor ctx) = access to the request that is running right now.
public class ContactsClient(HttpClient http, IHttpContextAccessor ctx)
{
    // GET http://localhost:5081/api/contacts/5
    // Returns null when the contact does not exist (404).
    // Throws when Contacts.Api is down (the controller turns that into 503).
    public async Task<ContactDto?> GetContactAsync(int id)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"api/contacts/{id}");

        // WHAT: pass the caller's token on to Contacts.Api ("token forwarding").
        // WHY:  Contacts.Api checks the token too. An agent may read any contact,
        //       a customer only their own, so Contacts.Api must know who is asking.
        var auth = ctx.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(auth))
            request.Headers.TryAddWithoutValidation("Authorization", auth);

        // WHAT: send the GET request and wait for the answer.
        var response = await http.SendAsync(request);

        // WHAT: 404 = no such contact → return null (not an error for us).
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        // WHAT: any other error code (500 ...) → throw. The controller catches it.
        response.EnsureSuccessStatusCode();

        // WHAT: turn the JSON answer into a ContactDto object.
        return await response.Content.ReadFromJsonAsync<ContactDto>();
    }
}