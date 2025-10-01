using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizCooldownDtos;
using GamePlanBackend.Application.DTOs.QuizDtos;
using GamePlanBackend.Application.DTOs.Tb_QuizDtos;

namespace GamePlanBackend.Domain.Interference.IQuizService
{
    public interface IQuizService
    {
        ResponseModel AddQuiz(QuizDto dto);
        ResponseModel GetAllQuizzes(string? quizId = null);
        ResponseModel GetQuizzesMeta(int? userId = null, string category = "");
        ResponseModel GetQuizQuestionsById(string quizId);
        ResponseModel BuyQuiz(BuyQuizByPoints dto);
        ResponseModel BuyQuizbystripe(BuyQuizByStripeDto dto);
        ResponseModel ResultQuizPoints(ResultQuizPointsDto dto);
        //ResponseModel ActivateCooldown(StartCooldownDto dto);
    }
}
