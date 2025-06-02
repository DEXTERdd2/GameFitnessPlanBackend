

namespace GamePlanBackend.Application.DTOs.PaymentDtos
{
    public class PaymentDto
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? ChecklistName { get; set; }
        public string? ToolName { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; } = "Paid";
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
