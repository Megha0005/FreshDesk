// FILE: Services/TokenService.cs
// WHAT: Makes JWT tokens.
// WHY:  After a good login we give the user a signed token. Every other service
//       (gateway, Contacts.Api, Tickets.Api) can CHECK it with the same secret key,
//       without calling Auth.Api again.
// LINKS: settings in appsettings.json -> "Jwt" (Key, Issuer, Audience).
//        The SAME three values are in every service's appsettings.json.

using System.Security.Claims;
using System.Text;
using Auth.Api.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Api.Services;

// A JWT has 3 parts separated by dots: header.payload.signature. The payload is only Base64,
// so anyone can read it (try https://jwt.io). Nobody can change it without the key, because
// then the signature no longer matches. So: never put a password inside a token.
public class TokenService(IConfiguration config)
{
    // WHAT: a token for a person who logged in.
    // The "claims" are facts about the user, written inside the token:
    //   sub = user id, name, email, role, contactId (customers only)
    public string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("name", user.Name),
            new("email", user.Email),
            new("role", user.Role)
        };

        if (user.ContactId is not null)
            claims.Add(new("contactId", user.ContactId.Value.ToString()));

        return Create(claims, TimeSpan.FromHours(1));   // 1 hour, then the user must log in again
    }

    // WHAT: a token for Auth.Api ITSELF, when it calls Contacts.Api at signup.
    // WHY:  service-to-service calls must be checked too. Role "Service" is
    //       allowed to create contacts, nothing else.
    public string CreateServiceToken()
    {
        var claims = new List<Claim>
        {
            new("sub", "auth-api"),
            new("name", "Auth.Api"),
            new("role", "Service")
        };

        return Create(claims, TimeSpan.FromMinutes(1));
    }

    private string Create(List<Claim> claims, TimeSpan lifetime)
    {
        var jwt = config.GetSection("Jwt");

        // WHAT: the secret key signs the token. If anyone changes one letter of the
        //       token, the signature no longer matches and every service rejects it.
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = jwt["Issuer"],                    // who made it: "FreshDesk.Auth"
            Audience = jwt["Audience"],                // who it is for: "FreshDesk"
            Expires = DateTime.UtcNow.Add(lifetime),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}