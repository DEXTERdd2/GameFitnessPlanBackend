using System.Linq;
using GamePlanBackend.Domain.Entities;

namespace GamePlanBackend.Application.Common.Leaderboard
{
    public static class LeaderboardQueryExtensions
    {
        // Window ke andar har user ki latest row (SQL-translateable)
        public static IQueryable<Tb_LeaderboardUser> LatestByUserInWindow(
            this IQueryable<Tb_LeaderboardUser> source,
            DateTime start, DateTime end)
        {
            var window = source.Where(x => x.LastUpdated >= start && x.LastUpdated < end);

            var latest =
                from r in window
                join m in
                    (from r2 in window
                     group r2 by r2.UserId into g
                     select new { UserId = g.Key, LastUpdated = g.Max(x => x.LastUpdated) })
                on new { r.UserId, r.LastUpdated } equals new { m.UserId, m.LastUpdated }
                select r;

            return latest;
        }
    }
}
