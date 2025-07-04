using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Domain.Interference.IUserChecklistProgressService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/user/checklist-progress")]
    public class ChecklistProgressController : ControllerBase
    {
        private readonly IUserChecklistProgressService _progressService;

        public ChecklistProgressController(IUserChecklistProgressService progressService)
        {
            _progressService = progressService;
        }

        [HttpGet("{userId}/{checklistId}")]
        public IActionResult GetChecklistProgress(int userId, string checklistId)
        {
            try
            {
                var result = _progressService.GetUserChecklistProgress(userId, checklistId);

              
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error while fetching checklist progress. " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }

        }
    }
}
