// FILE: Data/AttachmentsDb.cs
// WHAT: EF Core DbContext for the Attachments database (one table: Attachments).

using Attachments.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Attachments.Api.Data;

public class AttachmentsDb(DbContextOptions<AttachmentsDb> options) : DbContext(options)
{
    public DbSet<Attachment> Attachments => Set<Attachment>();
}