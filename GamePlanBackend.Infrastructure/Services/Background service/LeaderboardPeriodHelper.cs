using GamePlanBackend.Application.Enums;

namespace GamePlanBackend.Application.Common.Leaderboard
{
    public static class LeaderboardPeriodHelper
    {
        public static (DateTime start, DateTime end) GetWindowUtc(LeaderboardPeriod period)
        {
            if (period == LeaderboardPeriod.Daily)
            {
                var d = DateTime.UtcNow.Date;
                return (d, d.AddDays(1));
            }
            var now = DateTime.UtcNow;
            var start = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            return (start, start.AddMonths(1));
        }
    }
}
