
using ArcadeGameBackend.Domain.Interfaces.IStripePaymentService;
using GamePlanBackend.Application.DTOs.StripePaymentDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;

namespace GamePlanBackend.Infrastructure.Services.StripePaymentService
{
    public class StripePaymentService : IStripePaymentService
    {
        private readonly string _stripeSecretKey;


        public StripePaymentService(IConfiguration configuration)
        {
            _stripeSecretKey = configuration["Stripe:SecretKey"]
                ?? throw new ArgumentNullException("Stripe secret key is missing in configuration.");
            StripeConfiguration.ApiKey = _stripeSecretKey;


        }

        // ✅ Create Payment Intent (For Stripe Elements)
        public async Task<IActionResult> CreatePaymentIntent(PaymentIntentRequest paymentRequest)
        {
            try
            {
                if (paymentRequest.Amount <= 0)
                    throw new ArgumentException("Amount must be greater than zero.");

                var options = new PaymentIntentCreateOptions
                {
                    Amount = paymentRequest.Amount * 100, // Convert to cents (Stripe expects cents)
                    Currency = paymentRequest.Currency.ToLower(),
                    PaymentMethodTypes = new List<string> { "card" }
                };

                var service = new PaymentIntentService();
                var paymentIntent = await service.CreateAsync(options);

                // Return only clientSecret without additional metadata
                return new JsonResult(new { clientSecret = paymentIntent.ClientSecret });
            }
            catch (StripeException ex)
            {
                return new BadRequestObjectResult(new { error = $"Stripe Error: {ex.StripeError.Message}" });
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new { error = $"Payment Intent Creation Failed: {ex.Message}" });
            }
        }

        // ✅ Create Checkout Session (For QR Code)
        public async Task<CreateCheckoutSessionDto> CreateCheckoutSession(CreateCheckoutSessionDto checkoutRequest)
        {
            try
            {
                if (checkoutRequest.Amount <= 0)
                    throw new ArgumentException("Amount must be greater than zero.");

                var sessionService = new SessionService();

                // Create the session first, without referencing session.Id in the metadata
                var session = await sessionService.CreateAsync(new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = checkoutRequest.Currency,
                        UnitAmount = (long)(checkoutRequest.Amount * 100), // Convert to cents
                    },
                    Quantity = 1
                }
            },
                    Mode = "payment",
                    SuccessUrl = checkoutRequest.SuccessUrl,
                    CancelUrl = checkoutRequest.CancelUrl,
                });

                return new CreateCheckoutSessionDto
                {
                    Amount = checkoutRequest.Amount,
                    Currency = checkoutRequest.Currency,
                    SuccessUrl = checkoutRequest.SuccessUrl,
                    CancelUrl = checkoutRequest.CancelUrl,
                    CheckoutUrl = session.Url
                };
            }
            catch (StripeException ex)
            {
                throw new Exception($"Stripe Error: {ex.StripeError.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Checkout Session Creation Failed: {ex.Message}");
            }
        }
    }
}
