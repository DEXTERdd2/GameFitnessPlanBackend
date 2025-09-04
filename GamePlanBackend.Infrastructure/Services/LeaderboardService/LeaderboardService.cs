using GamePlanBackend.Application.Common.Leaderboard;
using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.LeaderboardUserDtos;
using GamePlanBackend.Application.Enums;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.ILeaderboardService;
using GamePlanBackend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GamePlanBackend.Services.Implementations
{
    public class LeaderboardService : ILeaderboardService
    {
        private readonly GamePlanBackendDbContext _dbContext;

        public LeaderboardService(GamePlanBackendDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public ResponseModel GetTop3(LeaderboardPeriod period)
        {
            try
            {
                var (start, end) = LeaderboardPeriodHelper.GetWindowUtc(period);

                var latest = _dbContext.Tb_LeaderboardUsers
                    .LatestByUserInWindow(start, end)   
                    .Include(x => x.User);

                var podiumRaw = latest
                    .OrderByDescending(x => x.XP)
                    .ThenByDescending(x => x.Score)
                    .ThenByDescending(x => x.Wins)
                    .Take(3)
                    .AsNoTracking()
                    .Select(x => new { x.UserId, Username = x.User!.Username, x.XP, x.Wins })
                    .ToList();

                var top3 = podiumRaw.Select((x, idx) => new LeaderboardTop3Dto
                {
                    Rank = idx + 1,
                    Username = x.Username ?? "Unknown",
                    PointsRequired = idx == 0 ? 0 : Math.Max(0, podiumRaw[idx - 1].XP - x.XP + 1),
                    Wins = x.Wins
                }).ToList();

                return ResponseData.FoundSuccessResponse(top3);
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse(ex.Message, ex);
            }
        }


        public ResponseModel GetSummary(int userId, LeaderboardPeriod period)
        {
            try
            {
                var (start, end) = LeaderboardPeriodHelper.GetWindowUtc(period);

       
                var latestQuery = _dbContext.Tb_LeaderboardUsers
                    .LatestByUserInWindow(start, end)
                    .Include(x => x.User);

                var me = latestQuery
                    .Where(x => x.UserId == userId)
                    .Select(x => new { x.Score, x.XP, x.Wins })
                    .AsNoTracking()
                    .FirstOrDefault();

                if (me == null)
                    return ResponseData.NotSuccessResponse("User not found in leaderboard window.");

               
                var higherCount = latestQuery.Count(x =>
                       x.XP > me.XP
                    || (x.XP == me.XP && x.Score > me.Score)
                    || (x.XP == me.XP && x.Score == me.Score && x.Wins > me.Wins)
                );

                var totalUsers = latestQuery.Count();

                var remaining = (end - DateTime.UtcNow);
                if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
                var label = $"{remaining.Days:D2}:{remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";

                var dto = new LeaderboardSummaryDto
                {
                    PointsToday = me.Score,     
                    TotalUsers = totalUsers,
                    TimeRemaining = label
                    
                };

                return ResponseData.FoundSuccessResponse(dto);
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse(ex.Message, ex);
            }
        }


        public ResponseModel GetPaginated(int page, int limit, LeaderboardPeriod period)
        {
            try
            {
                page = page <= 0 ? 1 : page;
                limit = limit <= 0 ? 10 : limit;
                int skip = (page - 1) * limit;

                var (start, end) = LeaderboardPeriodHelper.GetWindowUtc(period);

              
                var windowLatest = _dbContext.Tb_LeaderboardUsers
                    .LatestByUserInWindow(start, end);

               
                var ordered = (
                    from u in _dbContext.Tb_Users
                    join l in windowLatest on u.Id equals l.UserId into lj
                    from l in lj.DefaultIfEmpty()
                    select new
                    {
                        u.Id,
                        Username = u.Username ?? "Unknown",
                        Points = u.Points,                  
                        Avatar = u.Avatar,                  
                        Score = l != null ? l.Score : 0,   
                        Wins = l != null ? l.Wins : 0
                    })
                    .OrderByDescending(x => x.Points)        
                    .ThenBy(x => x.Id);                       

                var rows = ordered
                    .Skip(skip)
                    .Take(limit)
                    .AsNoTracking()
                    .ToList();

                var table = rows.Select((x, i) => new LeaderboardTableDto
                {
                    Rank = skip + i + 1,
                    Username = x.Username,
                    Score = x.Score,
                    Points = x.Points,
                    Wins = x.Wins,
                    Avatar = x.Avatar
                }).ToList();

                return ResponseData.GetSuccessResponse(table, "Leaderboard fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse(ex.Message, ex);
            }
        }







        public ResponseModel AddLeaderboardUser(LeaderboardCreateRequest request)
        {
            try
            {
                var user = _dbContext.Tb_Users.FirstOrDefault(u => u.Id == request.UserId);
                if (user == null)
                {
                    return ResponseData.NotSuccessResponse($"User with ID {request.UserId} does not exist.");
                }
                var entry = new Tb_LeaderboardUser
                {
                    UserId = request.UserId,
                    Score = request.Score,
                    XP = request.XP,
                    Wins = request.Wins,
                    LastUpdated = DateTime.UtcNow
                };

                _dbContext.Tb_LeaderboardUsers.Add(entry);
                _dbContext.SaveChanges();


                var savedEntry = _dbContext.Tb_LeaderboardUsers
                    .Include(x => x.User)
                    .FirstOrDefault(x => x.Id == entry.Id);

                return ResponseData.SaveResponse("Leaderboard user added successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("", ex.Message);
            }
        }

    }
}
