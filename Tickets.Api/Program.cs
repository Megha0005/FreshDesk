// FILE: Program.cs  (Tickets.Api, port 5082)
// WHAT: Starts the Tickets microservice.
// WHY:  Own database (FreshDeskTicketsDb) + an HTTP client to call Contacts.Api.

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Tickets.Api.Clients;
using Tickets.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();   // use the Controllers folder
builder.Services.AddOpenApi();       // API description for Scalar

builder.Services.AddDbContext<TicketsDb>(o =>   // connect to SQL Server
    o.UseSqlServer(builder.Configuration.GetConnectionString("TicketsDb")));

// WHAT: lets ContactsClient read the token of the CURRENT request,
//       so it can pass the same token on to Contacts.Api.
builder.Services.AddHttpContextAccessor();   // read the current request

// Typed HttpClient for Contacts.Api.
// BaseUrl: http://localhost:5081/ on this PC, http://contacts-api:8080/ in Docker
// (env var ContactsApi__BaseUrl). The code never changes, only the setting.
builder.Services.AddHttpClient<ContactsClient>(c =>   // client to call Contacts.Api
        c.BaseAddress = new Uri(builder.Configuration["ContactsApi:BaseUrl"]!))
    // One line = timeout + retry with backoff + circuit breaker.
    .AddStandardResilienceHandler();   // retry, timeout, circuit breaker

// Typed HttpClient for Notifications.Api (http://localhost:5084/, in Docker http://notifications-api:8080/).
// No retry / circuit breaker here on purpose: a short 2 second timeout, and a failure is only logged.
builder.Services.AddHttpClient<NotificationsClient>(c =>   // client to call Notifications.Api
{
    c.BaseAddress = new Uri(builder.Configuration["NotificationsApi:BaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(2);
});

// ---------- Check the login token (JWT made by Auth.Api) ----------
// The SAME block is in Contacts.Api, Auth.Api and the Gateway.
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
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();   // turns on role checks
builder.Services.AddHealthChecks();    // adds GET /health

var app = builder.Build();

// Create the database + tables (Tickets, TicketReplies) on first run.
// Note: EnsureCreated only works on a NEW database; it never adds tables to an existing one.
// If you change the models later, delete the database once (or use migrations in real projects).
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<TicketsDb>().Database.EnsureCreated();
}

app.MapOpenApi();
app.MapScalarApiReference();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
