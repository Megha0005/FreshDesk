// FILE: Clients/ContactsClient.cs
// WHAT: Auth.Api calls Contacts.Api to create a contact when a customer signs up.
// WHY:  The customer's details (name, email, phone, company) belong to Contacts.Api.
//       Auth.Api only keeps the login part and remembers the new ContactId.
// LINKS: registered in Program.cs -> AddHttpClient<ContactsClient>(...)

using System.Net.Http.Headers;
using Auth.Api.Services;

namespace Auth.Api.Clients;

public class ContactsClient(HttpClient http, TokenService tokens)
{
    // The answer from Contacts.Api. We only need the new id.
    private record CreatedContact(int Id);

    // POST http://localhost:5081/api/contacts  -> returns the new contact id.
    // Throws if Contacts.Api is down (the controller turns that into 503).
    public async Task<int> CreateContactAsync(string name, string email, string? phone, string? company)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/contacts")
        {
            Content = JsonContent.Create(new { name, email, phone, company })
        };

        // WHAT: show Contacts.Api a "Service" token: "I am Auth.Api, I may create contacts".
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.CreateServiceToken());

        var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<CreatedContact>();
        return created!.Id;
    }
}