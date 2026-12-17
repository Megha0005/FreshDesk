using System.Net;
using System.Net.Http.Json;

namespace Tickets.Api.Clients;

public record ContactDto(int Id, string Name, string Email);
//        (http://localhost:5081/ on this PC, http://contacts-api:8080/ in Docker).
public class ContactsClient(HttpClient http)
{
    // GET http://localhost:5081/api/contacts/5

    public async Task<ContactDto?> GetContactAsync(int id)
    {
        var response = await http.GetAsync($"api/contacts/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ContactDto>();
    }
}