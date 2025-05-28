
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.Tb_QuizDtos;

namespace GamePlanBackend.Domain.Interference.IQuizService
{
    public interface IQuizService
    {
        ResponseModel AddQuiz(QuizDto dto);
        ResponseModel GetAllQuizzes();
        ResponseModel GetQuizzesMeta();
        ResponseModel GetQuizById(int id);
    }
}
