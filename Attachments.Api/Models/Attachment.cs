// FILE: Models/Attachment.cs
// WHAT: The INFO about one uploaded file (name, size, who, when). The file itself is on disk.
// WHY:  Databases are bad at big files. We keep the file in a folder (or later: cloud storage)
//       and only the small info row in SQL Server.
//       TicketId points to a ticket in Tickets.Api (no foreign key: other service, other database).

using System.Text.Json.Serialization;

namespace Attachments.Api.Models;

public class Attachment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string FileName { get; set; } = "";        // the name the user saw, e.g. error.png

    [JsonIgnore]                                      // our private name on disk: never sent to the browser
    public string StoredName { get; set; } = "";

    public string ContentType { get; set; } = "";
    public long Size { get; set; }                    // bytes
    public string UploadedBy { get; set; } = "";      // name from the token
    public string UploadedByRole { get; set; } = "";
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}