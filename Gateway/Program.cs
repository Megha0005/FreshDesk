// FILE: Program.cs  (Gateway, port 5080)
// WHAT: 1) Checks the login token.  2) Forwards /api/... to the right service.
//       (The website is the Angular app, freshdesk-ui. The gateway serves no pages.)
// WHY:  One front door. Bad or missing tokens are stopped HERE, before any service.
// LINKS: routes and which ones need a token -> appsettings.json "ReverseProxy".

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Read routes and clusters from appsettings.json (section "ReverseProxy").
builder.Services.AddReverseProxy()                                        // turns on YARP (the gateway)
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));    // routes from appsettings.json

// ---------- Check the login token (JWT made by Auth.Api) ----------
// The gateway only checks "is this a real, unexpired FreshDesk token?".
// WHICH role may do WHAT is decided by each service ([Authorize(Roles = ...)]).
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // login check uses JWT
    .AddJwtBearer(o =>                                                     // rules to check a token
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();                                       // turns on "token required" routes

var app = builder.Build();

app.UseAuthentication(); // read the token -> who is calling?
app.UseAuthorization();  // routes with "default" policy -> no valid token = 401
app.MapReverseProxy();   // /api/auth, contacts, tickets, notifications, attachments, reports, articles -> the 7 services

app.Run();