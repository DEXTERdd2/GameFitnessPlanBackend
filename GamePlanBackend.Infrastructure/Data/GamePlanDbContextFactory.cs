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
                .SetBasePath(Directory.GetCurrentDirectory()) // Ensure this method is available
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<GamePlanBackendDbContext>();
            optionsBuilder.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                new MySqlServerVersion(new Version(10, 11, 11))
            );

            return new GamePlanBackendDbContext(optionsBuilder.Options);
        }
    }
}
