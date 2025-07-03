using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.ChecklistDtos;
using GamePlanBackend.Domain.Interference.IChecklistService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChecklistController : ControllerBase
    {
        private readonly IChecklistService _service;

        public ChecklistController(IChecklistService service)
        {
            _service = service;
        }

        [HttpPost("add")]
        public IActionResult Add([FromBody] ChecklistDto dto)
        {
            try
            {
                var result = _service.AddChecklist(dto);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("{checklistId}")]
        public IActionResult GetById(string checklistId)
        {
            try
            {
                var result = _service.GetChecklistById(checklistId);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);  
            }
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            try
            {
                var result = _service.GetAllChecklists();
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

    }
}
