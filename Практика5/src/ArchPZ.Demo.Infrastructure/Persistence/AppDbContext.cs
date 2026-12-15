using Microsoft.EntityFrameworkCore;

namespace ArchPZ.Demo.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public DbSet<OrderRecord> Orders => Set<OrderRecord>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
