//using GamePlanBackend.Application.Common.MiddleWare;
//using GamePlanBackend.Application.Common.ResponseType;
//using GamePlanBackend.Application.DTOs.LeaderboardUserDtos;
//using GamePlanBackend.Domain.Entities;
//using GamePlanBackend.Domain.Interference.ILeaderboardService;
//using GamePlanBackend.Infrastructure.Data;
//using Microsoft.EntityFrameworkCore;

//namespace GamePlanBackend.Services.Implementations
//{
//    public class LeaderboardService : ILeaderboardService
//    {
//        private readonly GamePlanBackendDbContext _dbContext;

//        public LeaderboardService(GamePlanBackendDbContext dbContext)
//        {
//            _dbContext = dbContext;
//        }

//        public ResponseModel GetTop3()
//        {
//            try
//            {
//                var top3 = _dbContext.Tb_LeaderboardUsers
//                    .Include(x => x.User)
//                    .AsEnumerable() 
//                    .GroupBy(x => x.UserId)
//                    .Select(g => g.OrderByDescending(x => x.Score).First()) 
//                    .OrderByDescending(x => x.Score)
//                    .Take(3)
//                    .Select((x, index) => new LeaderboardTop3Dto
//                    {
//                        Rank = index + 1,
//                        Username = x.User?.Username ?? "Unknown",
//                        PointsRequired = 10000, 
//                        Wins = x.Wins
//                    })
//                    .ToList();

//                return ResponseData.FoundSuccessResponse(top3);
//            }
//            catch (Exception ex)
//            {
//                return ResponseData.ErrorResponse(null, ex.Message);
//            }
//        }


//        public ResponseModel GetSummary(int userId)
//        {
//            try
//            {
//                var user = _dbContext.Tb_LeaderboardUsers.FirstOrDefault(x => x.UserId == userId);
//                if (user == null)
//                    return ResponseData.NotSuccessResponse("User not found in leaderboard.");

//                var periodEnd = DateTime.UtcNow.Date.AddDays(11);
//                var timeRemaining = periodEnd - DateTime.UtcNow;

//                var dto = new LeaderboardSummaryDto
//                {
//                    PointsToday = user.Score,
//                    TotalUsers = _dbContext.Tb_LeaderboardUsers.Count(),
//                    TimeRemaining = timeRemaining.ToString(@"dd\.hh\:mm\:ss")
//                };

//                return ResponseData.FoundSuccessResponse(dto);
//            }
//            catch (Exception ex)
//            {
//                return ResponseData.ErrorResponse(null, ex.Message);
//            }
//        }

//        public ResponseModel GetPaginated(int page, int limit)
//        {
//            try
//            {
//                int skip = (page - 1) * limit;

//                var leaderboard = _dbContext.Tb_LeaderboardUsers
//                    .Include(x => x.User)
//                    .AsEnumerable()
//                    .GroupBy(x => x.UserId)
//                    .Select(g => g.OrderByDescending(x => x.Score).First()) 
//                    .OrderByDescending(x => x.Score)
//                    .Skip(skip)
//                    .Take(limit)
//                    .Select((x, index) => new LeaderboardTableDto
//                    {
//                        Rank = skip + index + 1,
//                        Username = x.User?.Username ?? "Unknown",
//                        Score = x.Score,
//                        XP = x.XP,
//                        Wins = x.Wins
//                    })
//                    .ToList();

//                return ResponseData.FoundSuccessResponse(leaderboard);
//            }
//            catch (Exception ex)
//            {
//                return ResponseData.ErrorResponse(null, ex.Message);
//            }
//        }





//        public ResponseModel AddLeaderboardUser(LeaderboardCreateRequest request)
//        {
//            try
//            {
//                var user = _dbContext.Tb_Users.FirstOrDefault(u => u.Id == request.UserId);
//                if (user == null)
//                {
//                    return ResponseData.NotSuccessResponse($"User with ID {request.UserId} does not exist.");
//                }
//                var entry = new Tb_LeaderboardUser
//                {
//                    UserId = request.UserId,
//                    Score = request.Score,
//                    XP = request.XP,
//                    Wins = request.Wins,
//                    LastUpdated = DateTime.UtcNow
//                };

//                _dbContext.Tb_LeaderboardUsers.Add(entry);
//                _dbContext.SaveChanges();

          
//                var savedEntry = _dbContext.Tb_LeaderboardUsers
//                    .Include(x => x.User)
//                    .FirstOrDefault(x => x.Id == entry.Id);

//                return ResponseData.SaveResponse( "Leaderboard user added successfully.");
//            }
//            catch (Exception ex)
//            {
//                return ResponseData.ErrorResponse(null, ex.Message);
//            }
//        }

//    }
//}
