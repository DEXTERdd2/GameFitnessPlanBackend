using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizResultDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IQuizResultService;
using GamePlanBackend.Infrastructure.Data;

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
            // Step 1: Save the quiz result to Tb_QuizResults for history
            var result = new Tb_QuizResult
            {
                UserId = dto.UserId,
                QuizTitle = dto.QuizId,
                ResultData = dto.ResultData,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tb_QuizResults.Add(result);
            _context.SaveChanges();

            // Step 2: Update the User's ResultData field with the latest result
            var user = _context.Tb_Users.Find(dto.UserId);
            if (user != null)
            {
                user.ResultData = dto.ResultData;  // Update the User's ResultData
                _context.Tb_Users.Update(user);
                _context.SaveChanges();
            }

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
           
            var latestResult = _context.Tb_QuizResults
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .FirstOrDefault(); 

           
            if (latestResult == null)
                return ResponseData.ErrorResponse("No results found for the user.");

            var resultDto = new QuizResultDto
            {
                UserId = latestResult.UserId,
                QuizId = latestResult.QuizTitle,
                ResultData = latestResult.ResultData,
                CreatedAt = latestResult.CreatedAt
            };

            return ResponseData.GetSuccessResponse(resultDto, "Latest quiz result fetched for the user.");
        }
        catch (Exception ex)
        {
            return ResponseData.ErrorResponse("Failed to fetch quiz results", ex.Message);
        }
    }

}
