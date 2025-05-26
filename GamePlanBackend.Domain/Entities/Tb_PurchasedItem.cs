
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_PurchasedItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Tb_User")]
        public int UserId { get; set; }
        public virtual Tb_User? User { get; set; }

        [Required]
        public string? ItemType { get; set; }

        [Required]
        public string? ItemSlug { get; set; }

        public string? StripePaymentId { get; set; }

        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
    }
}
