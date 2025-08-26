using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GamePlanBackend.Infrastructure.Services.RefillTimerService
{
    public class RefillTimerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<RefillTimerService> _logger;

        private const int MaxHearts = 3;
        private static readonly TimeSpan HeartRefillInterval = TimeSpan.FromHours(3);
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(30);

        public RefillTimerService(IServiceProvider serviceProvider, ILogger<RefillTimerService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await UpdateUserRefillsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "RefillTimerService iteration failed");
                }

                await Task.Delay(PollInterval, stoppingToken);
            }
        }

        private async Task UpdateUserRefillsAsync(CancellationToken ct)
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<GamePlanBackendDbContext>();

            var now = DateTime.UtcNow;

            var users = await db.Tb_Users
                .Where(u => u.Hearts < MaxHearts && u.LastLifeClaimed != null)
                .ToListAsync(ct);

            bool changed = false;

            foreach (var user in users)
            {
                var elapsed = now - user.LastLifeClaimed!.Value;
                if (elapsed < HeartRefillInterval) continue;

                // kitne full 3h intervals guzar chukay?
                int canAdd = (int)(elapsed.Ticks / HeartRefillInterval.Ticks);
                int space = MaxHearts - user.Hearts;
                int add = Math.Min(space, canAdd);
                if (add <= 0) continue;

                user.Hearts += add;

                // leftover time preserve: timestamp ko add*interval se aage shift karo
                user.LastLifeClaimed = user.LastLifeClaimed.Value.Add(
                    TimeSpan.FromTicks(HeartRefillInterval.Ticks * add)
                );

                changed = true;
            }

            if (changed)
                await db.SaveChangesAsync(ct);
        }
    }
}
