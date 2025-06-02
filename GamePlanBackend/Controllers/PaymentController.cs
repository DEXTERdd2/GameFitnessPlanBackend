using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.DTOs.PaymentDtos;
using GamePlanBackend.Domain.Interference.IPaymentService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("save")]
        public IActionResult SavePayment([FromBody] PaymentDto paymentDto)
        {
            try
            {
                var result = _paymentService.SavePayment(paymentDto);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse(ex.Message, "Internal server error"));
            }
        }

        [HttpGet("all")]
        public IActionResult GetAllPayments()
        {
            try
            {
                var result = _paymentService.GetAllPayments();
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse(ex.Message, "Internal server error"));
            }
        }
    }
}
