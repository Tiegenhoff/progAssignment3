using Microsoft.EntityFrameworkCore;
using progassignment3.Models;
namespace progassignment3.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.NormalizedEmail).IsUnique();
    }
}
