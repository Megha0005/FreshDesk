// FILE: Models/Article.cs
// WHAT: One help article (a "how do I...?" answer) that customers can read before raising a ticket.
// WHY:  Own table in FreshDeskKnowledgeDb. Reading is much more common than writing,
//       so the Views counter shows which answers people need most.

namespace Knowledge.Api.Models;

public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "General";   // Account, Tickets, Billing, General ...
    public string Summary { get; set; } = "";           // one line shown in the list
    public string Body { get; set; } = "";              // the full answer
    public int Views { get; set; }
    public string CreatedBy { get; set; } = "";         // name of the staff member
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}