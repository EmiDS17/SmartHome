using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Companies.Entities;

namespace SmartHome.BusinessLogic.Test.Utility;

internal sealed class TestDbContext(DbContextOptions options)
    : DbContext(options)
{
    public DbSet<Company> Companies { get; set; }
}
