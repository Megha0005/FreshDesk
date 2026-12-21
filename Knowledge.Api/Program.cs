// FILE: Program.cs  (Knowledge.Api, port 5087)
// WHAT: Starts the Knowledge microservice (help articles).
// WHY:  Own database (FreshDeskKnowledgeDb). It never calls another service.
//       On the first run it adds a few sample articles, so the Help Center is not empty.

using System.Text;
using Knowledge.Api.Data;
using Knowledge.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenXmlPowerTools;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();                               // use the Controllers folder
builder.Services.AddOpenApi();                                   // API description for Scalar

builder.Services.AddDbContext<KnowledgeDb>(o =>                  // connect to SQL Server
    o.UseSqlServer(builder.Configuration.GetConnectionString("KnowledgeDb")));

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

// Create the database + table (Articles) on first run, and add sample articles once.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KnowledgeDb>();
    db.Database.EnsureCreated(); O.UseSqlServer(builder.Configuration.GetConnectionString("KnowledgeDb"));

    if (!db.Articles.Any())
    {
        db.Articles.AddRange(
            new Article
            {
                Category = "Account",
                Title = "How do I reset my password?",
                CreatedBy = "FreshDesk Team",
                Summary = "Get back into your account in two minutes.",
                Body = "1. Open the Login page.\n2. Click 'Forgot password'.\n3. Type your email and open the link we send you.\n4. Choose a new password (at least 6 characters) and log in again.\n\nNo email after 5 minutes? Check your spam folder, then raise a ticket."
            },
            new Article
            {
                Category = "Account",
                Title = "How do I change my email or phone number?",
                CreatedBy = "FreshDesk Team",
                Summary = "Keep your contact details up to date.",
                Body = "Your email is your login name, so an agent changes it for you.\n\nRaise a ticket with the subject 'Change my details' and write the new email or phone number. We confirm on the ticket when it is done."
            },
            new Article
            {
                Category = "Tickets",
                Title = "How do I raise a support ticket?",
                CreatedBy = "FreshDesk Team",
                Summary = "Tell us the problem and get a ticket number.",
                Body = "1. Log in and open 'My tickets'.\n2. Click '+ Raise a ticket'.\n3. Write a short subject and describe the problem. Add what you clicked and the error you saw.\n4. Pick how urgent it is and press Send.\n\nYou get a ticket number and an email when an agent replies."
            },
            new Article
            {
                Category = "Tickets",
                Title = "What do the ticket statuses mean?",
                CreatedBy = "FreshDesk Team",
                Summary = "Open, Pending, Resolved and Closed explained.",
                Body = "Open: we received it and an agent will look at it.\nPending: we are waiting for your answer.\nResolved: we think it is fixed. Reply if it is not.\nClosed: finished. Raise a new ticket if the problem comes back."
            },
            new Article
            {
                Category = "Tickets",
                Title = "How can I add a screenshot or file to my ticket?",
                CreatedBy = "FreshDesk Team",
                Summary = "Pictures and logs help us fix things faster.",
                Body = "Open your ticket and look for the 'Attachments' box.\nChoose a file (screenshot, PDF, log or text, up to 5 MB) and press Upload.\nYou and our agents can download it from the same box."
            },
            new Article
            {
                Category = "Billing",
                Title = "Where can I find my invoice?",
                CreatedBy = "FreshDesk Team",
                Summary = "Invoices are sent to your account email.",
                Body = "We email an invoice at the start of every month to the address you used at sign up.\n\nCannot find it? Raise a ticket with the subject 'Invoice' and the month you need."
            }
        );
        db.SaveChanges();
    }
}

app.MapOpenApi();
app.MapScalarApiReference();                                     // /scalar/v1

app.UseAuthentication();                                         // read the token -> who is calling?
app.UseAuthorization();                                          // check [Authorize] -> is that allowed?

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();