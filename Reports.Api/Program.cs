// FILE: Program.cs  (Reports.Api, port 5086)
// WHAT: Starts the Reports microservice.
// WHY:  NO database. Only an HTTP client to read tickets and replies from Tickets.Api.

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Reports.Api.Clients;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();                               // use the Controllers folder
builder.Services.AddOpenApi();                                   // API description for Scalar

// Lets TicketsClient read the token of the CURRENT request and pass it on to Tickets.Api.
builder.Services.AddHttpContextAccessor();                       // read the current request

// Typed HttpClient for Tickets.Api (http://localhost:5082/, in Docker http://tickets-api:8080/).
builder.Services.AddHttpClient<TicketsClient>(c =>               // client to call Tickets.Api
    c.BaseAddress = new Uri(builder.Configuration["TicketsApi:BaseUrl"]!))
    .AddStandardResilienceHandler();                             // retry, timeout, circuit breaker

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

app.MapOpenApi();
app.MapScalarApiReference();                                     // /scalar/v1

app.UseAuthentication();                                         // read the token -> who is calling?
app.UseAuthorization();                                          // check [Authorize] -> is that allowed?

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();