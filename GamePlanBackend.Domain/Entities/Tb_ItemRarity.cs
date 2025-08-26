
using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_ItemRarity
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;  // e.g., "Rare"
        public string Code { get; set; } = string.Empty;  // e.g., "rare"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
