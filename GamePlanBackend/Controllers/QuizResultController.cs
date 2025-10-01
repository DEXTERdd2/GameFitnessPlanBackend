using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.DTOs.QuizResultDtos;
using GamePlanBackend.Domain.Interference.IQuizResultService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizResultController : ControllerBase
    {
        private readonly IQuizResultService _quizResultService;

        public QuizResultController(IQuizResultService quizResultService)
        {
            _quizResultService = quizResultService;
        }

        [HttpPost("save")]
        public IActionResult SaveQuizResult([FromBody] QuizResultDto dto)
        {
            try
            {
                var result = _quizResultService.SaveQuizResult(dto);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Internal server error", ex.Message));
            }
        }
        [HttpGet("get-result")]
        public IActionResult GetQuizResult(int userId)
        {
            try
            {
             
                var result = _quizResultService.GetQuizResult(userId);

                if (result.statusCode == 200)
                {
                    return Ok(result);  
                }
                else
                {
                    return StatusCode(result.statusCode, result); 
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Internal server error", ex.Message));
            }
        }

    }
}
