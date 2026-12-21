// FILE: Models/Dtos.cs
// WHAT: The JSON shapes that come IN and go OUT of Auth.Api.
// WHY:  We never send the User class itself, because it has PasswordHash inside.
//       A "record" is a short class for data only.

namespace Auth.Api.Models;

// IN:  POST /api/auth/login
// A record is a short way to write a class that only holds data.
// public class LoginRequest
// {
//     public string Email { get; init; }
//     public string Password { get; init; }
// }
public record LoginRequest(string Email, string Password);

// IN:  POST /api/auth/signup (a customer makes an account)
public record SignupRequest(string Name, string Email, string Password, string? Phone, string? Company);

// IN:  POST /api/auth/users (the admin adds an Agent or Admin)
public record CreateUserRequest(string Name, string Email, string Password, string Role);

// OUT: after login or signup. The page keeps the token and shows name + role.
public record LoginResponse(string Token, string Name, string Email, string Role, int? ContactId);

// OUT: one row in the admin's user list (no password hash!).
public record UserDto(int Id, string Name, string Email, string Role, int? ContactId, DateTime CreatedAt);