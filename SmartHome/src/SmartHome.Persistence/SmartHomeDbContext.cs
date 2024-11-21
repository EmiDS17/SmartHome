using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;
using SmartHome.BusinessLogic.Devices.Entities;
using SmartHome.BusinessLogic.Homes.Entities;
using SmartHome.BusinessLogic.Sessions.Entities;
using SmartHome.BusinessLogic.Users.Entities;

namespace SmartHome.Persistence;

[ExcludeFromCodeCoverage]
public sealed class SmartHomeDbContext : DbContext
{
    public DbSet<Permit> Permits { get; init; }
    public DbSet<Role> Roles { get; init; }
    public DbSet<User> Users { get; init; }
    public DbSet<Company> Companies { get; init; }
    public DbSet<DeviceType> DeviceTypes { get; init; }
    public DbSet<Device> Devices { get; init; }
    public DbSet<Session> Sessions { get; init; }
    public DbSet<Home> Homes { get; init; }
    public DbSet<AssociatedHome> AssociatedHomes { get; init; }
    public DbSet<Notification> Notifications { get; init; }
    public DbSet<Room> Rooms { get; init; }
    public DbSet<HomePermit> HomePermits { get; init; }
    public DbSet<AssociatedDevice> AssociatedDevices { get; init; }

    public SmartHomeDbContext(DbContextOptions<SmartHomeDbContext> options)
        : base(options)
    {
        Database.Migrate();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        TableConfigs(modelBuilder);

        PrimaryKeyConfigs(modelBuilder);

        NavigationConfigs(modelBuilder);

        RoleAndPermitSeedData(modelBuilder);

        HomePermitSeedData(modelBuilder);

        DeviceTypeSeedData(modelBuilder);
    }

    private static void TableConfigs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Permit>().ToTable("Permits");
        modelBuilder.Entity<Role>().ToTable("Roles");
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Company>().ToTable("Companies");
        modelBuilder.Entity<DeviceType>().ToTable("DeviceTypes");
        modelBuilder.Entity<Device>().ToTable("Devices");
        modelBuilder.Entity<Session>().ToTable("Sessions");
        modelBuilder.Entity<Home>().ToTable("Homes");
        modelBuilder.Entity<AssociatedHome>().ToTable("AssociatedHomes");
        modelBuilder.Entity<HomePermit>().ToTable("HomePermits");
        modelBuilder.Entity<Notification>().ToTable("Notifications");
        modelBuilder.Entity<Room>().ToTable("Rooms");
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
        modelBuilder.Entity<AssociatedDevice>().HasKey(ad => ad.HardwareId);
        modelBuilder.Entity<Notification>().HasKey(nt => nt.Id);
        modelBuilder.Entity<Room>().HasKey(r => new { r.Name, r.HomeId });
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
            .HasValue<WindowSensor>("WindowSensor")
            .HasValue<Lamp>("Lamp")
            .HasValue<MovementSensor>("MovementSensor");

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

    private static void RoleAndPermitSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Permit>().HasData(
            new Permit { Id = Guid.Parse("67e2bf41-d441-4e3b-a792-16fb83222cb6"), Name = "CreateAdmin" },
            new Permit { Id = Guid.Parse("b5da279c-edcf-4cc7-971f-4e957fa88e4f"), Name = "DeleteAdmin" },
            new Permit { Id = Guid.Parse("e6cc0816-f1db-4840-80bc-9fd861813084"), Name = "CreateCompanyOwner" },
            new Permit { Id = Guid.Parse("898f5dab-c255-46ef-8779-765e87e3b409"), Name = "ViewAllAccounts" },
            new Permit { Id = Guid.Parse("a115b085-47dd-417c-b622-ac65cf852348"), Name = "ViewAllCompanies" },
            new Permit { Id = Guid.Parse("b08e0347-1085-4e10-a4a6-c5c2618dc0ce"), Name = "CreateCompany" },
            new Permit { Id = Guid.Parse("bed646c9-53d9-4141-84a5-046edb70c11c"), Name = "CreateCamera" },
            new Permit { Id = Guid.Parse("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b"), Name = "CreateWindowSensor" },
            new Permit { Id = Guid.Parse("05c4f922-2d8a-40e6-8931-4b6ea0ea7021"), Name = "CreateLamp" },
            new Permit { Id = Guid.Parse("6701dcd6-e077-4c77-bf52-dbbaf5e24e64"), Name = "CreateMovementSensor" },
            new Permit { Id = Guid.Parse("9e02de83-de1b-436f-821c-b85f666bb519"), Name = "CreateHome" },
            new Permit { Id = Guid.Parse("a701ee33-558c-449d-b284-fde151084bb7"), Name = "ManageMembers" },
            new Permit { Id = Guid.Parse("474ea71e-0be6-4d1d-85c7-6439345ef41c"), Name = "ManageDevices" },
            new Permit { Id = Guid.Parse("d8e931a7-8784-440e-a32f-d49ea8303f28"), Name = "ConfigureNotifications" });

        modelBuilder.Entity<Role>().HasData(
            new Role("Admin") { Id = Guid.Parse("9fff7cf5-ae76-4e2a-ade2-6c864937decf") },
            new Role("CompanyOwner") { Id = Guid.Parse("05f7d0ea-6983-43e5-868f-2d210cc6830b") },
            new Role("HomeOwner") { Id = Guid.Parse("c0fb97d8-e445-42df-8add-16fd240e8b53") },
            new Role("AdminAndHomeOwner") { Id = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677") },
            new Role("CompanyAndHomeOwner") { Id = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c") });

        modelBuilder.Entity<RolePermit>().HasData(
            new RolePermit // Admin has CreateAdmin permit
            {
                RoleId = Guid.Parse("9fff7cf5-ae76-4e2a-ade2-6c864937decf"),
                PermitId = Guid.Parse("67e2bf41-d441-4e3b-a792-16fb83222cb6")
            },
            new RolePermit // Admin has DeleteAdmin permit
            {
                RoleId = Guid.Parse("9fff7cf5-ae76-4e2a-ade2-6c864937decf"),
                PermitId = Guid.Parse("b5da279c-edcf-4cc7-971f-4e957fa88e4f")
            },
            new RolePermit // Admin has CreateCompanyOwner permit
            {
                RoleId = Guid.Parse("9fff7cf5-ae76-4e2a-ade2-6c864937decf"),
                PermitId = Guid.Parse("e6cc0816-f1db-4840-80bc-9fd861813084")
            },
            new RolePermit // Admin has ViewAllAccounts permit
            {
                RoleId = Guid.Parse("9fff7cf5-ae76-4e2a-ade2-6c864937decf"),
                PermitId = Guid.Parse("898f5dab-c255-46ef-8779-765e87e3b409")
            },
            new RolePermit // Admin has ViewAllCompanies permit
            {
                RoleId = Guid.Parse("9fff7cf5-ae76-4e2a-ade2-6c864937decf"),
                PermitId = Guid.Parse("a115b085-47dd-417c-b622-ac65cf852348")
            },
            new RolePermit // CompanyOwner has CreateCompany permit
            {
                RoleId = Guid.Parse("05f7d0ea-6983-43e5-868f-2d210cc6830b"),
                PermitId = Guid.Parse("b08e0347-1085-4e10-a4a6-c5c2618dc0ce")
            },
            new RolePermit // CompanyOwner has CreateCamera permit
            {
                RoleId = Guid.Parse("05f7d0ea-6983-43e5-868f-2d210cc6830b"),
                PermitId = Guid.Parse("bed646c9-53d9-4141-84a5-046edb70c11c")
            },
            new RolePermit // CompanyOwner has CreateWindowSensor permit
            {
                RoleId = Guid.Parse("05f7d0ea-6983-43e5-868f-2d210cc6830b"),
                PermitId = Guid.Parse("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b")
            },
            new RolePermit // CompanyOwner has CreateLamp permit
            {
                RoleId = Guid.Parse("05f7d0ea-6983-43e5-868f-2d210cc6830b"),
                PermitId = Guid.Parse("05c4f922-2d8a-40e6-8931-4b6ea0ea7021")
            },
            new RolePermit // CompanyOwner has CreateMovementSensor permit
            {
                RoleId = Guid.Parse("05f7d0ea-6983-43e5-868f-2d210cc6830b"),
                PermitId = Guid.Parse("6701dcd6-e077-4c77-bf52-dbbaf5e24e64")
            },
            new RolePermit // HomeOwner has CreateHome permit
            {
                RoleId = Guid.Parse("c0fb97d8-e445-42df-8add-16fd240e8b53"),
                PermitId = Guid.Parse("9e02de83-de1b-436f-821c-b85f666bb519")
            },
            new RolePermit // HomeOwner has ManageMembers permit
            {
                RoleId = Guid.Parse("c0fb97d8-e445-42df-8add-16fd240e8b53"),
                PermitId = Guid.Parse("a701ee33-558c-449d-b284-fde151084bb7")
            },
            new RolePermit // HomeOwner has ManageDevices permit
            {
                RoleId = Guid.Parse("c0fb97d8-e445-42df-8add-16fd240e8b53"),
                PermitId = Guid.Parse("474ea71e-0be6-4d1d-85c7-6439345ef41c")
            },
            new RolePermit // HomeOwner has ConfigureNotifications permit
            {
                RoleId = Guid.Parse("c0fb97d8-e445-42df-8add-16fd240e8b53"),
                PermitId = Guid.Parse("d8e931a7-8784-440e-a32f-d49ea8303f28")
            },
            new RolePermit // AdminAndHomeOwner has CreateAdmin permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("67e2bf41-d441-4e3b-a792-16fb83222cb6")
            },
            new RolePermit // AdminAndHomeOwner has DeleteAdmin permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("b5da279c-edcf-4cc7-971f-4e957fa88e4f")
            },
            new RolePermit // AdminAndHomeOwner has CreateCompanyOwner permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("e6cc0816-f1db-4840-80bc-9fd861813084")
            },
            new RolePermit // AdminAndHomeOwner has ViewAllAccounts permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("898f5dab-c255-46ef-8779-765e87e3b409")
            },
            new RolePermit // AdminAndHomeOwner has ViewAllCompanies permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("a115b085-47dd-417c-b622-ac65cf852348")
            },
            new RolePermit // AdminAndHomeOwner has CreateHome permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("9e02de83-de1b-436f-821c-b85f666bb519")
            },
            new RolePermit // AdminAndHomeOwner has ManageMembers permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("a701ee33-558c-449d-b284-fde151084bb7")
            },
            new RolePermit // AdminAndHomeOwner has ManageDevices permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("474ea71e-0be6-4d1d-85c7-6439345ef41c")
            },
            new RolePermit // AdminAndHomeOwner has ConfigureNotifications permit
            {
                RoleId = Guid.Parse("9b3301e3-3d1e-4f92-9eda-df750d93d677"),
                PermitId = Guid.Parse("d8e931a7-8784-440e-a32f-d49ea8303f28")
            },
            new RolePermit // CompanyAndHomeOwner has CreateCompany permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("b08e0347-1085-4e10-a4a6-c5c2618dc0ce")
            },
            new RolePermit // CompanyAndHomeOwner has CreateCamera permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("bed646c9-53d9-4141-84a5-046edb70c11c")
            },
            new RolePermit // CompanyAndHomeOwner has CreateWindowSensor permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("b1d63ed8-35e9-42a1-b96f-b7cbfbde477b")
            },
            new RolePermit // CompanyAndHomeOwner has CreateLamp permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("05c4f922-2d8a-40e6-8931-4b6ea0ea7021")
            },
            new RolePermit // CompanyAndHomeOwner has CreateMovementSensor permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("6701dcd6-e077-4c77-bf52-dbbaf5e24e64")
            },
            new RolePermit // CompanyAndHomeOwner has CreateHome permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("9e02de83-de1b-436f-821c-b85f666bb519")
            },
            new RolePermit // CompanyAndHomeOwner has ManageMembers permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("a701ee33-558c-449d-b284-fde151084bb7")
            },
            new RolePermit // CompanyAndHomeOwner has ManageDevices permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("474ea71e-0be6-4d1d-85c7-6439345ef41c")
            },
            new RolePermit // CompanyAndHomeOwner has ConfigureNotifications permit
            {
                RoleId = Guid.Parse("f2ccdda8-929b-4ba6-abcc-53d061b5246c"),
                PermitId = Guid.Parse("d8e931a7-8784-440e-a32f-d49ea8303f28")
            });
    }

    private static void HomePermitSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HomePermit>().HasData(
            new HomePermit(Guid.Parse("3aed758a-a421-40a0-8d99-58b6abb385a5"), "ReceiveNotifications"),
            new HomePermit(Guid.Parse("3410b141-f8f2-494f-b596-ba4dc8e3de10"), "AddDevices"),
            new HomePermit(Guid.Parse("58be7da9-316c-4c05-97b4-c39b84b3d245"), "ListDevices"),
            new HomePermit(Guid.Parse("6e2a6110-046a-405b-8a34-70c6542a29fe"), "CreateRoom"));
    }

    private static void DeviceTypeSeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DeviceType>().HasData(
            new DeviceType("Camera") { Id = DeviceType.Camera },
            new DeviceType("WindowSensor") { Id = DeviceType.WindowSensor },
            new DeviceType("Lamp") { Id = DeviceType.Lamp },
            new DeviceType("MovementSensor") { Id = DeviceType.MovementSensor });
    }
}
