using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizResultDtos;

namespace GamePlanBackend.Domain.Interference.IQuizResultService
{
    public interface IQuizResultService
    {
        ResponseModel SaveQuizResult(QuizResultDto dto);
        ResponseModel GetQuizResult(QuizResultResponse response);

    }
}
