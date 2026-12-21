// FILE: Data/NotificationsDb.cs
// WHAT: EF Core DbContext for the Notifications database (one table: Notifications).

using Microsoft.EntityFrameworkCore;
using Notifications.Api.Models;

namespace Notifications.Api.Data;

public class NotificationsDb(DbContextOptions<NotificationsDb> options) : DbContext(options)
{
    public DbSet<Notification> Notifications => Set<Notification>();
}
