using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using Tickets.Api.Models;

namespace Tickets.Api.Data
{
    public class TicketDb(DbContextOptions<TicketDb> options) : DbContext(options)
    {
        public DbSet<Ticket> Tickets => Set<Ticket>();
    }
}