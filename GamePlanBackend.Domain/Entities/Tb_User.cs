using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string? Name { get; set; } 

        [Required, MaxLength(150)]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? ResetCode { get; set; }
        public DateTime? ResetCodeExpiry { get; set; }

        [JsonIgnore]
        public virtual ICollection<Tb_PurchasedItem>? PurchasedItems { get; set; }
    }
}
