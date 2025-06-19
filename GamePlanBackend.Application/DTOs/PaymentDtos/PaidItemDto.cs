namespace GamePlanBackend.Application.DTOs.PaymentDtos
{
    public class PaidItemDto
    {
        public string? ChecklistName { get; set; }
        public string? ToolName { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
