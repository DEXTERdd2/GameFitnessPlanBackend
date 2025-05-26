using GamePlanBackend.Application.DTOs.StripePaymentDtos;
using Microsoft.AspNetCore.Mvc;


namespace ArcadeGameBackend.Domain.Interfaces.IStripePaymentService
{
    public interface IStripePaymentService
    {
        Task<IActionResult> CreatePaymentIntent(PaymentIntentRequest paymentRequest);
        Task<CreateCheckoutSessionDto> CreateCheckoutSession(CreateCheckoutSessionDto checkoutRequest);
        
    }

}
