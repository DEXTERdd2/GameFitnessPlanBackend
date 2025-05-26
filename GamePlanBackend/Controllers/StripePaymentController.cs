using ArcadeGameBackend.Domain.Interfaces.IStripePaymentService;
using GamePlanBackend.Application.DTOs.StripePaymentDtos;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [Route("api/payment")]
    [ApiController]
    public class StripePaymentController : ControllerBase
    {
        private readonly IStripePaymentService _stripePaymentService;


        public StripePaymentController(IStripePaymentService stripePaymentService)
        {
            _stripePaymentService = stripePaymentService;
        }

        // ✅ API 1: Create Payment Intent (For Stripe Elements)
        [HttpPost("create-payment-intent")]
        public async Task<IActionResult> CreatePaymentIntent([FromBody] PaymentIntentRequest request)
        {
            try
            {
                var response = await _stripePaymentService.CreatePaymentIntent(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // ✅ API 2: Create Checkout Session (For QR Code Payments)
        [HttpPost("create-checkout-session")]
        public async Task<IActionResult> CreateCheckoutSession([FromBody] CreateCheckoutSessionDto request)
        {
            try
            {
                var response = await _stripePaymentService.CreateCheckoutSession(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
