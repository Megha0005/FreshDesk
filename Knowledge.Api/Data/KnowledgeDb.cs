// FILE: Data/KnowledgeDb.cs
// WHAT: EF Core DbContext for the Knowledge database (one table: Articles).

using Knowledge.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Knowledge.Api.Data;

public class KnowledgeDb(DbContextOptions<KnowledgeDb> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
}