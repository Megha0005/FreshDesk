using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Tickets.Api.Clients;
using Tickets.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<TicketDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Tickets.Db")));

builder.Services.AddHttpClient<ContactsClient>(client =>
{
    var baseUrl = builder.Configuration["Contacts.Api:BaseUrl"]
        ?? throw new InvalidOperationException("Contacts.Api:BaseUrl is missing from appsettings.json.");
    client.BaseAddress = new Uri(baseUrl);
})
.AddStandardResilienceHandler();

builder.Services.AddHealthChecks();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<TicketDb>().Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
