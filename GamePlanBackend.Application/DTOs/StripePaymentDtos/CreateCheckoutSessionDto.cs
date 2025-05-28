

namespace GamePlanBackend.Application.DTOs.StripePaymentDtos
{
    public class CreateCheckoutSessionDto
    {
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
        public string? ProductName { get; set; }
        public string SuccessUrl { get; set; } = "https://yourdomain.com/success";
        public string CancelUrl { get; set; } = "https://yourdomain.com/cancel";
        public string CheckoutUrl { get; set; }
    }
}
