using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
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
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error" + ex.Message
                };
                return StatusCode(500, errorResponse);
             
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
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error" + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost("save-and-apply-refill")]
        public async Task<IActionResult> SavePaymentAndApplyRefill([FromBody] HeartPaymentSaveDto dto)
        {
            try
            {
                var result = await _paymentService.SavePaymentAndApplyRefill(dto); 
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error" + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }



        [HttpPost("doublexp/save")]
        public IActionResult SaveDoubleXp([FromBody] DoubleXpPaymentSaveDto dto)
        {
            try 
            { 
                var result = _paymentService.SaveDoubleXpPayment(dto);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error" + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }


        [HttpPost("quiz-frenzy/activate")]
        public IActionResult ActivateQuizFrenzy([FromBody] QuizFrenzyPaymentSaveDto dto)
        {
            try { 

            var result = _paymentService.ActivateQuizFrenzy(dto);
            return StatusCode(result.statusCode, result);

            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error" + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

    
        [HttpGet("quiz-frenzy/status/{userId}")]
        public IActionResult GetQuizFrenzyStatus(int userId)
        {
            try {

            var result = _paymentService.GetQuizFrenzyStatus(userId);
            return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Internal server error" + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }


    }

}
