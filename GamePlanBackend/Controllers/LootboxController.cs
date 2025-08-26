using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.LootboxDtos;
using GamePlanBackend.Domain.Interference.ILootboxService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LootboxController : ControllerBase
    {
        private readonly ILootboxService _lootboxService;

        public LootboxController(ILootboxService lootboxService)
        {
            _lootboxService = lootboxService;
        }


        [HttpGet("lootboxes")]
        public ActionResult<ResponseModel> GetLootboxDetails()
        {
            try
            {
                var result = _lootboxService.GetLootboxDetailsAsync();
                if (result.IsError)
                {
                    return BadRequest(result.ResponseMessage);
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    IsError = true,


                    ResponseMessage = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

       
        [HttpPost("lootbox open")]
        public ActionResult<ResponseModel> OpenLootbox([FromBody] LootboxOpenLogRequestDto requestDto)
        {
            try
            {
                var result = _lootboxService.OpenLootboxAsync(requestDto);
                if (result.IsError)
                {
                    return BadRequest(result.ResponseMessage);
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    IsError = true,
                    ResponseMessage = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        
        [HttpGet("logs/{userId}")]
        public ActionResult<ResponseModel> GetLootboxOpenLogs(int userId)
        {
            try
            {
                var result = _lootboxService.GetLootboxOpenLogsAsync(userId);
                if (result.IsError)
                {
                    return BadRequest(result.ResponseMessage);
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    IsError = true,
                    ResponseMessage = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }
    }

}
