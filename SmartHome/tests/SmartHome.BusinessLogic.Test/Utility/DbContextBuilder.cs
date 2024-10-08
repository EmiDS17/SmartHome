using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace SmartHome.BusinessLogic.Test.Utility;

internal sealed class DbContextBuilder
{
    private static readonly SqliteConnection Connection = new SqliteConnection("DataSource=:memory:");

    public static TestDbContext BuildTestDbContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite(Connection)
            .Options;

        Connection.Open();

        return new TestDbContext(options);
    }
}
