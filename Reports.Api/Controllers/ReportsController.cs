// FILE: Controllers/ReportsController.cs
// WHAT: One operation: a summary of the helpdesk for the admin and the agents.
// WHY:  A service that READS FROM OTHER SERVICES. It has no database. It calls Tickets.Api
//       (tickets + replies), then counts and averages in memory.
//       If Tickets.Api is down, reports cannot work: we answer 503 with a clear text.
//
//   GET /api/reports/summary   -> Agent, Admin

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reports.Api.Clients;

namespace Reports.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Agent,Admin")]   // customers get 403
public class ReportsController(TicketsClient tickets, ILogger<ReportsController> log) : ControllerBase
{
    // The answer. Records = small data-only classes, perfect for JSON answers.
    public record Count(string Name, int Value);                    // e.g. ("Open", 5)
    public record AgentStat(string Name, int Replies, int Tickets); // replies written, tickets touched
    public record DayStat(string Day, int Created);                 // tickets created that day
    public record Summary(int Total, int Open, int Unanswered, double AvgFirstReplyMinutes,
                          List<Count> ByStatus, List<Count> ByPriority,
                          List<AgentStat> Agents, List<DayStat> Last7Days);

    // GET /api/reports/summary
    [HttpGet("summary")]
    public async Task<ActionResult<Summary>> GetSummary()
    {
        List<TicketDto> allTickets;
        List<ReplyDto> allReplies;
        try
        {
            // Two calls to Tickets.Api, at the same time.
            var ticketsTask = tickets.GetTicketsAsync();
            var repliesTask = tickets.GetRepliesAsync();
            allTickets = await ticketsTask;
            allReplies = await repliesTask;
        }
        catch (Exception ex)
        {
            log.LogWarning("Tickets.Api is not answering: {Message}", ex.Message);
            return StatusCode(503, "Tickets service is down. Reports need it. Please try again later.");
        }

        // Only the replies written by staff count as "we answered".
        var staffReplies = allReplies.Where(r => r.AuthorRole != "Customer").ToList();

        // First staff reply of every ticket → how long did the customer wait?
        var waits = allTickets
            .Select(t => (ticket: t, first: staffReplies.Where(r => r.TicketId == t.Id)
                                                        .OrderBy(r => r.CreatedAt).FirstOrDefault()))
            .Where(x => x.first is not null)
            .Select(x => (x.first!.CreatedAt - x.ticket.CreatedAt).TotalMinutes)
            .ToList();

        var answeredIds = staffReplies.Select(r => r.TicketId).ToHashSet();
        var today = DateTime.UtcNow.Date;

        return new Summary(
            Total: allTickets.Count,
            Open: allTickets.Count(t => t.Status == "Open"),
            Unanswered: allTickets.Count(t => !answeredIds.Contains(t.Id)),
            AvgFirstReplyMinutes: waits.Count == 0 ? 0 : Math.Round(waits.Average(), 1),

            // Fixed lists, so a status with 0 tickets still shows in the chart.
            ByStatus: new[] { "Open", "Pending", "Resolved", "Closed" }
                .Select(s => new Count(s, allTickets.Count(t => t.Status == s))).ToList(),
            ByPriority: new[] { "Low", "Medium", "High", "Urgent" }
                .Select(p => new Count(p, allTickets.Count(t => t.Priority == p))).ToList(),

            // Per staff member: how many replies, on how many different tickets.
            Agents: staffReplies.GroupBy(r => r.AuthorName)
                .Select(g => new AgentStat(g.Key, g.Count(), g.Select(r => r.TicketId).Distinct().Count()))
                .OrderByDescending(a => a.Replies).ToList(),

            // Tickets created per day, oldest first.
            Last7Days: Enumerable.Range(0, 7).Select(i => today.AddDays(i - 6))
                .Select(d => new DayStat(d.ToString("yyyy-MM-dd"),
                                         allTickets.Count(t => t.CreatedAt.Date == d))).ToList());
    }
}