using System;
using GamePlanBackend.Application.Common.ResponseType;                 // ResponseModel
using GamePlanBackend.Application.DTOs.QuizCooldownDtos;              // StartCooldownDto
using GamePlanBackend.Domain.Interference.IQuizCooldownService;       // IQuizCooldownService
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/quiz")]
    public class QuizCooldownController : ControllerBase
    {
        private readonly IQuizCooldownService _cooldownService;

        public QuizCooldownController(IQuizCooldownService cooldownService)
        {
            _cooldownService = cooldownService;
        }

        [HttpPost("cooldown/activate")]
        public IActionResult ActivateCooldown([FromBody] StartCooldownDto request)
        {
            try
            {
                var result = _cooldownService.ActivateCooldown(request);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseModel
                {
                    statusCode = 500,
                    Message = "Cooldown activation failed: " + ex.Message
                });
            }
        }

    }
}
