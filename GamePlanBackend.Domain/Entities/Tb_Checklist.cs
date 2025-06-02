using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_Checklist
    {
        [Key]
        public int Id { get; set; }

        public string ChecklistId { get; set; } = null!;

        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string? Icon { get; set; }

        public decimal PriceCents { get; set; }

        public string? Type { get; set; }

        public string? Variant { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }

}
