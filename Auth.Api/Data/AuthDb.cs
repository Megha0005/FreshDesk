// FILE: Data/AuthDb.cs
// WHAT: EF Core DbContext for the Auth database (FreshDeskAuthDb).
// WHY:  Database per service: only Auth.Api knows the Users table.

using Auth.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Auth.Api.Data;

public class AuthDb(DbContextOptions<AuthDb> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // WHAT: no two users with the same email.
        // WHY:  the email is the login name, so it must be unique.
        model.Entity<User>().HasIndex(u => u.Email).IsUnique();
    }
}