using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.Persistence;

public sealed class SmartHomeDbContext : DbContext
{
    public DbSet<Permit> Permits { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Company> Companies { get; set; }

    public SmartHomeDbContext(DbContextOptions options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>().HasKey(c => c.Id);
        modelBuilder.Entity<User>().HasKey(u => u.Id);

        modelBuilder.Entity<User>()
            .HasOne(u => u.OwnedCompany)
            .WithOne(c => c.Owner)
            .HasForeignKey<Company>(c => c.OwnerId);
    }
}
