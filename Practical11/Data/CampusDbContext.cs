using Microsoft.EntityFrameworkCore;
using Practical11.Models;

namespace Practical11.Data;

public class CampusDbContext : DbContext
{
    public CampusDbContext(DbContextOptions<CampusDbContext> options) : base(options) { }

    public DbSet<CampusServiceRequest> CampusServiceRequests { get; set; }
}
