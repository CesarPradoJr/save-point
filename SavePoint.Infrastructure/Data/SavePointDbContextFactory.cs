using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SavePoint.Infrastructure.Data;

public class SavePointDbContextFactory : IDesignTimeDbContextFactory<SavePointDbContext>
{
    public SavePointDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets("d29565fa-2938-44e7-ad5c-2732f62d8016")
            .Build();

        var connectionString = configuration.GetConnectionString("Postgres");

        var optionsBuilder = new DbContextOptionsBuilder<SavePointDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new SavePointDbContext(optionsBuilder.Options);
    }
}