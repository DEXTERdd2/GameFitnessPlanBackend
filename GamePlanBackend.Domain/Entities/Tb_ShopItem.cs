using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_ShopItem
    {
        [Key]
        public int Id { get; set; }

        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

      
        [ForeignKey("Tb_ItemCategory")]          
        public int CategoryId { get; set; }

        [ForeignKey("Tb_ItemRarity")]            
        public int RarityId { get; set; }

        public int Coins { get; set; } = 0;
        public int DiscountPercent { get; set; } = 0; 

        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual Tb_ItemCategory Category { get; set; } = null!;
        public virtual Tb_ItemRarity Rarity { get; set; } = null!;
    }
}
