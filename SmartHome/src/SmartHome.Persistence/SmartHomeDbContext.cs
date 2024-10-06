using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Sessions;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.Persistence;

public sealed class SmartHomeDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Permit> Permits { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<DeviceType> DeviceTypes { get; set; }
    public DbSet<Device> Devices { get; set; }
    public DbSet<Session> Sessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>().HasKey(c => c.Id);
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<Device>().HasKey(d => d.Id);
        modelBuilder.Entity<DeviceType>().HasKey(dt => dt.Id);
        modelBuilder.Entity<Role>().HasKey(r => r.Id);
        modelBuilder.Entity<Permit>().HasKey(p => p.Id);
        modelBuilder.Entity<Session>().HasKey(s => s.Token);

        modelBuilder.Entity<Role>()
            .HasMany(r => r.Permits)
            .WithOne();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany()
            .HasForeignKey(u => u.RoleId);

        modelBuilder.Entity<User>()
            .HasOne(u => u.OwnedCompany)
            .WithOne(c => c.Owner)
            .HasForeignKey<Company>(c => c.OwnerId);

        modelBuilder.Entity<Company>()
            .HasMany(c => c.Devices)
            .WithOne(d => d.Company)
            .HasForeignKey(d => d.CompanyId);

        modelBuilder.Entity<Device>()
            .HasOne(d => d.Type)
            .WithMany()
            .HasForeignKey(d => d.TypeId);

        modelBuilder.Entity<Device>()
            .HasDiscriminator<string>("DeviceType")
            .HasValue<Camera>("Camera")
            .HasValue<Sensor>("Sensor");

        modelBuilder.Entity<Session>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId);
    }
}
