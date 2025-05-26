

namespace GamePlanBackend.Application.DTOs.StripePaymentDtos
{
    public class PaymentIntentRequest
    {
        public long Amount { get; set; }
        public string Currency { get; set; } = "usd";

    }
}
