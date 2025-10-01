
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizCooldownDtos;

namespace GamePlanBackend.Domain.Interference.IQuizCooldownService
{
   public interface IQuizCooldownService
    {
        ResponseModel ActivateCooldown(StartCooldownDto dto);
    }
}
