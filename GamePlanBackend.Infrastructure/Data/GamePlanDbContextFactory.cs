using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace GamePlanBackend.Infrastructure.Data
{
    public class GamePlanBackendDbContextFactory : IDesignTimeDbContextFactory<GamePlanBackendDbContext>
    {
        public GamePlanBackendDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<GamePlanBackendDbContext>();

            optionsBuilder.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql =>
                {
                    sql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    );
                    sql.CommandTimeout(30);
                }
            );

            return new GamePlanBackendDbContext(optionsBuilder.Options);
        }
    }
}
