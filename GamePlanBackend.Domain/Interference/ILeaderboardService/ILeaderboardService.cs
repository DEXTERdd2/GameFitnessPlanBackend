
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.LeaderboardUserDtos;

namespace GamePlanBackend.Domain.Interference.ILeaderboardService
{
    public interface ILeaderboardService
    {
        ResponseModel GetTop3();
        ResponseModel GetSummary(int userId);
        ResponseModel GetPaginated(int page, int limit);
        ResponseModel AddLeaderboardUser(LeaderboardCreateRequest request);
    }
}
