using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizResultDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IQuizResultService;
using GamePlanBackend.Infrastructure.Data;

namespace GamePlanBackend.Infrastructure.Services.QuizResultService
{
    public class QuizResultService : IQuizResultService
    {
        private readonly GamePlanBackendDbContext _context;

        public QuizResultService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        public ResponseModel SaveQuizResult(QuizResultDto dto)
        {
            try
            {
                var result = new Tb_QuizResult
                {
                    UserId = dto.UserId,
                    QuizTitle = dto.QuizTitle,
                    ResultData = dto.ResultData,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Tb_QuizResults.Add(result);
                _context.SaveChanges();

                return ResponseData.SaveResponse("Quiz result saved successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to save quiz result", ex.Message);
            }
        }

        public ResponseModel GetQuizResult(QuizResultResponse response)
        {
            try
            {
                var query = _context.Tb_QuizResults
                    .Where(r => r.UserId == response.userId && r.QuizTitle == response.quizTitle);

                if (response.createdAt.HasValue)
                    query = query.Where(r => r.CreatedAt == response.createdAt.Value);

                var result = query.OrderByDescending(r => r.CreatedAt).FirstOrDefault();

                if (result == null)
                    return ResponseData.ErrorResponse("Result not found");

                var dto = new QuizResultDto
                {
                    UserId = result.UserId,
                    QuizTitle = result.QuizTitle,
                    ResultData = result.ResultData,
                    CreatedAt = result.CreatedAt
                };

                return ResponseData.GetSuccessResponse(dto, "Quiz result fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to fetch quiz result", ex.Message);
            }
        }
    }
}
