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

        public ResponseModel GetQuizResult(int userId)
        {
            try
            {
                var results = _context.Tb_QuizResults
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToList();

                if (results == null || results.Count == 0)
                    return ResponseData.ErrorResponse("No results found for the user.");

           
                var dtoList = results.Select(result => new QuizResultDto
                {
                    UserId = result.UserId,
                    QuizTitle = result.QuizTitle,
                    ResultData = result.ResultData,
                    CreatedAt = result.CreatedAt
                }).ToList();

                return ResponseData.GetSuccessResponse(dtoList, "Quiz results fetched for the user.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to fetch quiz results", ex.Message);
            }
        }



    }
}
