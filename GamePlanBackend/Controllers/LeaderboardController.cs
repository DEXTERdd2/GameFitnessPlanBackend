using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.LeaderboardUserDtos;
using GamePlanBackend.Domain.Interference.ILeaderboardService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaderboardController : ControllerBase
    {
        private readonly ILeaderboardService _leaderboardService;

        public LeaderboardController(ILeaderboardService leaderboardService)
        {
            _leaderboardService = leaderboardService;
        }

        [HttpGet("top3")]
        public IActionResult GetTop3()
        {
            try
            {
                var result = _leaderboardService.GetTop3();
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    ResponseMessage = "Failed to fetch top 3: " + ex.Message,
                    IsError = true
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("summary")]
        public IActionResult GetSummary([FromQuery] int userId)
        {
            try
            {
                var result = _leaderboardService.GetSummary(userId);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    ResponseMessage = "Failed to fetch summary: " + ex.Message,
                    IsError = true
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("get")]
        public IActionResult GetPaginated([FromQuery] int page = 1, [FromQuery] int limit = 10)
        {
            try
            {
                var result = _leaderboardService.GetPaginated(page, limit);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    ResponseMessage = "Failed to fetch leaderboard: " + ex.Message,
                    IsError = true
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost("add")]
        public IActionResult Add([FromBody] LeaderboardCreateRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new ResponseModel
                    {
                        statusCode = 400,
                        ResponseMessage = "Request body is missing.",
                        IsError = true
                    });
                }

                var result = _leaderboardService.AddLeaderboardUser(request);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    ResponseMessage = "Failed to add user to leaderboard: " + ex.Message,
                    IsError = true
                };
                return StatusCode(500, errorResponse);
            }
        }
    }
}
