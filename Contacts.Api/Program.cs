// FILE: Program.cs  (Contacts.Api, port 5081)
// WHAT: Starts the Contacts microservice.
// WHY:  A small, normal ASP.NET Core API. "Micro" = one business job (contacts),
//       its own database, its own port, deployed alone.

using System.Text;
using Contacts.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();   // use the Controllers folder
builder.Services.AddOpenApi();       // API description for Scalar

// Own database. The connection string comes from appsettings.json,
// or from an environment variable when running in Docker (ConnectionStrings__ContactsDb).
builder.Services.AddDbContext<ContactsDb>(o =>   // connect to SQL Server
    o.UseSqlServer(builder.Configuration.GetConnectionString("ContactsDb")));

// ---------- Check the login token (JWT made by Auth.Api) ----------
// WHY: the gateway checks the token too, but every service checks it AGAIN
//      ("defense in depth"): never trust a call just because it came from inside.
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)   // login check uses JWT
    .AddJwtBearer(o =>   // rules to check a token
    {
        o.MapInboundClaims = false;   // keep claim names short: "role", "name", "contactId"
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            NameClaimType = "name",
            RoleClaimType = "role"   // [Authorize(Roles = "...")] reads this claim
        };
    });

builder.Services.AddAuthorization();   // turns on role checks

// Health check: GET /health answers "Healthy". Docker and load balancers use it.
builder.Services.AddHealthChecks();    // adds GET /health

var app = builder.Build();

// Create the database + table on first run (no migrations, to keep the demo short).
// In a real project use migrations (Add-Migration / Update-Database).
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ContactsDb>().Database.EnsureCreated();
}

app.MapOpenApi();
app.MapScalarApiReference();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();