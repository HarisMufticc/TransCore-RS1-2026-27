using Microsoft.EntityFrameworkCore.Design;

namespace Market.Infrastructure.Database;

/// <summary>
/// Creates the SQL Server model without starting the API, reading secrets or seeding data.
/// Database update commands must supply an explicit connection using --connection.
/// </summary>
public sealed class DatabaseContextDesignTimeFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseSqlServer("Server=127.0.0.1,1;Database=TransCoreDesignTimeOnly;Integrated Security=True;Connect Timeout=1;Encrypt=True")
            .Options;

        return new DatabaseContext(options, TimeProvider.System);
    }
}
