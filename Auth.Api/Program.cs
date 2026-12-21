// FILE: Program.cs  (Auth.Api, port 5083)
// WHAT: Starts the Auth (identity) microservice.
// WHY:  One job: who are you, and what is your role? It gives out JWT tokens.

using System.Text;
using Auth.Api.Clients;
using Auth.Api.Data;
using Auth.Api.Models;
using Auth.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();   // use the Controllers folder
builder.Services.AddOpenApi();       // API description for Scalar

builder.Services.AddDbContext<AuthDb>(o =>   // connect to SQL Server
    o.UseSqlServer(builder.Configuration.GetConnectionString("AuthDb")));

builder.Services.AddScoped<TokenService>();   // makes the JWT tokens

// HTTP client for Contacts.Api (used at signup).
// No retry here on purpose: retrying a POST could create the same contact twice.
builder.Services.AddHttpClient<ContactsClient>(c =>   // client to call Contacts.Api
{
    c.BaseAddress = new Uri(builder.Configuration["ContactsApi:BaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(10);
});

// ---------- Check tokens (only the admin endpoints need it here) ----------
// The SAME block is in Contacts.Api, Tickets.Api and the Gateway.
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)   // login check uses JWT
    .AddJwtBearer(o =>   // rules to check a token
    {
        o.MapInboundClaims = false;   // keep claim names short: "role", "name", "sub"
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt["Issuer"],         // made by Auth.Api?
            ValidAudience = jwt["Audience"],     // made for FreshDesk?
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)), // not changed?
            NameClaimType = "name",
            RoleClaimType = "role"               // [Authorize(Roles = "Admin")] reads this claim
        };
    });

builder.Services.AddAuthorization();   // turns on role checks
builder.Services.AddHealthChecks();    // adds GET /health

var app = builder.Build();

// Create the database on first run, and add 2 demo staff users if there are none.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuthDb>();
    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        var hasher = new PasswordHasher<User>();
        var admin = new User { Name = "Admin", Email = "admin@freshdesk.com", Role = "Admin" };
        var agent = new User { Name = "Asha (Agent)", Email = "agent@freshdesk.com", Role = "Agent" };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123"); // demo passwords only
        agent.PasswordHash = hasher.HashPassword(agent, "Agent@123");
        db.Users.AddRange(admin, agent);
        db.SaveChanges();
    }
}

app.MapOpenApi();
app.MapScalarApiReference();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();