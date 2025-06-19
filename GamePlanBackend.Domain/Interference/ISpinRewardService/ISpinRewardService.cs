using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.SpinRewardDtos;

namespace GamePlanBackend.Domain.Interference.ISpinRewardService
{
    public interface ISpinRewardService
    {
        ResponseModel GetSpinStatus(int userId);
        ResponseModel SaveSpinResult(SpinResultDto dto);
    }

}
