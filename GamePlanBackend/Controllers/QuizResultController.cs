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

        [HttpPost("get-result")]
        public IActionResult GetQuizResult(QuizResultResponse response)
        {
            try
            {
                var result = _quizResultService.GetQuizResult(response);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Internal server error", ex.Message));
            }
        }
    }
}
