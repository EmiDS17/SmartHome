using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Sessions.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.Persistence.Test.Utility;

internal sealed class TestDbContext(DbContextOptions options)
    : DbContext(options)
{
    public DbSet<Company> Companies { get; set; }
    public DbSet<Device> Devices { get; set; }
    public DbSet<DeviceType> DeviceTypes { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Permit> Permits { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<RolePermit> RolePermits { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<AssociatedDevice> AssociatedDevices { get; set; }

    public DbSet<Home> Homes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        PrimaryKeyConfigs(modelBuilder);

        NavigationConfigs(modelBuilder);
    }

    private static void PrimaryKeyConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>().HasKey(c => c.Id);
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<Device>().HasKey(d => d.Id);
        modelBuilder.Entity<DeviceType>().HasKey(dt => dt.Id);
        modelBuilder.Entity<Role>().HasKey(r => r.Id);
        modelBuilder.Entity<Permit>().HasKey(p => p.Id);
        modelBuilder.Entity<Session>().HasKey(s => s.Token);
        modelBuilder.Entity<RolePermit>().HasKey(rp => new { rp.RoleId, rp.PermitId });
        modelBuilder.Entity<Home>().HasKey(h => h.Id);
        modelBuilder.Entity<AssociatedHome>().HasKey(ah => new { ah.UserId, ah.HomeId });
        modelBuilder.Entity<HomePermit>().HasKey(hp => hp.Id);
        modelBuilder.Entity<Room>().HasKey(r => new { r.Name, r.HomeId });
        modelBuilder.Entity<AssociatedDevice>().HasKey(ad => ad.HardwareId);
        modelBuilder.Entity<HomePermitAssociation>().HasKey(hpa => new { hpa.UserId, hpa.HomeId, hpa.HomePermitId });
    }

    private static void NavigationConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RolePermit>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermits)
            .HasForeignKey(rp => rp.RoleId);

        modelBuilder.Entity<RolePermit>()
            .HasOne(rp => rp.Permit)
            .WithMany()
            .HasForeignKey(rp => rp.PermitId);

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
            .HasValue<WindowSensor>("Sensor");

        modelBuilder.Entity<Session>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId);

        modelBuilder.Entity<Home>()
            .HasMany(h => h.Members)
            .WithOne()
            .HasForeignKey(m => m.HomeId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.AssociatedHomes)
            .WithOne()
            .HasForeignKey(ah => ah.UserId);

        modelBuilder.Entity<Home>()
            .HasMany(h => h.Members)
            .WithOne()
            .HasForeignKey(ah => ah.HomeId);

        modelBuilder.Entity<AssociatedHome>()
            .HasMany(ah => ah.Permits)
            .WithOne()
            .IsRequired(false);

        modelBuilder.Entity<Home>()
            .HasMany(h => h.AssociatedDevices)
            .WithOne()
            .HasForeignKey(ad => ad.HomeId);

        modelBuilder.Entity<Device>().OwnsOne(d => d.Model, model =>
        {
            model.Property(m => m.Value).HasColumnName("ModelValue");
        });

        modelBuilder.Entity<AssociatedDevice>()
            .HasOne<Device>()
            .WithMany()
            .HasForeignKey(ad => ad.DeviceId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Notifications)
            .WithOne();

        modelBuilder.Entity<Notification>()
            .HasOne(nt => nt.Home)
            .WithMany();

        modelBuilder.Entity<Notification>()
            .HasOne(nt => nt.Device)
            .WithMany();

        modelBuilder.Entity<Home>()
            .HasMany(r => r.Rooms)
            .WithOne()
            .HasForeignKey(r => r.HomeId);

        modelBuilder.Entity<HomePermitAssociation>()
            .HasOne(hpa => hpa.Permit)
            .WithMany()
            .HasForeignKey(hpa => hpa.HomePermitId);

        modelBuilder.Entity<HomePermitAssociation>()
            .HasOne(hpa => hpa.AssociatedHome)
            .WithMany(hp => hp.Permits)
            .HasForeignKey(hpa => new { hpa.UserId, hpa.HomeId });
    }
}
