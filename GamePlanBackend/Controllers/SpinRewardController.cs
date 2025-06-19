using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.DTOs.SpinRewardDtos;
using GamePlanBackend.Domain.Interference.ISpinRewardService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpinRewardController : ControllerBase
    {
        private readonly ISpinRewardService _spinRewardService;

        public SpinRewardController(ISpinRewardService spinRewardService)
        {
            _spinRewardService = spinRewardService;
        }

        
        [HttpGet("spin-status")]
        public IActionResult GetSpinStatus([FromQuery] int userId)
        {
            try
            {
                if (userId <= 0)
                    return BadRequest(ResponseData.NotSuccessResponse("Invalid user ID"));

                var result = _spinRewardService.GetSpinStatus(userId);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
               
                return StatusCode(500, ResponseData.ErrorResponse("Error fetching spin status", ex.Message));
            }
        }

        
        
        [HttpPost("spin-result")]
        public IActionResult SaveSpinResult([FromBody] SpinResultDto dto)
        {
            try
            {
                // Validate the input data
                if (dto == null || dto.UserId <= 0 || dto.Reward == null)
                    return BadRequest(ResponseData.NotSuccessResponse("User ID and reward data are required."));

                // Pass the dto to the service to save the spin result
                var result = _spinRewardService.SaveSpinResult(dto);

                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Error saving spin result", ex.Message));
            }
        }
    }
}
