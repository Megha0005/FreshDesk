// FILE: Models/User.cs
// WHAT: One person who can log in: a Customer, an Agent or an Admin.
// WHY:  Users and passwords live ONLY in Auth.Api (its own database).
//       The other services never see passwords; they only read the token.

namespace Auth.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";

    // WHAT: never the real password, only a HASH (a one-way scrambled form).
    // WHY:  if the database leaks, nobody can read the passwords.
    public string PasswordHash { get; set; } = "";

    // WHAT: "Customer", "Agent" or "Admin". Goes into the token.
    public string Role { get; set; } = "Customer";

    // WHAT: only for customers: their contact id in Contacts.Api (not a foreign key,
    //       it is another service's database). Goes into the token as "contactId".
    public int? ContactId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
