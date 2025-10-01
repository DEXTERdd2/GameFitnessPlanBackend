using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizCooldownDtos;
using GamePlanBackend.Application.DTOs.QuizDtos;
using GamePlanBackend.Application.DTOs.Tb_QuizDtos;
using GamePlanBackend.Domain.Interference.IQuizService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class QuizController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuizController(IQuizService quizService)
        {
            _quizService = quizService;
        }

       
        [HttpPost("add")]
        public IActionResult AddQuiz([FromBody] QuizDto dto)
        {
            try
            {
                var result = _quizService.AddQuiz(dto);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Internal server error", ex.Message));
            }
        }

        
        [HttpGet("all")]
        public IActionResult GetAllQuizzes([FromQuery] string? quizId)
        {
            try
            {
                var result = _quizService.GetAllQuizzes(quizId);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Failed to fetch quizzes", ex.Message));
            }
        }
        [HttpGet("quizzesmeta")]
        public IActionResult GetQuizzesMeta([FromQuery] int? userId, [FromQuery] string category = "")
        {
            try
            {
                var result = _quizService.GetQuizzesMeta(userId, category);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Internal server error", ex.Message));
            }
        }


        [HttpGet("meta-with-questions")]
        public IActionResult GetQuizMetaWithQuestions(string quizId)
        {
            try
            {
                var result = _quizService.GetQuizQuestionsById(quizId);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Internal server error", ex.Message));
            }
        }

        [HttpPost("buy-by-points")]
        public IActionResult BuyQuizByPoints([FromBody] BuyQuizByPoints dto)
        {
            try
            {
                var response = _quizService.BuyQuiz(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = ResponseData.ErrorResponse("Error occurred while purchasing quiz", ex.Message);
                return StatusCode(500, errorResponse);
            }
        }


        [HttpPost("buy-by-stripe")]
        public IActionResult BuyQuizByStripe([FromBody] BuyQuizByStripeDto dto)
        {
            try
            {
                var response = _quizService.BuyQuizbystripe(dto);
                return StatusCode(response.statusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Error: " + ex.Message,
                    IsError = true
                };
                return StatusCode(500, errorResponse);
            }
        }


        [HttpPost("result-points")]
        public IActionResult ResultsQuizPoints([FromBody] ResultQuizPointsDto dto)
        {
            try
            {
                var response = _quizService.ResultQuizPoints(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var error = ResponseData.ErrorResponse("Error occurred while rewarding points", ex.Message);
                return StatusCode(500, error);
            }
        }


        //[HttpPost("activate")]
        //public IActionResult Activate([FromBody] StartCooldownDto request)
        //{
        //    try
        //    {
        //        var result = _quizService.ActivateCooldown(request);
        //        return StatusCode(result.statusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        var errorResponse = new ResponseModel
        //        {
        //            statusCode = 500,
        //            Message = "Cooldown activation failed: " + ex.Message
        //        };
        //        return StatusCode(500, errorResponse);
        //    }
        //}

    }
}
