using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Domain.Interference.IPaymentService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/user/paid-items")]
    public class PaidItemsController : ControllerBase
    {
        private readonly IPaidItemsService _paidItemsService;

        public PaidItemsController(IPaidItemsService paidItemsService)
        {
            _paidItemsService = paidItemsService;
        }

        [HttpGet]
        public IActionResult GetPaidItems(int userId)
        {
            try
            {
                var result = _paidItemsService.GetPaidItems(userId);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Error fetching paid items." + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }
    }
}
