using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.LeaderboardUserDtos;
using GamePlanBackend.Application.Enums;

namespace GamePlanBackend.Domain.Interference.ILeaderboardService
{
    public interface ILeaderboardService
    {
        ResponseModel GetTop3(LeaderboardPeriod period);
        ResponseModel GetSummary(int userId, LeaderboardPeriod period);
        ResponseModel GetPaginated(int page, int limit, LeaderboardPeriod period);
        ResponseModel AddLeaderboardUser(LeaderboardCreateRequest request);
    }
}
