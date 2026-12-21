// FILE: Program.cs  (Notifications.Api, port 5084)
// WHAT: Starts the Notifications microservice.
// WHY:  Own database (FreshDeskNotificationsDb). It never calls another service: it only RECEIVES calls.

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Notifications.Api.Data;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();                               // use the Controllers folder
builder.Services.AddOpenApi();                                   // API description for Scalar

builder.Services.AddDbContext<NotificationsDb>(o =>              // connect to SQL Server
    o.UseSqlServer(builder.Configuration.GetConnectionString("NotificationsDb")));

// ---------- Check the login token (JWT made by Auth.Api) ----------
// The SAME block is in every service and the Gateway.
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // login check uses JWT
    .AddJwtBearer(o =>                                           // rules to check a token
    {
        o.MapInboundClaims = false;                              // keep claim names short: "role", "name", "contactId"
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();                             // turns on role checks
builder.Services.AddHealthChecks();                              // adds GET /health

var app = builder.Build();

// Create the database + table (Notifications) on first run.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<NotificationsDb>().Database.EnsureCreated();
}

app.MapOpenApi();
app.MapScalarApiReference();                                     // /scalar/v1

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();