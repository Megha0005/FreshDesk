// FILE: Controllers/AttachmentsController.cs
// WHAT: Upload a file to a ticket, list the files of a ticket, download one, delete one.
// WHY:  Shows file upload (multipart form) and "files live outside the database".
//       Who may touch a file = who may see its ticket. Tickets.Api decides that (TicketsClient).
//
//   GET    /api/attachments?ticketId=7        -> list the files of a ticket
//   POST   /api/attachments                   -> upload (form fields: ticketId + file, max 5 MB)
//   GET    /api/attachments/3/download        -> the file itself
//   DELETE /api/attachments/3                 -> the uploader, or an Agent/Admin

using Attachments.Api.Clients;
using Attachments.Api.Data;
using Attachments.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Attachments.Api.Controllers;

[ApiController]
[Route("api/attachments")]
[Authorize]   // no valid token → 401
public class AttachmentsController(
    AttachmentsDb db,
    TicketsClient tickets,
    IConfiguration config,
    IWebHostEnvironment env,
    ILogger<AttachmentsController> log) : ControllerBase
{
    private const long MaxBytes = 5 * 1024 * 1024;   // 5 MB per file

    // Only harmless file types. (Never allow .exe, .bat ... : people would download them.)
    private static readonly string[] Allowed = [".png", ".jpg", ".jpeg", ".gif", ".pdf", ".txt", ".log", ".docx"];

    // The folder on disk. Relative path = inside the project folder; absolute path (Docker) = as given.
    private string Folder => Path.GetFullPath(Path.Combine(env.ContentRootPath, config["Storage:Path"] ?? "Uploads"));

    // Asks Tickets.Api. Returns an error answer (404 / 503) or null when all is fine.
    private async Task<ActionResult?> CheckTicketAsync(int ticketId)
    {
        try
        {
            return await tickets.CanAccessAsync(ticketId) ? null : NotFound();
        }
        catch (Exception ex)
        {
            log.LogWarning("Tickets.Api is not answering: {Message}", ex.Message);
            return StatusCode(503, "Tickets service is down. Please try again later.");
        }
    }

    // GET /api/attachments?ticketId=7
    [HttpGet]
    public async Task<ActionResult<List<Attachment>>> GetForTicket(int ticketId)
    {
        var error = await CheckTicketAsync(ticketId);
        if (error is not null) return error;

        return await db.Attachments.Where(a => a.TicketId == ticketId)
                                   .OrderBy(a => a.UploadedAt).ToListAsync();
    }

    // POST /api/attachments    (multipart/form-data)
    [HttpPost]
    [RequestSizeLimit(6 * 1024 * 1024)]   // refuse huge requests early
    public async Task<ActionResult<Attachment>> Upload([FromForm] int ticketId, IFormFile file)
    {
        if (file is null || file.Length == 0) return BadRequest("Choose a file.");
        if (file.Length > MaxBytes) return BadRequest("The file is bigger than 5 MB.");

        var fileName = Path.GetFileName(file.FileName);          // drop any folder part (safety)
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (!Allowed.Contains(ext))
            return BadRequest($"File type {ext} is not allowed. Allowed: {string.Join(" ", Allowed)}");

        var error = await CheckTicketAsync(ticketId);
        if (error is not null) return error;

        // Save under a random name, so two files called "error.png" never overwrite each other.
        Directory.CreateDirectory(Folder);
        var storedName = Guid.NewGuid().ToString("N") + ext;
        using (var stream = System.IO.File.Create(Path.Combine(Folder, storedName)))
            await file.CopyToAsync(stream);

        var attachment = new Attachment
        {
            TicketId = ticketId,
            FileName = fileName,
            StoredName = storedName,
            ContentType = file.ContentType,
            Size = file.Length,
            UploadedBy = User.Identity?.Name ?? "",              // from the token
            UploadedByRole = User.FindFirst("role")?.Value ?? "",
            UploadedAt = DateTime.UtcNow
        };

        db.Attachments.Add(attachment);
        await db.SaveChangesAsync();

        return attachment;
    }

    // GET /api/attachments/3/download
    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id)
    {
        var attachment = await db.Attachments.FindAsync(id);
        if (attachment is null) return NotFound();

        var error = await CheckTicketAsync(attachment.TicketId);
        if (error is not null) return error;

        var path = Path.Combine(Folder, attachment.StoredName);
        if (!System.IO.File.Exists(path)) return NotFound();

        return PhysicalFile(path, attachment.ContentType, attachment.FileName);
    }

    // DELETE /api/attachments/3
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var attachment = await db.Attachments.FindAsync(id);
        if (attachment is null) return NotFound();

        var error = await CheckTicketAsync(attachment.TicketId);
        if (error is not null) return error;

        // The uploader may delete their own file. Staff may delete any.
        var isStaff = User.IsInRole("Agent") || User.IsInRole("Admin");
        if (!isStaff && attachment.UploadedBy != User.Identity?.Name) return Forbid();

        var path = Path.Combine(Folder, attachment.StoredName);
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

        db.Attachments.Remove(attachment);
        await db.SaveChangesAsync();

        return NoContent();
    }
}